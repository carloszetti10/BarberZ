"use client"; // Indica que esta pagina roda no navegador

import { useEffect, useState } from "react"; // Hooks basicos do React
import { Save } from "lucide-react"; // Icone do botao salvar
import { PageHeader } from "@/components/layout/PageHeader"; // Cabecalho da pagina
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card/Card"; // Card padrao
import { Button } from "@/components/ui/button/Button"; // Botao padrao
import { Input } from "@/components/ui/input/Input"; // Campo de texto
import { Select } from "@/components/ui/select/Select"; // Caixa de selecao
import { FormField } from "@/components/forms/FormField"; // Campo de formulario
import { FormActions } from "@/components/forms/FormActions"; // Rodape com botoes
import { Toast } from "@/components/feedback/Toast"; // Aviso rapido
import { CadastroBaseShell } from "@/modules/cadastros-base/components/CadastroBaseShell"; // Layout
import {
  buscarEmpresaDemo,
  salvarEmpresaDemo,
  somenteNumeros,
} from "@/modules/cadastros-base/services/cadastrosStorage"; // Funcoes do localStorage
import type { ConfiguracaoEmpresa } from "@/modules/cadastros-base/types/cadastrosBase"; // Tipo Empresa

export default function ConfiguracoesEmpresaPage() {
  // Estado unico com todos os campos da empresa e configuracoes da agenda.
  const [empresa, setEmpresa] = useState<ConfiguracaoEmpresa | null>(null);
  // Mensagem de erro de validacao, se houver.
  const [erroFormulario, setErroFormulario] = useState("");
  // Estados do aviso rapido (Toast).
  const [avisoVisivel, setAvisoVisivel] = useState(false);
  const [avisoTexto, setAvisoTexto] = useState("");

  // Carrega os dados salvos da empresa quando a tela abre.
  useEffect(() => {
    setEmpresa(buscarEmpresaDemo());
  }, []);

  // Funcao auxiliar simples para atualizar qualquer campo da empresa.
  function atualizarCampo<K extends keyof ConfiguracaoEmpresa>(
    campo: K,
    valor: ConfiguracaoEmpresa[K]
  ) {
    if (!empresa) return;
    setEmpresa({ ...empresa, [campo]: valor });
  }

  // Valida e salva as configuracoes da empresa no localStorage.
  function salvarConfiguracoes(evento: React.FormEvent) {
    evento.preventDefault();
    if (!empresa) return;

    // Regra 1: Nome da empresa e obrigatorio.
    if (!empresa.nome.trim()) {
      setErroFormulario("Informe o nome da empresa.");
      return;
    }

    // Regra 2: Slug aceita apenas letras minusculas, numeros e hifen.
    const slugValido = /^[a-z0-9-]+$/.test(empresa.slug.trim());
    if (!slugValido) {
      setErroFormulario(
        "O slug deve conter apenas letras minúsculas, números e hífen."
      );
      return;
    }

    // Regra 3: Antecedencia maxima deve ficar entre 1 e 365 dias.
    if (
      empresa.diasAntecedenciaAgendamento < 1 ||
      empresa.diasAntecedenciaAgendamento > 365
    ) {
      setErroFormulario("A antecedência máxima deve ser entre 1 e 365 dias.");
      return;
    }

    // Regra 4: Antecedencia minima nao pode ser negativa.
    if (empresa.minutosAntecedenciaMinima < 0) {
      setErroFormulario("A antecedência mínima não pode ser negativa.");
      return;
    }

    // Limpa os campos numericos antes de salvar.
    const empresaPronta: ConfiguracaoEmpresa = {
      ...empresa,
      nome: empresa.nome.trim(),
      slug: empresa.slug.trim(),
      documento: somenteNumeros(empresa.documento),
      telefone: somenteNumeros(empresa.telefone),
      cep: somenteNumeros(empresa.cep),
      uf: empresa.uf.trim().toUpperCase().slice(0, 2),
    };

    setErroFormulario("");
    setEmpresa(empresaPronta);
    salvarEmpresaDemo(empresaPronta);

    // Mostra aviso de sucesso.
    setAvisoTexto("Configurações da empresa salvas com sucesso.");
    setAvisoVisivel(true);
    setTimeout(() => setAvisoVisivel(false), 2500);
  }

  // Enquanto carrega o estado inicial, nao renderiza o formulario vazio.
  if (!empresa) return null;

  return (
    <CadastroBaseShell activeKey="configuracoes">
      <PageHeader
        title="Configurações da Empresa"
        subtitle="Dados cadastrais do estabelecimento e parâmetros gerais da agenda."
      />

      <form onSubmit={salvarConfiguracoes} className="space-y-6">
        {/* Card 1: Dados principais e contato da empresa */}
        <Card>
          <CardHeader>
            <CardTitle>Dados da Empresa</CardTitle>
          </CardHeader>
          <CardContent className="grid grid-cols-1 gap-4 md:grid-cols-2">
            <FormField label="Nome da empresa" required>
              <Input
                value={empresa.nome}
                onChange={(e) => atualizarCampo("nome", e.target.value)}
              />
            </FormField>

            <FormField
              label="Slug do link público"
              required
              hint="Usado na URL /b/seu-slug (apenas minúsculas, números e hífen)"
            >
              <Input
                value={empresa.slug}
                onChange={(e) => atualizarCampo("slug", e.target.value)}
              />
            </FormField>

            <FormField label="CPF ou CNPJ (opcional)">
              <Input
                value={empresa.documento}
                onChange={(e) => atualizarCampo("documento", e.target.value)}
                placeholder="Somente números"
              />
            </FormField>

            <FormField label="Telefone de contato">
              <Input
                value={empresa.telefone}
                onChange={(e) => atualizarCampo("telefone", e.target.value)}
                placeholder="63999990000"
              />
            </FormField>

            <FormField label="E-mail de contato">
              <Input
                type="email"
                value={empresa.email}
                onChange={(e) => atualizarCampo("email", e.target.value)}
              />
            </FormField>

            <FormField label="Fuso horário (IANA)" required>
              <Select
                value={empresa.fusoHorario}
                onChange={(e) => atualizarCampo("fusoHorario", e.target.value)}
              >
                <option value="America/Sao_Paulo">America/Sao_Paulo (Brasília)</option>
                <option value="America/Araguaina">America/Araguaina (Tocantins)</option>
                <option value="America/Manaus">America/Manaus (Amazonas)</option>
                <option value="America/Fortaleza">America/Fortaleza (Nordeste)</option>
                <option value="America/Cuiaba">America/Cuiaba (Mato Grosso)</option>
              </Select>
            </FormField>
          </CardContent>
        </Card>

        {/* Card 2: Endereco do estabelecimento */}
        <Card>
          <CardHeader>
            <CardTitle>Endereço</CardTitle>
          </CardHeader>
          <CardContent className="grid grid-cols-1 gap-4 md:grid-cols-3">
            <FormField label="CEP">
              <Input
                value={empresa.cep}
                onChange={(e) => atualizarCampo("cep", e.target.value)}
                placeholder="77000000"
              />
            </FormField>

            <FormField label="Logradouro" className="md:col-span-2">
              <Input
                value={empresa.logradouro}
                onChange={(e) => atualizarCampo("logradouro", e.target.value)}
              />
            </FormField>

            <FormField label="Número">
              <Input
                value={empresa.numero}
                onChange={(e) => atualizarCampo("numero", e.target.value)}
              />
            </FormField>

            <FormField label="Complemento">
              <Input
                value={empresa.complemento}
                onChange={(e) => atualizarCampo("complemento", e.target.value)}
              />
            </FormField>

            <FormField label="Bairro">
              <Input
                value={empresa.bairro}
                onChange={(e) => atualizarCampo("bairro", e.target.value)}
              />
            </FormField>

            <FormField label="Cidade" className="md:col-span-2">
              <Input
                value={empresa.cidade}
                onChange={(e) => atualizarCampo("cidade", e.target.value)}
              />
            </FormField>

            <FormField label="UF">
              <Input
                maxLength={2}
                value={empresa.uf}
                onChange={(e) => atualizarCampo("uf", e.target.value)}
                placeholder="TO"
              />
            </FormField>
          </CardContent>
        </Card>

        {/* Card 3: Parametros gerais da agenda */}
        <Card>
          <CardHeader>
            <CardTitle>Parâmetros Gerais da Agenda</CardTitle>
          </CardHeader>
          <CardContent className="grid grid-cols-1 gap-4 md:grid-cols-3">
            <FormField
              label="Intervalo entre horários"
              required
              hint="Grade de início para todos os profissionais"
            >
              <Select
                value={String(empresa.intervaloAgendamentoMinutos)}
                onChange={(e) =>
                  atualizarCampo(
                    "intervaloAgendamentoMinutos",
                    Number(e.target.value) as 15 | 20 | 30
                  )
                }
              >
                <option value="15">15 minutos</option>
                <option value="20">20 minutos</option>
                <option value="30">30 minutos (padrão)</option>
              </Select>
            </FormField>

            <FormField
              label="Antecedência máxima (dias)"
              required
              hint="Quantos dias à frente o cliente pode agendar"
            >
              <Input
                type="number"
                min={1}
                max={365}
                value={empresa.diasAntecedenciaAgendamento}
                onChange={(e) =>
                  atualizarCampo(
                    "diasAntecedenciaAgendamento",
                    Number(e.target.value)
                  )
                }
              />
            </FormField>

            <FormField
              label="Antecedência mínima (minutos)"
              required
              hint="Tempo mínimo antes do horário iniciar"
            >
              <Input
                type="number"
                min={0}
                value={empresa.minutosAntecedenciaMinima}
                onChange={(e) =>
                  atualizarCampo(
                    "minutosAntecedenciaMinima",
                    Number(e.target.value)
                  )
                }
              />
            </FormField>
          </CardContent>
        </Card>

        {erroFormulario && (
          <p className="text-sm font-medium text-danger">{erroFormulario}</p>
        )}

        <FormActions>
          <Button type="submit">
            <Save className="h-4 w-4" />
            Salvar configurações
          </Button>
        </FormActions>
      </form>

      <Toast visible={avisoVisivel} message={avisoTexto} />
    </CadastroBaseShell>
  );
}
