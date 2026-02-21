export type TipoTransacao = 'Receita' | 'Despesa'

export interface Pessoa {
  id: number
  nome: string
  idade: number
  dataCriacao: string
}

export interface Categoria {
  id: number
  nome: string
  tipo: TipoTransacao
  dataCriacao: string
}

export interface Transacao {
  id: number
  descricao: string
  valor: number
  tipo: TipoTransacao
  data: string
  pessoaId: number
  pessoaNome: string
  categoriaId: number
  categoriaNome: string
  dataCriacao: string
}

export interface PessoaInput {
  nome: string
  idade: number
}

export interface CategoriaInput {
  nome: string
  tipo: TipoTransacao
}

export interface TransacaoInput {
  descricao: string
  valor: number
  tipo: TipoTransacao
  data: string
  pessoaId: number
  categoriaId: number
}

export interface RelatorioPessoa {
  pessoaId: number
  pessoaNome: string
  totalReceitas: number
  totalDespesas: number
  saldo: number
}

export interface RelatorioCategoria {
  categoriaId: number
  categoriaNome: string
  tipo: TipoTransacao
  total: number
}