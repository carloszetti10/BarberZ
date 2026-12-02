"use client";

import { useMemo, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  Store,
  BadgeCheck,
  CreditCard,
  Search,
  Pencil,
  Trash2,
  UserPlus,
  Users,
  ShieldCheck,
  LogIn,
} from "lucide-react";
import { AppShell } from "@/components/layout/AppShell";
import { PageHeader } from "@/components/layout/PageHeader";
import { masterNavigationGroups } from "@/components/layout/Navigation";
import { Button } from "@/components/ui/button/Button";
import { Input } from "@/components/ui/input/Input";
import { Select } from "@/components/ui/select/Select";
import { Badge } from "@/components/ui/badge/Badge";
import { Dialog } from "@/components/ui/dialog/Dialog";
import { FormField } from "@/components/forms/FormField";
import { FormActions } from "@/components/forms/FormActions";
import { DataTable, type DataTableColumn } from "@/components/tables/DataTable";
import { TableActions } from "@/components/tables/TableActions";
import { ConfirmDialog } from "@/components/feedback/ConfirmDialog";
import { Loading } from "@/components/feedback/Loading";
import { ErrorState } from "@/components/feedback/ErrorState";
import { Toast } from "@/components/feedback/Toast";
import { defaultPrimaryColor } from "@/lib/theme";
import {
  useAdminPanel,
  empresaMasterSchema,
  usuarioMasterSchema,
  type EmpresaMaster,
  type EmpresaMasterFormValues,
  type UsuarioMasterFormValues,
  type UsuarioMasterItem,
} from "@/modules/admin";
import type { UsuarioSessao } from "@/types/common";

const usuarioMasterSessao: UsuarioSessao = {
  nomeUsuario: "Usuário Master",
  email: "master@barbererp.com.br",
  nomeEmpresa: "Administração Geral",
  papel: "AdmSistema",
};

export default function AdminPage() {
  const {
    painelQuery,
    salvarEmpresaMutation,
    excluirEmpresaMutation,
    criarUsuarioMutation,
  } = useAdminPanel();

  const [activeKey, setActiveKey] = useState("empresas");
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<"all" | "Ativa" | "Suspensa">("all");

  const [companyModalOpen, setCompanyModalOpen] = useState(false);
  const [editingCompany, setEditingCompany] = useState<EmpresaMaster | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<EmpresaMaster | null>(null);
  const [userModalOpen, setUserModalOpen] = useState(false);

  const [toastVisible, setToastVisible] = useState(false);
  const [toastMessage, setToastMessage] = useState("");
  const timerRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  const companyForm = useForm<EmpresaMasterFormValues>({
    resolver: zodResolver(empresaMasterSchema),
    defaultValues: {
      nome: "",
      cnpj: "",
      cidade: "",
      responsavel: "",
      plano: "Plano Essencial",
      status: "Ativa",
      corPrimaria: defaultPrimaryColor,
    },
  });

  const userForm = useForm<UsuarioMasterFormValues>({
    resolver: zodResolver(usuarioMasterSchema),
    defaultValues: {
      nome: "",
      email: "",
      senha: "",
      empresa: "",
      perfil: "Administrador da empresa",
      status: "Ativo",
    },
  });

  function showToast(msg: string) {
    setToastMessage(msg);
    setToastVisible(true);
    if (timerRef.current) clearTimeout(timerRef.current);
    timerRef.current = setTimeout(() => setToastVisible(false), 2400);
  }

  function openNewCompanyModal() {
    setEditingCompany(null);
    companyForm.reset({
      id: undefined,
      nome: "",
      cnpj: "",
      cidade: "",
      responsavel: "",
      plano: "Plano Essencial",
      status: "Ativa",
      corPrimaria: defaultPrimaryColor,
    });
    setCompanyModalOpen(true);
  }

  function openEditCompanyModal(empresa: EmpresaMaster) {
    setEditingCompany(empresa);
    companyForm.reset({
      id: empresa.id,
      nome: empresa.nome,
      cnpj: empresa.cnpj,
      cidade: empresa.cidade,
      responsavel: empresa.responsavel,
      plano: empresa.plano,
      status: empresa.status,
      corPrimaria: empresa.corPrimaria || defaultPrimaryColor,
    });
    setCompanyModalOpen(true);
  }

  function openNewUserModal() {
    const primeiraEmpresa = painelQuery.data?.empresas[0]?.nome ?? "";
    userForm.reset({
      nome: "",
      email: "",
      senha: "",
      empresa: primeiraEmpresa,
      perfil: "Administrador da empresa",
      status: "Ativo",
    });
    setUserModalOpen(true);
  }

  async function onSubmitCompany(values: EmpresaMasterFormValues) {
    await salvarEmpresaMutation.mutateAsync(values);
    setCompanyModalOpen(false);
    showToast(
      values.id
        ? `Empresa "${values.nome}" alterada com sucesso!`
        : `Empresa "${values.nome}" cadastrada!`
    );
  }

  async function onConfirmDelete() {
    if (!deleteTarget) return;
    const nome = deleteTarget.nome;
    await excluirEmpresaMutation.mutateAsync(deleteTarget.id);
    setDeleteTarget(null);
    showToast(`Empresa "${nome}" excluída.`);
  }

  async function onSubmitUser(values: UsuarioMasterFormValues) {
    await criarUsuarioMutation.mutateAsync(values);
    setUserModalOpen(false);
    showToast(`Usuário "${values.nome}" cadastrado em ${values.empresa}!`);
  }

  const filteredCompanies = useMemo(() => {
    const list = painelQuery.data?.empresas ?? [];
    const q = search.trim().toLowerCase();
    return list.filter((item) => {
      const matchText =
        !q ||
        item.nome.toLowerCase().includes(q) ||
        item.cnpj.toLowerCase().includes(q) ||
        item.cidade.toLowerCase().includes(q);
      const matchStatus = statusFilter === "all" || item.status === statusFilter;
      return matchText && matchStatus;
    });
  }, [painelQuery.data?.empresas, search, statusFilter]);

  const companyColumns: DataTableColumn<EmpresaMaster>[] = [
    {
      key: "empresa",
      header: "Empresa",
      render: (item) => (
        <div className="flex items-center gap-2.5">
          <span
            className="h-3 w-3 shrink-0 rounded-full border border-outline-variant dark:border-dark-border"
            style={{ backgroundColor: item.corPrimaria }}
            title={`Cor primária: ${item.corPrimaria}`}
          />
          <div className="flex flex-col">
            <span className="text-[13px] font-semibold text-on-surface dark:text-dark-text whitespace-nowrap">
              {item.nome}
            </span>
            <span className="text-xs text-on-surface-variant dark:text-dark-muted">
              {item.responsavel}
            </span>
          </div>
        </div>
      ),
    },
    {
      key: "cnpj",
      header: "CNPJ",
      render: (item) => (
        <span className="font-mono text-xs text-on-surface dark:text-dark-text tabular-nums whitespace-nowrap">
          {item.cnpj}
        </span>
      ),
    },
    {
      key: "cidade",
      header: "Cidade",
      render: (item) => (
        <span className="text-sm text-on-surface-variant dark:text-dark-muted whitespace-nowrap">
          {item.cidade}
        </span>
      ),
    },
    {
      key: "plano",
      header: "Plano",
      render: (item) => (
        <span className="text-sm text-on-surface dark:text-dark-text whitespace-nowrap">
          {item.plano}
        </span>
      ),
    },
    {
      key: "status",
      header: "Status",
      render: (item) => (
        <Badge variant={item.status === "Ativa" ? "confirmed" : "cancelled"}>
          {item.status}
        </Badge>
      ),
    },
    {
      key: "acoes",
      header: "Ações",
      className: "text-right",
      render: (item) => (
        <TableActions>
          <Button
            variant="outline"
            size="sm"
            onClick={() => openEditCompanyModal(item)}
            className="h-8 px-2.5 text-xs"
          >
            <Pencil className="h-3.5 w-3.5" aria-hidden="true" />
            <span>Alterar</span>
          </Button>
          <Button
            variant="ghost"
            size="sm"
            onClick={() => setDeleteTarget(item)}
            className="h-8 px-2.5 text-xs bg-secondary-container text-on-secondary-container hover:opacity-90"
          >
            <Trash2 className="h-3.5 w-3.5" aria-hidden="true" />
            <span>Excluir</span>
          </Button>
        </TableActions>
      ),
    },
  ];

  const userColumns: DataTableColumn<UsuarioMasterItem>[] = [
    {
      key: "usuario",
      header: "Usuário",
      render: (item) => (
        <div className="flex flex-col">
          <span className="text-[13px] font-semibold text-on-surface dark:text-dark-text whitespace-nowrap">
            {item.nome}
          </span>
          <span className="text-xs text-on-surface-variant dark:text-dark-muted">
            {item.email}
          </span>
        </div>
      ),
    },
    {
      key: "empresa",
      header: "Empresa",
      render: (item) => (
        <span className="text-sm text-on-surface dark:text-dark-text whitespace-nowrap">
          {item.empresa}
        </span>
      ),
    },
    {
      key: "perfil",
      header: "Perfil",
      render: (item) => (
        <span className="text-sm text-on-surface-variant dark:text-dark-muted">
          {item.perfil}
        </span>
      ),
    },
    {
      key: "status",
      header: "Status",
      render: (item) => (
        <Badge variant={item.status === "Ativo" ? "confirmed" : "cancelled"}>
          {item.status}
        </Badge>
      ),
    },
  ];

  function handleSelectNav(key: string, label: string) {
    if (key === "empresas" || key === "usuarios") {
      setActiveKey(key);
      return;
    }
    showToast(`Seção "${label}" será conectada na próxima etapa.`);
  }

  if (painelQuery.isLoading) {
    return (
      <div className="min-h-dvh flex items-center justify-center bg-background dark:bg-dark-bg">
        <Loading label="Carregando painel gerencial..." />
      </div>
    );
  }

  if (painelQuery.isError || !painelQuery.data) {
    return (
      <div className="min-h-dvh flex items-center justify-center bg-background dark:bg-dark-bg p-4">
        <ErrorState
          message="Não foi possível carregar o painel gerencial."
          onRetry={() => painelQuery.refetch()}
        />
      </div>
    );
  }

  const { empresas, usuarios, receitaMensal, acessosHoje } = painelQuery.data;
  const activeCount = empresas.filter((e) => e.status === "Ativa").length;
  const isUsersView = activeKey === "usuarios";
  const corPrimariaAtual = companyForm.watch("corPrimaria");

  return (
    <>
      <AppShell
        usuario={usuarioMasterSessao}
        activeKey={activeKey}
        badge="Master"
        showHelp={false}
        isMaster
        navGroups={masterNavigationGroups}
        onSelectItem={handleSelectNav}
      >
        {!isUsersView ? (
          <div className="flex flex-col gap-6">
            <PageHeader
              title="Gerenciamento de empresas"
              subtitle="Cadastre, altere ou exclua barbearias conectadas ao sistema"
              actions={
                <Button onClick={openNewCompanyModal}>
                  <Store className="h-[18px] w-[18px]" aria-hidden="true" />
                  <span>Cadastrar empresa</span>
                </Button>
              }
            />

            <section
              aria-label="Resumo gerencial"
              className="grid grid-cols-1 md:grid-cols-3 gap-4 items-stretch"
            >
              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Empresas cadastradas
                  </span>
                  <Store className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {empresas.length}
                  </span>
                  <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                    Base ativa
                  </span>
                </div>
              </article>

              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Empresas ativas
                  </span>
                  <BadgeCheck className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {activeCount}
                  </span>
                  <Badge variant="confirmed">Em operação</Badge>
                </div>
              </article>

              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Receita mensal (MRR)
                  </span>
                  <CreditCard className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums whitespace-nowrap">
                    {receitaMensal}
                  </span>
                  <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                    Assinaturas
                  </span>
                </div>
              </article>
            </section>

            <section
              aria-label="Filtros de empresas"
              className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4"
            >
              <div className="relative flex-1 max-w-md">
                <Search
                  className="pointer-events-none absolute left-3 top-1/2 h-[18px] w-[18px] -translate-y-1/2 text-on-surface-variant dark:text-dark-muted"
                  aria-hidden="true"
                />
                <Input
                  type="search"
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                  placeholder="Buscar por nome, CNPJ ou cidade..."
                  className="pl-9"
                />
              </div>
              <div className="flex items-center gap-2">
                <label
                  htmlFor="status-filter"
                  className="shrink-0 text-xs font-semibold text-on-surface-variant dark:text-dark-muted"
                >
                  Status:
                </label>
                <Select
                  id="status-filter"
                  value={statusFilter}
                  onChange={(e) =>
                    setStatusFilter(e.target.value as "all" | "Ativa" | "Suspensa")
                  }
                  className="w-auto min-w-[130px]"
                >
                  <option value="all">Todas</option>
                  <option value="Ativa">Ativas</option>
                  <option value="Suspensa">Suspensas</option>
                </Select>
              </div>
            </section>

            <DataTable
              columns={companyColumns}
              data={filteredCompanies}
              keyExtractor={(item) => item.id}
              emptyTitle="Nenhuma empresa encontrada com os filtros informados."
            />
          </div>
        ) : (
          <div className="flex flex-col gap-6">
            <PageHeader
              title="Gerenciamento de usuários"
              subtitle="Cadastre e gerencie os usuários vinculados às barbearias"
              actions={
                <Button onClick={openNewUserModal}>
                  <UserPlus className="h-[18px] w-[18px]" aria-hidden="true" />
                  <span>Cadastrar usuário</span>
                </Button>
              }
            />

            <section
              aria-label="Resumo de usuários"
              className="grid grid-cols-1 md:grid-cols-3 gap-4 items-stretch"
            >
              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Usuários cadastrados
                  </span>
                  <Users className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {usuarios.length}
                  </span>
                  <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                    Contas ativas
                  </span>
                </div>
              </article>

              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Administradores
                  </span>
                  <ShieldCheck className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {
                      usuarios.filter(
                        (u) => u.perfil === "Administrador da empresa"
                      ).length
                    }
                  </span>
                  <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                    Por empresa
                  </span>
                </div>
              </article>

              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Acessos hoje
                  </span>
                  <LogIn className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {acessosHoje}
                  </span>
                  <Badge variant="confirmed">Normal</Badge>
                </div>
              </article>
            </section>

            <DataTable
              columns={userColumns}
              data={usuarios}
              keyExtractor={(item) => item.id}
              emptyTitle="Nenhum usuário cadastrado."
            />
          </div>
        )}
      </AppShell>

      {/* Modal: Cadastrar / Alterar Empresa */}
      <Dialog
        open={companyModalOpen}
        onClose={() => setCompanyModalOpen(false)}
        title={editingCompany ? "Alterar empresa" : "Cadastrar empresa"}
        className="max-w-lg"
      >
        <form
          onSubmit={companyForm.handleSubmit(onSubmitCompany)}
          className="flex flex-col gap-4"
          noValidate
        >
          <FormField
            id="field-name"
            label="Nome da empresa"
            required
            error={companyForm.formState.errors.nome?.message}
          >
            <Input
              id="field-name"
              placeholder="Ex.: Barbearia Central"
              {...companyForm.register("nome")}
            />
          </FormField>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="field-cnpj"
              label="CNPJ"
              required
              error={companyForm.formState.errors.cnpj?.message}
            >
              <Input
                id="field-cnpj"
                placeholder="00.000.000/0001-00"
                className="tabular-nums"
                {...companyForm.register("cnpj")}
              />
            </FormField>

            <FormField
              id="field-city"
              label="Cidade / UF"
              required
              error={companyForm.formState.errors.cidade?.message}
            >
              <Input
                id="field-city"
                placeholder="São Paulo, SP"
                {...companyForm.register("cidade")}
              />
            </FormField>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="field-owner"
              label="Responsável"
              required
              error={companyForm.formState.errors.responsavel?.message}
            >
              <Input
                id="field-owner"
                placeholder="Nome do responsável"
                {...companyForm.register("responsavel")}
              />
            </FormField>

            <FormField
              id="field-plan"
              label="Plano"
              error={companyForm.formState.errors.plano?.message}
            >
              <Select id="field-plan" {...companyForm.register("plano")}>
                <option value="Plano Essencial">Plano Essencial</option>
                <option value="Plano Pro">Plano Pro</option>
                <option value="Multi-unidade">Multi-unidade</option>
              </Select>
            </FormField>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="field-status"
              label="Status"
              error={companyForm.formState.errors.status?.message}
            >
              <Select id="field-status" {...companyForm.register("status")}>
                <option value="Ativa">Ativa</option>
                <option value="Suspensa">Suspensa</option>
              </Select>
            </FormField>

            <FormField
              id="field-cor-primaria"
              label="Cor primária"
              error={companyForm.formState.errors.corPrimaria?.message}
            >
              <div className="flex items-center gap-2">
                <input
                  type="color"
                  aria-label="Selecionar cor primária"
                  value={
                    /^#[0-9a-fA-F]{6}$/.test(corPrimariaAtual)
                      ? corPrimariaAtual
                      : defaultPrimaryColor
                  }
                  onChange={(e) =>
                    companyForm.setValue("corPrimaria", e.target.value.toUpperCase(), {
                      shouldValidate: true,
                    })
                  }
                  className="h-11 w-12 shrink-0 cursor-pointer rounded-lg border border-outline-variant dark:border-dark-border bg-surface p-1"
                />
                <Input
                  id="field-cor-primaria"
                  placeholder="#163A66"
                  className="font-mono uppercase"
                  {...companyForm.register("corPrimaria")}
                />
              </div>
            </FormField>
          </div>

          <FormActions className="border-t border-outline-variant dark:border-dark-border pt-4">
            <Button
              variant="outline"
              onClick={() => setCompanyModalOpen(false)}
            >
              Cancelar
            </Button>
            <Button type="submit">Salvar empresa</Button>
          </FormActions>
        </form>
      </Dialog>

      {/* Modal: Cadastrar Usuário */}
      <Dialog
        open={userModalOpen}
        onClose={() => setUserModalOpen(false)}
        title="Cadastrar usuário"
        className="max-w-lg"
      >
        <form
          onSubmit={userForm.handleSubmit(onSubmitUser)}
          className="flex flex-col gap-4"
          noValidate
        >
          <FormField
            id="user-name"
            label="Nome completo"
            required
            error={userForm.formState.errors.nome?.message}
          >
            <Input
              id="user-name"
              placeholder="Ex.: Lucas Almeida"
              {...userForm.register("nome")}
            />
          </FormField>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="user-email"
              label="E-mail de acesso"
              required
              error={userForm.formState.errors.email?.message}
            >
              <Input
                id="user-email"
                type="email"
                placeholder="usuario@barbearia.com.br"
                {...userForm.register("email")}
              />
            </FormField>

            <FormField
              id="user-password"
              label="Senha inicial"
              required
              error={userForm.formState.errors.senha?.message}
            >
              <Input
                id="user-password"
                type="password"
                placeholder="Mínimo 8 caracteres"
                {...userForm.register("senha")}
              />
            </FormField>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="user-company"
              label="Empresa vinculada"
              error={userForm.formState.errors.empresa?.message}
            >
              <Select id="user-company" {...userForm.register("empresa")}>
                {empresas.map((emp) => (
                  <option key={emp.id} value={emp.nome}>
                    {emp.nome}
                  </option>
                ))}
              </Select>
            </FormField>

            <FormField
              id="user-role"
              label="Perfil de acesso"
              error={userForm.formState.errors.perfil?.message}
            >
              <Select id="user-role" {...userForm.register("perfil")}>
                <option value="Administrador da empresa">
                  Administrador da empresa
                </option>
                <option value="Gerente">Gerente</option>
                <option value="Barbeiro">Barbeiro</option>
                <option value="Usuário Master">Usuário Master</option>
              </Select>
            </FormField>
          </div>

          <FormField
            id="user-status"
            label="Status"
            error={userForm.formState.errors.status?.message}
          >
            <Select id="user-status" {...userForm.register("status")}>
              <option value="Ativo">Ativo</option>
              <option value="Inativo">Inativo</option>
            </Select>
          </FormField>

          <FormActions className="border-t border-outline-variant dark:border-dark-border pt-4">
            <Button variant="outline" onClick={() => setUserModalOpen(false)}>
              Cancelar
            </Button>
            <Button type="submit">Salvar usuário</Button>
          </FormActions>
        </form>
      </Dialog>

      <ConfirmDialog
        open={deleteTarget !== null}
        title="Excluir empresa?"
        message={
          deleteTarget
            ? `Deseja excluir "${deleteTarget.nome}" do sistema?`
            : "Esta ação removerá o acesso da empresa ao painel."
        }
        onConfirm={onConfirmDelete}
        onCancel={() => setDeleteTarget(null)}
      />

      <Toast visible={toastVisible} message={toastMessage} />
    </>
  );
}
