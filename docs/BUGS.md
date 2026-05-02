# Bugs Encontrados

Este documento descreve os bugs identificados durante a análise e execução dos testes.

---

## Nota sobre Limitação de Testabilidade

As propriedades `Pessoa` e `Categoria` da entidade `Transacao` possuem `internal set`. O `MinhasFinancas.Domain.csproj` concede `InternalsVisibleTo` apenas para `MinhasFinancas.Application` e `MinhasFinancas.Infrastructure` — **não** para projetos de teste externos. Isso impede que os setters com regras de negócio sejam exercitados diretamente em testes unitários externos sem alterar o código da aplicação (o que está fora do escopo do desafio).

**Solução adotada:** as regras dos setters são cobertas pelos **testes de integração via HTTP** (`TransacoesControllerTests`), onde o `TransacaoService` executa os setters naturalmente dentro do assembly `Application`.

---

## BUG-001 — Regras de negócio retornam HTTP 500 em vez de 400

**Arquivo afetado:** `api/MinhasFinancas.API/Controllers/TransacoesController.cs`

**Severidade:** Alta

**Descrição:**

O `TransacoesController` captura apenas `ArgumentException` no bloco `catch` do endpoint `Create`:

```csharp
catch (ArgumentException ex)
{
    return BadRequest(ex.Message);
}
```

Porém, as duas regras de negócio principais lançam `InvalidOperationException`, não `ArgumentException`:

- **Menor de idade tentando registrar receita** → lançado em `Transacao.Pessoa` setter
- **Categoria incompatível com o tipo da transação** → lançado em `Transacao.Categoria` setter

Como `InvalidOperationException` não é capturada pelo controller, ela sobe para o `ExceptionMiddleware`, que a trata como erro interno do servidor e retorna **HTTP 500**.

**Comportamento esperado:** HTTP 400 (Bad Request) com mensagem clara sobre a regra violada.

**Comportamento atual:** HTTP 500 (Internal Server Error).

**Testes que documentam o bug:**
- `TransacoesControllerTests.Create_DeveRetornar400_QuandoMenorDeIdadeRegistraReceita`
- `TransacoesControllerTests.Create_DeveRetornar400_QuandoCategoriaIncompativelComTipo`

---

## BUG-002 — TransacaoService não implementa Update nem Delete

**Arquivo afetado:** `api/MinhasFinancas.Application/Services/TransacaoService.cs`

**Severidade:** Média

**Descrição:**

O `TransacaoService` (e o `ITransacaoService`) não possui métodos de atualização (`UpdateAsync`) nem de remoção (`DeleteAsync`) de transações. O controller `TransacoesController` também não expõe endpoints `PUT` ou `DELETE` para transações.

Isso significa que, uma vez criada, uma transação não pode ser editada ou removida individualmente pela API, o que é uma funcionalidade esperada em qualquer CRUD.

**Comportamento esperado:** Endpoints `PUT /transacoes/{id}` e `DELETE /transacoes/{id}` disponíveis.

**Comportamento atual:** Apenas `GET` e `POST` estão disponíveis para transações.

---

## BUG-003 — Delete de Pessoa com ID inexistente retorna 204 em vez de 404

**Arquivo afetado:** `api/MinhasFinancas.Infrastructure/Repositories/RepositoryBase.cs`

**Severidade:** Baixa

**Descrição:**

O método `DeleteAsync(Guid id)` no `RepositoryBase` busca a entidade e, se não encontrar, **simplesmente não faz nada** (sem lançar exceção):

```csharp
public async Task DeleteAsync(Guid id)
{
    var entity = await GetByIdAsync(id);
    if (entity != null)
    {
        _dbSet.Remove(entity);
    }
    // Sem throw quando não encontrado!
}
```

O `PessoasController` tenta capturar `KeyNotFoundException` para retornar 404, mas ela nunca é lançada. Logo, `DELETE /pessoas/{id-inexistente}` retorna **204 No Content** em vez de **404 Not Found**.

**Comportamento esperado:** HTTP 404 quando a pessoa não existe.

**Comportamento atual:** HTTP 204 (como se tivesse deletado com sucesso).

**Teste que documenta o bug:**
- `PessoasControllerTests.Delete_DeveRetornar404_QuandoPessoaNaoExiste`

---

## BUG-004 — Exclusão em cascata não configurada explicitamente no DbContext

**Arquivo afetado:** `api/MinhasFinancas.Infrastructure/Data/MinhasFinancasDbContext.cs`

**Severidade:** Média

**Descrição:**

O `DbContext` configura os relacionamentos `Transacao → Pessoa` e `Transacao → Categoria` sem definir o comportamento de deleção em cascata (`OnDelete`):

```csharp
modelBuilder.Entity<Transacao>()
    .HasOne(t => t.Pessoa)
    .WithMany()
    .HasForeignKey(t => t.PessoaId);
    // Sem: .OnDelete(DeleteBehavior.Cascade)
```

O EF Core com SQLite pode assumir o comportamento padrão (Cascade em alguns cenários), mas isso não é garantido e pode falhar em outros bancos de dados (como SQL Server, onde o padrão é `Restrict`). A regra de negócio exige exclusão em cascata explícita.

**Comportamento esperado:** Ao deletar uma pessoa, todas as suas transações devem ser removidas automaticamente.

**Comportamento atual:** Comportamento depende do banco e configuração padrão do EF Core — não está garantido.

**Teste que documenta o bug:**
- `TransacoesControllerTests.DeletePessoa_DeveRemoverTransacoesAssociadas`

---

## BUG-005 — Verificação de menor de idade no frontend depende do campo `idade` da API

**Arquivo afetado:** `web/src/components/molecules/TransacaoForm.tsx`

**Severidade:** Baixa

**Descrição:**

O `TransacaoForm` verifica se a pessoa selecionada é menor de idade usando:

```typescript
const isMinor = selectedPessoa && selectedPessoa.idade < 18;
```

O campo `idade` é calculado no servidor e retornado no DTO. Se por algum motivo a serialização retornar `null`, `undefined`, ou `0` incorretamente, a verificação `undefined < 18` resulta em `false`, permitindo que um menor selecione o tipo "Receita" no frontend (embora o backend ainda bloqueie via BUG-001 — que retorna 500).

Além disso, a verificação de frontend é apenas uma camada de UX — a camada de segurança real depende do backend, que atualmente retorna 500 (BUG-001) em vez de 400.

**Comportamento esperado:** Verificação dupla confiável: frontend bloqueia a seleção e backend retorna 400 com mensagem clara.

**Comportamento atual:** Frontend pode falhar silenciosamente; backend retorna 500 em vez de 400.

---

## BUG-006 — Porta da API inconsistente entre frontend e backend

**Arquivo afetado:** `api/MinhasFinancas.API/Properties/launchSettings.json` e `web/src/lib/api.ts`

**Severidade:** Média

**Descrição:**

O `launchSettings.json` configura a API para rodar em `http://localhost:5135`, mas o frontend aponta para `http://localhost:5000` como URL base:

```csharp
// launchSettings.json
"applicationUrl": "http://localhost:5135"
```

```typescript
// web/src/lib/api.ts
const DEFAULT_API_URL = "http://localhost:5000/api/v1.0";
```

Ao rodar a aplicação sem Docker, o frontend não consegue se comunicar com a API, resultando em `ERR_CONNECTION_REFUSED` em todas as chamadas. O Docker contorna o problema via rede interna entre containers, mas o ambiente de desenvolvimento local está quebrado por padrão.

**Comportamento esperado:** Frontend e backend utilizando a mesma porta, ou variável de ambiente configurada para sobrescrever a URL padrão.

**Comportamento atual:** Qualquer operação que dependa da API falha com `ERR_CONNECTION_REFUSED` ao rodar sem Docker.