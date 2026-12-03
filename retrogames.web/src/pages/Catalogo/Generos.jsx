import { Link } from 'react-router-dom'

import { generoApi, jogoApi } from '../../api/servicos'
import CapaJogo from '../../components/CapaJogo.jsx'
import Icone from '../../components/Icone.jsx'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'
import { useConsulta } from '../../hooks/useConsulta'

const CAPAS_POR_GENERO = 3

// Busca os gêneros e, para cada um, os primeiros jogos (para as capas) e o total de jogos.
// Usa só rotas públicas que já existem: GET /api/Genero e GET /api/Jogo?idGenero=.
async function listarGenerosComJogos() {
  const generos = await generoApi.listar()

  return Promise.all(
    generos.map(async (genero) => {
      const resultado = await jogoApi.listar({
        idGenero: genero.id,
        pagina: 1,
        tamanhoPagina: CAPAS_POR_GENERO,
      })
      return { ...genero, totalJogos: resultado.totalItens, jogos: resultado.itens }
    }),
  )
}

export default function Generos() {
  const generos = useConsulta(listarGenerosComJogos)

  return (
    <>
      <h1 className="titulo-pagina">Gêneros</h1>
      <p className="texto-apoio">Escolha um gênero para ver os jogos dele no catálogo.</p>

      {generos.erro && <MensagemErro mensagem={generos.erro} aoTentarNovamente={generos.recarregar} />}

      {!generos.erro && !generos.dados && <Carregando texto="Carregando os gêneros..." />}

      {generos.dados?.length === 0 && (
        <EstadoVazio titulo="Ainda não há gêneros cadastrados">
          <Link to="/" className="btn btn-primary">
            Ver o catálogo
          </Link>
        </EstadoVazio>
      )}

      {generos.dados?.length > 0 && (
        <ul className="grade-de-generos">
          {generos.dados.map((genero) => (
            <li key={genero.id}>
              {/* O clique abre o catálogo já filtrado pelo gênero. */}
              <Link to={`/?idGenero=${genero.id}`} className="cartao-genero">
                <span
                  className={`cartao-genero-capas ${genero.jogos.length === 0 ? 'cartao-genero-sem-capas' : ''}`}
                  aria-hidden="true"
                >
                  {genero.jogos.length === 0 && <Icone nome="controle" tamanho={56} />}
                  {genero.jogos.map((jogo) => (
                    <CapaJogo
                      key={jogo.id}
                      id={jogo.id}
                      nome={jogo.nome}
                      nomePlataforma={jogo.nomePlataforma}
                      tamanho="leque"
                    />
                  ))}
                </span>
                <span className="cartao-genero-nome">{genero.nome}</span>
                <span className="cartao-genero-total">
                  {genero.totalJogos === 0
                    ? 'Nenhum jogo no momento'
                    : `${genero.totalJogos} ${genero.totalJogos === 1 ? 'jogo' : 'jogos'}`}
                </span>
              </Link>
            </li>
          ))}
        </ul>
      )}
    </>
  )
}
