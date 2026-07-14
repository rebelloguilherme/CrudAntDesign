import { PlusOutlined } from "@ant-design/icons";
import { Button, Flex, Input, Typography, message } from "antd";
import { useEffect, useRef, useState } from "react";
import type { CriarProdutoInput, Produto, ProdutoHistorico } from "../../types/produto";
import ProdutoFormModal from "./ProdutoFormModal";
import ProdutoHistoricoModal from "./ProdutoHistoricoModal";
import ProdutosTable from "./ProdutosTable";
import type { ProdutosApi } from "./produtosApiFactory";

interface ProdutosCrudProps {
  api: ProdutosApi;
  titulo: string;
  ativo: boolean;
}

function ProdutosCrud({ api, titulo, ativo }: ProdutosCrudProps) {
  const [produtos, setProdutos] = useState<Produto[]>([]);
  const [loading, setLoading] = useState(false);
  const [salvando, setSalvando] = useState(false);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [produtoEmEdicao, setProdutoEmEdicao] = useState<Produto | null>(null);
  const [busca, setBusca] = useState("");
  const [isHistoricoModalOpen, setIsHistoricoModalOpen] = useState(false);
  const [produtoDoHistorico, setProdutoDoHistorico] = useState<Produto | null>(null);
  const [historico, setHistorico] = useState<ProdutoHistorico[]>([]);
  const [carregandoHistorico, setCarregandoHistorico] = useState(false);

  // Garante que, se duas requisições de listagem estiverem em voo (ex.: o
  // StrictMode do React invoca o efeito de carregamento duas vezes em
  // desenvolvimento), só o resultado da requisição mais recente é aplicado —
  // evita que uma resposta antiga sobrescreva a lista após criar/editar/excluir.
  const ultimaRequisicaoId = useRef(0);

  async function carregarProdutos(nome?: string) {
    const idDestaRequisicao = ++ultimaRequisicaoId.current;
    setLoading(true);
    try {
      const dados = await api.listar(nome ? { nome } : undefined);
      if (idDestaRequisicao === ultimaRequisicaoId.current) {
        setProdutos(dados);
      }
    } catch {
      message.error("Erro ao carregar produtos");
    } finally {
      if (idDestaRequisicao === ultimaRequisicaoId.current) {
        setLoading(false);
      }
    }
  }

  // Reexecuta a busca sempre que esta aba volta a ficar ativa — o antd Tabs
  // mantém o componente da aba inativa montado (não recria nem desmonta),
  // então sem isso os dados ficam desatualizados ao alternar de aba.
  useEffect(() => {
    if (!ativo) return;
    // eslint-disable-next-line react-hooks/set-state-in-effect -- setState ocorre após o await, não de forma síncrona
    carregarProdutos(busca);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [ativo]);

  function handleNovoProduto() {
    setProdutoEmEdicao(null);
    setIsModalOpen(true);
  }

  function handleEditar(produto: Produto) {
    setProdutoEmEdicao(produto);
    setIsModalOpen(true);
  }

  async function handleVerHistorico(produto: Produto) {
    setProdutoDoHistorico(produto);
    setIsHistoricoModalOpen(true);
    setCarregandoHistorico(true);
    try {
      const dados = await api.obterHistorico(produto.id);
      setHistorico(dados);
    } catch {
      message.error("Erro ao carregar histórico");
    } finally {
      setCarregandoHistorico(false);
    }
  }

  async function handleExcluir(id: number) {
    try {
      await api.excluir(id);
      message.success("Produto excluído");
      carregarProdutos(busca);
    } catch {
      message.error("Erro ao excluir produto");
    }
  }

  async function handleSalvar(dados: CriarProdutoInput) {
    setSalvando(true);
    try {
      if (produtoEmEdicao) {
        await api.atualizar(produtoEmEdicao.id, dados);
        message.success("Produto atualizado");
      } else {
        await api.criar(dados);
        message.success("Produto criado com sucesso");
      }
      setIsModalOpen(false);
      carregarProdutos(busca);
    } catch {
      message.error("Erro ao salvar produto");
    } finally {
      setSalvando(false);
    }
  }

  return (
    <div>
      <Typography.Title level={4}>{titulo}</Typography.Title>
      <Flex justify="space-between" style={{ marginBottom: 16 }}>
        <Input.Search
          placeholder="Buscar por nome"
          allowClear
          style={{ maxWidth: 300 }}
          onSearch={(valor) => {
            setBusca(valor);
            carregarProdutos(valor);
          }}
        />
        <Button type="primary" icon={<PlusOutlined />} onClick={handleNovoProduto}>
          Novo Produto
        </Button>
      </Flex>

      <ProdutosTable
        produtos={produtos}
        loading={loading}
        onEditar={handleEditar}
        onExcluir={handleExcluir}
        onVerHistorico={handleVerHistorico}
      />

      <ProdutoFormModal
        open={isModalOpen}
        produtoInicial={produtoEmEdicao}
        confirmLoading={salvando}
        onSalvar={handleSalvar}
        onCancelar={() => setIsModalOpen(false)}
      />

      <ProdutoHistoricoModal
        open={isHistoricoModalOpen}
        produtoNome={produtoDoHistorico?.nome}
        historico={historico}
        loading={carregandoHistorico}
        onFechar={() => setIsHistoricoModalOpen(false)}
      />
    </div>
  );
}

export default ProdutosCrud;
