import { test, expect } from "@playwright/test";
import { TransacoesPage } from "./pages/TransacoesPage";

/**
 * Testes E2E para as regras de negócio de Transações.
 *
 * Regras testadas:
 * 1. Menor de idade não pode registrar receita
 * 2. Aviso visual exibido quando menor de idade é selecionado
 * 3. Despesas são permitidas para qualquer idade
 * 4. Categoria deve ser compatível com tipo (bloqueio via backend)
 */

test.describe("Transações — Regras de negócio", () => {
  let transacoesPage: TransacoesPage;

  test.beforeEach(async ({ page }) => {
    transacoesPage = new TransacoesPage(page);
  });

  test("deve exibir aviso e bloquear Receita quando menor de idade é selecionado", async ({
    page,
  }) => {
    await transacoesPage.goto();
    await transacoesPage.abrirFormularioCriacao();

    // Seleciona uma pessoa menor de idade (deve existir no seed ou ser criada antes)
    // Nota: em ambiente de CI, configure os seeds adequadamente
    await transacoesPage.selecionarPessoa("Menor");
    await transacoesPage.verificarAvisoMenorDeIdade();
    await transacoesPage.verificarBotaoReceitaDesabilitado();
  });

  test("deve permitir cadastrar despesa para menor de idade", async ({ page }) => {
    await transacoesPage.goto();
    await transacoesPage.abrirFormularioCriacao();

    await transacoesPage.preencherDescricao("Despesa Menor E2E");
    await transacoesPage.preencherValor("15");

    const hoje = new Date().toISOString().split("T")[0];
    await transacoesPage.preencherData(hoje);
    await transacoesPage.selecionarTipo("Despesa");
    await transacoesPage.selecionarPessoa("Menor");
    await transacoesPage.selecionarCategoria("Alimentação");
    await transacoesPage.submeterFormulario();

    await transacoesPage.verificarTransacaoNaLista("Despesa Menor E2E");
  });

  test("deve bloquear receita para menor de idade via validação de frontend", async ({
    page,
  }) => {
  await transacoesPage.goto();
  await transacoesPage.abrirFormularioCriacao();
  await transacoesPage.selecionarPessoa("Pedro Oliveira"); // pessoa menor do seed
  await transacoesPage.verificarAvisoMenorDeIdade();
  // Verifica que a opção receita está desabilitada no select
  await expect(page.locator("#tipo option[value='receita']")).toBeDisabled();
  });

  test("deve exibir lista de transações", async ({ page }) => {
    await transacoesPage.goto();
    await expect(page).toHaveURL(/transacoes/);
    await expect(page.getByRole("main")).toBeVisible();
  });
});

test.describe("Transações — Validação de campos", () => {
  let transacoesPage: TransacoesPage;

  test.beforeEach(async ({ page }) => {
    transacoesPage = new TransacoesPage(page);
    await transacoesPage.goto();
  });

  test("deve bloquear valor negativo ou zero", async ({ page }) => {
    await transacoesPage.abrirFormularioCriacao();
    await transacoesPage.preencherDescricao("Teste valor inválido");
    await transacoesPage.preencherValor("-10");
    await transacoesPage.submeterFormulario();

    await expect(page.getByText(/valor.*positivo|positivo.*valor/i)).toBeVisible();
  });

  test("deve bloquear descrição vazia", async ({ page }) => {
    await transacoesPage.abrirFormularioCriacao();
    await transacoesPage.preencherValor("100");
    await transacoesPage.submeterFormulario();

    await expect(page.getByText(/descrição.*obrigatória|obrigatória/i)).toBeVisible();
  });
});
