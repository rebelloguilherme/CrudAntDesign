export interface Produto {
  id: number;
  nome: string;
  descricao: string | null;
  preco: number;
  estoque: number;
  categoria: string;
  criadoEm: string;
}

export interface CriarProdutoInput {
  nome: string;
  descricao?: string | null;
  preco: number;
  estoque: number;
  categoria: string;
}

export type AtualizarProdutoInput = CriarProdutoInput;
