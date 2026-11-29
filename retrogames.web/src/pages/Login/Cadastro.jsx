import { useState } from 'react'
import { Link, Navigate, useNavigate, useSearchParams } from 'react-router-dom'

import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import Icone from '../../components/Icone.jsx'
import { Carregando } from '../../components/MensagensEstado.jsx'
import { useAutenticacao } from '../../hooks/useAutenticacao'
import { comDestino, obterDestino } from '../../lib/navegacao'

// C01: cadastro de cliente. A regra da senha é conferida pela API;
// a tela só explica a regra antes e mostra o que a API respondeu.
export default function Cadastro() {
  const { cadastrar, estaAutenticado, carregando } = useAutenticacao()
  const [parametros] = useSearchParams()
  const navegar = useNavigate()
  const destino = obterDestino(parametros)

  const [campos, setCampos] = useState({ nome: '', email: '', senha: '', confirmacao: '' })
  const [enviando, setEnviando] = useState(false)
  const [mensagem, setMensagem] = useState('')
  const [errosDosCampos, setErrosDosCampos] = useState({})

  if (carregando) return <Carregando texto="Verificando sessão..." />
  if (estaAutenticado && !enviando) return <Navigate to={destino} replace />

  function alterar(evento) {
    const { name, value } = evento.target
    setCampos((atuais) => ({ ...atuais, [name]: value }))
    // Ao corrigir o campo, o erro dele some.
    setErrosDosCampos((atuais) => ({ ...atuais, [name]: undefined }))
  }

  async function aoEnviar(evento) {
    evento.preventDefault()
    setMensagem('')

    // Engano de digitação se resolve aqui, antes de criar a conta com a senha errada.
    if (campos.senha !== campos.confirmacao) {
      setErrosDosCampos({ confirmacao: 'As senhas não são iguais. Digite a mesma senha nos dois campos.' })
      return
    }

    setEnviando(true)
    setErrosDosCampos({})
    try {
      await cadastrar({ nome: campos.nome.trim(), email: campos.email.trim(), senha: campos.senha })
      navegar(destino, { replace: true })
    } catch (erro) {
      const erros = obterErrosDosCampos(erro)
      setErrosDosCampos(erros)
      setMensagem(Object.keys(erros).length > 0 ? '' : obterMensagemErro(erro))
      setEnviando(false)
    }
  }

  const classe = (campo) => `form-control ${errosDosCampos[campo] ? 'is-invalid' : ''}`

  return (
    <section className="painel painel-estreito">
      <h1 className="titulo-pagina">Criar conta</h1>
      <p className="text-secondary">Leva menos de um minuto. Depois é só montar o carrinho.</p>

      {mensagem && (
        <div className="aviso aviso-erro" role="alert">
          <Icone nome="alerta" />
          <span>
            {mensagem} <Link to={comDestino('/login', parametros)}>Entrar na minha conta</Link>
          </span>
        </div>
      )}

      <form onSubmit={aoEnviar} noValidate>
        <div className="mb-3">
          <label htmlFor="nome" className="form-label">
            Nome
          </label>
          <input
            id="nome"
            name="nome"
            type="text"
            className={classe('nome')}
            value={campos.nome}
            onChange={alterar}
            autoComplete="name"
            maxLength={100}
            required
            autoFocus
            aria-describedby={errosDosCampos.nome ? 'erro-nome' : undefined}
          />
          {errosDosCampos.nome && (
            <div id="erro-nome" className="invalid-feedback">
              {errosDosCampos.nome}
            </div>
          )}
        </div>

        <div className="mb-3">
          <label htmlFor="email" className="form-label">
            E-mail
          </label>
          <input
            id="email"
            name="email"
            type="email"
            className={classe('email')}
            value={campos.email}
            onChange={alterar}
            autoComplete="email"
            inputMode="email"
            maxLength={150}
            required
            aria-describedby={errosDosCampos.email ? 'erro-email' : 'ajuda-email'}
          />
          {errosDosCampos.email ? (
            <div id="erro-email" className="invalid-feedback">
              {errosDosCampos.email}
            </div>
          ) : (
            <div id="ajuda-email" className="form-text">
              Você vai usar este e-mail para entrar.
            </div>
          )}
        </div>

        <div className="mb-3">
          <label htmlFor="senha" className="form-label">
            Senha
          </label>
          <input
            id="senha"
            name="senha"
            type="password"
            className={classe('senha')}
            value={campos.senha}
            onChange={alterar}
            autoComplete="new-password"
            required
            aria-describedby={errosDosCampos.senha ? 'erro-senha ajuda-senha' : 'ajuda-senha'}
          />
          {errosDosCampos.senha && (
            <div id="erro-senha" className="invalid-feedback">
              {errosDosCampos.senha}
            </div>
          )}
          <div id="ajuda-senha" className="form-text">
            Mínimo de 8 caracteres, com pelo menos uma letra e um número.
          </div>
        </div>

        <div className="mb-4">
          <label htmlFor="confirmacao" className="form-label">
            Repita a senha
          </label>
          <input
            id="confirmacao"
            name="confirmacao"
            type="password"
            className={classe('confirmacao')}
            value={campos.confirmacao}
            onChange={alterar}
            autoComplete="new-password"
            required
            aria-describedby={errosDosCampos.confirmacao ? 'erro-confirmacao' : undefined}
          />
          {errosDosCampos.confirmacao && (
            <div id="erro-confirmacao" className="invalid-feedback">
              {errosDosCampos.confirmacao}
            </div>
          )}
        </div>

        <button type="submit" className="btn btn-primary btn-lg w-100" disabled={enviando}>
          {enviando ? 'Criando conta...' : 'Criar conta'}
        </button>
      </form>

      <p className="painel-rodape">
        Já tem conta? <Link to={comDestino('/login', parametros)}>Entrar</Link>
      </p>
    </section>
  )
}
