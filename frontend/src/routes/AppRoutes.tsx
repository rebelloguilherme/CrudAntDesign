import { Navigate, Route, Routes } from "react-router-dom";
import ProdutosPage from "../features/produtos/ProdutosPage";
import MainLayout from "../layouts/MainLayout";
import NotFoundPage from "../pages/NotFoundPage";

function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<MainLayout />}>
        <Route index element={<Navigate to="/produtos" replace />} />
        <Route path="produtos" element={<ProdutosPage />} />
      </Route>
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  );
}

export default AppRoutes;
