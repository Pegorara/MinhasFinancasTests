import { describe, it, expect } from "vitest";

/**
 * Testes unitários para lógica de frontend relacionada a regras de negócio.
 * Testa a lógica de verificação de menor de idade isolada do componente.
 *
 * BUG FRONTEND ENCONTRADO:
 * - BUG-005: No TransacaoForm, a verificação de menor de idade usa `selectedPessoa.idade < 18`.
 *   Porém, o campo `idade` vem do servidor como dado calculado. Se a API retornar `idade`
 *   incorreto (ex: null ou undefined por serialização), o check `idade < 18` seria `NaN < 18`
 *   que retorna false, permitindo que um menor cadastre receita no frontend
 *   (embora o backend ainda bloqueie).
 */

// ---------------------------------------------------------------
// Lógica de menor de idade (espelho do TransacaoForm)
// ---------------------------------------------------------------

function isMinor(pessoa: { idade: number } | null): boolean {
  if (!pessoa) return false;
  return pessoa.idade < 18;
}

function canRegisterReceita(pessoa: { idade: number } | null): boolean {
  return !isMinor(pessoa);
}

describe("Regra: menor de idade não pode registrar receita (lógica de frontend)", () => {
  it("pessoa com 17 anos é menor de idade", () => {
    expect(isMinor({ idade: 17 })).toBe(true);
  });

  it("pessoa com 18 anos não é menor de idade", () => {
    expect(isMinor({ idade: 18 })).toBe(false);
  });

  it("pessoa com 0 anos é menor de idade", () => {
    expect(isMinor({ idade: 0 })).toBe(true);
  });

  it("pessoa com 30 anos não é menor de idade", () => {
    expect(isMinor({ idade: 30 })).toBe(false);
  });

  it("null não é menor de idade (sem pessoa selecionada)", () => {
    expect(isMinor(null)).toBe(false);
  });

  it("menor não pode registrar receita", () => {
    expect(canRegisterReceita({ idade: 16 })).toBe(false);
  });

  it("maior pode registrar receita", () => {
    expect(canRegisterReceita({ idade: 25 })).toBe(true);
  });

  it("exatamente 18 anos pode registrar receita", () => {
    expect(canRegisterReceita({ idade: 18 })).toBe(true);
  });
});

// ---------------------------------------------------------------
// Formatação de valores monetários (utilitário do sistema)
// ---------------------------------------------------------------

function formatCurrency(value: number): string {
  return new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL",
  }).format(value);
}

describe("Formatação de valores monetários", () => {
  it("deve formatar valor em reais corretamente", () => {
    const result = formatCurrency(1500);
    expect(result).toContain("1.500");
  });

  it("deve formatar valor com decimais", () => {
    const result = formatCurrency(99.9);
    expect(result).toContain("99");
  });

  it("deve formatar zero", () => {
    const result = formatCurrency(0);
    expect(result).toContain("0");
  });
});

// ---------------------------------------------------------------
// Cálculo de totais (lógica de dashboard)
// ---------------------------------------------------------------

type Transacao = { tipo: "Despesa" | "Receita"; valor: number };

function calcularSaldo(transacoes: Transacao[]): number {
  return transacoes.reduce((acc, t) => {
    return t.tipo === "Receita" ? acc + t.valor : acc - t.valor;
  }, 0);
}

describe("Cálculo de saldo", () => {
  it("deve retornar zero para lista vazia", () => {
    expect(calcularSaldo([])).toBe(0);
  });

  it("deve somar receitas e subtrair despesas", () => {
    const transacoes: Transacao[] = [
      { tipo: "Receita", valor: 1000 },
      { tipo: "Despesa", valor: 300 },
      { tipo: "Despesa", valor: 200 },
    ];
    expect(calcularSaldo(transacoes)).toBe(500);
  });

  it("pode resultar em saldo negativo", () => {
    const transacoes: Transacao[] = [
      { tipo: "Despesa", valor: 1000 },
      { tipo: "Receita", valor: 200 },
    ];
    expect(calcularSaldo(transacoes)).toBe(-800);
  });
});
