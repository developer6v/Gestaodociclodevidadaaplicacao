import { useState } from 'react'
import { Link, useParams } from 'react-router-dom'

import { jogoApi } from '../../api/servicos'
import CapaJogo from '../../components/CapaJogo.jsx'
import Icone from '../../components/Icone.jsx'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'
import { QUANTIDADE_MAXIMA } from '../../contexts/CarrinhoProvider.jsx'
import { useAutenticacao } from '../../hooks/useAutenticacao'
import { useCarrinho } from '../../hooks/useCarrinho'
import { useConsulta } from '../../hooks/useConsulta'
import { formatarPreco } from '../../lib/formato'

export default function DetalheJogo() {
  const { id } = useParams()
  const { dados, erro, carregando, recarregar } = useConsulta(() => jogoApi.buscarPorId(id), id)

  if (erro) {
    return (
      <>
        <LinkVoltar />
        <MensagemErro mensagem={erro} aoTentarNovamente={recarregar} />
      </>
    )
  }

  // Trocar de jogo não pode mostrar o jogo anterior: espera a resposta.
  if (carregando || !dados) return <Carregando texto="Carregando o jogo..." />

  // key: ao trocar de jogo, a quantidade e o aviso voltam ao início.
  return <Detalhe key={dados.id} jogo={dados} />
}

function LinkVoltar() {
  return (
    <Link to="/" className="link-voltar">
      <Icone nome="voltar" tamanho={18} />
      Voltar ao catálogo
    </Link>
  )
}

function Detalhe({ jogo }) {
  const { ehAdministrador } = useAutenticacao()
  const { adicionar, quantidadeDoJogo } = useCarrinho()
  const [quantidade, setQuantidade] = useState(1)
  const [aviso, setAviso] = useState(null)

  const disponivel = jogo.ativo !== false && jogo.estoque > 0
  const limite = Math.min(QUANTIDADE_MAXIMA, jogo.estoque)
  const noCarrinho = quantidadeDoJogo(jogo.id)
  const restante = Math.max(0, limite - noCarrinho)
  const opcoes = Array.from({ length: Math.max(1, restante) }, (_, indice) => indice + 1)
  const quantidadeEscolhida = Math.min(quantidade, Math.max(1, restante))

  function aoAdicionar() {
    const adicionadas = adicionar(jogo, quantidadeEscolhida)
    setQuantidade(1)
    setAviso(
      adicionadas > 0
        ? {
            tipo: 'sucesso',
            texto: `${adicionadas} ${adicionadas === 1 ? 'unidade adicionada' : 'unidades adicionadas'} ao carrinho.`,
          }
        : { tipo: 'limite', texto: 'Você já tem no carrinho o máximo deste jogo.' },
    )
  }

  return (
    <>
      <LinkVoltar />

      <article className="row g-4 g-lg-5 detalhe-jogo">
        <div className="col-12 col-md-5">
          <CapaJogo id={jogo.id} nome={jogo.nome} nomePlataforma={jogo.nomePlataforma} tamanho="grande" />
        </div>

        <div className="col-12 col-md-7">
          <span className="etiqueta etiqueta-plataforma etiqueta-solta">{jogo.nomePlataforma}</span>
          <h1 className="titulo-pagina mt-3">{jogo.nome}</h1>

          <dl className="ficha">
            <div>
              <dt>Ano</dt>
              <dd>{jogo.anoLancamento}</dd>
            </div>
            <div>
              <dt>Condição</dt>
              <dd>{jogo.descricaoCondicao}</dd>
            </div>
            <div>
              <dt>Estoque</dt>
              <dd>
                {!disponivel
                  ? 'Esgotado'
                  : jogo.estoque === 1
                    ? 'Última unidade'
                    : `${jogo.estoque} unidades`}
              </dd>
            </div>
          </dl>

          {jogo.generos?.length > 0 && (
            <ul className="lista-generos" aria-label="Gêneros">
              {jogo.generos.map((genero) => (
                <li key={genero.id}>{genero.nome}</li>
              ))}
            </ul>
          )}

          {jogo.descricao && <p className="detalhe-descricao">{jogo.descricao}</p>}

          <div className="painel caixa-compra">
            <p className="preco preco-grande mb-0">{formatarPreco(jogo.preco)}</p>

            {ehAdministrador ? (
              <Link to={`/admin/jogos/${jogo.id}/editar`} className="btn btn-outline-primary">
                <Icone nome="editar" tamanho={18} />
                Editar este jogo
              </Link>
            ) : disponivel ? (
              <>
                <div className="caixa-compra-acoes">
                  <div>
                    <label htmlFor="quantidade" className="form-label">
                      Quantidade
                    </label>
                    <select
                      id="quantidade"
                      className="form-select"
                      value={quantidadeEscolhida}
                      onChange={(evento) => setQuantidade(Number(evento.target.value))}
                      disabled={restante === 0}
                      aria-describedby="ajuda-quantidade"
                    >
                      {opcoes.map((opcao) => (
                        <option key={opcao} value={opcao}>
                          {opcao}
                        </option>
                      ))}
                    </select>
                  </div>
                  <button
                    type="button"
                    className="btn btn-primary btn-lg flex-grow-1"
                    onClick={aoAdicionar}
                    disabled={restante === 0}
                  >
                    <Icone nome="carrinho" />
                    Adicionar ao carrinho
                  </button>
                </div>
                <p id="ajuda-quantidade" className="form-text mb-0">
                  {restante === 0
                    ? `Você já tem ${noCarrinho} no carrinho, o máximo para este jogo.`
                    : noCarrinho > 0
                      ? `Você já tem ${noCarrinho} no carrinho. Dá para levar mais ${restante}.`
                      : `Até ${limite} ${limite === 1 ? 'unidade' : 'unidades'} deste jogo por pedido.`}
                </p>
              </>
            ) : (
              <>
                <button type="button" className="btn btn-secondary btn-lg" disabled>
                  Esgotado
                </button>
                <p className="form-text mb-0">
                  Este jogo não está disponível agora. <Link to="/">Veja outros jogos no catálogo.</Link>
                </p>
              </>
            )}

            {aviso && (
              <div
                className={`aviso ${aviso.tipo === 'sucesso' ? 'aviso-sucesso' : 'aviso-atencao'}`}
                role="status"
              >
                <Icone nome={aviso.tipo === 'sucesso' ? 'confirmar' : 'alerta'} />
                <span>{aviso.texto}</span>
                <span className="aviso-acoes">
                  <Link to="/carrinho" className="btn btn-primary">
                    Ver carrinho
                  </Link>
                  <Link to="/" className="btn btn-outline-primary">
                    Continuar comprando
                  </Link>
                </span>
              </div>
            )}
          </div>
        </div>
      </article>
    </>
  )
}
