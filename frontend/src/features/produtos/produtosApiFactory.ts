import axiosClient from "../../api/axiosClient";
import type {
  AtualizarProdutoInput,
  CriarProdutoInput,
  Produto,
  ProdutoHistorico,
} from "../../types/produto";

export interface ProdutosApi {
  listar: (filtros?: { nome?: string; categoria?: string }) => Promise<Produto[]>;
  buscarPorId: (id: number) => Promise<Produto>;
  criar: (dados: CriarProdutoInput) => Promise<Produto>;
  atualizar: (id: number, dados: AtualizarProdutoInput) => Promise<void>;
  excluir: (id: number) => Promise<void>;
  obterHistorico: (id: number) => Promise<ProdutoHistorico[]>;
}

export function criarProdutosApi(basePath: string): ProdutosApi {
  return {
    async listar(filtros) {
      const { data } = await axiosClient.get<Produto[]>(basePath, { params: filtros });
      return data;
    },
    async buscarPorId(id) {
      const { data } = await axiosClient.get<Produto>(`${basePath}/${id}`);
      return data;
    },
    async criar(dados) {
      const { data } = await axiosClient.post<Produto>(basePath, dados);
      return data;
    },
    async atualizar(id, dados) {
      await axiosClient.put(`${basePath}/${id}`, dados);
    },
    async excluir(id) {
      await axiosClient.delete(`${basePath}/${id}`);
    },
    async obterHistorico(id) {
      const { data } = await axiosClient.get<ProdutoHistorico[]>(`${basePath}/${id}/historico`);
      return data;
    },
  };
}
