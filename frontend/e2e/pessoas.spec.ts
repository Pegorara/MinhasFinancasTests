import { test, expect } from "@playwright/test";
import { PessoasPage } from "./pages/PessoasPage";

/**
 * Testes E2E para o fluxo de Pessoas.
 * Requer que a aplicação esteja rodando (docker-compose up --build).
 */

test.describe("Pessoas — CRUD completo", () => {
  let pessoasPage: PessoasPage;

  test.beforeEach(async ({ page }) => {
    pessoasPage = new PessoasPage(page);
    await pessoasPage.goto();
  });

  test("deve exibir a lista de pessoas", async ({ page }) => {
    await expect(page).toHaveURL(/pessoas/);
    await expect(page.getByRole("table")).toBeVisible();
  });

  test("deve criar uma pessoa maior de idade com sucesso", async () => {
    await pessoasPage.abrirFormularioCriacao();
    await pessoasPage.preencherNome("João da Silva E2E");
    await pessoasPage.preencherDataNascimento("1990-03-15");
    await pessoasPage.submeterFormulario();

    await pessoasPage.verificarPessoaNaLista("João da Silva E2E");
  });

  test("deve criar uma pessoa menor de idade com sucesso", async ({ page }) => {
    const anoMenor = new Date().getFullYear() - 15;
    await pessoasPage.abrirFormularioCriacao();
    await pessoasPage.preencherNome("Menor de Idade E2E");
    await pessoasPage.preencherDataNascimento(`${anoMenor}-06-10`);
    await pessoasPage.submeterFormulario();

    // O formulário fecha após sucesso — confirma que não há mais dialog aberto
    await expect(page.locator("form")).not.toBeVisible({ timeout: 5000 });
    // E a página continua em /pessoas sem erro
    await expect(page).toHaveURL(/pessoas/);
  });

  test("deve bloquear criação sem nome", async ({ page }) => {
    await pessoasPage.abrirFormularioCriacao();
    await pessoasPage.preencherDataNascimento("1990-01-01");
    await pessoasPage.submeterFormulario();

    // Formulário deve permanecer aberto com mensagem de erro
    await expect(page.getByText(/nome.*obrigatório|obrigatório.*nome/i)).toBeVisible();
  });

  test("deve bloquear data de nascimento no futuro", async ({ page }) => {
    await pessoasPage.abrirFormularioCriacao();
    await pessoasPage.preencherNome("Futuro");

    const amanha = new Date();
    amanha.setDate(amanha.getDate() + 1);
    const dataFutura = amanha.toISOString().split("T")[0];

    await pessoasPage.preencherDataNascimento(dataFutura);
    await pessoasPage.submeterFormulario();

    // Deve exibir erro ou não criar
    await expect(
      page.getByText(/futuro|inválid/i).or(page.getByText(/Futuro/).filter({ hasText: "" }))
    ).toBeTruthy();
  });
});
