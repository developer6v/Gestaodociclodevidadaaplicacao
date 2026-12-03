import { useState } from 'react'

import { obterUrlCapa } from '../lib/capas'

// Capa do jogo. Quando existe foto em public/capas (veja lib/capas.js), mostra a foto.
// Sem foto, ou se o arquivo não carregar, mostra a capa desenhada pelo próprio site:
// a cor vem da plataforma e o desenho em pixels vem do nome do jogo,
// então o mesmo jogo tem sempre a mesma capa.
function gerarNumero(texto) {
  let numero = 7
  for (const letra of String(texto ?? '')) {
    numero = (numero * 31 + letra.codePointAt(0)) % 2147483647
  }
  return numero
}

function gerarPixels(nome) {
  let semente = gerarNumero(nome) || 1
  const pixels = []
  // Grade 6x6 espelhada: lembra um personagem de fliperama, sem copiar nenhum.
  for (let linha = 0; linha < 6; linha++) {
    for (let coluna = 0; coluna < 3; coluna++) {
      semente = (semente * 48271) % 2147483647
      if (semente % 100 < 52) {
        pixels.push([coluna, linha], [5 - coluna, linha])
      }
    }
  }
  return pixels
}

function iniciais(nome) {
  return String(nome ?? '')
    .split(/\s+/)
    .filter((palavra) => /^[\p{L}\p{N}]/u.test(palavra))
    .slice(0, 2)
    .map((palavra) => palavra[0].toUpperCase())
    .join('')
}

export default function CapaJogo({ id, nome, nomePlataforma, tamanho = 'media' }) {
  const urlFoto = obterUrlCapa(id)
  const [fotoFalhou, setFotoFalhou] = useState(false)

  if (urlFoto && !fotoFalhou) {
    return (
      <div className={`capa-jogo capa-jogo-${tamanho} capa-jogo-foto`} aria-hidden="true">
        {/* A mesma foto, desfocada, preenche o fundo: capas em pé e deitadas cabem sem corte. */}
        <img className="capa-jogo-fundo" src={urlFoto} alt="" />
        <img
          className="capa-jogo-imagem"
          src={urlFoto}
          alt=""
          loading="lazy"
          onError={() => setFotoFalhou(true)}
        />
      </div>
    )
  }

  const matiz = gerarNumero(nomePlataforma) % 360
  const pixels = gerarPixels(nome)

  return (
    <div
      className={`capa-jogo capa-jogo-${tamanho}`}
      style={{ '--capa-matiz': matiz }}
      aria-hidden="true"
    >
      <svg viewBox="-1 -1 8 8" shapeRendering="crispEdges" className="capa-jogo-pixels">
        {pixels.map(([x, y]) => (
          <rect key={`${x}-${y}`} x={x} y={y} width="1" height="1" />
        ))}
      </svg>
      <span className="capa-jogo-iniciais">{iniciais(nome)}</span>
    </div>
  )
}
