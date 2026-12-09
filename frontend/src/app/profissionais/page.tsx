"use client"; // Indica que esta pagina roda no navegador

import { useEffect, useState } from "react"; // Hooks basicos do React
import { Plus, Pencil, Search, UserCheck, UserX } from "lucide-react"; // Icones simples
import { PageHeader } from "@/components/layout/PageHeader"; // Cabecalho da pagina
import { Button } from "@/components/ui/button/Button"; // Botao padrao
import { Input } from "@/components/ui/input/Input"; // Campo de texto
import { Badge } from "@/components/ui/badge/Badge"; // Etiqueta de status
import { Dialog } from "@/components/ui/dialog/Dialog"; // Modal
import { Checkbox } from "@/components/ui/checkbox/Checkbox"; // Caixa de selecao
import { FormField } from "@/components/forms/FormField"; // Campo de formulario
import { FormActions } from "@/components/forms/FormActions"; // Acoes do formulario
import { DataTable, type DataTableColumn } from "@/components/tables/DataTable"; // Tabela
import { TableActions } from "@/components/tables/TableActions"; // Botoes da linha
import { Toast } from "@/components/feedback/Toast"; // Aviso rapido
import { CadastroBaseShell } from "@/modules/cadastros-base/components/CadastroBaseShell"; // Layout
import {
  listarProfissionaisDemo,
  salvarProfissionaisDemo,
  somenteNumeros,
} from "@/modules/cadastros-base/services/cadastrosStorage"; // Funcoes de armazenamento local
import type { Profissional } from "@/modules/cadastros-base/types/cadastrosBase"; // Tipo Profissional

export default function ProfissionaisPage() {
  // Lista de profissionais carregada do localStorage.
  const [profissionais, setProfissionais] = useState<Profissional[]>([]);
  // Texto digitado na busca.
  const [busca, setBusca] = useState("");
  // Controla se o modal de cadastro/edicao esta aberto.
  const [modalAberto, setModalAberto] = useState(false);
  // Profissional sendo editado (ou null se for novo).
  const [profissionalEditando, setProfissionalEditando] =
    useState<Profissional | null>(null);

  // Campos simples do formulario.
  const [nome, setNome] = useState("");
  const [telefone, setTelefone] = useState("");
  const [fotoUrl, setFotoUrl] = useState("");
  const [aceitaOnline, setAceitaOnline] = useState(true);
  const [erroFormulario, setErroFormulario] = useState("");

  // Aviso rapido (Toast).
  const [avisoVisivel, setAvisoVisivel] = useState(false);
  const [avisoTexto, setAvisoTexto] = useState("");

  // Carrega os profissionais quando a pagina abre.
  useEffect(() => {
    setProfissionais(listarProfissionaisDemo());
  }, []);

  // Mostra um aviso temporario na tela.
  function mostrarAviso(mensagem: string) {
    setAvisoTexto(mensagem);
    setAvisoVisivel(true);
    setTimeout(() => setAvisoVisivel(false), 2500);
  }

  // Limpa o formulario e abre o modal para cadastrar novo profissional.
  function abrirNovoProfissional() {
    setProfissionalEditando(null);
    setNome("");
    setTelefone("");
    setFotoUrl("");
    setAceitaOnline(true);
    setErroFormulario("");
    setModalAberto(true);
  }

  // Preenche o formulario com o profissional escolhido para edicao.
  function abrirEditarProfissional(profissional: Profissional) {
    setProfissionalEditando(profissional);
    setNome(profissional.nome);
    setTelefone(profissional.telefone);
    setFotoUrl(profissional.fotoUrl);
    setAceitaOnline(profissional.aceitaAgendamentoOnline);
    setErroFormulario("");
    setModalAberto(true);
  }

  // Valida e salva o profissional no estado e no localStorage.
  function salvarProfissional(evento: React.FormEvent) {
    // Impede o reload da pagina ao enviar o formulario.
    evento.preventDefault();

    const nomeLimpo = nome.trim();
    const telefoneLimpo = somenteNumeros(telefone);

    // Regra: nome do profissional e obrigatorio.
    if (!nomeLimpo) {
      setErroFormulario("Informe o nome do profissional.");
      return;
    }

    let novaLista: Profissional[];

    if (profissionalEditando) {
      // Atualiza o profissional existente na lista.
      novaLista = profissionais.map((item) =>
        item.id === profissionalEditando.id
          ? {
              ...item,
              nome: nomeLimpo,
              telefone: telefoneLimpo,
              fotoUrl: fotoUrl.trim(),
              aceitaAgendamentoOnline: aceitaOnline,
            }
          : item
      );
      mostrarAviso("Profissional atualizado com sucesso.");
    } else {
      // Gera o proximo ID disponivel.
      const proximoId =
        profissionais.length > 0
          ? Math.max(...profissionais.map((p) => p.id)) + 1
          : 1;

      // Cria o novo profissional ativo por padrao.
      const novoProfissional: Profissional = {
        id: proximoId,
        nome: nomeLimpo,
        telefone: telefoneLimpo,
        fotoUrl: fotoUrl.trim(),
        aceitaAgendamentoOnline: aceitaOnline,
        ativo: true,
      };

      novaLista = [novoProfissional, ...profissionais];
      mostrarAviso("Profissional cadastrado com sucesso.");
    }

    setProfissionais(novaLista);
    salvarProfissionaisDemo(novaLista);
    setModalAberto(false);
  }

  // Ativa ou inativa o profissional sem excluir o historico.
  function alternarStatusProfissional(profissional: Profissional) {
    const novaLista = profissionais.map((item) =>
      item.id === profissional.id ? { ...item, ativo: !item.ativo } : item
    );
    setProfissionais(novaLista);
    salvarProfissionaisDemo(novaLista);
    mostrarAviso(
      profissional.ativo ? "Profissional inativado." : "Profissional reativado."
    );
  }

  // Filtra a lista pelo texto digitado na busca.
  const profissionaisFiltrados = profissionais.filter((item) => {
    const termo = busca.trim().toLowerCase();
    if (!termo) return true;
    return (
      item.nome.toLowerCase().includes(termo) ||
      item.telefone.includes(somenteNumeros(termo) || termo)
    );
  });

  // Configura as colunas da tabela de profissionais.
  const colunas: DataTableColumn<Profissional>[] = [
    {
      key: "nome",
      header: "Profissional",
      render: (profissional) => (
        <span className="font-medium text-on-surface dark:text-dark-text">
          {profissional.nome}
        </span>
      ),
    },
    {
      key: "telefone",
      header: "Telefone",
      render: (profissional) => (
        <span>{profissional.telefone || "Não informado"}</span>
      ),
    },
    {
      key: "online",
      header: "Agendamento online",
      render: (profissional) => (
        <Badge
          variant={profissional.aceitaAgendamentoOnline ? "confirmed" : "pending"}
        >
          {profissional.aceitaAgendamentoOnline ? "Visível no link" : "Somente interno"}
        </Badge>
      ),
    },
    {
      key: "status",
      header: "Situação",
      render: (profissional) => (
        <Badge variant={profissional.ativo ? "confirmed" : "cancelled"}>
          {profissional.ativo ? "Ativo" : "Inativo"}
        </Badge>
      ),
    },
    {
      key: "acoes",
      header: "Ações",
      render: (profissional) => (
        <TableActions>
          <Button
            type="button"
            variant="secondary"
            size="sm"
            onClick={() => abrirEditarProfissional(profissional)}
          >
            <Pencil className="h-3.5 w-3.5" />
            Editar
          </Button>
          <Button
            type="button"
            variant="secondary"
            size="sm"
            onClick={() => alternarStatusProfissional(profissional)}
          >
            {profissional.ativo ? (
              <>
                <UserX className="h-3.5 w-3.5" />
                Inativar
              </>
            ) : (
              <>
                <UserCheck className="h-3.5 w-3.5" />
                Reativar
              </>
            )}
          </Button>
        </TableActions>
      ),
    },
  ];

  return (
    <CadastroBaseShell activeKey="colaboradores">
      <PageHeader
        title="Profissionais"
        subtitle="Cadastre quem realiza os atendimentos na empresa."
        actions={
          <Button type="button" onClick={abrirNovoProfissional}>
            <Plus className="h-4 w-4" />
            Novo profissional
          </Button>
        }
      />

      <div className="mb-4 flex max-w-md items-center gap-2">
        <div className="relative w-full">
          <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-on-surface-muted" />
          <Input
            value={busca}
            onChange={(e) => setBusca(e.target.value)}
            placeholder="Buscar profissional por nome..."
            className="pl-9"
          />
        </div>
      </div>

      <DataTable
        columns={colunas}
        data={profissionaisFiltrados}
        keyExtractor={(profissional) => profissional.id}
        emptyTitle="Nenhum profissional encontrado."
      />

      <Dialog
        open={modalAberto}
        onClose={() => setModalAberto(false)}
        title={profissionalEditando ? "Editar profissional" : "Novo profissional"}
        subtitle="Na Etapa 2 e 3 você vinculará os horários e serviços dele."
      >
        <form onSubmit={salvarProfissional} className="space-y-4">
          <FormField label="Nome exibido" required>
            <Input
              value={nome}
              onChange={(e) => setNome(e.target.value)}
              placeholder="Ex: João Pedro"
            />
          </FormField>

          <FormField label="Telefone (opcional)">
            <Input
              value={telefone}
              onChange={(e) => setTelefone(e.target.value)}
              placeholder="5563999990000"
            />
          </FormField>

          <FormField label="URL da foto (opcional)">
            <Input
              value={fotoUrl}
              onChange={(e) => setFotoUrl(e.target.value)}
              placeholder="https://..."
            />
          </FormField>

          <Checkbox
            checked={aceitaOnline}
            onChange={(e) => setAceitaOnline(e.target.checked)}
            label="Exibir este profissional na página pública de agendamento"
          />

          {erroFormulario && (
            <p className="text-sm font-medium text-danger">{erroFormulario}</p>
          )}

          <FormActions>
            <Button
              type="button"
              variant="secondary"
              onClick={() => setModalAberto(false)}
            >
              Cancelar
            </Button>
            <Button type="submit">Salvar profissional</Button>
          </FormActions>
        </form>
      </Dialog>

      <Toast visible={avisoVisivel} message={avisoTexto} />
    </CadastroBaseShell>
  );
}
