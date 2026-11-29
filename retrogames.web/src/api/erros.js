const MODEL_STATE_INVALIDO = 3

const SEM_CONEXAO = 'Não foi possível conectar ao servidor.'
const ERRO_GENERICO = 'Algo deu errado. Tente novamente em instantes.'

function obterEnvelope(erro) {
  const corpo = erro?.response?.data
  return corpo && typeof corpo === 'object' ? corpo : null
}

// Código de resposta do envelope (ResponseCodes ou BusinessErrors), ou null.
export function obterCodigoErro(erro) {
  return obterEnvelope(erro)?.responseCode ?? null
}

// Mensagem para mostrar ao usuário: nunca o status HTTP, sempre o texto da API.
export function obterMensagemErro(erro) {
  if (!erro?.response) return SEM_CONEXAO

  const envelope = obterEnvelope(erro)
  if (envelope?.errorMessage) return envelope.errorMessage

  // Sem envelope: o proxy do Vite respondeu no lugar da API (API parada).
  return erro.response.status >= 500 ? SEM_CONEXAO : ERRO_GENERICO
}

// Com responseCode 3, devolve { campo: mensagem }; nos demais casos, {}.
export function obterErrosDosCampos(erro) {
  const envelope = obterEnvelope(erro)
  if (envelope?.responseCode !== MODEL_STATE_INVALIDO) return {}
  if (!envelope.data || typeof envelope.data !== 'object') return {}

  const erros = {}
  for (const [campo, mensagens] of Object.entries(envelope.data)) {
    erros[campo] = Array.isArray(mensagens) ? mensagens[0] : String(mensagens)
  }
  return erros
}
