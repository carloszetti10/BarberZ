import { z } from "zod";

export const empresaMasterSchema = z
  .object({
    id: z.number().optional(),
    nome: z.string().trim().min(2, "Informe o nome da empresa."),
    slug: z.string().trim().optional(),
    fusoHorario: z.string().trim().min(3, "Informe o fuso horário."),
    ativa: z.boolean(),
    corPrimaria: z
      .string()
      .regex(/^#[0-9a-fA-F]{6}$/, "Informe uma cor hexadecimal válida (ex.: #163A66)."),
    responsavelNome: z.string().trim().optional(),
    responsavelEmail: z.string().trim().optional(),
    responsavelTelefone: z.string().trim().optional(),
    senhaProvisoria: z.string().optional(),
  })
  .superRefine((data, ctx) => {
    const email = data.responsavelEmail?.trim() ?? "";
    if (!email) return;

    const emailCheck = z.string().email().safeParse(email);
    if (!emailCheck.success) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        path: ["responsavelEmail"],
        message: "Informe um e-mail válido para o responsável.",
      });
    }

    if (!data.responsavelNome || data.responsavelNome.trim().length < 2) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        path: ["responsavelNome"],
        message: "Informe o nome do responsável.",
      });
    }

    if (
      data.senhaProvisoria &&
      data.senhaProvisoria.length > 0 &&
      data.senhaProvisoria.length < 8
    ) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        path: ["senhaProvisoria"],
        message: "A senha provisória deve ter no mínimo 8 caracteres.",
      });
    }
  });

export type EmpresaMasterFormValues = z.infer<typeof empresaMasterSchema>;

export const usuarioMasterSchema = z.object({
  empresaId: z.coerce
    .number()
    .int()
    .positive("Selecione a empresa vinculada."),
  nome: z.string().trim().min(2, "Informe o nome completo."),
  email: z.string().trim().email("Informe um e-mail válido."),
  telefone: z.string().trim().optional(),
  senhaProvisoria: z
    .string()
    .min(8, "A senha provisória deve ter no mínimo 8 caracteres."),
  codigoPerfil: z.enum(["PROPRIETARIO", "COLABORADOR"]),
  ativo: z.boolean(),
});

export type UsuarioMasterFormValues = z.infer<typeof usuarioMasterSchema>;
