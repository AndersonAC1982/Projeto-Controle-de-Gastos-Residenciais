export interface Pessoa {
  id: number;
  nome: string;
  idade: number;
  dataCriacao: string;
}

export interface Categoria {
  id: number;
  nome: string;
  tipo: string;
  dataCriacao: string;
}

export interface Transacao {
  id: number;
  descricao: string;
  valor: number;
  tipo: 'Receita' | 'Despesa';
  data: string;
  pessoaId: number;
  pessoaNome?: string;
  categoriaId: number;
  categoriaNome?: string;
  dataCriacao: string;
}

export interface LinhaRelatorioPessoa {
  pessoaId: number;
  pessoaNome: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export interface LinhaRelatorioCategoria {
  categoriaId: number;
  categoriaNome: string;
  tipo: 'Receita' | 'Despesa';
  total: number;
}
