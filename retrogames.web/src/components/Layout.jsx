import { useState } from 'react'
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'

import { useAutenticacao } from '../hooks/useAutenticacao'
import { useCarrinho } from '../hooks/useCarrinho'
import Icone from './Icone.jsx'
import Logo from './Logo.jsx'

// Moldura comum a todas as telas: topo (marca e conta), menu flutuante,
// área da página (<Outlet />) e rodapé.
export default function Layout() {
  const { usuario, estaAutenticado, ehAdministrador, sair } = useAutenticacao()
  const { quantidadeTotal } = useCarrinho()
  const [saindo, setSaindo] = useState(false)
  const navegar = useNavigate()

  const primeiroNome = usuario?.nome?.trim().split(/\s+/)[0] ?? ''

  async function aoSair() {
    setSaindo(true)
    try {
      await sair()
    } finally {
      setSaindo(false)
      navegar('/')
    }
  }

  return (
    <div className="pagina">
      <a href="#conteudo" className="pular-para-conteudo">
        Pular para o conteúdo
      </a>

      {/* Topo: a marca e tudo o que é da conta (carrinho, entrar, sair). Rola junto com a página. */}
      <header className="topo">
        <div className="container topo-linha">
          <Link to="/" className="topo-marca" aria-label="RetroGames: ir para o catálogo">
            <Logo />
          </Link>

          <div className="topo-conta">
            {!ehAdministrador && (
              <Link
                to="/carrinho"
                className="btn btn-carrinho"
                aria-label={`Carrinho, ${quantidadeTotal} ${quantidadeTotal === 1 ? 'item' : 'itens'}`}
              >
                <Icone nome="carrinho" />
                <span className="topo-texto-longo">Carrinho</span>
                {quantidadeTotal > 0 && <span className="contador-carrinho">{quantidadeTotal}</span>}
              </Link>
            )}

            {estaAutenticado ? (
              <>
                <span className="saudacao topo-texto-longo">
                  <Icone nome="usuario" tamanho={18} />
                  Olá, {primeiroNome}
                </span>
                <button type="button" className="btn btn-outline-primary" onClick={aoSair} disabled={saindo}>
                  <Icone nome="sair" tamanho={18} />
                  {saindo ? 'Saindo...' : 'Sair'}
                </button>
              </>
            ) : (
              <>
                <Link to="/login" className="btn btn-outline-primary">
                  Entrar
                </Link>
                <Link to="/cadastro" className="btn btn-primary">
                  Criar conta
                </Link>
              </>
            )}
          </div>
        </div>
      </header>

      {/* Menu das seções: fica preso no alto da tela enquanto a página rola. */}
      <nav className="menu-flutuante" aria-label="Menu principal">
        <ul className="menu-flutuante-lista">
          <li>
            <NavLink to="/" end className="menu-flutuante-link">
              Catálogo
            </NavLink>
          </li>
          <li>
            <NavLink to="/generos" className="menu-flutuante-link">
              Gêneros
            </NavLink>
          </li>

          {estaAutenticado && !ehAdministrador && (
            <li>
              <NavLink to="/meus-pedidos" className="menu-flutuante-link">
                Meus pedidos
              </NavLink>
            </li>
          )}

          {ehAdministrador && (
            <>
              <li>
                <NavLink to="/admin/jogos" className="menu-flutuante-link">
                  Gerenciar jogos
                </NavLink>
              </li>
              <li>
                <NavLink to="/admin/plataformas" className="menu-flutuante-link">
                  Plataformas
                </NavLink>
              </li>
            </>
          )}
        </ul>
      </nav>

      <main id="conteudo" className="conteudo container" tabIndex={-1}>
        <Outlet />
      </main>

      <footer className="rodape">
        <div className="container rodape-conteudo">
          <Logo />
          <p className="mb-0">Jogos retrô usados, testados e prontos para jogar.</p>
          <p className="mb-0 rodape-nota">Projeto acadêmico · Gestão do Ciclo de Vida da Aplicação</p>
        </div>
      </footer>
    </div>
  )
}
