"use client"; // Indica que esta pagina roda no navegador

import { useEffect, useState } from "react"; // Hooks do React
import { Plus, Pencil, Search, CheckCircle2, Ban } from "lucide-react"; // Icones
import { PageHeader } from "@/components/layout/PageHeader"; // Cabecalho
import { Button } from "@/components/ui/button/Button"; // Botao
import { Input } from "@/components/ui/input/Input"; // Campo de texto
import { Badge } from "@/components/ui/badge/Badge"; // Etiqueta de status
import { Dialog } from "@/components/ui/dialog/Dialog"; // Modal
import { Checkbox } from "@/components/ui/checkbox/Checkbox"; // Checkbox
import { FormField } from "@/components/forms/FormField"; // Campo de formulario
import { FormActions } from "@/components/forms/FormActions"; // Botoes do formulario
import { DataTable, type DataTableColumn } from "@/components/tables/DataTable"; // Tabela
import { TableActions } from "@/components/tables/TableActions"; // Acoes na tabela
import { Toast } from "@/components/feedback/Toast"; // Aviso rapido
import { CadastroBaseShell } from "@/modules/cadastros-base/components/CadastroBaseShell"; // Layout
import {
  formatarMoeda,
  listarServicosDemo,
  salvarServicosDemo,
} from "@/modules/cadastros-base/services/cadastrosStorage"; // Armazenamento local
import type { Servico } from "@/modules/cadastros-base/types/cadastrosBase"; // Tipo Servico

export default function ServicosPage() {
  // Lista de servicos carregada do localStorage.
  const [servicos, setServicos] = useState<Servico[]>([]);
  // Texto digitado na busca.
  const [busca, setBusca] = useState("");
  // Controla se o modal de criar/editar esta aberto.
  const [modalAberto, setModalAberto] = useState(false);
  // Guarda o servico em edicao (ou null para novo cadastro).
  const [servicoEditando, setServicoEditando] = useState<Servico | null>(null);

  // Estados simples para os campos do formulario.
  const [nome, setNome] = useState("");
  const [descricao, setDescricao] = useState("");
  const [duracaoMinutos, setDuracaoMinutos] = useState("30");
  const [valor, setValor] = useState("45");
  const [permiteOnline, setPermiteOnline] = useState(true);
  const [erroFormulario, setErroFormulario] = useState("");

  // Estados do aviso rapido (Toast).
  const [avisoVisivel, setAvisoVisivel] = useState(false);
  const [avisoTexto, setAvisoTexto] = useState("");

  // Carrega os servicos ao abrir a tela.
  useEffect(() => {
    setServicos(listarServicosDemo());
  }, []);

  // Exibe aviso temporario na tela.
  function mostrarAviso(mensagem: string) {
    setAvisoTexto(mensagem);
    setAvisoVisivel(true);
    setTimeout(() => setAvisoVisivel(false), 2500);
  }

  // Abre o modal limpo para cadastrar um novo servico.
  function abrirNovoServico() {
    setServicoEditando(null);
    setNome("");
    setDescricao("");
    setDuracaoMinutos("30");
    setValor("45");
    setPermiteOnline(true);
    setErroFormulario("");
    setModalAberto(true);
  }

  // Abre o modal preenchido com os dados do servico escolhido.
  function abrirEditarServico(servico: Servico) {
    setServicoEditando(servico);
    setNome(servico.nome);
    setDescricao(servico.descricao);
    setDuracaoMinutos(String(servico.duracaoMinutos));
    setValor(String(servico.valor));
    setPermiteOnline(servico.permiteAgendamentoOnline);
    setErroFormulario("");
    setModalAberto(true);
  }

  // Valida as regras do servico e salva no localStorage.
  function salvarServico(evento: React.FormEvent) {
    evento.preventDefault();

    const nomeLimpo = nome.trim();
    const duracaoNumero = Number(duracaoMinutos);
    const valorNumero = Number(valor.replace(",", "."));

    // Regra 1: Nome e obrigatorio.
    if (!nomeLimpo) {
      setErroFormulario("Informe o nome do serviço.");
      return;
    }

    // Regra 2: Duracao precisa ser maior que zero e ate 480 minutos.
    if (!Number.isFinite(duracaoNumero) || duracaoNumero <= 0 || duracaoNumero > 480) {
      setErroFormulario("A duração deve ser entre 1 e 480 minutos.");
      return;
    }

    // Regra 3: Valor nao pode ser negativo.
    if (!Number.isFinite(valorNumero) || valorNumero < 0) {
      setErroFormulario("Informe um valor válido (maior ou igual a zero).");
      return;
    }

    // Regra 4: Nao repetir nome entre servicos ativos da mesma empresa.
    const nomeRepetido = servicos.some(
      (item) =>
        item.ativo &&
        item.nome.toLowerCase() === nomeLimpo.toLowerCase() &&
        item.id !== servicoEditando?.id
    );
    if (nomeRepetido) {
      setErroFormulario("Já existe um serviço ativo com este nome.");
      return;
    }

    let novaLista: Servico[];

    if (servicoEditando) {
      novaLista = servicos.map((item) =>
        item.id === servicoEditando.id
          ? {
              ...item,
              nome: nomeLimpo,
              descricao: descricao.trim(),
              duracaoMinutos: duracaoNumero,
              valor: valorNumero,
              permiteAgendamentoOnline: permiteOnline,
            }
          : item
      );
      mostrarAviso("Serviço atualizado com sucesso.");
    } else {
      const proximoId =
        servicos.length > 0 ? Math.max(...servicos.map((s) => s.id)) + 1 : 1;

      const novoServico: Servico = {
        id: proximoId,
        nome: nomeLimpo,
        descricao: descricao.trim(),
        duracaoMinutos: duracaoNumero,
        valor: valorNumero,
        permiteAgendamentoOnline: permiteOnline,
        ativo: true,
      };

      novaLista = [novoServico, ...servicos];
      mostrarAviso("Serviço cadastrado com sucesso.");
    }

    setServicos(novaLista);
    salvarServicosDemo(novaLista);
    setModalAberto(false);
  }

  // Ativa ou inativa o servico sem apagar do historico.
  function alternarStatusServico(servico: Servico) {
    const novaLista = servicos.map((item) =>
      item.id === servico.id ? { ...item, ativo: !item.ativo } : item
    );
    setServicos(novaLista);
    salvarServicosDemo(novaLista);
    mostrarAviso(servico.ativo ? "Serviço inativado." : "Serviço reativado.");
  }

  // Filtra os servicos pelo termo digitado na busca.
  const servicosFiltrados = servicos.filter((item) => {
    const termo = busca.trim().toLowerCase();
    if (!termo) return true;
    return item.nome.toLowerCase().includes(termo);
  });

  // Colunas exibidas na tabela.
  const colunas: DataTableColumn<Servico>[] = [
    {
      key: "nome",
      header: "Serviço",
      render: (servico) => (
        <div>
          <p className="font-medium text-on-surface dark:text-dark-text">
            {servico.nome}
          </p>
          {servico.descricao && (
            <p className="text-xs text-on-surface-muted dark:text-dark-muted">
              {servico.descricao}
            </p>
          )}
        </div>
      ),
    },
    {
      key: "duracao",
      header: "Duração",
      render: (servico) => <span>{servico.duracaoMinutos} min</span>,
    },
    {
      key: "valor",
      header: "Valor",
      render: (servico) => (
        <span className="font-medium">{formatarMoeda(servico.valor)}</span>
      ),
    },
    {
      key: "online",
      header: "Link público",
      render: (servico) => (
        <Badge
          variant={servico.permiteAgendamentoOnline ? "confirmed" : "pending"}
        >
          {servico.permiteAgendamentoOnline ? "Visível" : "Interno"}
        </Badge>
      ),
    },
    {
      key: "status",
      header: "Situação",
      render: (servico) => (
        <Badge variant={servico.ativo ? "confirmed" : "cancelled"}>
          {servico.ativo ? "Ativo" : "Inativo"}
        </Badge>
      ),
    },
    {
      key: "acoes",
      header: "Ações",
      render: (servico) => (
        <TableActions>
          <Button
            type="button"
            variant="secondary"
            size="sm"
            onClick={() => abrirEditarServico(servico)}
          >
            <Pencil className="h-3.5 w-3.5" />
            Editar
          </Button>
          <Button
            type="button"
            variant="secondary"
            size="sm"
            onClick={() => alternarStatusServico(servico)}
          >
            {servico.ativo ? (
              <>
                <Ban className="h-3.5 w-3.5" />
                Inativar
              </>
            ) : (
              <>
                <CheckCircle2 className="h-3.5 w-3.5" />
                Reativar
              </>
            )}
          </Button>
        </TableActions>
      ),
    },
  ];

  return (
    <CadastroBaseShell activeKey="servicos">
      <PageHeader
        title="Serviços"
        subtitle="Defina duração e preço dos serviços usados no cálculo da agenda."
        actions={
          <Button type="button" onClick={abrirNovoServico}>
            <Plus className="h-4 w-4" />
            Novo serviço
          </Button>
        }
      />

      <div className="mb-4 flex max-w-md items-center gap-2">
        <div className="relative w-full">
          <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-on-surface-muted" />
          <Input
            value={busca}
            onChange={(e) => setBusca(e.target.value)}
            placeholder="Buscar serviço por nome..."
            className="pl-9"
          />
        </div>
      </div>

      <DataTable
        columns={colunas}
        data={servicosFiltrados}
        keyExtractor={(servico) => servico.id}
        emptyTitle="Nenhum serviço encontrado."
      />

      <Dialog
        open={modalAberto}
        onClose={() => setModalAberto(false)}
        title={servicoEditando ? "Editar serviço" : "Novo serviço"}
        subtitle="Alterar preço ou duração não altera agendamentos já realizados."
      >
        <form onSubmit={salvarServico} className="space-y-4">
          <FormField label="Nome do serviço" required>
            <Input
              value={nome}
              onChange={(e) => setNome(e.target.value)}
              placeholder="Ex: Corte masculino"
            />
          </FormField>

          <FormField label="Descrição (opcional)">
            <Input
              value={descricao}
              onChange={(e) => setDescricao(e.target.value)}
              placeholder="Detalhes do atendimento..."
            />
          </FormField>

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <FormField label="Duração (minutos)" required>
              <Input
                type="number"
                min={1}
                max={480}
                value={duracaoMinutos}
                onChange={(e) => setDuracaoMinutos(e.target.value)}
              />
            </FormField>

            <FormField label="Valor (R$)" required>
              <Input
                type="number"
                step="0.01"
                min={0}
                value={valor}
                onChange={(e) => setValor(e.target.value)}
              />
            </FormField>
          </div>

          <Checkbox
            checked={permiteOnline}
            onChange={(e) => setPermiteOnline(e.target.checked)}
            label="Exibir este serviço na página pública de agendamento"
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
            <Button type="submit">Salvar serviço</Button>
          </FormActions>
        </form>
      </Dialog>

      <Toast visible={avisoVisivel} message={avisoTexto} />
    </CadastroBaseShell>
  );
}
