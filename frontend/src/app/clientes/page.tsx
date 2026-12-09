"use client"; // Indica que esta pagina e interativa no navegador

import { useEffect, useState } from "react"; // Hooks basicos do React para estado e efeito
import { Plus, Pencil, Search, UserCheck, UserX } from "lucide-react"; // Icones simples
import { PageHeader } from "@/components/layout/PageHeader"; // Cabecalho padrao da pagina
import { Button } from "@/components/ui/button/Button"; // Botao padrao do projeto
import { Input } from "@/components/ui/input/Input"; // Campo de texto padrao
import { Badge } from "@/components/ui/badge/Badge"; // Etiqueta de status (Ativo/Inativo)
import { Dialog } from "@/components/ui/dialog/Dialog"; // Modal padrao do projeto
import { FormField } from "@/components/forms/FormField"; // Campo de formulario com label e erro
import { FormActions } from "@/components/forms/FormActions"; // Rodape de botoes do formulario
import { DataTable, type DataTableColumn } from "@/components/tables/DataTable"; // Tabela padrao
import { TableActions } from "@/components/tables/TableActions"; // Grupo de botoes de acao na tabela
import { Toast } from "@/components/feedback/Toast"; // Aviso rapido no canto da tela
import { CadastroBaseShell } from "@/modules/cadastros-base/components/CadastroBaseShell"; // Layout compartilhado
import {
  listarClientesDemo,
  salvarClientesDemo,
  somenteNumeros,
} from "@/modules/cadastros-base/services/cadastrosStorage"; // Funcoes de leitura e salvamento local
import type { Cliente } from "@/modules/cadastros-base/types/cadastrosBase"; // Tipo Cliente

export default function ClientesPage() {
  // Lista completa de clientes carregada do localStorage.
  const [clientes, setClientes] = useState<Cliente[]>([]);
  // Texto digitado na barra de busca.
  const [busca, setBusca] = useState("");
  // Controla se o modal de criar/editar cliente esta aberto.
  const [modalAberto, setModalAberto] = useState(false);
  // Guarda o cliente que esta sendo editado (ou null quando for um novo cadastro).
  const [clienteEditando, setClienteEditando] = useState<Cliente | null>(null);

  // Estados simples para cada campo do formulario.
  const [nome, setNome] = useState("");
  const [telefone, setTelefone] = useState("");
  const [email, setEmail] = useState("");
  const [dataNascimento, setDataNascimento] = useState("");
  const [observacao, setObservacao] = useState("");
  const [erroFormulario, setErroFormulario] = useState("");

  // Estados para mostrar o aviso (Toast) quando salvar ou alterar status.
  const [avisoVisivel, setAvisoVisivel] = useState(false);
  const [avisoTexto, setAvisoTexto] = useState("");

  // Carrega a lista de clientes uma unica vez quando a pagina abre no navegador.
  useEffect(() => {
    setClientes(listarClientesDemo());
  }, []);

  // Funcao auxiliar para exibir um aviso rapido na tela.
  function mostrarAviso(mensagem: string) {
    setAvisoTexto(mensagem);
    setAvisoVisivel(true);
    setTimeout(() => setAvisoVisivel(false), 2500);
  }

  // Abre o modal limpo para cadastrar um cliente novo.
  function abrirNovoCliente() {
    setClienteEditando(null);
    setNome("");
    setTelefone("");
    setEmail("");
    setDataNascimento("");
    setObservacao("");
    setErroFormulario("");
    setModalAberto(true);
  }

  // Abre o modal preenchido com os dados do cliente escolhido para edicao.
  function abrirEditarCliente(cliente: Cliente) {
    setClienteEditando(cliente);
    setNome(cliente.nome);
    setTelefone(cliente.telefone);
    setEmail(cliente.email);
    setDataNascimento(cliente.dataNascimento);
    setObservacao(cliente.observacao);
    setErroFormulario("");
    setModalAberto(true);
  }

  // Valida e salva o cliente (novo ou editado) na lista e no localStorage.
  function salvarCliente(evento: React.FormEvent) {
    // Evita que o navegador recarregue a pagina ao enviar o formulario.
    evento.preventDefault();

    // Remove espacos extras do nome e deixa apenas digitos no telefone.
    const nomeLimpo = nome.trim();
    const telefoneLimpo = somenteNumeros(telefone);

    // Regra 1: Nome e obrigatorio.
    if (!nomeLimpo) {
      setErroFormulario("Informe o nome do cliente.");
      return;
    }

    // Regra 2: Telefone e obrigatorio e precisa ter pelo menos 10 digitos.
    if (telefoneLimpo.length < 10) {
      setErroFormulario("Informe um telefone válido com DDD (mínimo 10 dígitos).");
      return;
    }

    // Regra 3: Nao pode repetir telefone de outro cliente na mesma empresa.
    const telefoneDuplicado = clientes.some(
      (item) => item.telefone === telefoneLimpo && item.id !== clienteEditando?.id
    );
    if (telefoneDuplicado) {
      setErroFormulario("Já existe um cliente cadastrado com este telefone.");
      return;
    }

    let novaLista: Cliente[];

    if (clienteEditando) {
      // Atualiza apenas o cliente que esta sendo editado.
      novaLista = clientes.map((item) =>
        item.id === clienteEditando.id
          ? {
              ...item,
              nome: nomeLimpo,
              telefone: telefoneLimpo,
              email: email.trim(),
              dataNascimento,
              observacao: observacao.trim(),
            }
          : item
      );
      mostrarAviso("Cliente atualizado com sucesso.");
    } else {
      // Calcula o proximo ID disponivel de forma simples.
      const proximoId =
        clientes.length > 0 ? Math.max(...clientes.map((c) => c.id)) + 1 : 1;

      // Cria o objeto do novo cliente sempre ativo.
      const novoCliente: Cliente = {
        id: proximoId,
        nome: nomeLimpo,
        telefone: telefoneLimpo,
        email: email.trim(),
        dataNascimento,
        observacao: observacao.trim(),
        ativo: true,
      };

      // Adiciona o novo cliente no inicio da lista.
      novaLista = [novoCliente, ...clientes];
      mostrarAviso("Cliente cadastrado com sucesso.");
    }

    // Atualiza o estado da tela e salva no localStorage.
    setClientes(novaLista);
    salvarClientesDemo(novaLista);
    setModalAberto(false);
  }

  // Alterna entre ativo e inativo sem apagar o cliente (preserva historico de agendamentos).
  function alternarStatusCliente(cliente: Cliente) {
    const novaLista = clientes.map((item) =>
      item.id === cliente.id ? { ...item, ativo: !item.ativo } : item
    );
    setClientes(novaLista);
    salvarClientesDemo(novaLista);
    mostrarAviso(cliente.ativo ? "Cliente inativado." : "Cliente reativado.");
  }

  // Filtra os clientes pelo nome ou telefone digitado na busca.
  const clientesFiltrados = clientes.filter((item) => {
    const termo = busca.trim().toLowerCase();
    if (!termo) return true;
    return (
      item.nome.toLowerCase().includes(termo) ||
      item.telefone.includes(somenteNumeros(termo) || termo)
    );
  });

  // Define as colunas que aparecem na tabela.
  const colunas: DataTableColumn<Cliente>[] = [
    {
      key: "nome",
      header: "Nome",
      render: (cliente) => (
        <div>
          <p className="font-medium text-on-surface dark:text-dark-text">
            {cliente.nome}
          </p>
          {cliente.email && (
            <p className="text-xs text-on-surface-muted dark:text-dark-muted">
              {cliente.email}
            </p>
          )}
        </div>
      ),
    },
    {
      key: "telefone",
      header: "Telefone / WhatsApp",
      render: (cliente) => <span>{cliente.telefone}</span>,
    },
    {
      key: "status",
      header: "Situação",
      render: (cliente) => (
        <Badge variant={cliente.ativo ? "confirmed" : "cancelled"}>
          {cliente.ativo ? "Ativo" : "Inativo"}
        </Badge>
      ),
    },
    {
      key: "acoes",
      header: "Ações",
      render: (cliente) => (
        <TableActions>
          <Button
            type="button"
            variant="secondary"
            size="sm"
            onClick={() => abrirEditarCliente(cliente)}
          >
            <Pencil className="h-3.5 w-3.5" />
            Editar
          </Button>
          <Button
            type="button"
            variant="secondary"
            size="sm"
            onClick={() => alternarStatusCliente(cliente)}
          >
            {cliente.ativo ? (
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
    <CadastroBaseShell activeKey="clientes">
      {/* Cabecalho da tela com titulo e botao de novo cadastro */}
      <PageHeader
        title="Clientes"
        subtitle="Cadastro de clientes da empresa para atendimentos e agendamentos."
        actions={
          <Button type="button" onClick={abrirNovoCliente}>
            <Plus className="h-4 w-4" />
            Novo cliente
          </Button>
        }
      />

      {/* Barra de busca simples por nome ou telefone */}
      <div className="mb-4 flex max-w-md items-center gap-2">
        <div className="relative w-full">
          <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-on-surface-muted" />
          <Input
            value={busca}
            onChange={(e) => setBusca(e.target.value)}
            placeholder="Buscar por nome ou telefone..."
            className="pl-9"
          />
        </div>
      </div>

      {/* Tabela com a lista de clientes filtrada */}
      <DataTable
        columns={colunas}
        data={clientesFiltrados}
        keyExtractor={(cliente) => cliente.id}
        emptyTitle="Nenhum cliente encontrado."
      />

      {/* Modal de cadastro e edicao de cliente */}
      <Dialog
        open={modalAberto}
        onClose={() => setModalAberto(false)}
        title={clienteEditando ? "Editar cliente" : "Novo cliente"}
        subtitle="Os dados ficam salvos localmente no navegador nesta etapa."
      >
        <form onSubmit={salvarCliente} className="space-y-4">
          <FormField label="Nome completo" required>
            <Input
              value={nome}
              onChange={(e) => setNome(e.target.value)}
              placeholder="Ex: Carlos Eduardo"
            />
          </FormField>

          <FormField
            label="Telefone / WhatsApp (com DDD)"
            required
            hint="Digite apenas números, ex: 5563999990000"
          >
            <Input
              value={telefone}
              onChange={(e) => setTelefone(e.target.value)}
              placeholder="5563999990000"
            />
          </FormField>

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <FormField label="E-mail (opcional)">
              <Input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="cliente@email.com"
              />
            </FormField>

            <FormField label="Data de nascimento (opcional)">
              <Input
                type="date"
                value={dataNascimento}
                onChange={(e) => setDataNascimento(e.target.value)}
              />
            </FormField>
          </div>

          <FormField label="Observações internas (opcional)">
            <Input
              value={observacao}
              onChange={(e) => setObservacao(e.target.value)}
              placeholder="Preferências de atendimento..."
            />
          </FormField>

          {/* Exibe mensagem de erro caso falte algum dado obrigatorio */}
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
            <Button type="submit">Salvar cliente</Button>
          </FormActions>
        </form>
      </Dialog>

      {/* Aviso rapido de sucesso */}
      <Toast visible={avisoVisivel} message={avisoTexto} />
    </CadastroBaseShell>
  );
}
