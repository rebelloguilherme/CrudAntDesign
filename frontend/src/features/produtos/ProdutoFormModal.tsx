import { Form, Input, InputNumber, Modal, Select } from "antd";
import { useEffect } from "react";
import type { CriarProdutoInput, Produto } from "../../types/produto";

const CATEGORIAS = ["Eletrônicos", "Alimentos", "Vestuário", "Outros"];

interface ProdutoFormModalProps {
  open: boolean;
  produtoInicial: Produto | null;
  confirmLoading: boolean;
  onSalvar: (dados: CriarProdutoInput) => void;
  onCancelar: () => void;
}

function ProdutoFormModal({
  open,
  produtoInicial,
  confirmLoading,
  onSalvar,
  onCancelar,
}: ProdutoFormModalProps) {
  const [form] = Form.useForm<CriarProdutoInput>();

  useEffect(() => {
    if (produtoInicial) {
      form.setFieldsValue(produtoInicial);
    } else {
      form.resetFields();
    }
  }, [produtoInicial, form]);

  async function handleOk() {
    const valores = await form.validateFields();
    onSalvar(valores);
  }

  return (
    <Modal
      title={produtoInicial ? "Editar produto" : "Novo produto"}
      open={open}
      onOk={handleOk}
      onCancel={onCancelar}
      confirmLoading={confirmLoading}
      okText="Salvar"
      cancelText="Cancelar"
      destroyOnHidden
    >
      <Form form={form} layout="vertical">
        <Form.Item name="nome" label="Nome" rules={[{ required: true, message: "Nome é obrigatório" }]}>
          <Input maxLength={150} />
        </Form.Item>
        <Form.Item name="descricao" label="Descrição">
          <Input.TextArea maxLength={1000} rows={3} />
        </Form.Item>
        <Form.Item
          name="preco"
          label="Preço"
          rules={[{ required: true, message: "Preço é obrigatório" }]}
        >
          <InputNumber min={0.01} step={0.01} addonBefore="R$" style={{ width: "100%" }} />
        </Form.Item>
        <Form.Item
          name="estoque"
          label="Estoque"
          rules={[{ required: true, message: "Estoque é obrigatório" }]}
        >
          <InputNumber min={0} style={{ width: "100%" }} />
        </Form.Item>
        <Form.Item
          name="categoria"
          label="Categoria"
          rules={[{ required: true, message: "Categoria é obrigatória" }]}
        >
          <Select options={CATEGORIAS.map((categoria) => ({ label: categoria, value: categoria }))} />
        </Form.Item>
      </Form>
    </Modal>
  );
}

export default ProdutoFormModal;
