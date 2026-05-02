# Minhas Finanças — Repositório de Testes

## Estrutura do Repositório

```
tests/
├── backend/
│   ├── Unit/                          # Testes unitários (.NET / xUnit)
│   │   ├── Domain/
│   │   │   ├── PessoaTests.cs         # Cálculo de idade, maioridade
│   │   │   ├── CategoriaTests.cs      # Compatibilidade de tipo (PermiteTipo)
│   │   │   └── TransacaoTests.cs      # Regras: menor de idade, categoria incompat.
│   │   └── Services/
│   │       ├── PessoaServiceTests.cs  # Testes do PessoaService com Moq
│   │       └── TransacaoServiceTests.cs
│   └── Integration/                   # Testes de integração (.NET / xUnit)
│       ├── Fixtures/
│       │   └── MinhasFinancasWebFactory.cs  # WebApplicationFactory + InMemory DB
│       └── Controllers/
│           ├── PessoasControllerTests.cs
│           ├── CategoriasControllerTests.cs
│           └── TransacoesControllerTests.cs
├── frontend/
│   ├── unit/                          # Testes unitários (Vitest)
│   │   ├── setup.ts
│   │   ├── schemas.test.ts            # Validação dos schemas Zod
│   │   └── businessRules.test.ts      # Lógica de menor de idade, totais
│   ├── e2e/                           # Testes End-to-End (Playwright)
│   │   ├── pages/
│   │   │   ├── PessoasPage.ts         # Page Object para Pessoas
│   │   │   └── TransacoesPage.ts      # Page Object para Transações
│   │   ├── pessoas.spec.ts
│   │   └── transacoes.spec.ts
│   ├── vitest.config.ts
│   ├── playwright.config.ts
│   └── package.json
├── docs/
│   └── BUGS.md                        # Bugs encontrados documentados
└── .github/
    └── workflows/
        └── tests.yml                  # CI com GitHub Actions
```

---

## Como Rodar os Testes

### 1. Testes Unitários — Backend

```bash
cd tests/backend/Unit
dotnet restore
dotnet test --verbosity normal
```

### 2. Testes de Integração — Backend

```bash
cd tests/backend/Integration
dotnet restore
dotnet test --verbosity normal
```

> Os testes de integração sobem uma `WebApplicationFactory` com banco **InMemory**, não precisam de infraestrutura externa.

### 3. Testes Unitários — Frontend (Vitest)

```bash
cd tests/frontend
npm install
npm run test:unit
```

Para rodar em modo watch (desenvolvimento):

```bash
npm run test:unit:watch
```

### 4. Testes E2E — Frontend (Playwright)

**Passo 1:** Suba a aplicação:

```bash
# Na raiz do projeto da aplicação
docker-compose up --build
```

**Passo 2:** Instale os browsers e rode os testes:

```bash
cd tests/frontend
npm install
npx playwright install --with-deps chromium
npm run test:e2e
```

Para ver o relatório HTML:

```bash
npm run test:e2e:report
```

---

## Pirâmide de Testes

```
           /\
          /  \
         / E2E\        ← Playwright: fluxos reais de usuário
        /------\
       /        \
      /Integração\     ← xUnit + WebApplicationFactory + InMemory DB
     /------------\
    /              \
   /   Unitários   \   ← xUnit + Moq (backend) / Vitest (frontend)
  /________________\
```

### Unitários (base larga)
Testam a **menor unidade de código possível** de forma isolada, sem dependências externas:
- Entidades de domínio: lógica de `CalcularIdade`, `EhMaiorDeIdade`, `PermiteTipo`, setters de `Transacao`
- Services: comportamento com repositórios mockados (Moq)
- Schemas Zod: validações de formulário
- Funções de utilitário e regras de frontend

**Vantagens:** Rápidos, determinísticos, fáceis de manter.

### Integração (meio)
Testam **camadas integradas** usando `WebApplicationFactory` do ASP.NET Core com banco InMemory:
- Controllers recebendo requisições HTTP reais
- Serialização/deserialização de JSON
- Pipeline completo: middleware → controller → service → repositório → banco
- Regras de negócio via HTTP (e onde os bugs ficam evidentes)

**Vantagens:** Detectam bugs de integração entre camadas sem precisar de infraestrutura real.

### E2E (topo)
Testam o **sistema completo** do ponto de vista do usuário, com Playwright:
- Fluxos reais: criar pessoa, criar transação, verificar validações
- Regras de UX: aviso de menor de idade, campos bloqueados
- Requerem a aplicação rodando (Docker)

**Vantagens:** Garantem que a experiência do usuário funciona de ponta a ponta.

---

## Bugs Encontrados

Veja o arquivo [`docs/BUGS.md`](docs/BUGS.md) para a documentação completa. Resumo:

| ID | Severidade | Descrição |
|----|-----------|-----------|
| BUG-001 | Alta | Regras de negócio retornam HTTP 500 em vez de 400 (InvalidOperationException não capturada no controller) |
| BUG-002 | Média | TransacaoService não implementa Update nem Delete de transações |
| BUG-003 | Baixa | DELETE de pessoa inexistente retorna 204 em vez de 404 |
| BUG-004 | Média | Exclusão em cascata de transações não configurada explicitamente no DbContext |
| BUG-005 | Baixa | Verificação de menor de idade no frontend depende de campo `idade` que pode ser nulo |
| BUG-006 | Média | Porta da API inconsistente entre frontend e backend |

---

## Justificativa das Escolhas

### Backend — xUnit
Padrão da comunidade .NET, excelente integração com `dotnet test`, suporte nativo a testes paralelos e fixtures.

### Backend — Moq
Biblioteca de mocking mais popular no ecossistema .NET. Permite isolar completamente as dependências nos testes unitários sem tocar no banco de dados.

### Backend — FluentAssertions
Torna os asserts muito mais legíveis e as mensagens de erro mais descritivas, melhorando a experiência de diagnóstico.

### Backend — WebApplicationFactory + InMemory
Permite testar a API HTTP completa sem banco real. Cada teste recebe um banco isolado (via Guid no nome), garantindo independência total entre testes.

### Frontend — Vitest
Solução nativa do ecossistema Vite (mesmo que o projeto usa rolldown-vite). Extremamente rápido, compatível com Jest API, ótima integração com TypeScript.

### Frontend — Playwright
Ferramenta moderna para E2E, com suporte a múltiplos browsers, screenshots automáticos em falhas, traces para debugging e excelente DX. Escolhido por ser mais robusto que Cypress para aplicações modernas.

### Page Object Model (E2E)
Padrão que separa os seletores da lógica de teste, facilitando manutenção quando a UI muda.
