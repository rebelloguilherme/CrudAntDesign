import { DeleteOutlined } from "@ant-design/icons";
import { Button, Popconfirm } from "antd";

interface ConfirmDeleteButtonProps {
  titulo: string;
  onConfirmar: () => void;
}

function ConfirmDeleteButton({ titulo, onConfirmar }: ConfirmDeleteButtonProps) {
  return (
    <Popconfirm
      title={titulo}
      okText="Sim"
      cancelText="Não"
      okType="danger"
      onConfirm={onConfirmar}
    >
      <Button danger icon={<DeleteOutlined />} size="small">
        Excluir
      </Button>
    </Popconfirm>
  );
}

export default ConfirmDeleteButton;
