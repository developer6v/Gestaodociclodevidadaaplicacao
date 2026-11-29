// Ícones próprios, em SVG inline: sem pacote de ícones e sem imagens de terceiros.
const TRACOS = {
  carrinho: (
    <>
      <path d="M3 4h2.5l2.2 10.5h10.1L20 7H7" />
      <circle cx="9.5" cy="19" r="1.5" />
      <circle cx="17" cy="19" r="1.5" />
    </>
  ),
  busca: (
    <>
      <circle cx="11" cy="11" r="6.5" />
      <path d="M16 16l4.5 4.5" />
    </>
  ),
  usuario: (
    <>
      <circle cx="12" cy="8" r="4" />
      <path d="M4.5 20.5c1-4 4-6 7.5-6s6.500 2 7.500 6" />
    </>
  ),
  sair: (
    <>
      <path d="M10 4H5v16h5" />
      <path d="M14 8l4 4-4 4" />
      <path d="M18 12H9" />
    </>
  ),
  lixeira: (
    <>
      <path d="M4 7h16" />
      <path d="M9 7V4h6v3" />
      <path d="M6.5 7l1 13h9l1-13" />
      <path d="M10 11v5M14 11v5" />
    </>
  ),
  editar: (
    <>
      <path d="M4 20h4L19 9l-4-4L4 16v4z" />
      <path d="M13.500 6.500l4 4" />
    </>
  ),
  mais: <path d="M12 5v14M5 12h14" />,
  menos: <path d="M5 12h14" />,
  voltar: (
    <>
      <path d="M11 6l-6 6 6 6" />
      <path d="M5 12h14" />
    </>
  ),
  confirmar: <path d="M4.500 12.500l5 5L19.500 7" />,
  alerta: (
    <>
      <path d="M12 3.500l9.500 16.500h-19L12 3.500z" />
      <path d="M12 10v4.500" />
      <path d="M12 17.200v.300" />
    </>
  ),
  pedidos: (
    <>
      <path d="M4 8l8-4 8 4v8l-8 4-8-4V8z" />
      <path d="M4 8l8 4 8-4" />
      <path d="M12 12v8" />
    </>
  ),
  controle: (
    <>
      <rect x="2.500" y="7.500" width="19" height="10" rx="3" />
      <path d="M7.500 10.500v4M5.500 12.500h4" />
      <path d="M15.500 14v.300M18 11.500v.300" />
    </>
  ),
  vazio: (
    <>
      <rect x="4" y="4" width="16" height="16" rx="2" />
      <path d="M9 10v.300M15 10v.300" />
      <path d="M9 16c1-1.300 2-2 3-2s2 .700 3 2" />
    </>
  ),
  ajustes: (
    <>
      <path d="M4 7h10M18 7h2M4 17h2M10 17h10" />
      <circle cx="16" cy="7" r="2" />
      <circle cx="8" cy="17" r="2" />
    </>
  ),
}

// Decorativo por padrão (aria-hidden). Passe `rotulo` quando o ícone for a única informação.
export default function Icone({ nome, tamanho = 20, rotulo, className = '' }) {
  return (
    <svg
      className={`icone ${className}`}
      width={tamanho}
      height={tamanho}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2"
      strokeLinecap="round"
      strokeLinejoin="round"
      role={rotulo ? 'img' : undefined}
      aria-label={rotulo}
      aria-hidden={rotulo ? undefined : true}
      focusable="false"
    >
      {TRACOS[nome]}
    </svg>
  )
}
