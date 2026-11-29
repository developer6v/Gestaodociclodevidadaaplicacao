import { useState } from 'react'
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'

import { useAutenticacao } from '../hooks/useAutenticacao'
import { useCarrinho } from '../hooks/useCarrinho'
import Icone from './Icone.jsx'
import Logo from './Logo.jsx'

// Moldura comum a todas as telas: menu, área da página (<Outlet />) e rodapé.
export default function Layout() {
  const { usuario, estaAutenticado, ehAdministrador, sair } = useAutenticacao()
  const { quantidadeTotal } = useCarrinho()
  const [menuAberto, setMenuAberto] = useState(false)
  const [saindo, setSaindo] = useState(false)
  const navegar = useNavigate()

  const fecharMenu = () => setMenuAberto(false)
  const primeiroNome = usuario?.nome?.trim().split(/\s+/)[0] ?? ''

  async function aoSair() {
    setSaindo(true)
    try {
      await sair()
    } finally {
      setSaindo(false)
      fecharMenu()
      navegar('/')
    }
  }

  return (
    <div className="pagina">
      <a href="#conteudo" className="pular-para-conteudo">
        Pular para o conteúdo
      </a>

      <header className="cabecalho">
        <nav className="navbar navbar-expand-lg" aria-label="Menu principal">
          <div className="container">
            <Link to="/" className="navbar-brand" onClick={fecharMenu} aria-label="RetroGames: ir para o catálogo">
              <Logo />
            </Link>

            {/* No celular o carrinho fica sempre à vista, fora do menu recolhido. */}
            {!ehAdministrador && (
              <Link
                to="/carrinho"
                className="btn btn-carrinho d-lg-none ms-auto me-2"
                onClick={fecharMenu}
                aria-label={`Carrinho, ${quantidadeTotal} ${quantidadeTotal === 1 ? 'item' : 'itens'}`}
              >
                <Icone nome="carrinho" />
                {quantidadeTotal > 0 && <span className="contador-carrinho">{quantidadeTotal}</span>}
              </Link>
            )}

            <button
              type="button"
              className="navbar-toggler"
              aria-controls="menu-principal"
              aria-expanded={menuAberto}
              aria-label={menuAberto ? 'Fechar menu' : 'Abrir menu'}
              onClick={() => setMenuAberto((aberto) => !aberto)}
            >
              <span className="navbar-toggler-icon" />
            </button>

            <div id="menu-principal" className={`collapse navbar-collapse ${menuAberto ? 'show' : ''}`}>
              <ul className="navbar-nav me-auto">
                <li className="nav-item">
                  <NavLink to="/" end className="nav-link" onClick={fecharMenu}>
                    Catálogo
                  </NavLink>
                </li>

                {estaAutenticado && !ehAdministrador && (
                  <li className="nav-item">
                    <NavLink to="/meus-pedidos" className="nav-link" onClick={fecharMenu}>
                      Meus pedidos
                    </NavLink>
                  </li>
                )}

                {ehAdministrador && (
                  <li className="nav-item dropdown">
                    <button
                      type="button"
                      className="nav-link dropdown-toggle"
                      data-bs-toggle="dropdown"
                      aria-expanded="false"
                    >
                      Administração
                    </button>
                    <ul className="dropdown-menu">
                      <li>
                        <NavLink to="/admin/jogos" className="dropdown-item" onClick={fecharMenu}>
                          Jogos
                        </NavLink>
                      </li>
                      <li>
                        <NavLink to="/admin/plataformas" className="dropdown-item" onClick={fecharMenu}>
                          Plataformas
                        </NavLink>
                      </li>
                    </ul>
                  </li>
                )}
              </ul>

              <ul className="navbar-nav align-items-lg-center gap-lg-2">
                {!ehAdministrador && (
                  <li className="nav-item d-none d-lg-block">
                    <NavLink to="/carrinho" className="nav-link nav-link-carrinho">
                      <Icone nome="carrinho" />
                      Carrinho
                      <span
                        className={`contador-carrinho ${quantidadeTotal === 0 ? 'contador-vazio' : ''}`}
                        aria-label={`${quantidadeTotal} ${quantidadeTotal === 1 ? 'item' : 'itens'}`}
                      >
                        {quantidadeTotal}
                      </span>
                    </NavLink>
                  </li>
                )}

                {estaAutenticado ? (
                  <>
                    <li className="nav-item">
                      <span className="navbar-text saudacao">
                        <Icone nome="usuario" tamanho={18} />
                        Olá, {primeiroNome}
                      </span>
                    </li>
                    <li className="nav-item">
                      <button
                        type="button"
                        className="btn btn-outline-primary w-100"
                        onClick={aoSair}
                        disabled={saindo}
                      >
                        <Icone nome="sair" tamanho={18} />
                        {saindo ? 'Saindo...' : 'Sair'}
                      </button>
                    </li>
                  </>
                ) : (
                  <>
                    <li className="nav-item">
                      <NavLink to="/login" className="nav-link" onClick={fecharMenu}>
                        Entrar
                      </NavLink>
                    </li>
                    <li className="nav-item">
                      <Link to="/cadastro" className="btn btn-primary w-100" onClick={fecharMenu}>
                        Criar conta
                      </Link>
                    </li>
                  </>
                )}
              </ul>
            </div>
          </div>
        </nav>
      </header>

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
