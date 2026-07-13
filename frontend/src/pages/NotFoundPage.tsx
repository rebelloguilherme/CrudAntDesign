import { Button, Result } from "antd";
import { useNavigate } from "react-router-dom";

function NotFoundPage() {
  const navigate = useNavigate();

  return (
    <Result
      status="404"
      title="404"
      subTitle="Página não encontrada."
      extra={
        <Button type="primary" onClick={() => navigate("/produtos")}>
          Voltar para Produtos
        </Button>
      }
    />
  );
}

export default NotFoundPage;
