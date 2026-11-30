import { Link, useLocation } from 'react-router-dom'

import { pedidoApi } from '../../api/servicos'
import Icone from '../../components/Icone.jsx'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'
import { useConsulta } from '../../hooks/useConsulta'
import { formatarDataHora, formatarPreco } from '../../lib/formato'

// Cada situação tem sempre a mesma cor, aqui e em qualquer outra tela.
const CLASSES_DA_SITUACAO = {
  Pendente: 'situacao-pendente',
  Pago: 'situacao-pago',
  Enviado: 'situacao-enviado',
  Cancelado: 'situacao-cancelado',
}

// C05: só os pedidos do cliente logado, do mais recente para o mais antigo (ordem da API).
export default function MeusPedidos() {
  const { dados: pedidos, erro, carregando, recarregar } = useConsulta(pedidoApi.listarMeus)
  const idPedidoCriado = useLocation().state?.idPedidoCriado

  return (
    <>
      <div className="cabecalho-pagina">
        <h1 className="titulo-pagina mb-0">Meus pedidos</h1>
        <Link to="/" className="link-voltar mb-0">
          <Icone nome="voltar" tamanho={18} />
          Voltar ao catálogo
        </Link>
      </div>

      {idPedidoCriado !== undefined && (
        <div className="aviso aviso-sucesso" role="status">
          <Icone nome="confirmar" />
          <span>
            <strong>Pedido{idPedidoCriado ? ` nº ${idPedidoCriado}` : ''} recebido!</strong> Ele está como
            Pendente até a confirmação do pagamento.
          </span>
        </div>
      )}

      {erro && <MensagemErro mensagem={erro} aoTentarNovamente={recarregar} />}

      {!erro && !pedidos && carregando && <Carregando texto="Carregando os seus pedidos..." />}

      {!erro && pedidos && pedidos.length === 0 && (
        <EstadoVazio titulo="Você ainda não fez nenhum pedido" icone="pedidos">
          <p>Quando você finalizar uma compra, ela aparece aqui com a situação e os itens.</p>
          <Link to="/" className="btn btn-primary">
            Escolher um jogo
          </Link>
        </EstadoVazio>
      )}

      {!erro && pedidos && pedidos.length > 0 && (
        <ul className="lista-pedidos">
          {pedidos.map((pedido) => (
            <li
              key={pedido.id}
              className={`painel pedido ${pedido.id === idPedidoCriado ? 'pedido-novo' : ''}`}
            >
              <header className="pedido-cabecalho">
                <div>
                  <h2 className="titulo-secao mb-1">Pedido nº {pedido.id}</h2>
                  <p className="pedido-data mb-0">Feito em {formatarDataHora(pedido.dataPedido)}</p>
                </div>
                <span className={`situacao ${CLASSES_DA_SITUACAO[pedido.situacao] ?? ''}`}>
                  {pedido.situacao}
                </span>
              </header>

              <div className="table-responsive">
                <table className="table tabela-itens align-middle mb-0">
                  <thead>
                    <tr>
                      <th scope="col">Jogo</th>
                      <th scope="col" className="text-end">
                        Qtd.
                      </th>
                      <th scope="col" className="text-end">
                        Preço pago
                      </th>
                      <th scope="col" className="text-end d-none d-sm-table-cell">
                        Subtotal
                      </th>
                    </tr>
                  </thead>
                  <tbody>
                    {pedido.itens.map((item) => (
                      <tr key={item.idJogo}>
                        <td>
                          <Link to={`/jogos/${item.idJogo}`}>{item.nomeJogo}</Link>
                        </td>
                        <td className="text-end">{item.quantidade}</td>
                        <td className="text-end">{formatarPreco(item.precoUnitario)}</td>
                        <td className="text-end d-none d-sm-table-cell">
                          {formatarPreco(item.subtotal ?? item.precoUnitario * item.quantidade)}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              <p className="pedido-total">
                Total <strong>{formatarPreco(pedido.total)}</strong>
              </p>
            </li>
          ))}
        </ul>
      )}
    </>
  )
}
