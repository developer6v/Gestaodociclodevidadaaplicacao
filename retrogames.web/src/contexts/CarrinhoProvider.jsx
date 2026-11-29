import { useCallback, useEffect, useMemo, useState } from 'react'

import { CarrinhoContext } from './carrinhoContext'

const CHAVE = 'retrogames.carrinho'

// C03/C04: cada jogo entra de 1 a 10 unidades por pedido.
export const QUANTIDADE_MINIMA = 1
export const QUANTIDADE_MAXIMA = 10

// Maior quantidade que o item aceita: o limite do pedido ou o estoque conhecido, o que for menor.
export function limiteDoItem(item) {
  const estoque = Number.isFinite(item.estoque) ? item.estoque : QUANTIDADE_MAXIMA
  return Math.max(0, Math.min(QUANTIDADE_MAXIMA, estoque))
}

function limitar(quantidade, item) {
  const limite = Math.max(QUANTIDADE_MINIMA, limiteDoItem(item))
  const numero = Math.trunc(Number(quantidade)) || QUANTIDADE_MINIMA
  return Math.min(limite, Math.max(QUANTIDADE_MINIMA, numero))
}

// O carrinho é dado de exibição, não de sessão: por isso pode ficar no localStorage (RS01).
function lerCarrinho() {
  try {
    const itens = JSON.parse(window.localStorage.getItem(CHAVE) ?? '[]')
    if (!Array.isArray(itens)) return []
    return itens.filter((item) => Number.isInteger(item?.idJogo) && item.quantidade >= 1)
  } catch {
    return []
  }
}

export default function CarrinhoProvider({ children }) {
  const [itens, setItens] = useState(lerCarrinho)

  useEffect(() => {
    try {
      window.localStorage.setItem(CHAVE, JSON.stringify(itens))
    } catch {
      // Sem acesso ao armazenamento (modo restrito): o carrinho vale só nesta aba.
    }
  }, [itens])

  // Mantém o carrinho igual em todas as abas abertas.
  useEffect(() => {
    const aoMudar = (evento) => {
      if (evento.key === CHAVE) setItens(lerCarrinho())
    }
    window.addEventListener('storage', aoMudar)
    return () => window.removeEventListener('storage', aoMudar)
  }, [])

  // Devolve quantas unidades entraram de fato (0 quando o item já está no limite).
  const adicionar = useCallback(
    (jogo, quantidade = 1) => {
      const atual = itens.find((item) => item.idJogo === jogo.id)
      const base = {
        idJogo: jogo.id,
        nome: jogo.nome,
        preco: jogo.preco,
        nomePlataforma: jogo.nomePlataforma,
        estoque: jogo.estoque,
        disponivel: true,
      }
      const anterior = atual?.quantidade ?? 0
      const limite = limiteDoItem(base)
      const nova = Math.min(limite, anterior + Math.max(1, quantidade))
      if (nova <= anterior) return 0

      setItens((lista) => {
        const semOJogo = lista.filter((item) => item.idJogo !== jogo.id)
        const posicao = lista.findIndex((item) => item.idJogo === jogo.id)
        const item = { ...base, quantidade: nova }
        if (posicao < 0) return [...semOJogo, item]
        return lista.map((existente) => (existente.idJogo === jogo.id ? item : existente))
      })
      return nova - anterior
    },
    [itens],
  )

  const alterarQuantidade = useCallback((idJogo, quantidade) => {
    setItens((lista) =>
      lista.map((item) =>
        item.idJogo === idJogo ? { ...item, quantidade: limitar(quantidade, item) } : item,
      ),
    )
  }, [])

  const remover = useCallback((idJogo) => {
    setItens((lista) => lista.filter((item) => item.idJogo !== idJogo))
  }, [])

  const esvaziar = useCallback(() => setItens([]), [])

  // Atualiza preço, estoque e disponibilidade com o que a API informou agora.
  // Recebe { [idJogo]: jogo } ou { [idJogo]: null } para jogo que saiu de venda.
  const sincronizar = useCallback((jogosPorId) => {
    setItens((lista) =>
      lista.map((item) => {
        if (!(item.idJogo in jogosPorId)) return item
        const jogo = jogosPorId[item.idJogo]
        if (!jogo || jogo.ativo === false) return { ...item, disponivel: false, estoque: 0 }

        const atualizado = {
          ...item,
          nome: jogo.nome,
          preco: jogo.preco,
          nomePlataforma: jogo.nomePlataforma,
          estoque: jogo.estoque,
          disponivel: jogo.estoque > 0,
        }
        return jogo.estoque > 0
          ? { ...atualizado, quantidade: limitar(item.quantidade, atualizado) }
          : atualizado
      }),
    )
  }, [])

  const valor = useMemo(() => {
    const quantidadeTotal = itens.reduce((soma, item) => soma + item.quantidade, 0)
    const valorTotal = itens.reduce((soma, item) => soma + item.preco * item.quantidade, 0)
    return {
      itens,
      quantidadeTotal,
      valorTotal,
      quantidadeDoJogo: (idJogo) => itens.find((item) => item.idJogo === idJogo)?.quantidade ?? 0,
      adicionar,
      alterarQuantidade,
      remover,
      esvaziar,
      sincronizar,
    }
  }, [itens, adicionar, alterarQuantidade, remover, esvaziar, sincronizar])

  return <CarrinhoContext.Provider value={valor}>{children}</CarrinhoContext.Provider>
}
