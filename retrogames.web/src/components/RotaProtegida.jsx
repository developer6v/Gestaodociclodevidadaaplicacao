import { Navigate, Outlet, useLocation } from 'react-router-dom'

import { useAutenticacao } from '../hooks/useAutenticacao'
import { Carregando } from './MensagensEstado.jsx'

// Proteção de usabilidade: leva ao login quem não pode ver a tela.
// Quem protege de verdade é a API, com 401 e 403 (RS03).
export default function RotaProtegida({ somenteAdministrador = false }) {
  const { carregando, estaAutenticado, ehAdministrador } = useAutenticacao()
  const local = useLocation()

  // Enquanto o GET /Autenticacao/eu não responde, não dá para decidir: espera.
  if (carregando) return <Carregando texto="Verificando sessão..." />

  if (!estaAutenticado) {
    const voltarPara = encodeURIComponent(local.pathname + local.search)
    return <Navigate to={`/login?voltarPara=${voltarPara}`} replace />
  }

  if (somenteAdministrador && !ehAdministrador) return <Navigate to="/" replace />

  return <Outlet />
}
