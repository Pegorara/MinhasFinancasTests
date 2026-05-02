import { Page, expect } from "@playwright/test";

/**
 * Page Object para a página de Transações.
 */
export class TransacoesPage {
  constructor(private readonly page: Page) {}

  async goto() {
    await this.page.goto("/transacoes");
    await this.page.waitForLoadState("networkidle");
  }

  async abrirFormularioCriacao() {
    await this.page.getByRole("button", { name: "Adicionar Transação" }).click();
    await this.page.waitForSelector("form");
  }

  async preencherDescricao(descricao: string) {
    await this.page.locator("#descricao").fill(descricao);
  }

  async preencherValor(valor: string) {
    await this.page.locator("#valor").fill(valor);
  }

  async preencherData(data: string) {
    await this.page.locator("#data").fill(data);
  }

  async selecionarTipo(tipo: "Despesa" | "Receita") {
    await this.page.locator("#tipo").selectOption(tipo);
  }

  async selecionarPessoa(nomePessoa: string) {
    await this.page.locator("#pessoa-select").fill(nomePessoa);
    await this.page.getByRole("option", { name: nomePessoa }).first().click();
  }

  async selecionarCategoria(descricaoCategoria: string) {
    await this.page.locator("#categoria-select").fill(descricaoCategoria);
    await this.page.getByRole("option", { name: descricaoCategoria }).click();
  }

  async submeterFormulario() {
    await this.page.getByRole("button", { name: "Salvar" }).click();
  }

  async verificarMensagemErro(mensagem: string | RegExp) {
    await expect(this.page.getByText(mensagem)).toBeVisible();
  }

  async verificarAvisoMenorDeIdade() {
    await expect(
      this.page.locator("p.text-yellow-600")
    ).toBeVisible();
  }

  async verificarBotaoReceitaDesabilitado() {
    await expect(
      this.page.locator("#tipo option[value='receita']")
    ).toBeDisabled();
  }

  async verificarTransacaoNaLista(descricao: string) {
    await expect(this.page.getByRole("cell", { name: descricao }).first())
      .toBeVisible();
  }
}
