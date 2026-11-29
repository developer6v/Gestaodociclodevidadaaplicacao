import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'

import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { condicaoJogoApi, generoApi, jogoApi, plataformaApi } from '../../api/servicos'
import Icone from '../../components/Icone.jsx'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'
import { useConsulta } from '../../hooks/useConsulta'

const JOGO_NOVO = {
  nome: '',
  descricao: '',
  anoLancamento: '',
  preco: '',
  estoque: '0',
  idPlataforma: '',
  idCondicaoJogo: '',
  idsGeneros: [],
  ativo: true,
}

function paraCampos(jogo) {
  return {
    nome: jogo.nome,
    descricao: jogo.descricao ?? '',
    anoLancamento: String(jogo.anoLancamento),
    preco: String(jogo.preco),
    estoque: String(jogo.estoque),
    idPlataforma: String(jogo.idPlataforma),
    idCondicaoJogo: String(jogo.idCondicaoJogo),
    idsGeneros: (jogo.generos ?? []).map((genero) => genero.id),
    ativo: jogo.ativo,
  }
}

// Inclusão (/admin/jogos/novo) e alteração (/admin/jogos/:id/editar) na mesma tela.
export default function FormularioJogo() {
  const { id } = useParams()

  // Carrega as listas de apoio e, na edição, o jogo: tudo junto, num só estado de carregamento.
  const { dados, erro, carregando, recarregar } = useConsulta(async () => {
    const [plataformas, generos, condicoes, jogo] = await Promise.all([
      plataformaApi.listar(),
      generoApi.listar(),
      condicaoJogoApi.listar(),
      id ? jogoApi.buscarPorId(id) : null,
    ])
    return { plataformas, generos, condicoes, jogo }
  }, id ?? 'novo')

  if (erro) {
    return (
      <>
        <LinkVoltar />
        <MensagemErro mensagem={erro} aoTentarNovamente={recarregar} />
      </>
    )
  }
  if (carregando || !dados) return <Carregando texto="Carregando o formulário..." />

  // key: trocar de jogo recomeça o formulário com os dados certos.
  return <Formulario key={id ?? 'novo'} id={id} {...dados} />
}

function LinkVoltar() {
  return (
    <Link to="/admin/jogos" className="link-voltar">
      <Icone nome="voltar" tamanho={18} />
      Voltar à lista de jogos
    </Link>
  )
}

function Formulario({ id, plataformas, generos, condicoes, jogo }) {
  const navegar = useNavigate()
  const editando = Boolean(id)

  const [campos, setCampos] = useState(() => (jogo ? paraCampos(jogo) : JOGO_NOVO))
  const [errosDosCampos, setErrosDosCampos] = useState({})
  const [mensagemErro, setMensagemErro] = useState('')
  const [salvando, setSalvando] = useState(false)

  function alterarCampo(evento) {
    const { name, value, type, checked } = evento.target
    setCampos((atuais) => ({ ...atuais, [name]: type === 'checkbox' ? checked : value }))
    setErrosDosCampos((atuais) => ({ ...atuais, [name]: undefined }))
  }

  function alternarGenero(idGenero) {
    setCampos((atuais) => ({
      ...atuais,
      idsGeneros: atuais.idsGeneros.includes(idGenero)
        ? atuais.idsGeneros.filter((existente) => existente !== idGenero)
        : [...atuais.idsGeneros, idGenero],
    }))
    setErrosDosCampos((atuais) => ({ ...atuais, idsGeneros: undefined }))
  }

  async function aoSalvar(evento) {
    evento.preventDefault()
    setSalvando(true)
    setMensagemErro('')
    setErrosDosCampos({})

    // Os campos devolvem texto: os números são convertidos antes do envio.
    const dadosDoJogo = {
      nome: campos.nome.trim(),
      descricao: campos.descricao.trim() || null,
      anoLancamento: Number(campos.anoLancamento),
      preco: Number(String(campos.preco).replace(',', '.')),
      estoque: Number(campos.estoque),
      idPlataforma: Number(campos.idPlataforma),
      idCondicaoJogo: Number(campos.idCondicaoJogo),
      idsGeneros: campos.idsGeneros,
    }

    try {
      if (editando) {
        await jogoApi.alterar(id, { ...dadosDoJogo, ativo: campos.ativo })
      } else {
        await jogoApi.inserir(dadosDoJogo)
      }
      navegar('/admin/jogos', {
        state: { mensagem: `“${dadosDoJogo.nome}” foi ${editando ? 'alterado' : 'incluído'}.` },
      })
    } catch (falha) {
      const erros = obterErrosDosCampos(falha)
      setErrosDosCampos(erros)
      setMensagemErro(
        Object.keys(erros).length > 0
          ? 'Confira os campos marcados em vermelho.'
          : obterMensagemErro(falha),
      )
      setSalvando(false)
      window.scrollTo({ top: 0, behavior: 'smooth' })
    }
  }

  const classe = (campo, base = 'form-control') => `${base} ${errosDosCampos[campo] ? 'is-invalid' : ''}`
  const erroDo = (campo) =>
    errosDosCampos[campo] && <div className="invalid-feedback d-block">{errosDosCampos[campo]}</div>

  return (
    <>
      <LinkVoltar />
      <h1 className="titulo-pagina">{editando ? `Editar “${jogo.nome}”` : 'Novo jogo'}</h1>

      {mensagemErro && (
        <div className="aviso aviso-erro" role="alert">
          <Icone nome="alerta" />
          <span>{mensagemErro}</span>
        </div>
      )}

      <form className="painel" onSubmit={aoSalvar} noValidate>
        <div className="row g-3">
          <div className="col-12 col-lg-8">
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
              maxLength={150}
              required
            />
            {erroDo('nome')}
          </div>

          <div className="col-12 col-sm-6 col-lg-4">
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
            {erroDo('anoLancamento')}
            <div id="ajuda-ano" className="form-text">
              Entre 1970 e 2100.
            </div>
          </div>

          <div className="col-12">
            <label htmlFor="descricao" className="form-label">
              Descrição <span className="text-secondary">(opcional)</span>
            </label>
            <textarea
              id="descricao"
              name="descricao"
              rows={3}
              className={classe('descricao')}
              value={campos.descricao}
              onChange={alterarCampo}
              maxLength={1000}
            />
            {erroDo('descricao')}
          </div>

          <div className="col-12 col-sm-6 col-lg-3">
            <label htmlFor="preco" className="form-label">
              Preço (R$)
            </label>
            <input
              id="preco"
              name="preco"
              type="number"
              inputMode="decimal"
              step="0.01"
              min="0.01"
              className={classe('preco')}
              value={campos.preco}
              onChange={alterarCampo}
              required
              aria-describedby="ajuda-preco"
            />
            {erroDo('preco')}
            <div id="ajuda-preco" className="form-text">
              Maior que zero, com até 2 casas.
            </div>
          </div>

          <div className="col-12 col-sm-6 col-lg-3">
            <label htmlFor="estoque" className="form-label">
              Estoque
            </label>
            <input
              id="estoque"
              name="estoque"
              type="number"
              inputMode="numeric"
              step="1"
              min="0"
              className={classe('estoque')}
              value={campos.estoque}
              onChange={alterarCampo}
              required
            />
            {erroDo('estoque')}
          </div>

          <div className="col-12 col-sm-6 col-lg-3">
            <label htmlFor="idPlataforma" className="form-label">
              Plataforma
            </label>
            <select
              id="idPlataforma"
              name="idPlataforma"
              className={classe('idPlataforma', 'form-select')}
              value={campos.idPlataforma}
              onChange={alterarCampo}
              required
            >
              <option value="">Selecione...</option>
              {plataformas.map((plataforma) => (
                <option key={plataforma.id} value={plataforma.id}>
                  {plataforma.nome}
                </option>
              ))}
            </select>
            {erroDo('idPlataforma')}
          </div>

          <div className="col-12 col-sm-6 col-lg-3">
            <label htmlFor="idCondicaoJogo" className="form-label">
              Condição
            </label>
            <select
              id="idCondicaoJogo"
              name="idCondicaoJogo"
              className={classe('idCondicaoJogo', 'form-select')}
              value={campos.idCondicaoJogo}
              onChange={alterarCampo}
              required
            >
              <option value="">Selecione...</option>
              {condicoes.map((condicao) => (
                <option key={condicao.id} value={condicao.id}>
                  {condicao.descricao}
                </option>
              ))}
            </select>
            {erroDo('idCondicaoJogo')}
          </div>

          <div className="col-12">
            <fieldset>
              <legend className="form-label">Gêneros</legend>
              <div className="grade-generos">
                {generos.map((genero) => (
                  <div key={genero.id} className="form-check">
                    <input
                      id={`genero-${genero.id}`}
                      type="checkbox"
                      className={classe('idsGeneros', 'form-check-input')}
                      checked={campos.idsGeneros.includes(genero.id)}
                      onChange={() => alternarGenero(genero.id)}
                    />
                    <label htmlFor={`genero-${genero.id}`} className="form-check-label">
                      {genero.nome}
                    </label>
                  </div>
                ))}
              </div>
              {erroDo('idsGeneros')}
              <div className="form-text">Marque pelo menos um.</div>
            </fieldset>
          </div>

          {editando && (
            <div className="col-12">
              <div className="form-check form-switch">
                <input
                  id="ativo"
                  name="ativo"
                  type="checkbox"
                  role="switch"
                  className="form-check-input"
                  checked={campos.ativo}
                  onChange={alterarCampo}
                />
                <label htmlFor="ativo" className="form-check-label">
                  Ativo (aparece no catálogo)
                </label>
              </div>
            </div>
          )}
        </div>

        <div className="d-flex flex-wrap gap-2 mt-4">
          <button type="submit" className="btn btn-primary" disabled={salvando}>
            {salvando ? 'Salvando...' : editando ? 'Salvar alteração' : 'Incluir jogo'}
          </button>
          <Link to="/admin/jogos" className="btn btn-outline-primary">
            Cancelar
          </Link>
        </div>
      </form>
    </>
  )
}
