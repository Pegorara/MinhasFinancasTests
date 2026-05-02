import { Page, expect } from "@playwright/test";

/**
 * Page Object para a página de Pessoas.
 */
export class PessoasPage {
  constructor(private readonly page: Page) {}

  async goto() {
    await this.page.goto("/pessoas");
    await this.page.waitForLoadState("networkidle");
  }

  async abrirFormularioCriacao() {
    await this.page.getByRole("button", { name: "Adicionar Pessoa" }).click();
    await this.page.waitForSelector("form");
  }

  async preencherNome(nome: string) {
    await this.page.locator("#nome").fill(nome);
  }

  async preencherDataNascimento(data: string) {
    await this.page.locator("#dataNascimento").fill(data);
  }

  async submeterFormulario() {
    await this.page.getByRole("button", { name: "Salvar" }).click();
  }

  async verificarPessoaNaLista(nome: string) {
    await expect(this.page.getByRole("cell", { name: nome }).first())
      .toBeVisible({ timeout: 10000 });
  }

  async verificarMensagemErro(mensagem: string | RegExp) {
    await expect(this.page.getByText(mensagem)).toBeVisible();
  }

  async deletarPessoa(nome: string) {
    const row = this.page.getByRole("row").filter({ hasText: nome });
    await row.getByRole("button", { name: "Deletar" }).click();
    const confirmButton = this.page.getByRole("button", { name: "Confirmar" });
    if (await confirmButton.isVisible({ timeout: 2000 }).catch(() => false)) {
      await confirmButton.click();
    }
  }
}
