import { EditOutlined, HistoryOutlined } from "@ant-design/icons";
import { Button, Space, Table, Tag } from "antd";
import type { ColumnsType } from "antd/es/table";
import ConfirmDeleteButton from "../../components/ConfirmDeleteButton";
import type { Produto } from "../../types/produto";

interface ProdutosTableProps {
  produtos: Produto[];
  loading: boolean;
  onEditar: (produto: Produto) => void;
  onExcluir: (id: number) => void;
  onVerHistorico: (produto: Produto) => void;
}

function formatarPreco(preco: number) {
  return preco.toLocaleString("pt-BR", { style: "currency", currency: "BRL" });
}

function ProdutosTable({ produtos, loading, onEditar, onExcluir, onVerHistorico }: ProdutosTableProps) {
  const colunas: ColumnsType<Produto> = [
    {
      title: "Nome",
      dataIndex: "nome",
      sorter: (a, b) => a.nome.localeCompare(b.nome),
    },
    {
      title: "Categoria",
      dataIndex: "categoria",
      render: (categoria: string) => <Tag>{categoria}</Tag>,
      filters: Array.from(new Set(produtos.map((p) => p.categoria))).map((categoria) => ({
        text: categoria,
        value: categoria,
      })),
      onFilter: (value, produto) => produto.categoria === value,
    },
    {
      title: "Preço",
      dataIndex: "preco",
      sorter: (a, b) => a.preco - b.preco,
      render: formatarPreco,
    },
    {
      title: "Estoque",
      dataIndex: "estoque",
      sorter: (a, b) => a.estoque - b.estoque,
    },
    {
      title: "Ações",
      key: "acoes",
      render: (_, produto) => (
        <Space>
          <Button icon={<EditOutlined />} size="small" onClick={() => onEditar(produto)}>
            Editar
          </Button>
          <Button icon={<HistoryOutlined />} size="small" onClick={() => onVerHistorico(produto)}>
            Histórico
          </Button>
          <ConfirmDeleteButton
            titulo={`Excluir "${produto.nome}"?`}
            onConfirmar={() => onExcluir(produto.id)}
          />
        </Space>
      ),
    },
  ];

  return (
    <Table
      rowKey="id"
      columns={colunas}
      dataSource={produtos}
      loading={loading}
      pagination={{ pageSize: 8 }}
    />
  );
}

export default ProdutosTable;
