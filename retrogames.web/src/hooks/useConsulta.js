import { useCallback, useEffect, useState } from 'react'

import { obterMensagemErro } from '../api/erros'

// Busca dados na API e controla os três estados de toda tela: carregando, erro e dados.
// `chave` identifica a consulta (por exemplo, os filtros da URL): quando ela muda, busca de novo.
// Enquanto a nova resposta não chega, `dados` mantém o resultado anterior e `carregando` fica true.
export function useConsulta(consultar, chave = '') {
  const [estado, setEstado] = useState({ chave: null, dados: null, erro: null })
  const [tentativa, setTentativa] = useState(0)
  const chaveAtual = `${chave}#${tentativa}`

  useEffect(() => {
    let ativo = true

    consultar()
      .then((dados) => ativo && setEstado({ chave: chaveAtual, dados, erro: null }))
      .catch(
        (erro) =>
          ativo && setEstado({ chave: chaveAtual, dados: null, erro: obterMensagemErro(erro) }),
      )

    return () => {
      ativo = false
    }
    // A consulta é refeita só quando a chave muda, e não a cada renderização.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [chaveAtual])

  const recarregar = useCallback(() => setTentativa((numero) => numero + 1), [])
  const carregando = estado.chave !== chaveAtual

  return {
    dados: estado.dados,
    erro: carregando ? null : estado.erro,
    carregando,
    recarregar,
  }
}
