import { useState } from 'react'
import { Link, Navigate, useNavigate, useSearchParams } from 'react-router-dom'

import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import Icone from '../../components/Icone.jsx'
import { Carregando } from '../../components/MensagensEstado.jsx'
import { useAutenticacao } from '../../hooks/useAutenticacao'
import { comDestino, obterDestino } from '../../lib/navegacao'

export default function Login() {
  const { entrar, estaAutenticado, carregando } = useAutenticacao()
  const [parametros] = useSearchParams()
  const navegar = useNavigate()
  const destino = obterDestino(parametros)

  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [enviando, setEnviando] = useState(false)
  const [mensagem, setMensagem] = useState('')
  const [errosDosCampos, setErrosDosCampos] = useState({})

  if (carregando) return <Carregando texto="Verificando sessão..." />
  // Quem já está logado não precisa ver o login: segue para o destino.
  if (estaAutenticado && !enviando) return <Navigate to={destino} replace />

  async function aoEnviar(evento) {
    evento.preventDefault()
    setEnviando(true)
    setMensagem('')
    setErrosDosCampos({})

    try {
      await entrar(email.trim(), senha)
      navegar(destino, { replace: true })
    } catch (erro) {
      const campos = obterErrosDosCampos(erro)
      setErrosDosCampos(campos)
      // Com erro por campo, a mensagem geral seria repetição.
      setMensagem(Object.keys(campos).length > 0 ? '' : obterMensagemErro(erro))
      setEnviando(false)
    }
  }

  return (
    <section className="painel painel-estreito">
      <h1 className="titulo-pagina">Entrar</h1>
      <p className="text-secondary">
        {destino === '/'
          ? 'Acesse a sua conta para comprar e acompanhar os pedidos.'
          : 'Entre para continuar de onde você parou.'}
      </p>

      {mensagem && (
        <div className="aviso aviso-erro" role="alert">
          <Icone nome="alerta" />
          <span>{mensagem}</span>
        </div>
      )}

      <form onSubmit={aoEnviar} noValidate>
        <div className="mb-3">
          <label htmlFor="email" className="form-label">
            E-mail
          </label>
          <input
            id="email"
            type="email"
            className={`form-control ${errosDosCampos.email ? 'is-invalid' : ''}`}
            value={email}
            onChange={(evento) => setEmail(evento.target.value)}
            autoComplete="email"
            inputMode="email"
            required
            autoFocus
            aria-describedby={errosDosCampos.email ? 'erro-email' : undefined}
          />
          {errosDosCampos.email && (
            <div id="erro-email" className="invalid-feedback">
              {errosDosCampos.email}
            </div>
          )}
        </div>

        <div className="mb-4">
          <label htmlFor="senha" className="form-label">
            Senha
          </label>
          <input
            id="senha"
            type="password"
            className={`form-control ${errosDosCampos.senha ? 'is-invalid' : ''}`}
            value={senha}
            onChange={(evento) => setSenha(evento.target.value)}
            autoComplete="current-password"
            required
            aria-describedby={errosDosCampos.senha ? 'erro-senha' : undefined}
          />
          {errosDosCampos.senha && (
            <div id="erro-senha" className="invalid-feedback">
              {errosDosCampos.senha}
            </div>
          )}
        </div>

        <button type="submit" className="btn btn-primary btn-lg w-100" disabled={enviando}>
          {enviando ? 'Entrando...' : 'Entrar'}
        </button>
      </form>

      <p className="painel-rodape">
        Ainda não tem conta? <Link to={comDestino('/cadastro', parametros)}>Criar conta</Link>
      </p>
    </section>
  )
}
