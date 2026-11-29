import Icone from './Icone.jsx'

// Toda tela que busca dados trata três estados: carregando, erro e vazio.

export function Carregando({ texto = 'Carregando...' }) {
  return (
    <div className="estado estado-carregando" role="status" aria-live="polite">
      <span className="blocos-carregando" aria-hidden="true">
        <i />
        <i />
        <i />
      </span>
      <p className="estado-texto">{texto}</p>
    </div>
  )
}

export function MensagemErro({ mensagem, aoTentarNovamente }) {
  return (
    <div className="estado estado-erro" role="alert">
      <Icone nome="alerta" tamanho={40} className="estado-icone" />
      <p className="estado-titulo">Não deu certo desta vez</p>
      <p className="estado-texto">{mensagem}</p>
      {aoTentarNovamente && (
        <button type="button" className="btn btn-primary" onClick={aoTentarNovamente}>
          Tentar novamente
        </button>
      )}
    </div>
  )
}

// `children` recebe o próximo passo: um link ou botão que tira o usuário do vazio.
export function EstadoVazio({ titulo, children, icone = 'vazio' }) {
  return (
    <div className="estado estado-vazio">
      <Icone nome={icone} tamanho={44} className="estado-icone" />
      <p className="estado-titulo">{titulo}</p>
      {children && <div className="estado-texto">{children}</div>}
    </div>
  )
}
