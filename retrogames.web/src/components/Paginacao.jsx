// Mostra no máximo 5 números em volta da página atual.
function paginasVisiveis(pagina, totalPaginas) {
  const inicio = Math.max(1, Math.min(pagina - 2, totalPaginas - 4))
  const fim = Math.min(totalPaginas, inicio + 4)
  const paginas = []
  for (let numero = inicio; numero <= fim; numero++) paginas.push(numero)
  return paginas
}

export default function Paginacao({ pagina, totalPaginas, aoMudar }) {
  if (!totalPaginas || totalPaginas <= 1) return null

  return (
    <nav aria-label="Páginas de resultados" className="mt-4">
      <ul className="pagination justify-content-center flex-wrap gap-1 mb-0">
        <li className={`page-item ${pagina <= 1 ? 'disabled' : ''}`}>
          <button
            type="button"
            className="page-link"
            onClick={() => aoMudar(pagina - 1)}
            disabled={pagina <= 1}
          >
            Anterior
          </button>
        </li>

        {paginasVisiveis(pagina, totalPaginas).map((numero) => (
          <li key={numero} className={`page-item ${numero === pagina ? 'active' : ''}`}>
            <button
              type="button"
              className="page-link"
              onClick={() => aoMudar(numero)}
              aria-current={numero === pagina ? 'page' : undefined}
              aria-label={`Página ${numero}`}
            >
              {numero}
            </button>
          </li>
        ))}

        <li className={`page-item ${pagina >= totalPaginas ? 'disabled' : ''}`}>
          <button
            type="button"
            className="page-link"
            onClick={() => aoMudar(pagina + 1)}
            disabled={pagina >= totalPaginas}
          >
            Próxima
          </button>
        </li>
      </ul>
      <p className="text-center text-secondary small mt-2 mb-0">
        Página {pagina} de {totalPaginas}
      </p>
    </nav>
  )
}
