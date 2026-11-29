// Destino depois do login ou do cadastro. Só aceita caminho interno do site
// ("/carrinho"), para o parâmetro voltarPara não levar a outro endereço.
export function obterDestino(parametros) {
  const voltarPara = parametros.get('voltarPara') ?? ''
  const interno = voltarPara.startsWith('/') && !voltarPara.startsWith('//') && !voltarPara.includes('\\')
  return interno ? voltarPara : '/'
}

// Mantém o voltarPara ao trocar entre Login e Cadastro.
export function comDestino(caminho, parametros) {
  const destino = obterDestino(parametros)
  return destino === '/' ? caminho : `${caminho}?voltarPara=${encodeURIComponent(destino)}`
}
