import { useCallback, useEffect, useMemo, useState } from 'react'

import { autenticacaoApi } from '../api/servicos'
import { AutenticacaoContext } from './autenticacaoContext'

const PERFIL_ADMINISTRADOR = 'Administrador'

// O cookie de sessão é HttpOnly: o JavaScript não o lê. Para saber quem está logado,
// o front pergunta à API (GET /Autenticacao/eu) ao abrir o site e a cada F5.
// Nada de sessão é guardado em localStorage nem em sessionStorage (RS01).
export default function AutenticacaoProvider({ children }) {
  const [usuario, setUsuario] = useState(null)
  const [carregando, setCarregando] = useState(true)

  useEffect(() => {
    let ativo = true

    autenticacaoApi
      .usuarioAtual()
      .then((dados) => ativo && setUsuario(dados))
      .catch(() => ativo && setUsuario(null)) // 401 aqui significa visitante: é normal
      .finally(() => ativo && setCarregando(false))

    return () => {
      ativo = false
    }
  }, [])

  useEffect(() => {
    const limpar = () => setUsuario(null)
    window.addEventListener('sessao:expirada', limpar)
    return () => window.removeEventListener('sessao:expirada', limpar)
  }, [])

  const entrar = useCallback(async (email, senha) => {
    const dados = await autenticacaoApi.entrar(email, senha)
    setUsuario(dados)
    return dados
  }, [])

  // C01: depois do cadastro, a API já devolve o cookie e a sessão começa.
  const cadastrar = useCallback(async (cadastro) => {
    const dados = await autenticacaoApi.cadastrar(cadastro)
    setUsuario(dados)
    return dados
  }, [])

  const sair = useCallback(async () => {
    try {
      await autenticacaoApi.sair()
    } finally {
      setUsuario(null)
    }
  }, [])

  const valor = useMemo(
    () => ({
      usuario,
      carregando,
      estaAutenticado: usuario !== null,
      ehAdministrador: usuario?.perfil === PERFIL_ADMINISTRADOR,
      entrar,
      cadastrar,
      sair,
    }),
    [usuario, carregando, entrar, cadastrar, sair],
  )

  return <AutenticacaoContext.Provider value={valor}>{children}</AutenticacaoContext.Provider>
}
