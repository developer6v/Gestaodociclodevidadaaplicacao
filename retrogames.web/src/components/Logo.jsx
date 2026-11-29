// Logotipo do grupo: um cartucho em pixel art com o nome da loja.
export default function Logo({ compacto = false }) {
  return (
    <span className="logo">
      <svg
        className="logo-simbolo"
        viewBox="0 0 32 32"
        width="36"
        height="36"
        shapeRendering="crispEdges"
        aria-hidden="true"
        focusable="false"
      >
        <rect x="11" y="3" width="10" height="4" fill="var(--rg-ciano)" />
        <rect x="4" y="7" width="24" height="20" fill="var(--rg-amarelo)" />
        <rect x="4" y="7" width="24" height="4" fill="var(--rg-rosa)" />
        <rect x="4" y="25" width="24" height="2" fill="#c9952a" />
        <rect x="9" y="14" width="2" height="8" fill="var(--rg-fundo)" />
        <rect x="6" y="17" width="8" height="2" fill="var(--rg-fundo)" />
        <rect x="18" y="19" width="3" height="3" fill="var(--rg-fundo)" />
        <rect x="23" y="15" width="3" height="3" fill="var(--rg-fundo)" />
      </svg>
      {!compacto && (
        <span className="logo-nome">
          Retro<span className="logo-destaque">Games</span>
        </span>
      )}
    </span>
  )
}
