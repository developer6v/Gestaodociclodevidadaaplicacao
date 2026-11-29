const formatadorPreco = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })

const formatadorDataHora = new Intl.DateTimeFormat('pt-BR', {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

// 199.9 -> "R$ 199,90"
export function formatarPreco(valor) {
  return formatadorPreco.format(Number(valor) || 0)
}

// A API envia a data em UTC; aqui ela aparece no fuso do navegador: "29/11/2026 21:15".
export function formatarDataHora(valor) {
  if (!valor) return ''

  let texto = String(valor)
  // Sem indicação de fuso, a data é UTC (regra do banco: dt_ em UTC).
  if (!/(Z|[+-]\d{2}:\d{2})$/.test(texto)) texto += 'Z'

  const data = new Date(texto)
  if (Number.isNaN(data.getTime())) return ''

  return formatadorDataHora.format(data).replace(',', '')
}
