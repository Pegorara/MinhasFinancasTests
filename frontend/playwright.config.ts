import { defineConfig, devices } from "@playwright/test";

/**
 * Configuração do Playwright para testes E2E.
 * A API deve estar rodando em http://localhost:5000
 * O frontend deve estar rodando em http://localhost:5173
 *
 * Para rodar: docker-compose up --build (na raiz do projeto da aplicação)
 * Depois: npx playwright test
 */
export default defineConfig({
  testDir: "./e2e",
  timeout: 30_000,
  expect: { timeout: 5_000 },
  fullyParallel: false, // sequencial para evitar conflitos no banco
  retries: 1,
  reporter: [["html", { outputFolder: "playwright-report" }], ["list"]],

  use: {
    baseURL: "http://localhost:5173",
    trace: "on-first-retry",
    screenshot: "only-on-failure",
    video: "retain-on-failure",
  },

  projects: [
    {
      name: "chromium",
      use: { ...devices["Desktop Chrome"] },
    },
  ],

  // webServer: opcional — descomente se quiser que o Playwright suba os servidores:
  // webServer: [
  //   {
  //     command: "docker-compose up",
  //     url: "http://localhost:5173",
  //     reuseExistingServer: true,
  //     timeout: 60_000,
  //   },
  // ],
});
