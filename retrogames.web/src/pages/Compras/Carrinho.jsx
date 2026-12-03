import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'

import { obterMensagemErro } from '../../api/erros'
import { jogoApi, pedidoApi } from '../../api/servicos'
import CapaJogo from '../../components/CapaJogo.jsx'
import Icone from '../../components/Icone.jsx'
import { EstadoVazio } from '../../components/MensagensEstado.jsx'
import { QUANTIDADE_MINIMA, limiteDoItem } from '../../contexts/CarrinhoProvider.jsx'
import { useCarrinho } from '../../hooks/useCarrinho'
import { formatarPreco } from '../../lib/formato'

// C03 e C04: o carrinho vive no navegador; a API só fica sabendo da compra ao finalizar.
export default function Carrinho() {
  const { itens, quantidadeTotal, valorTotal, alterarQuantidade, remover, esvaziar, sincronizar } =
    useCarrinho()
  const navegar = useNavigate()

  const [confirmando, setConfirmando] = useState(false)
  const [finalizando, setFinalizando] = useState(false)
  const [mensagemErro, setMensagemErro] = useState('')

  // Confere na API o preço, o estoque e se cada jogo continua à venda.
  const atualizarItens = useCallback(
    async (idsDosJogos) => {
      const respostas = await Promise.allSettled(idsDosJogos.map((id) => jogoApi.buscarPorId(id)))
      const jogosPorId = {}
      respostas.forEach((resposta, indice) => {
        if (resposta.status === 'fulfilled') {
          jogosPorId[idsDosJogos[indice]] = resposta.value
        } else if (resposta.reason?.response?.status === 404) {
          jogosPorId[idsDosJogos[indice]] = null // jogo saiu de venda
        }
        // Falha de conexão: mantém o item como está, sem acusar indisponibilidade.
      })
      sincronizar(jogosPorId)
    },
    [sincronizar],
  )

  // Ao abrir o carrinho, atualiza os itens uma vez.
  useEffect(() => {
    const ids = itens.map((item) => item.idJogo)
    if (ids.length > 0) atualizarItens(ids)
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  const itensComProblema = itens.filter((item) => item.disponivel === false || limiteDoItem(item) < 1)
  const podeFinalizar = itens.length > 0 && itensComProblema.length === 0

  async function aoFinalizar() {
    setFinalizando(true)
    setMensagemErro('')
    try {
      const pedido = await pedidoApi.finalizar(itens)
      esvaziar()
      navegar('/meus-pedidos', { replace: true, state: { idPedidoCriado: pedido?.id ?? null } })
    } catch (erro) {
      // 401: o interceptor avisa que a sessão expirou e a RotaProtegida leva ao login,
      // com voltarPara=/carrinho. Os itens continuam guardados.
      setMensagemErro(obterMensagemErro(erro))
      setConfirmando(false)
      setFinalizando(false)
      // Estoque ou disponibilidade mudou: mostra a situação atual de cada item.
      atualizarItens(itens.map((item) => item.idJogo))
    }
  }

  function aoEsvaziar() {
    if (window.confirm('Remover todos os itens do carrinho?')) {
      esvaziar()
      setMensagemErro('')
    }
  }

  if (itens.length === 0) {
    return (
      <>
        <h1 className="titulo-pagina">Carrinho</h1>
        <EstadoVazio titulo="Seu carrinho está vazio" icone="carrinho">
          <p>Escolha um jogo no catálogo e toque em “Adicionar ao carrinho”.</p>
          <Link to="/" className="btn btn-primary">
            Ver o catálogo
          </Link>
        </EstadoVazio>
      </>
    )
  }

  return (
    <>
      <div className="cabecalho-pagina">
        <h1 className="titulo-pagina mb-0">Carrinho</h1>
        <Link to="/" className="link-voltar mb-0">
          <Icone nome="voltar" tamanho={18} />
          Continuar comprando
        </Link>
      </div>

      {mensagemErro && (
        <div className="aviso aviso-erro" role="alert">
          <Icone nome="alerta" />
          <span>
            <strong>{mensagemErro}</strong> Nada foi cobrado e os seus itens continuam no carrinho. Confira
            as quantidades abaixo e finalize de novo.
          </span>
        </div>
      )}

      <div className="row g-4">
        <div className="col-12 col-lg-8">
          <ul className="lista-carrinho" aria-label="Itens do carrinho">
            {itens.map((item) => {
              const limite = limiteDoItem(item)
              const indisponivel = item.disponivel === false || limite < 1
              const opcoes = Array.from({ length: Math.max(limite, 1) }, (_, indice) => indice + 1)

              return (
                <li key={item.idJogo} className={`item-carrinho ${indisponivel ? 'item-indisponivel' : ''}`}>
                  <CapaJogo id={item.idJogo} nome={item.nome} nomePlataforma={item.nomePlataforma} tamanho="pequena" />

                  <div className="item-carrinho-dados">
                    <Link to={`/jogos/${item.idJogo}`} className="item-carrinho-nome">
                      {item.nome}
                    </Link>
                    <p className="item-carrinho-meta">
                      {item.nomePlataforma} · {formatarPreco(item.preco)} cada
                    </p>
                    {indisponivel ? (
                      <p className="item-carrinho-alerta">
                        <Icone nome="alerta" tamanho={16} />
                        Indisponível no momento. Remova para finalizar a compra.
                      </p>
                    ) : (
                      item.quantidade >= limite &&
                      limite < 10 && (
                        <p className="item-carrinho-meta">
                          {limite === 1 ? 'Última unidade em estoque.' : `Só restam ${limite} em estoque.`}
                        </p>
                      )
                    )}
                  </div>

                  <div className="item-carrinho-quantidade">
                    <label htmlFor={`quantidade-${item.idJogo}`} className="visually-hidden">
                      Quantidade de {item.nome}
                    </label>
                    <div className="seletor-quantidade">
                      <button
                        type="button"
                        className="btn btn-outline-primary"
                        onClick={() => alterarQuantidade(item.idJogo, item.quantidade - 1)}
                        disabled={indisponivel || item.quantidade <= QUANTIDADE_MINIMA}
                        aria-label={`Diminuir a quantidade de ${item.nome}`}
                      >
                        <Icone nome="menos" tamanho={18} />
                      </button>
                      <select
                        id={`quantidade-${item.idJogo}`}
                        className="form-select"
                        value={Math.min(item.quantidade, Math.max(limite, 1))}
                        onChange={(evento) => alterarQuantidade(item.idJogo, Number(evento.target.value))}
                        disabled={indisponivel}
                      >
                        {opcoes.map((opcao) => (
                          <option key={opcao} value={opcao}>
                            {opcao}
                          </option>
                        ))}
                      </select>
                      <button
                        type="button"
                        className="btn btn-outline-primary"
                        onClick={() => alterarQuantidade(item.idJogo, item.quantidade + 1)}
                        disabled={indisponivel || item.quantidade >= limite}
                        aria-label={`Aumentar a quantidade de ${item.nome}`}
                      >
                        <Icone nome="mais" tamanho={18} />
                      </button>
                    </div>
                  </div>

                  <p className="item-carrinho-subtotal">
                    <span className="visually-hidden">Subtotal: </span>
                    {formatarPreco(item.preco * item.quantidade)}
                  </p>

                  <button
                    type="button"
                    className="btn btn-outline-danger item-carrinho-remover"
                    onClick={() => remover(item.idJogo)}
                    aria-label={`Remover ${item.nome} do carrinho`}
                  >
                    <Icone nome="lixeira" tamanho={18} />
                    Remover
                  </button>
                </li>
              )
            })}
          </ul>

          <button type="button" className="btn btn-outline-danger mt-3" onClick={aoEsvaziar}>
            <Icone nome="lixeira" tamanho={18} />
            Esvaziar carrinho
          </button>
        </div>

        <div className="col-12 col-lg-4">
          <aside className="painel resumo-pedido" aria-label="Resumo do pedido">
            <h2 className="titulo-secao">{confirmando ? 'Confirme o seu pedido' : 'Resumo'}</h2>

            {confirmando && (
              <ul className="resumo-itens">
                {itens.map((item) => (
                  <li key={item.idJogo}>
                    <span>
                      {item.quantidade}× {item.nome}
                    </span>
                    <span>{formatarPreco(item.preco * item.quantidade)}</span>
                  </li>
                ))}
              </ul>
            )}

            <dl className="resumo-valores">
              <div>
                <dt>Itens</dt>
                <dd>{quantidadeTotal}</dd>
              </div>
              <div className="resumo-total">
                <dt>Total</dt>
                <dd>{formatarPreco(valorTotal)}</dd>
              </div>
            </dl>

            {confirmando ? (
              <>
                <p className="form-text">
                  O valor final é conferido pela loja no momento da compra. Depois de confirmar, o pedido
                  aparece em Meus pedidos.
                </p>
                <div className="d-grid gap-2">
                  <button
                    type="button"
                    className="btn btn-primary btn-lg"
                    onClick={aoFinalizar}
                    disabled={finalizando}
                  >
                    {finalizando ? 'Finalizando...' : 'Confirmar pedido'}
                  </button>
                  <button
                    type="button"
                    className="btn btn-outline-primary"
                    onClick={() => setConfirmando(false)}
                    disabled={finalizando}
                  >
                    Voltar e revisar
                  </button>
                </div>
              </>
            ) : (
              <>
                <div className="d-grid">
                  <button
                    type="button"
                    className="btn btn-primary btn-lg"
                    onClick={() => setConfirmando(true)}
                    disabled={!podeFinalizar}
                    aria-describedby={podeFinalizar ? undefined : 'motivo-bloqueio'}
                  >
                    Finalizar compra
                  </button>
                </div>
                {!podeFinalizar && (
                  <p id="motivo-bloqueio" className="form-text item-carrinho-alerta">
                    <Icone nome="alerta" tamanho={16} />
                    Remova {itensComProblema.length === 1 ? 'o item indisponível' : 'os itens indisponíveis'}{' '}
                    para continuar.
                  </p>
                )}
              </>
            )}
          </aside>
        </div>
      </div>
    </>
  )
}
