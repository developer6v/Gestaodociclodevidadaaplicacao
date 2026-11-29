import axios from 'axios'

// Único arquivo do projeto que importa o Axios.
// withCredentials faz o cookie de sessão (HttpOnly) ir junto em toda requisição.
const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

// Rotas em que o 401 é resposta esperada (visitante ou senha errada), e não sessão expirada.
const ROTAS_COM_401_ESPERADO = ['/Autenticacao/eu', '/Autenticacao/login']

api.interceptors.response.use(
  (resposta) => resposta,
  (erro) => {
    const rota = erro.config?.url ?? ''
    const esperado = ROTAS_COM_401_ESPERADO.some((trecho) => rota.includes(trecho))

    if (erro.response?.status === 401 && !esperado) {
      window.dispatchEvent(new Event('sessao:expirada'))
    }

    return Promise.reject(erro)
  },
)

export default api
