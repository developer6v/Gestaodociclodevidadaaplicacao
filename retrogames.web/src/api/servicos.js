import api from './api'

// Uma função por endpoint. Cada uma devolve o campo data do envelope.
const dados = (resposta) => resposta.data.data

export const autenticacaoApi = {
  entrar: (email, senha) => api.post('/Autenticacao/login', { email, senha }).then(dados),
  cadastrar: (cadastro) => api.post('/Autenticacao/cadastrar', cadastro).then(dados),
  sair: () => api.post('/Autenticacao/logout').then(dados),
  usuarioAtual: () => api.get('/Autenticacao/eu').then(dados),
}

export const plataformaApi = {
  listar: () => api.get('/Plataforma').then(dados),
  buscarPorId: (id) => api.get(`/Plataforma/${id}`).then(dados),
  inserir: (plataforma) => api.post('/Plataforma', plataforma).then(dados),
  alterar: (id, plataforma) => api.put(`/Plataforma/${id}`, plataforma).then(dados),
  excluir: (id) => api.delete(`/Plataforma/${id}`).then(dados),
}

export const generoApi = {
  listar: () => api.get('/Genero').then(dados),
}

export const condicaoJogoApi = {
  listar: () => api.get('/CondicaoJogo').then(dados),
}

export const jogoApi = {
  listar: (filtro) => api.get('/Jogo', { params: filtro }).then(dados),
  buscarPorId: (id) => api.get(`/Jogo/${id}`).then(dados),
  inserir: (jogo) => api.post('/Jogo', jogo).then(dados),
  alterar: (id, jogo) => api.put(`/Jogo/${id}`, jogo).then(dados),
  desativar: (id) => api.delete(`/Jogo/${id}`).then(dados),
}

export const pedidoApi = {
  // O front envia só o jogo e a quantidade: o preço vem sempre do banco.
  finalizar: (itens) =>
    api
      .post('/Pedido', {
        itens: itens.map((item) => ({ idJogo: item.idJogo, quantidade: item.quantidade })),
      })
      .then(dados),
  listarMeus: () => api.get('/Pedido/meus').then(dados),
}
