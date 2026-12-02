import { z } from "zod";

export const empresaMasterSchema = z.object({
  id: z.string().optional(),
  nome: z.string().trim().min(2, "Informe o nome da empresa."),
  cnpj: z.string().trim().min(14, "Informe um CNPJ válido."),
  cidade: z.string().trim().min(2, "Informe a cidade e UF."),
  responsavel: z.string().trim().min(2, "Informe o responsável."),
  plano: z.enum(["Plano Essencial", "Plano Pro", "Multi-unidade"]),
  status: z.enum(["Ativa", "Suspensa"]),
  corPrimaria: z
    .string()
    .regex(/^#[0-9a-fA-F]{6}$/, "Informe uma cor hexadecimal válida (ex.: #163A66)."),
});

export type EmpresaMasterFormValues = z.infer<typeof empresaMasterSchema>;

export const usuarioMasterSchema = z.object({
  nome: z.string().trim().min(2, "Informe o nome completo."),
  email: z.string().trim().email("Informe um e-mail válido."),
  senha: z.string().min(8, "A senha deve ter no mínimo 8 caracteres."),
  empresa: z.string().trim().min(1, "Selecione a empresa vinculada."),
  perfil: z.string().trim().min(1, "Selecione o perfil de acesso."),
  status: z.enum(["Ativo", "Inativo"]),
});

export type UsuarioMasterFormValues = z.infer<typeof usuarioMasterSchema>;
