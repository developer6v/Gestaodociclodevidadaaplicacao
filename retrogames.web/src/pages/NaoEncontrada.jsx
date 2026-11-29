import { Link } from 'react-router-dom'

export default function NaoEncontrada() {
  return (
    <section className="estado estado-vazio pagina-404">
      <p className="pagina-404-numero" aria-hidden="true">
        404
      </p>
      <h1 className="titulo-pagina">Fim de jogo: página não encontrada</h1>
      <p className="estado-texto">
        O endereço que você abriu não existe ou mudou de lugar. O catálogo continua no mesmo lugar.
      </p>
      <Link to="/" className="btn btn-primary">
        Voltar ao catálogo
      </Link>
    </section>
  )
}
