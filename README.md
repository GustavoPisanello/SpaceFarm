# 🛰️ SpaceFarm API

> API REST para monitoramento agrícola via satélite — desenvolvida com .NET 10, ASP.NET Core Web API e Oracle Database.

---

## 📖 Descrição

O **SpaceFarm** é uma API de monitoramento agrícola que utiliza dados coletados por satélites e sensores remotos para acompanhar a saúde das plantações em tempo real. O sistema registra leituras de índices de vegetação (NDVI), umidade do solo, temperatura e precipitação, gerando alertas automáticos quando os valores saem do intervalo seguro.

---

## 🌍 Conexão com o Tema Espacial e ODS

O projeto conecta tecnologia espacial à sustentabilidade agrícola, alinhado à **ODS 2 — Fome Zero** e à **ODS 13 — Ação Climática**.

Satélites em órbita terrestre já são utilizados por agências como NASA e ESA para monitorar o índice de vegetação (NDVI), umidade do solo e variações climáticas em escala global. A SpaceFarm simula esse ecossistema, permitindo que produtores rurais tomem decisões baseadas em dados orbitais — otimizando o uso de água, antecipando pragas e prevenindo perdas causadas por eventos climáticos extremos.

---

## 👥 Integrantes do Grupo

| Nome Completo | RM |
|---|---|
| Integrante 1 | RM000000 |
| Integrante 2 | RM000000 |
| Integrante 3 | RM000000 |
| Integrante 4 | RM000000 |
| Integrante 5 | RM000000 |

---

## 🛠️ Tecnologias Utilizadas

- **.NET 10** — plataforma principal
- **ASP.NET Core Web API** — framework da API
- **Entity Framework Core 10** — ORM para acesso ao banco
- **Oracle Database** — banco de dados relacional
- **Oracle.EntityFrameworkCore** — driver Oracle para EF Core
- **Swagger / OpenAPI** — documentação interativa dos endpoints

---

## 🗂️ Estrutura do Projeto

```
SpaceFarm.API/
├── Controllers/           # Endpoints da API
├── Domain/
│   ├── Entities/          # Modelos de domínio (POO + herança)
│   ├── Interfaces/        # Contratos de repositórios e serviços
│   └── Enums/             # Enumeradores (TipoOrbita, TipoSensor)
├── Application/
│   └── Services/          # Regras de negócio (BaseService + MonitoramentoService)
├── Infrastructure/
│   ├── Data/              # AppDbContext (EF Core)
│   └── Repositories/      # Implementações dos repositórios
└── Exceptions/            # Middleware global + AppException
```

---

## 🚀 Instruções de Execução

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Oracle Database (local ou na nuvem)
- Git

### Passo a passo

**1. Clone o repositório**
```bash
git clone https://github.com/seu-usuario/spacefarm-api.git
cd spacefarm-api/SpaceFarm.API
```

**2. Configure a connection string**

Abra o arquivo `appsettings.json` e ajuste com suas credenciais Oracle:
```json
{
  "ConnectionStrings": {
    "OracleConnection": "User Id=SEU_USUARIO;Password=SUA_SENHA;Data Source=localhost:1521/XEPDB1;"
  }
}
```

**3. Instale as dependências**
```bash
dotnet restore
```

**4. Aplique as migrations**
```bash
dotnet ef database update
```

**5. Execute a aplicação**
```bash
dotnet run
```

**6. Acesse o Swagger**

Abra no navegador: `https://localhost:{porta}/swagger`

---

## 📡 Endpoints Principais

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/fazenda` | Lista todas as fazendas |
| GET | `/api/fazenda/{id}` | Busca fazenda por ID |
| GET | `/api/fazenda/{id}/leituras` | Leituras com filtro de período |
| POST | `/api/fazenda` | Cadastra nova fazenda |
| DELETE | `/api/fazenda/{id}` | Remove fazenda |
| GET | `/api/satelite` | Lista todos os satélites |
| GET | `/api/satelite/ativos` | Lista satélites ativos |
| GET | `/api/satelite/{id}` | Busca satélite com sensores |
| POST | `/api/satelite` | Cadastra novo satélite |
| POST | `/api/monitoramento/leitura` | Registra leitura de sensor |
| GET | `/api/monitoramento/alertas` | Lista alertas ativos |
| GET | `/api/monitoramento/historico/{fazendaId}` | Histórico de leituras por período |
| PATCH | `/api/monitoramento/alertas/{id}/resolver` | Resolve um alerta |

---

## 🗺️ Diagrama do Projeto

Veja o arquivo [`DIAGRAMA.md`](./DIAGRAMA.md) no repositório para o diagrama de classes e o fluxo da aplicação.

---

## 📸 Evidências de Execução

> Adicione aqui prints do Swagger com os endpoints sendo chamados, ou um link para o vídeo de demonstração.
