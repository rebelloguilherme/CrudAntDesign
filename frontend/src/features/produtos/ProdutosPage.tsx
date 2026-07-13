import { Tabs } from "antd";
import { useState } from "react";
import ProdutosCrud from "./ProdutosCrud";
import produtosDapperApi from "./produtosDapperApi";
import produtosEfApi from "./produtosEfApi";

function ProdutosPage() {
  const [abaAtiva, setAbaAtiva] = useState("ef");

  return (
    <Tabs
      activeKey={abaAtiva}
      onChange={setAbaAtiva}
      items={[
        {
          key: "ef",
          label: "Entity Framework",
          children: (
            <ProdutosCrud api={produtosEfApi} titulo="Produtos (EF Core)" ativo={abaAtiva === "ef"} />
          ),
        },
        {
          key: "dapper",
          label: "Dapper",
          children: (
            <ProdutosCrud
              api={produtosDapperApi}
              titulo="Produtos (Dapper)"
              ativo={abaAtiva === "dapper"}
            />
          ),
        },
      ]}
    />
  );
}

export default ProdutosPage;
