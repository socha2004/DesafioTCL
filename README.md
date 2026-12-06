# Teste Técnico — TCL SEMP

API REST para controle de tarefas, com banco de dados rodando localmente em SQLite no momento da execução.

---

## Descrição da solução

Este repositório contém uma API REST para o gerenciamento completo de tarefas (CRUD), permitindo criar, listar, consultar, editar, excluir e alterar o status de uma tarefa.

Cada tarefa é composta por um identificador, título, descrição opcional, data de criação e status. Toda tarefa nova é criada automaticamente com o status `Pendente` e com a data de criação gerada pelo servidor, garantindo que esses valores não dependam do que o cliente envia.

A API é documentada via Swagger/OpenAPI, possui validação de entrada por Data Annotations e um handler global de exceções que padroniza as respostas de erro no formato `ProblemDetails`, sem expor stack traces ao cliente.

O armazenamento é feito em SQLite, com o schema controlado por migrations do Entity Framework Core. As migrations pendentes são aplicadas automaticamente na inicialização da aplicação, de modo que o projeto funcione em um clone limpo sem nenhum passo manual de banco de dados.

### Endpoints disponíveis

| Método | Rota | Descrição | Sucesso |
| --- | --- | --- | --- |
| `GET` | `/api/tarefa` | Lista todas as tarefas cadastradas | `200` |
| `GET` | `/api/tarefa/{id}` | Consulta uma tarefa pelo identificador | `200` |
| `POST` | `/api/tarefa` | Cadastra uma nova tarefa | `201` |
| `PUT` | `/api/tarefa/{id}` | Atualiza título, descrição e status | `200` |
| `PATCH` | `/api/tarefa/{id}/status` | Atualiza somente o status | `200` |
| `DELETE` | `/api/tarefa/{id}` | Exclui uma tarefa | `204` |

Os endpoints de consulta, atualização e exclusão por `id` retornam `404` quando a tarefa não existe.

### Status da tarefa

O status é representado por um enum e trafega como valor numérico no JSON. A resposta inclui também o campo `statusDescricao`, com o rótulo legível.

| Valor | Status | `statusDescricao` |
| --- | --- | --- |
| `0` | `Pendente` | Pendente |
| `1` | `EmAndamento` | Em andamento |
| `2` | `Concluida` | Concluido |

---

## Tecnologias utilizadas

Ao decorrer do desenvolvimento foram utilizadas as seguintes ferramentas:

- **C# / .NET 10** — SDK `10.0.100` ou superior
- **ASP.NET Core Web API** `10.0.15` — controllers, injeção de dependência, `ProblemDetails`
- **Entity Framework Core 10** `10.0.15` — ORM, migrations e provider SQLite
- **SQLite** — banco de dados relacional em arquivo local
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore` `10.3.1`) — documentação interativa da API

---

## Como executar o projeto

### Pré-requisitos

Inicialmente você precisa ter as seguintes ferramentas:

- **[.NET SDK 10](https://dotnet.microsoft.com/download)** (`10.0.100` ou superior)
- **Git** — apenas se for clonar o repositório. Também é possível baixar o projeto como ZIP.


### Executando

#### 1. Clone o repositório

```bash
git clone https://github.com/socha2004/desafiotcl
```

#### 2. Acesse a pasta do projeto e restaure as dependências

```bash
cd desafiotcl && dotnet restore
```

#### 3. Execute a aplicação

```bash
dotnet run --project DesafioTCL.API
```

> O comando deve ser executado a partir da raiz do repositório, indicando o projeto com `--project`. Alternativamente, você pode entrar na pasta `DesafioTCL.API` e execute `dotnet run`.

#### 4. Acesse a documentação interativa

```
http://localhost:5292/swagger
```

As portas configuradas em `launchSettings.json` são `http://localhost:5292` e `https://localhost:7217`.

### Banco de dados

O arquivo `DesafioTCL.db` é criado automaticamente na primeira execução, na pasta do projeto, e as migrations pendentes são aplicadas no startup.

Para recriar o banco do zero, basta parar a aplicação, excluir o arquivo `DesafioTCL.API/DesafioTCL.db` e executar novamente.


### Desenvolvimento

Para executar com recarregamento automático a cada alteração no código:

```bash
dotnet watch run --project DesafioTCL.API
```

---

## Estrutura do projeto

```text
desafiotcl/
├── DesafioTCL.sln              # Solution, na raiz do repositório
├── global.json                 
├── README.md
└── DesafioTCL.API/
    ├── Controllers/            # Endpoints HTTP
    ├── Services/               # Regras de negócio e mapeamento para DTOs
    ├── Repositories/           # Acesso a dados via EF Core
    ├── Data/                   # AppDbContext e configuração do modelo
    ├── Models/                 # Entidades de domínio
    ├── DTOs/                   # Contratos de entrada e saída da API
    ├── Enums/                  # Enum StatusTarefa
    ├── Exceptions/             # Handler global de exceções
    ├── Migrations/             # Migrations do EF Core
    ├── Properties/             # launchSettings.json
    └── appsettings.json        # Connection string e logging
```

### Camadas

```mermaid
flowchart LR
    C[Cliente HTTP] --> CT[Controllers]
    CT --> S[Services]
    S --> R[Repositories]
    R --> DB[(SQLite)]
```

| Pasta | Responsabilidade |
| --- | --- |
| `Controllers` | Recebe a requisição, delega ao service e devolve o status HTTP adequado. Não contém regra de negócio. |
| `Services` | Regras de negócio (status inicial, `DataCriacao`, normalização de texto) e conversão de entidade para DTO. |
| `Repositories` | Isola o acesso ao banco atrás de `ITarefaRepository`, mantendo o EF Core fora das camadas superiores. |
| `Data` | `AppDbContext` com `DbSet<Tarefa>` e configuração de chaves, tamanhos máximos e obrigatoriedade dos campos. |
| `Models` | Entidade `Tarefa` |
| `DTOs` | Separam o contrato da API da entidade de domínio, evitando expor o modelo interno. |
| `Exceptions` | `GlobalExceptionHandler` converte exceções não tratadas em respostas `ProblemDetails` com status `500`. |

---

## Decisões técnicas

* **Arquitetura em camadas**: Para separar claramente as responsabilidades de cada parte do sistema, cada camada possui sua responsabilidade como roteamento (controller), regras de negócio (Services) e persistência de dados (Repositories).

* **Utilização de Enum para o status**: Para ter segurança no momento de criação da tarefa, assim evitando cadastro de status divergentes, a atualização é realizada apenas enviando o index do valor correspondente no Enum

* **Utilização de DTOs**: Evitar exposição de dados desnecessários ao cliente e consumir apenas valores que serão usados de fato

---

## Melhorias futuras

* **Novos atributos de domínio** - Adição de prioridade e prazo, podendo definir tarefas como baixa, média e alta e o prazo a ser cumprido

* **Filtragem de resultados** - no GET /api/tarefa poderia ser implementado questões de paginação, filtro e ordenação

* **Autenticação e Vínculo com Usuário** - Possibilitar cadastro e autenticação na plataforma e relacionar tarefas com seus respectivos usuários