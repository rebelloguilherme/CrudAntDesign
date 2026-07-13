import { Empty, Modal, Timeline, Typography } from "antd";
import type { ProdutoHistorico } from "../../types/produto";

interface ProdutoHistoricoModalProps {
  open: boolean;
  produtoNome?: string;
  historico: ProdutoHistorico[];
  loading: boolean;
  onFechar: () => void;
}

function formatarDataHora(dataHora: string) {
  return new Date(dataHora).toLocaleString("pt-BR");
}

function ProdutoHistoricoModal({
  open,
  produtoNome,
  historico,
  loading,
  onFechar,
}: ProdutoHistoricoModalProps) {
  return (
    <Modal
      title={`Histórico de alterações${produtoNome ? ` — ${produtoNome}` : ""}`}
      open={open}
      onCancel={onFechar}
      footer={null}
      confirmLoading={loading}
    >
      {historico.length === 0 ? (
        <Empty description="Nenhuma alteração registrada" />
      ) : (
        <Timeline
          items={historico.map((item) => ({
            content: (
              <>
                <Typography.Text strong>{item.acao}</Typography.Text>
                {" — "}
                <Typography.Text type="secondary">{formatarDataHora(item.dataHora)}</Typography.Text>
                <br />
                <Typography.Text>{item.descricao}</Typography.Text>
              </>
            ),
          }))}
        />
      )}
    </Modal>
  );
}

export default ProdutoHistoricoModal;
