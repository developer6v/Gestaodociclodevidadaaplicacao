import { useState } from 'react'

import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { plataformaApi } from '../../api/servicos'
import Icone from '../../components/Icone.jsx'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'
import { useConsulta } from '../../hooks/useConsulta'

const FORMULARIO_VAZIO = { nome: '', fabricante: '', anoLancamento: '' }

// Manutenção de plataformas: lista, inclusão, alteração e exclusão.
// A tela não repete as regras: mostra o que a API respondeu.
export default function Plataforma() {
  const { dados: plataformas, erro, carregando, recarregar } = useConsulta(plataformaApi.listar)

  const [emEdicao, setEmEdicao] = useState(null)
  const [campos, setCampos] = useState(FORMULARIO_VAZIO)
  const [errosDosCampos, setErrosDosCampos] = useState({})
  const [mensagemErro, setMensagemErro] = useState('')
  const [mensagemSucesso, setMensagemSucesso] = useState('')
  const [salvando, setSalvando] = useState(false)
  const [idExcluindo, setIdExcluindo] = useState(null)

  function limparFormulario() {
    setEmEdicao(null)
    setCampos(FORMULARIO_VAZIO)
    setErrosDosCampos({})
    setMensagemErro('')
  }

  function editar(plataforma) {
    setEmEdicao(plataforma)
    setCampos({
      nome: plataforma.nome,
      fabricante: plataforma.fabricante,
      anoLancamento: String(plataforma.anoLancamento),
    })
    setErrosDosCampos({})
    setMensagemErro('')
    setMensagemSucesso('')
    document.getElementById('formulario-plataforma')?.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }

  function alterarCampo(evento) {
    const { name, value } = evento.target
    setCampos((atuais) => ({ ...atuais, [name]: value }))
    setErrosDosCampos((atuais) => ({ ...atuais, [name]: undefined }))
  }

  async function aoSalvar(evento) {
    evento.preventDefault()
    setSalvando(true)
    setMensagemErro('')
    setMensagemSucesso('')
    setErrosDosCampos({})

    // Os campos do formulário devolvem texto: o ano segue como número.
    const plataforma = {
      nome: campos.nome.trim(),
      fabricante: campos.fabricante.trim(),
      anoLancamento: Number(campos.anoLancamento),
    }

    try {
      if (emEdicao) {
        await plataformaApi.alterar(emEdicao.id, plataforma)
        setMensagemSucesso(`Plataforma “${plataforma.nome}” alterada.`)
      } else {
        await plataformaApi.inserir(plataforma)
        setMensagemSucesso(`Plataforma “${plataforma.nome}” incluída.`)
      }
      limparFormulario()
      recarregar()
    } catch (falha) {
      const erros = obterErrosDosCampos(falha)
      setErrosDosCampos(erros)
      setMensagemErro(Object.keys(erros).length > 0 ? '' : obterMensagemErro(falha))
    } finally {
      setSalvando(false)
    }
  }

  async function excluir(plataforma) {
    if (!window.confirm(`Excluir a plataforma “${plataforma.nome}”? Esta ação não pode ser desfeita.`)) return

    setIdExcluindo(plataforma.id)
    setMensagemErro('')
    setMensagemSucesso('')
    try {
      await plataformaApi.excluir(plataforma.id)
      if (emEdicao?.id === plataforma.id) limparFormulario()
      setMensagemSucesso(`Plataforma “${plataforma.nome}” excluída.`)
      recarregar()
    } catch (falha) {
      setMensagemErro(obterMensagemErro(falha))
    } finally {
      setIdExcluindo(null)
    }
  }

  const classe = (campo) => `form-control ${errosDosCampos[campo] ? 'is-invalid' : ''}`

  return (
    <>
      <h1 className="titulo-pagina">Plataformas</h1>

      {mensagemSucesso && (
        <div className="aviso aviso-sucesso" role="status">
          <Icone nome="confirmar" />
          <span>{mensagemSucesso}</span>
        </div>
      )}
      {mensagemErro && (
        <div className="aviso aviso-erro" role="alert">
          <Icone nome="alerta" />
          <span>{mensagemErro}</span>
        </div>
      )}

      <div className="row g-4">
        <div className="col-12 col-lg-4 order-lg-2">
          <section id="formulario-plataforma" className="painel" aria-labelledby="titulo-formulario">
            <h2 id="titulo-formulario" className="titulo-secao">
              {emEdicao ? `Alterar “${emEdicao.nome}”` : 'Nova plataforma'}
            </h2>

            <form onSubmit={aoSalvar} noValidate>
              <div className="mb-3">
                <label htmlFor="nome" className="form-label">
                  Nome
                </label>
                <input
                  id="nome"
                  name="nome"
                  type="text"
                  className={classe('nome')}
                  value={campos.nome}
                  onChange={alterarCampo}
                  maxLength={80}
                  required
                />
                {errosDosCampos.nome && <div className="invalid-feedback">{errosDosCampos.nome}</div>}
              </div>

              <div className="mb-3">
                <label htmlFor="fabricante" className="form-label">
                  Fabricante
                </label>
                <input
                  id="fabricante"
                  name="fabricante"
                  type="text"
                  className={classe('fabricante')}
                  value={campos.fabricante}
                  onChange={alterarCampo}
                  maxLength={80}
                  required
                />
                {errosDosCampos.fabricante && (
                  <div className="invalid-feedback">{errosDosCampos.fabricante}</div>
                )}
              </div>

              <div className="mb-4">
                <label htmlFor="anoLancamento" className="form-label">
                  Ano de lançamento
                </label>
                <input
                  id="anoLancamento"
                  name="anoLancamento"
                  type="number"
                  inputMode="numeric"
                  className={classe('anoLancamento')}
                  value={campos.anoLancamento}
                  onChange={alterarCampo}
                  min={1970}
                  max={2100}
                  required
                  aria-describedby="ajuda-ano"
                />
                {errosDosCampos.anoLancamento && (
                  <div className="invalid-feedback">{errosDosCampos.anoLancamento}</div>
                )}
                <div id="ajuda-ano" className="form-text">
                  Entre 1970 e 2100.
                </div>
              </div>

              <div className="d-flex flex-wrap gap-2">
                <button type="submit" className="btn btn-primary flex-grow-1" disabled={salvando}>
                  {salvando ? 'Salvando...' : emEdicao ? 'Salvar alteração' : 'Incluir plataforma'}
                </button>
                {emEdicao && (
                  <button
                    type="button"
                    className="btn btn-outline-primary"
                    onClick={limparFormulario}
                    disabled={salvando}
                  >
                    Cancelar
                  </button>
                )}
              </div>
            </form>
          </section>
        </div>

        <div className="col-12 col-lg-8 order-lg-1">
          {erro && <MensagemErro mensagem={erro} aoTentarNovamente={recarregar} />}
          {!erro && !plataformas && carregando && <Carregando texto="Carregando as plataformas..." />}

          {!erro && plataformas && plataformas.length === 0 && (
            <EstadoVazio titulo="Nenhuma plataforma cadastrada">
              <p>Use o formulário “Nova plataforma” para incluir a primeira.</p>
            </EstadoVazio>
          )}

          {!erro && plataformas && plataformas.length > 0 && (
            <div className="painel painel-tabela">
              <div className="table-responsive">
                <table className="table align-middle mb-0">
                  <thead>
                    <tr>
                      <th scope="col">Nome</th>
                      <th scope="col">Fabricante</th>
                      <th scope="col">Ano</th>
                      <th scope="col" className="text-end">
                        Ações
                      </th>
                    </tr>
                  </thead>
                  <tbody>
                    {plataformas.map((plataforma) => (
                      <tr key={plataforma.id} className={emEdicao?.id === plataforma.id ? 'linha-em-edicao' : ''}>
                        <td>{plataforma.nome}</td>
                        <td>{plataforma.fabricante}</td>
                        <td>{plataforma.anoLancamento}</td>
                        <td>
                          <div className="acoes-tabela">
                            <button
                              type="button"
                              className="btn btn-outline-primary"
                              onClick={() => editar(plataforma)}
                              aria-label={`Editar ${plataforma.nome}`}
                            >
                              <Icone nome="editar" tamanho={18} />
                              Editar
                            </button>
                            <button
                              type="button"
                              className="btn btn-outline-danger"
                              onClick={() => excluir(plataforma)}
                              disabled={idExcluindo === plataforma.id}
                              aria-label={`Excluir ${plataforma.nome}`}
                            >
                              <Icone nome="lixeira" tamanho={18} />
                              {idExcluindo === plataforma.id ? 'Excluindo...' : 'Excluir'}
                            </button>
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}
        </div>
      </div>
    </>
  )
}
