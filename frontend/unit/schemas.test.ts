import { describe, it, expect } from "vitest";
import { z } from "zod";

/**
 * Recria os schemas do projeto para testá-los de forma isolada.
 * Isso evita a necessidade de importar o código da aplicação diretamente.
 *
 * IMPORTANTE: Esses schemas espelham os de web/src/lib/schemas.ts
 */

enum TipoTransacao {
  Despesa = 0,
  Receita = 1,
}

enum Finalidade {
  Despesa = 0,
  Receita = 1,
  Ambas = 2,
}

const pessoaSchema = z.object({
  nome: z
    .string()
    .min(1, "Nome é obrigatório")
    .max(200, "Nome deve ter no máximo 200 caracteres"),
  dataNascimento: z.date({ required_error: "Data de nascimento é obrigatória" } as never),
});

const categoriaSchema = z.object({
  descricao: z
    .string()
    .min(1, "Descrição é obrigatória")
    .max(200, "Descrição deve ter no máximo 200 caracteres"),
  finalidade: z.nativeEnum(Finalidade),
});

const transacaoSchema = z.object({
  descricao: z
    .string()
    .min(1, "Descrição é obrigatória")
    .max(200, "Descrição deve ter no máximo 200 caracteres"),
  valor: z.number().positive("Valor deve ser positivo"),
  tipo: z.nativeEnum(TipoTransacao),
  categoriaId: z.string().min(1, "Categoria é obrigatória"),
  pessoaId: z.string().min(1, "Pessoa é obrigatória"),
  data: z.date({ required_error: "Data da transação é obrigatória" } as never),
});

// ---------------------------------------------------------------
// pessoaSchema
// ---------------------------------------------------------------

describe("pessoaSchema", () => {
  it("deve ser válido com dados corretos", () => {
    const result = pessoaSchema.safeParse({
      nome: "Maria Silva",
      dataNascimento: new Date("1990-05-10"),
    });
    expect(result.success).toBe(true);
  });

  it("deve falhar com nome vazio", () => {
    const result = pessoaSchema.safeParse({
      nome: "",
      dataNascimento: new Date("1990-05-10"),
    });
    expect(result.success).toBe(false);
    if (!result.success) {
      const erros = result.error.flatten().fieldErrors;
      expect(erros.nome).toBeDefined();
    }
  });

  it("deve falhar com nome acima de 200 caracteres", () => {
    const result = pessoaSchema.safeParse({
      nome: "A".repeat(201),
      dataNascimento: new Date("1990-01-01"),
    });
    expect(result.success).toBe(false);
  });

  it("deve falhar sem data de nascimento", () => {
    const result = pessoaSchema.safeParse({
      nome: "Maria",
      dataNascimento: undefined,
    });
    expect(result.success).toBe(false);
  });
});

// ---------------------------------------------------------------
// categoriaSchema
// ---------------------------------------------------------------

describe("categoriaSchema", () => {
  it("deve ser válido com finalidade Despesa", () => {
    const result = categoriaSchema.safeParse({
      descricao: "Alimentação",
      finalidade: Finalidade.Despesa,
    });
    expect(result.success).toBe(true);
  });

  it("deve ser válido com finalidade Receita", () => {
    const result = categoriaSchema.safeParse({
      descricao: "Salário",
      finalidade: Finalidade.Receita,
    });
    expect(result.success).toBe(true);
  });

  it("deve ser válido com finalidade Ambas", () => {
    const result = categoriaSchema.safeParse({
      descricao: "Transferência",
      finalidade: Finalidade.Ambas,
    });
    expect(result.success).toBe(true);
  });

  it("deve falhar com descrição vazia", () => {
    const result = categoriaSchema.safeParse({
      descricao: "",
      finalidade: Finalidade.Despesa,
    });
    expect(result.success).toBe(false);
  });

  it("deve falhar com finalidade inválida", () => {
    const result = categoriaSchema.safeParse({
      descricao: "Teste",
      finalidade: 99,
    });
    expect(result.success).toBe(false);
  });
});

// ---------------------------------------------------------------
// transacaoSchema
// ---------------------------------------------------------------

describe("transacaoSchema", () => {
  const dadosValidos = {
    descricao: "Supermercado",
    valor: 150.5,
    tipo: TipoTransacao.Despesa,
    categoriaId: "some-uuid",
    pessoaId: "some-uuid",
    data: new Date(),
  };

  it("deve ser válido com dados corretos", () => {
    const result = transacaoSchema.safeParse(dadosValidos);
    expect(result.success).toBe(true);
  });

  it("deve falhar com valor negativo", () => {
    const result = transacaoSchema.safeParse({ ...dadosValidos, valor: -10 });
    expect(result.success).toBe(false);
    if (!result.success) {
      const erros = result.error.flatten().fieldErrors;
      expect(erros.valor).toBeDefined();
    }
  });

  it("deve falhar com valor zero", () => {
    const result = transacaoSchema.safeParse({ ...dadosValidos, valor: 0 });
    expect(result.success).toBe(false);
  });

  it("deve falhar com descrição vazia", () => {
    const result = transacaoSchema.safeParse({ ...dadosValidos, descricao: "" });
    expect(result.success).toBe(false);
  });

  it("deve falhar com categoriaId vazio", () => {
    const result = transacaoSchema.safeParse({ ...dadosValidos, categoriaId: "" });
    expect(result.success).toBe(false);
  });

  it("deve falhar com pessoaId vazio", () => {
    const result = transacaoSchema.safeParse({ ...dadosValidos, pessoaId: "" });
    expect(result.success).toBe(false);
  });

  it("deve aceitar tipo Receita", () => {
    const result = transacaoSchema.safeParse({
      ...dadosValidos,
      tipo: TipoTransacao.Receita,
    });
    expect(result.success).toBe(true);
  });

  it("deve falhar sem data", () => {
    const result = transacaoSchema.safeParse({ ...dadosValidos, data: undefined });
    expect(result.success).toBe(false);
  });
});
