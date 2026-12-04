import { z } from "zod";

export const criarUsuarioSchema = z.object({
  nome: z.string().trim().min(2, "Informe o nome completo."),
  email: z.string().trim().email("Informe um e-mail válido."),
  telefone: z.string().trim().optional(),
  senhaProvisoria: z
    .string()
    .min(8, "A senha provisória deve ter no mínimo 8 caracteres.")
    .refine(
      (s) => /[a-zA-Z]/.test(s) && /\d/.test(s),
      "A senha provisória deve conter letras e números."
    ),
  perfilIds: z.array(z.number()).min(1, "Selecione ao menos um perfil."),
});

export const atualizarUsuarioSchema = z.object({
  nome: z.string().trim().min(2, "Informe o nome completo."),
  telefone: z.string().trim().optional(),
  perfilIds: z.array(z.number()).min(1, "Selecione ao menos um perfil."),
  ativo: z.boolean(),
});

export const perfilFormSchema = z.object({
  nome: z.string().trim().min(2, "Informe o nome do perfil."),
  descricao: z.string().trim().optional(),
  ativo: z.boolean(),
});

export type CriarUsuarioFormValues = z.infer<typeof criarUsuarioSchema>;
export type AtualizarUsuarioFormValues = z.infer<typeof atualizarUsuarioSchema>;
export type PerfilFormValues = z.infer<typeof perfilFormSchema>;
