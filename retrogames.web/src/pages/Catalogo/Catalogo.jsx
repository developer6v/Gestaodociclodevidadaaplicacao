import { useSearchParams } from 'react-router-dom'

import { generoApi, jogoApi, plataformaApi } from '../../api/servicos'
import CardJogo from '../../components/CardJogo.jsx'
import Icone from '../../components/Icone.jsx'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'
import Paginacao from '../../components/Paginacao.jsx'
import { useConsulta } from '../../hooks/useConsulta'
import { obterUrlCapa } from '../../lib/capas'

const TAMANHO_PAGINA = 12

// Capas que enfeitam a vitrine (ids de jogos dos dados de exemplo). Sem foto, a capa não aparece.
const CAPAS_DA_VITRINE = [5, 7, 17].map(obterUrlCapa).filter(Boolean)

// Filtro em botões: todas as opções ficam à vista e a escolhida fica marcada.
// Substitui a caixa de seleção; cada botão informa o estado com aria-pressed.
function FiltroOpcoes({ titulo, textoTodos, opcoes, valor, aoEscolher }) {
  return (
    <div className="filtro-opcoes" role="group" aria-label={titulo}>
      <span className="filtro-opcoes-titulo">{titulo}</span>
      <div className="filtro-opcoes-lista">
        <button
          type="button"
          className="opcao-filtro"
          aria-pressed={valor === ''}
          onClick={() => aoEscolher('')}
        >
          {textoTodos}
        </button>
        {opcoes.map((opcao) => (
          <button
            key={opcao.id}
            type="button"
            className="opcao-filtro"
            aria-pressed={valor === String(opcao.id)}
            onClick={() => aoEscolher(String(opcao.id))}
          >
            {opcao.nome}
          </button>
        ))}
      </div>
    </div>
  )
}

export default function Catalogo() {
  // Os filtros ficam na URL: o link pode ser compartilhado e o Voltar do navegador funciona.
  const [parametros, setParametros] = useSearchParams()
  const busca = parametros.get('busca') ?? ''
  const idPlataforma = parametros.get('idPlataforma') ?? ''
  const idGenero = parametros.get('idGenero') ?? ''
  const pagina = Math.max(1, Number(parametros.get('pagina')) || 1)
  const temFiltro = Boolean(busca || idPlataforma || idGenero)

  // As listas dos filtros carregam uma vez; os jogos recarregam quando um filtro da URL muda.
  const plataformas = useConsulta(plataformaApi.listar)
  const generos = useConsulta(generoApi.listar)
  const jogos = useConsulta(
    () =>
      jogoApi.listar({
        busca: busca || undefined,
        idPlataforma: idPlataforma || undefined,
        idGenero: idGenero || undefined,
        pagina,
        tamanhoPagina: TAMANHO_PAGINA,
      }),
    parametros.toString(),
  )

  // Trocar um filtro volta à página 1.
  function alterarFiltro(nome, valor) {
    const novos = new URLSearchParams(parametros)
    if (valor) novos.set(nome, valor)
    else novos.delete(nome)
    novos.delete('pagina')
    setParametros(novos)
  }

  function mudarPagina(numero) {
    const novos = new URLSearchParams(parametros)
    if (numero > 1) novos.set('pagina', String(numero))
    else novos.delete('pagina')
    setParametros(novos)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  function aoBuscar(evento) {
    evento.preventDefault()
    const texto = new FormData(evento.currentTarget).get('busca')?.toString().trim() ?? ''
    alterarFiltro('busca', texto)
  }

  const resultado = jogos.dados
  const total = resultado?.totalItens ?? 0

  return (
    <>
      <section className="vitrine">
        <div className="vitrine-conteudo">
          <p className="vitrine-chamada">Aperte start</p>
          <h1 className="vitrine-titulo">Clássicos usados, prontos para jogar de novo</h1>
          <p className="vitrine-texto">
            Cartuchos e discos testados um a um. Escolha a plataforma, ache o seu jogo e leve para casa.
          </p>
        </div>

        {/* Enfeite: três capas da loja, só em telas largas. */}
        <div className="vitrine-capas" aria-hidden="true">
          {CAPAS_DA_VITRINE.map((url) => (
            <img key={url} src={url} alt="" />
          ))}
        </div>
      </section>

      <section className="painel filtros" aria-label="Busca e filtros">
        <form className="filtros-busca" onSubmit={aoBuscar} role="search">
          <label htmlFor="busca" className="visually-hidden">
            Buscar por nome
          </label>
          <div className="input-group">
            {/* key: quando a busca da URL muda (Voltar do navegador), o campo acompanha. */}
            <input
              key={busca}
              id="busca"
              name="busca"
              type="search"
              className="form-control"
              placeholder="Buscar por nome. Ex.: Mario, Sonic..."
              defaultValue={busca}
              maxLength={150}
              autoComplete="off"
            />
            <button type="submit" className="btn btn-primary">
              <Icone nome="busca" tamanho={18} />
              Buscar
            </button>
          </div>
        </form>

        <FiltroOpcoes
          titulo="Plataforma"
          textoTodos="Todas"
          opcoes={plataformas.dados ?? []}
          valor={idPlataforma}
          aoEscolher={(id) => alterarFiltro('idPlataforma', id)}
        />

        <FiltroOpcoes
          titulo="Gênero"
          textoTodos="Todos"
          opcoes={generos.dados ?? []}
          valor={idGenero}
          aoEscolher={(id) => alterarFiltro('idGenero', id)}
        />

        {temFiltro && (
          <button type="button" className="btn btn-outline-primary filtros-limpar" onClick={() => setParametros({})}>
            Limpar filtros
          </button>
        )}
      </section>

      <section aria-label="Jogos à venda" aria-busy={jogos.carregando}>
        {jogos.erro && <MensagemErro mensagem={jogos.erro} aoTentarNovamente={jogos.recarregar} />}

        {!jogos.erro && !resultado && <Carregando texto="Carregando o catálogo..." />}

        {!jogos.erro && resultado && (
          <>
            <p className="contagem-resultados" role="status">
              {jogos.carregando
                ? 'Atualizando a lista...'
                : total === 0
                  ? 'Nenhum jogo encontrado'
                  : `${total} ${total === 1 ? 'jogo encontrado' : 'jogos encontrados'}`}
            </p>

            {resultado.itens.length === 0 ? (
              <EstadoVazio titulo="Nenhum jogo combina com a sua busca" icone="busca">
                <p>Confira a grafia, tente outra palavra ou veja o catálogo inteiro.</p>
                <button type="button" className="btn btn-primary" onClick={() => setParametros({})}>
                  Ver todos os jogos
                </button>
              </EstadoVazio>
            ) : (
              <div className={`row g-3 g-lg-4 ${jogos.carregando ? 'lista-atualizando' : ''}`}>
                {resultado.itens.map((jogo) => (
                  <div key={jogo.id} className="col-12 col-sm-6 col-lg-4 col-xl-3">
                    <CardJogo jogo={jogo} />
                  </div>
                ))}
              </div>
            )}

            <Paginacao pagina={resultado.pagina} totalPaginas={resultado.totalPaginas} aoMudar={mudarPagina} />
          </>
        )}
      </section>
    </>
  )
}
