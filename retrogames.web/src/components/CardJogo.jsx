import { Link } from 'react-router-dom'

import { formatarPreco } from '../lib/formato'
import CapaJogo from './CapaJogo.jsx'

// Cartão do catálogo: só o que importa para escolher um jogo, e um único botão.
export default function CardJogo({ jogo }) {
  const esgotado = jogo.estoque <= 0

  return (
    <article className={`card card-jogo h-100 ${esgotado ? 'card-jogo-esgotado' : ''}`}>
      <div className="card-jogo-capa">
        <CapaJogo id={jogo.id} nome={jogo.nome} nomePlataforma={jogo.nomePlataforma} />
        {esgotado && <span className="etiqueta etiqueta-esgotado">Esgotado</span>}
      </div>

      <div className="card-body d-flex flex-column">
        {/* A plataforma fica fora da capa, para não cobrir a foto. */}
        <span className="etiqueta etiqueta-plataforma card-jogo-plataforma">{jogo.nomePlataforma}</span>
        <h2 className="card-jogo-nome">{jogo.nome}</h2>
        <p className="card-jogo-meta">
          {jogo.anoLancamento} · {jogo.descricaoCondicao}
        </p>

        {jogo.generos?.length > 0 && (
          <ul className="lista-generos" aria-label="Gêneros">
            {jogo.generos.map((genero) => (
              <li key={genero}>{genero}</li>
            ))}
          </ul>
        )}

        <div className="card-jogo-rodape mt-auto">
          <span className="preco">{formatarPreco(jogo.preco)}</span>
          <Link to={`/jogos/${jogo.id}`} className="btn btn-primary stretched-link">
            Ver jogo<span className="visually-hidden">: {jogo.nome}</span>
          </Link>
        </div>
      </div>
    </article>
  )
}
