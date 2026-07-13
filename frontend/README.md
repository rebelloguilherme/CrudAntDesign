# Frontend — Aprendendo React + Ant Design

Este documento é uma introdução prática a React, Vite, TypeScript e Ant Design, usando os arquivos reais deste projeto como exemplo. A ideia é que você leia isto com o código aberto ao lado: `src/features/produtos/ProdutosCrud.tsx` é o arquivo mais importante para entender o "ciclo de vida" de uma tela em React.

Como você já tem experiência com backend .NET, as comparações abaixo usam analogias com C#/ASP.NET quando ajudam.

## 1. O que é Vite

[Vite](https://vite.dev/) é a ferramenta que compila e serve o projeto durante o desenvolvimento — o equivalente, em espírito, ao `dotnet watch run`: você roda `npm run dev`, ele sobe um servidor local (`http://localhost:5173`) e recompila/atualiza a página automaticamente (Hot Module Reload) a cada salvamento, sem precisar recarregar a página inteira.

Os scripts disponíveis (em `package.json`):

```bash
npm run dev      # servidor de desenvolvimento com HMR
npm run build    # type-check (tsc) + build de produção (pasta dist/)
npm run lint      # ESLint
npm run preview  # serve o build de produção localmente
```

## 2. O que é React

React é uma biblioteca para construir interfaces a partir de **componentes**: funções que recebem dados de entrada (`props`) e retornam JSX (uma sintaxe parecida com HTML, mas que é JavaScript/TypeScript de verdade).

Pense num componente como um método que recebe parâmetros e devolve a "view" — só que, diferente de um `View` do MVC tradicional, ele é reexecutado automaticamente sempre que seus dados de entrada mudam.

### 2.1 JSX e props

Olhe `ProdutosPage.tsx`:

```tsx
<ProdutosCrud api={produtosEfApi} titulo="Produtos (EF Core)" ativo={abaAtiva === "ef"} />
```

`<ProdutosCrud .../>` está invocando o componente `ProdutosCrud`, passando três **props**: `api`, `titulo` e `ativo`. É equivalente a instanciar uma classe passando parâmetros pelo construtor — exceto que aqui é uma chamada de função, e as props são só um objeto:

```tsx
// definição em ProdutosCrud.tsx
interface ProdutosCrudProps {
  api: ProdutosApi;
  titulo: string;
  ativo: boolean;
}

function ProdutosCrud({ api, titulo, ativo }: ProdutosCrudProps) {
  // ...
  return <div>...</div>;
}
```

Note como o **mesmo componente** `ProdutosCrud` é usado duas vezes em `ProdutosPage.tsx` — uma para a API do EF Core, outra para a do Dapper. Isso é reuso de UI via props, sem herança nem interfaces — só passando uma "implementação" (`api`) diferente a cada vez.

### 2.2 State (`useState`)

Um componente "lembra" de coisas entre renderizações usando `useState`. Em `ProdutosCrud.tsx`:

```tsx
const [produtos, setProdutos] = useState<Produto[]>([]);
const [loading, setLoading] = useState(false);
```

`produtos` é o valor atual; `setProdutos` é a única forma válida de alterá-lo. Chamar `setProdutos(novaLista)` diz ao React "esse dado mudou, re-renderize este componente". Isso é parecido com uma propriedade que dispara `INotifyPropertyChanged` — só que automático: você nunca mexe em `produtos` diretamente, sempre via `setProdutos`.

### 2.3 Efeitos (`useEffect`) e o ciclo de vida

`useEffect` roda código em resposta a mudanças — é o lugar para buscar dados de uma API, por exemplo. Em `ProdutosCrud.tsx`:

```tsx
useEffect(() => {
  if (!ativo) return;
  carregarProdutos(busca);
}, [ativo]);
```

Isso lê: "toda vez que `ativo` mudar de valor, execute esta função". O array `[ativo]` é a lista de dependências — o efeito só roda de novo quando algo nessa lista muda (similar a um trigger que dispara em `UPDATE` de uma coluna específica).

**Por que isso existe neste projeto:** o Ant Design `Tabs` mantém o componente da aba inativa montado em memória (não o destrói ao trocar de aba). Sem o `useEffect` reagindo a `ativo`, a aba "Dapper" mostraria dados desatualizados depois de você criar um produto na aba "Entity Framework" — mesmo eles apontando para a mesma tabela do banco. O efeito recarrega a lista sempre que a aba volta a ficar visível.

Há também uma proteção contra **condição de corrida**, no mesmo arquivo:

```tsx
const ultimaRequisicaoId = useRef(0);

async function carregarProdutos(nome?: string) {
  const idDestaRequisicao = ++ultimaRequisicaoId.current;
  const dados = await api.listar(nome ? { nome } : undefined);
  if (idDestaRequisicao === ultimaRequisicaoId.current) {
    setProdutos(dados); // só aplica se for a requisição mais recente
  }
}
```

Em desenvolvimento, o React invoca efeitos duas vezes de propósito (`StrictMode`, em `main.tsx`) para ajudar a achar bugs de efeitos colaterais não controlados. Se duas chamadas a `carregarProdutos` estiverem "em voo" e a mais antiga responder depois da mais nova, ela sobrescreveria a lista com dados velhos. O `useRef` guarda um contador que nunca dispara re-renderização por si só (diferente de `useState`) — serve só para "lembrar de um número" entre execuções, aqui usado para identificar qual foi a última requisição disparada e ignorar respostas atrasadas.

### 2.4 Renderização condicional e listas

Em `ProdutosTable.tsx`, a tabela é gerada a partir de um array de configuração de colunas (`columns`) e da lista `produtos` (a `dataSource`) — o componente `Table` do Ant Design cuida de iterar e renderizar uma linha por item, algo como um `@foreach` em Razor, mas declarativo.

## 3. Por que Ant Design, e o que usamos dele

[Ant Design](https://ant.design/) é uma biblioteca de componentes de UI prontos (botões, tabelas, formulários, modais...) com um design system consistente — evita reescrever do zero coisas como validação visual de formulário, paginação de tabela ou diálogos de confirmação.

Componentes usados neste projeto e onde encontrá-los:

| Componente AntD | Onde é usado | Para quê |
|---|---|---|
| `Layout`, `Sider`, `Header`, `Content` | `layouts/MainLayout.tsx` | Esqueleto visual da aplicação (menu lateral + cabeçalho + área de conteúdo) |
| `Menu` | `layouts/MainLayout.tsx` | Navegação lateral |
| `Tabs` | `features/produtos/ProdutosPage.tsx` | As abas "Entity Framework" / "Dapper" |
| `Table` | `features/produtos/ProdutosTable.tsx` | Listagem de produtos, com ordenação (`sorter`) e filtro por categoria (`filters`/`onFilter`) |
| `Modal` + `Form` | `features/produtos/ProdutoFormModal.tsx` | Formulário de criação/edição dentro de um diálogo |
| `Input`, `InputNumber`, `Select`, `Input.Search` | `ProdutoFormModal.tsx` / `ProdutosCrud.tsx` | Campos do formulário e busca |
| `Popconfirm` | `components/ConfirmDeleteButton.tsx` | Confirmação antes de excluir |
| `message` | `ProdutosCrud.tsx` | Notificações de sucesso/erro (toast) |

### Formulário controlado pelo AntD (`Form`)

Em `ProdutoFormModal.tsx`, o AntD `Form` gerencia o estado dos campos, validação e mensagens de erro — você não precisa de um `useState` por campo:

```tsx
const [form] = Form.useForm<CriarProdutoInput>();

<Form form={form} layout="vertical">
  <Form.Item name="nome" label="Nome" rules={[{ required: true, message: "Nome é obrigatório" }]}>
    <Input maxLength={150} />
  </Form.Item>
  ...
</Form>
```

`form.validateFields()` (chamado em `handleOk`) dispara a validação de todas as `rules` — parecido com `ModelState.IsValid` no ASP.NET, mas executado no cliente antes mesmo de chamar a API.

## 4. Roteamento com react-router-dom

`routes/AppRoutes.tsx` define as rotas da aplicação (o equivalente a definir `MapControllerRoute`/endpoints, mas para páginas no navegador):

```tsx
<Routes>
  <Route path="/" element={<MainLayout />}>
    <Route index element={<Navigate to="/produtos" replace />} />
    <Route path="produtos" element={<ProdutosPage />} />
  </Route>
  <Route path="*" element={<NotFoundPage />} />
</Routes>
```

`<MainLayout />` é uma rota "guarda" que renderiza o layout (menu + cabeçalho) e usa `<Outlet />` para encaixar a rota filha ativa — assim o menu lateral não precisa ser recriado a cada navegação.

## 5. Comunicação assíncrona com a API (Axios)

`api/axiosClient.ts` cria uma instância única do Axios apontando para o backend:

```ts
const axiosClient = axios.create({ baseURL: "http://localhost:5180/api" });
```

`features/produtos/produtosApiFactory.ts` usa essa instância para montar um "client" de API com os 5 métodos do CRUD, parametrizado pelo caminho base:

```ts
export function criarProdutosApi(basePath: string): ProdutosApi {
  return {
    async listar(filtros) {
      const { data } = await axiosClient.get<Produto[]>(basePath, { params: filtros });
      return data;
    },
    async criar(dados) {
      const { data } = await axiosClient.post<Produto>(basePath, dados);
      return data;
    },
    // atualizar, excluir, buscarPorId...
  };
}
```

`produtosEfApi.ts` e `produtosDapperApi.ts` só chamam essa fábrica com paths diferentes (`/produtos-ef` e `/produtos-dapper`) — é assim que o mesmo componente `ProdutosCrud` consegue falar com as duas trilhas do backend sem duplicar lógica de UI.

Todo `await axiosClient.get(...)` é uma chamada assíncrona — o `async`/`await` em TypeScript funciona de forma muito parecida ao `async`/`await` do C#: a função pausa ali, mas não bloqueia a thread (no caso do navegador, não bloqueia a UI).

## 6. TypeScript neste projeto

Os tipos em `types/produto.ts` descrevem o formato dos dados trocados com a API:

```ts
export interface Produto {
  id: number;
  nome: string;
  descricao: string | null;
  preco: number;
  estoque: number;
  categoria: string;
  criadoEm: string;
}
```

Isso é o equivalente a um DTO/record em C# — mas só existe em tempo de compilação (vira JavaScript puro no build, sem custo em runtime). O ganho é autocomplete e erros de tipo pegos antes de rodar, exatamente como em C#.

## 7. Mapa rápido: pasta → conceito

| Pasta/arquivo | Conceito React/AntD envolvido |
|---|---|
| `main.tsx` | Ponto de entrada; `StrictMode`; onde a árvore React é montada no DOM |
| `App.tsx` | Componente raiz |
| `routes/AppRoutes.tsx` | Roteamento (`react-router-dom`) |
| `layouts/MainLayout.tsx` | Layout compartilhado + `Outlet` |
| `features/produtos/ProdutosPage.tsx` | Composição de componentes, `state` elevado (`abaAtiva`) compartilhado entre abas |
| `features/produtos/ProdutosCrud.tsx` | `useState`, `useEffect`, `useRef`, chamadas assíncronas |
| `features/produtos/ProdutosTable.tsx` | Renderização de listas via `Table` do AntD |
| `features/produtos/ProdutoFormModal.tsx` | `Form` controlado, validação, `Modal` |
| `features/produtos/produtosApiFactory.ts` | Camada de acesso a dados do frontend (paralelo ao repositório no backend) |
| `api/axiosClient.ts` | Configuração centralizada do cliente HTTP |
| `types/produto.ts` | Tipagem estática (TypeScript) |

## 8. Exercícios sugeridos

Para praticar, tente implementar (sem perguntar a resposta primeiro):

1. **Paginação no servidor**: hoje a paginação é só visual (`pagination` do `Table`, todos os dados vêm de uma vez). Adicione parâmetros `page`/`pageSize` na chamada à API e no backend.
2. **Campo de descrição na tabela**: adicione a coluna `Descrição` em `ProdutosTable.tsx` — pratique `dataIndex` e `render`.
3. **Loading state no botão de salvar**: já existe (`confirmLoading`/`salvando`) — leia como ele flui de `ProdutosCrud` até o `Modal`, e explique para você mesmo por que ele existe.
4. **Um terceiro "indicador" no Dashboard**: crie uma nova rota `/produtos/relatorio` que mostra só a contagem de produtos por categoria, reaproveitando `produtosEfApi`.
5. **Trocar `message` por `notification`**: explore a diferença entre os dois componentes de feedback do AntD.

Boa parte do aprendizado aqui vem de alterar um arquivo, salvar, e ver o HMR do Vite atualizar a tela na hora — não tenha medo de experimentar diretamente nos arquivos deste projeto.
