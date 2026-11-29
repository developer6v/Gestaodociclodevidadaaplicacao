import { useState } from 'react'
import { Link, useLocation, useSearchParams } from 'react-router-dom'

import { obterMensagemErro } from '../../api/erros'
import { jogoApi } from '../../api/servicos'
import Icone from '../../components/Icone.jsx'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'
import Paginacao from '../../components/Paginacao.jsx'
import { useConsulta } from '../../hooks/useConsulta'
import { formatarPreco } from '../../lib/formato'

const TAMANHO_PAGINA = 10

// Lista de jogos do administrador: mostra também os inativos (RN04).
export default function Jogos() {
  const [parametros, setParametros] = useSearchParams()
  const busca = parametros.get('busca') ?? ''
  const pagina = Math.max(1, Number(parametros.get('pagina')) || 1)
  const mensagemDaGravacao = useLocation().state?.mensagem

  const {
    dados: resultado,
    erro,
    carregando,
    recarregar,
  } = useConsulta(
    () =>
      jogoApi.listar({
        busca: busca || undefined,
        pagina,
        tamanhoPagina: TAMANHO_PAGINA,
        incluirInativos: true,
      }),
    parametros.toString(),
  )

  const [idDesativando, setIdDesativando] = useState(null)
  const [mensagemErro, setMensagemErro] = useState('')
  const [mensagemSucesso, setMensagemSucesso] = useState('')

  function aoBuscar(evento) {
    evento.preventDefault()
    const texto = new FormData(evento.currentTarget).get('busca')?.toString().trim() ?? ''
    setParametros(texto ? { busca: texto } : {})
  }

  function mudarPagina(numero) {
    const novos = new URLSearchParams(parametros)
    if (numero > 1) novos.set('pagina', String(numero))
    else novos.delete('pagina')
    setParametros(novos)
  }

  async function desativar(jogo) {
    const confirmou = window.confirm(
      `Desativar “${jogo.nome}”? O jogo sai do catálogo, mas continua cadastrado e pode ser reativado na edição.`,
    )
    if (!confirmou) return

    setIdDesativando(jogo.id)
    setMensagemErro('')
    setMensagemSucesso('')
    try {
      await jogoApi.desativar(jogo.id)
      setMensagemSucesso(`“${jogo.nome}” foi desativado e saiu do catálogo.`)
      recarregar()
    } catch (falha) {
      setMensagemErro(obterMensagemErro(falha))
    } finally {
      setIdDesativando(null)
    }
  }

  return (
    <>
      <div className="cabecalho-pagina">
        <h1 className="titulo-pagina mb-0">Jogos</h1>
        <Link to="/admin/jogos/novo" className="btn btn-primary">
          <Icone nome="mais" tamanho={18} />
          Novo jogo
        </Link>
      </div>

      {(mensagemSucesso || mensagemDaGravacao) && (
        <div className="aviso aviso-sucesso" role="status">
          <Icone nome="confirmar" />
          <span>{mensagemSucesso || mensagemDaGravacao}</span>
        </div>
      )}
      {mensagemErro && (
        <div className="aviso aviso-erro" role="alert">
          <Icone nome="alerta" />
          <span>{mensagemErro}</span>
        </div>
      )}

      <form className="painel filtros" onSubmit={aoBuscar} role="search">
        <label htmlFor="busca" className="form-label">
          Buscar por nome
        </label>
        <div className="input-group">
          <input
            key={busca}
            id="busca"
            name="busca"
            type="search"
            className="form-control"
            defaultValue={busca}
            maxLength={150}
            autoComplete="off"
          />
          <button type="submit" className="btn btn-primary">
            <Icone nome="busca" tamanho={18} />
            Buscar
          </button>
          {busca && (
            <button type="button" className="btn btn-outline-primary" onClick={() => setParametros({})}>
              Limpar
            </button>
          )}
        </div>
      </form>

      {erro && <MensagemErro mensagem={erro} aoTentarNovamente={recarregar} />}
      {!erro && !resultado && carregando && <Carregando texto="Carregando os jogos..." />}

      {!erro && resultado && resultado.itens.length === 0 && (
        <EstadoVazio titulo={busca ? 'Nenhum jogo com esse nome' : 'Nenhum jogo cadastrado'} icone="controle">
          <p>{busca ? 'Tente outra palavra ou limpe a busca.' : 'Comece incluindo o primeiro jogo.'}</p>
          <Link to="/admin/jogos/novo" className="btn btn-primary">
            Novo jogo
          </Link>
        </EstadoVazio>
      )}

      {!erro && resultado && resultado.itens.length > 0 && (
        <>
          <div className={`painel painel-tabela ${carregando ? 'lista-atualizando' : ''}`}>
            <div className="table-responsive">
              <table className="table align-middle mb-0">
                <thead>
                  <tr>
                    <th scope="col">Nome</th>
                    <th scope="col">Plataforma</th>
                    <th scope="col" className="text-end">
                      Preço
                    </th>
                    <th scope="col" className="text-end">
                      Estoque
                    </th>
                    <th scope="col">Situação</th>
                    <th scope="col" className="text-end">
                      Ações
                    </th>
                  </tr>
                </thead>
                <tbody>
                  {resultado.itens.map((jogo) => (
                    <tr key={jogo.id} className={jogo.ativo ? '' : 'linha-inativa'}>
                      <td>{jogo.nome}</td>
                      <td>{jogo.nomePlataforma}</td>
                      <td className="text-end text-nowrap">{formatarPreco(jogo.preco)}</td>
                      <td className="text-end">{jogo.estoque}</td>
                      <td>
                        <span className={`situacao ${jogo.ativo ? 'situacao-pago' : 'situacao-cancelado'}`}>
                          {jogo.ativo ? 'Ativo' : 'Inativo'}
                        </span>
                      </td>
                      <td>
                        <div className="acoes-tabela">
                          <Link
                            to={`/admin/jogos/${jogo.id}/editar`}
                            className="btn btn-outline-primary"
                            aria-label={`Editar ${jogo.nome}`}
                          >
                            <Icone nome="editar" tamanho={18} />
                            Editar
                          </Link>
                          <button
                            type="button"
                            className="btn btn-outline-danger"
                            onClick={() => desativar(jogo)}
                            disabled={!jogo.ativo || idDesativando === jogo.id}
                            aria-label={`Desativar ${jogo.nome}`}
                          >
                            <Icone nome="lixeira" tamanho={18} />
                            {idDesativando === jogo.id ? 'Desativando...' : 'Desativar'}
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <Paginacao pagina={resultado.pagina} totalPaginas={resultado.totalPaginas} aoMudar={mudarPagina} />
        </>
      )}
    </>
  )
}
