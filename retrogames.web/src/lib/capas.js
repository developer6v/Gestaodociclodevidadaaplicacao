// Fotos das capas: arquivos em public/capas, com o id do jogo como nome (1.png, 2.jpg...).
// A lista abaixo diz quais jogos têm foto e em que formato. Jogo fora da lista
// (por exemplo, um jogo novo cadastrado pelo administrador) usa a capa desenhada pelo site.
const FORMATOS = {
  1: 'png',
  2: 'jpg',
  3: 'png',
  4: 'jpg',
  5: 'jpg',
  6: 'jpg',
  7: 'jpg',
  8: 'jpg',
  9: 'png',
  10: 'png',
  11: 'png',
  12: 'jpg',
  13: 'jpg',
  14: 'jpg',
  15: 'png',
  16: 'png',
  17: 'jpg',
  18: 'jpg',
  19: 'jpg',
  20: 'jpg',
  21: 'png',
  22: 'jpg',
  23: 'webp',
  24: 'jpg',
}

// Devolve o endereço da foto do jogo, ou null quando o jogo não tem foto.
export function obterUrlCapa(idJogo) {
  const formato = FORMATOS[idJogo]
  return formato ? `/capas/${idJogo}.${formato}` : null
}
