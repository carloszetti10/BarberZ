"use client";

import { useEffect, useMemo, useRef, useState } from "react";
import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  Store,
  BadgeCheck,
  Users,
  Search,
  Pencil,
  Trash2,
  UserPlus,
  Building2,
  CheckCircle2,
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
import { FormError } from "@/components/forms/FormError";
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
import { useLogoutMutation, useSessaoAtual } from "@/modules/auth";

export default function AdminPage() {
  const router = useRouter();
  const sessaoQuery = useSessaoAtual();
  const logoutMutation = useLogoutMutation();

  useEffect(() => {
    if (sessaoQuery.isError) {
      router.replace("/login");
    } else if (sessaoQuery.data && !sessaoQuery.data.ehAdmSistema) {
      router.replace("/");
    }
  }, [sessaoQuery.isError, sessaoQuery.data, router]);

  async function handleLogout() {
    await logoutMutation.mutateAsync();
    router.replace("/login");
  }

  const {
    painelQuery,
    salvarEmpresaMutation,
    excluirEmpresaMutation,
    criarUsuarioMutation,
  } = useAdminPanel();

  const [activeKey, setActiveKey] = useState("empresas");
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<"all" | "ativa" | "suspensa">("all");

  const [companyModalOpen, setCompanyModalOpen] = useState(false);
  const [editingCompany, setEditingCompany] = useState<EmpresaMaster | null>(null);
  const [companyError, setCompanyError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<EmpresaMaster | null>(null);

  const [userModalOpen, setUserModalOpen] = useState(false);
  const [userError, setUserError] = useState<string | null>(null);

  const [toastVisible, setToastVisible] = useState(false);
  const [toastMessage, setToastMessage] = useState("");
  const timerRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  const companyForm = useForm<EmpresaMasterFormValues>({
    resolver: zodResolver(empresaMasterSchema),
    defaultValues: {
      nome: "",
      slug: "",
      fusoHorario: "America/Sao_Paulo",
      ativa: true,
      corPrimaria: defaultPrimaryColor,
      responsavelNome: "",
      responsavelEmail: "",
      responsavelTelefone: "",
      senhaProvisoria: "",
    },
  });

  const userForm = useForm<UsuarioMasterFormValues>({
    resolver: zodResolver(usuarioMasterSchema),
    defaultValues: {
      empresaId: 0,
      nome: "",
      email: "",
      telefone: "",
      senhaProvisoria: "",
      codigoPerfil: "PROPRIETARIO",
      ativo: true,
    },
  });

  function showToast(msg: string) {
    setToastMessage(msg);
    setToastVisible(true);
    if (timerRef.current) clearTimeout(timerRef.current);
    timerRef.current = setTimeout(() => setToastVisible(false), 2600);
  }

  function openNewCompanyModal() {
    setEditingCompany(null);
    setCompanyError(null);
    companyForm.reset({
      id: undefined,
      nome: "",
      slug: "",
      fusoHorario: "America/Sao_Paulo",
      ativa: true,
      corPrimaria: defaultPrimaryColor,
      responsavelNome: "",
      responsavelEmail: "",
      responsavelTelefone: "",
      senhaProvisoria: "",
    });
    setCompanyModalOpen(true);
  }

  function openEditCompanyModal(empresa: EmpresaMaster) {
    setEditingCompany(empresa);
    setCompanyError(null);
    companyForm.reset({
      id: empresa.id,
      nome: empresa.nome,
      slug: empresa.slug,
      fusoHorario: empresa.fusoHorario || "America/Sao_Paulo",
      ativa: empresa.ativa,
      corPrimaria: empresa.corPrimaria || defaultPrimaryColor,
      responsavelNome: "",
      responsavelEmail: "",
      responsavelTelefone: "",
      senhaProvisoria: "",
    });
    setCompanyModalOpen(true);
  }

  function openNewUserModal() {
    const primeiraEmpresaId = painelQuery.data?.empresas[0]?.id ?? 0;
    setUserError(null);
    userForm.reset({
      empresaId: primeiraEmpresaId,
      nome: "",
      email: "",
      telefone: "",
      senhaProvisoria: "",
      codigoPerfil: "PROPRIETARIO",
      ativo: true,
    });
    setUserModalOpen(true);
  }

  async function onSubmitCompany(values: EmpresaMasterFormValues) {
    setCompanyError(null);
    try {
      await salvarEmpresaMutation.mutateAsync(values);
      setCompanyModalOpen(false);
      showToast(
        values.id
          ? `Empresa "${values.nome}" alterada com sucesso!`
          : `Empresa "${values.nome}" cadastrada!`
      );
    } catch (err) {
      setCompanyError(
        err instanceof Error ? err.message : "Não foi possível salvar a empresa."
      );
    }
  }

  async function onConfirmDelete() {
    if (!deleteTarget) return;
    const nome = deleteTarget.nome;
    try {
      await excluirEmpresaMutation.mutateAsync(deleteTarget.id);
      setDeleteTarget(null);
      showToast(`Empresa "${nome}" excluída.`);
    } catch (err) {
      setDeleteTarget(null);
      showToast(
        err instanceof Error ? err.message : "Não foi possível excluir a empresa."
      );
    }
  }

  async function onSubmitUser(values: UsuarioMasterFormValues) {
    setUserError(null);
    try {
      const criado = await criarUsuarioMutation.mutateAsync(values);
      setUserModalOpen(false);
      showToast(`Usuário "${criado.nome}" cadastrado em ${criado.empresa}!`);
    } catch (err) {
      setUserError(
        err instanceof Error ? err.message : "Não foi possível cadastrar o usuário."
      );
    }
  }

  const filteredCompanies = useMemo(() => {
    const list = painelQuery.data?.empresas ?? [];
    const q = search.trim().toLowerCase();
    return list.filter((item) => {
      const matchText =
        !q ||
        item.nome.toLowerCase().includes(q) ||
        item.slug.toLowerCase().includes(q) ||
        (item.responsavelNome?.toLowerCase().includes(q) ?? false) ||
        (item.responsavelEmail?.toLowerCase().includes(q) ?? false);
      const matchStatus =
        statusFilter === "all" ||
        (statusFilter === "ativa" && item.ativa) ||
        (statusFilter === "suspensa" && !item.ativa);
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
            style={{ backgroundColor: item.corPrimaria || defaultPrimaryColor }}
            title={`Cor primária: ${item.corPrimaria || defaultPrimaryColor}`}
          />
          <div className="flex flex-col">
            <span className="text-[13px] font-semibold text-on-surface dark:text-dark-text whitespace-nowrap">
              {item.nome}
            </span>
            <span className="text-xs font-mono text-on-surface-variant dark:text-dark-muted">
              {item.slug}
            </span>
          </div>
        </div>
      ),
    },
    {
      key: "responsavel",
      header: "Responsável",
      render: (item) =>
        item.responsavelNome ? (
          <div className="flex flex-col">
            <span className="text-sm text-on-surface dark:text-dark-text whitespace-nowrap">
              {item.responsavelNome}
            </span>
            {item.responsavelEmail && (
              <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                {item.responsavelEmail}
              </span>
            )}
          </div>
        ) : (
          <span className="text-xs text-on-surface-variant dark:text-dark-muted">
            Sem responsável vinculado
          </span>
        ),
    },
    {
      key: "usuarios",
      header: "Usuários",
      render: (item) => (
        <span className="text-sm text-on-surface dark:text-dark-text tabular-nums">
          {item.totalUsuarios}
        </span>
      ),
    },
    {
      key: "fuso",
      header: "Fuso horário",
      render: (item) => (
        <span className="text-xs text-on-surface-variant dark:text-dark-muted whitespace-nowrap">
          {item.fusoHorario}
        </span>
      ),
    },
    {
      key: "status",
      header: "Status",
      render: (item) => (
        <Badge variant={item.ativa ? "confirmed" : "cancelled"}>
          {item.ativa ? "Ativa" : "Suspensa"}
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
        <Badge variant={item.ativo ? "confirmed" : "cancelled"}>
          {item.ativo ? "Ativo" : "Inativo"}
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

  if (sessaoQuery.isLoading || painelQuery.isLoading || !sessaoQuery.data) {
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

  const { empresas, usuarios, totalEmpresas, empresasAtivas, totalUsuarios } =
    painelQuery.data;
  const isUsersView = activeKey === "usuarios";
  const usuariosAtivos = usuarios.filter((u) => u.ativo).length;
  const empresasComUsuarios = new Set(usuarios.map((u) => u.empresaId)).size;
  const corPrimariaAtual = companyForm.watch("corPrimaria");

  return (
    <>
      <AppShell
        usuario={sessaoQuery.data}
        activeKey={activeKey}
        badge="Master"
        showHelp={false}
        isMaster
        navGroups={masterNavigationGroups}
        onSelectItem={handleSelectNav}
        onLogout={handleLogout}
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
                    {totalEmpresas}
                  </span>
                  <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                    Base real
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
                    {empresasAtivas}
                  </span>
                  <Badge variant="confirmed">Em operação</Badge>
                </div>
              </article>

              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Usuários vinculados
                  </span>
                  <Users className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {totalUsuarios}
                  </span>
                  <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                    Contas nas empresas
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
                  placeholder="Buscar por nome, slug ou responsável..."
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
                    setStatusFilter(e.target.value as "all" | "ativa" | "suspensa")
                  }
                  className="w-auto min-w-[130px]"
                >
                  <option value="all">Todas</option>
                  <option value="ativa">Ativas</option>
                  <option value="suspensa">Suspensas</option>
                </Select>
              </div>
            </section>

            <DataTable
              columns={companyColumns}
              data={filteredCompanies}
              keyExtractor={(item) => String(item.id)}
              emptyTitle="Nenhuma empresa cadastrada."
            />
          </div>
        ) : (
          <div className="flex flex-col gap-6">
            <PageHeader
              title="Gerenciamento de usuários"
              subtitle="Cadastre e gerencie os usuários vinculados às barbearias"
              actions={
                <Button
                  onClick={openNewUserModal}
                  disabled={empresas.length === 0}
                >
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
                    Vínculos totais
                  </span>
                </div>
              </article>

              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Contas ativas
                  </span>
                  <CheckCircle2 className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {usuariosAtivos}
                  </span>
                  <Badge variant="confirmed">Liberadas</Badge>
                </div>
              </article>

              <article className="flex h-full flex-col justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-4">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                    Empresas com usuários
                  </span>
                  <Building2 className="h-5 w-5 text-primary dark:text-topbar-muted" aria-hidden="true" />
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[28px] leading-9 font-bold text-on-surface dark:text-dark-text tabular-nums">
                    {empresasComUsuarios}
                  </span>
                  <span className="text-xs text-on-surface-variant dark:text-dark-muted">
                    De {totalEmpresas} empresas
                  </span>
                </div>
              </article>
            </section>

            <DataTable
              columns={userColumns}
              data={usuarios}
              keyExtractor={(item) => String(item.usuarioEmpresaId)}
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
          <FormError message={companyError ?? undefined} />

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
              id="field-slug"
              label="Slug (opcional)"
              error={companyForm.formState.errors.slug?.message}
            >
              <Input
                id="field-slug"
                placeholder="barbearia-central"
                {...companyForm.register("slug")}
              />
            </FormField>

            <FormField
              id="field-fuso"
              label="Fuso horário"
              error={companyForm.formState.errors.fusoHorario?.message}
            >
              <Select id="field-fuso" {...companyForm.register("fusoHorario")}>
                <option value="America/Sao_Paulo">America/Sao_Paulo</option>
                <option value="America/Manaus">America/Manaus</option>
                <option value="America/Fortaleza">America/Fortaleza</option>
                <option value="America/Recife">America/Recife</option>
                <option value="America/Cuiaba">America/Cuiaba</option>
                <option value="America/Rio_Branco">America/Rio_Branco</option>
              </Select>
            </FormField>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="field-status"
              label="Status"
              error={companyForm.formState.errors.ativa?.message}
            >
              <Select
                id="field-status"
                value={companyForm.watch("ativa") ? "true" : "false"}
                onChange={(e) =>
                  companyForm.setValue("ativa", e.target.value === "true", {
                    shouldValidate: true,
                  })
                }
              >
                <option value="true">Ativa</option>
                <option value="false">Suspensa</option>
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

          {!editingCompany && (
            <div className="flex flex-col gap-3 rounded-lg border border-outline-variant dark:border-dark-border p-3">
              <p className="text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
                Primeiro proprietário (opcional)
              </p>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                <FormField
                  id="field-owner-name"
                  label="Nome do responsável"
                  error={companyForm.formState.errors.responsavelNome?.message}
                >
                  <Input
                    id="field-owner-name"
                    placeholder="Ex.: João Silva"
                    {...companyForm.register("responsavelNome")}
                  />
                </FormField>

                <FormField
                  id="field-owner-email"
                  label="E-mail de acesso"
                  error={companyForm.formState.errors.responsavelEmail?.message}
                >
                  <Input
                    id="field-owner-email"
                    type="email"
                    placeholder="joao@barbearia.com"
                    {...companyForm.register("responsavelEmail")}
                  />
                </FormField>
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                <FormField
                  id="field-owner-phone"
                  label="Telefone"
                  error={companyForm.formState.errors.responsavelTelefone?.message}
                >
                  <Input
                    id="field-owner-phone"
                    placeholder="(11) 99999-9999"
                    {...companyForm.register("responsavelTelefone")}
                  />
                </FormField>

                <FormField
                  id="field-owner-password"
                  label="Senha provisória"
                  error={companyForm.formState.errors.senhaProvisoria?.message}
                >
                  <Input
                    id="field-owner-password"
                    type="password"
                    placeholder="Mínimo 8 caracteres"
                    {...companyForm.register("senhaProvisoria")}
                  />
                </FormField>
              </div>
            </div>
          )}

          <FormActions className="border-t border-outline-variant dark:border-dark-border pt-4">
            <Button
              variant="outline"
              onClick={() => setCompanyModalOpen(false)}
            >
              Cancelar
            </Button>
            <Button type="submit" disabled={salvarEmpresaMutation.isPending}>
              {salvarEmpresaMutation.isPending ? "Salvando..." : "Salvar empresa"}
            </Button>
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
          <FormError message={userError ?? undefined} />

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
              label="Senha provisória"
              required
              error={userForm.formState.errors.senhaProvisoria?.message}
            >
              <Input
                id="user-password"
                type="password"
                placeholder="Mínimo 8 caracteres"
                {...userForm.register("senhaProvisoria")}
              />
            </FormField>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="user-company"
              label="Empresa vinculada"
              required
              error={userForm.formState.errors.empresaId?.message}
            >
              <Select
                id="user-company"
                value={String(userForm.watch("empresaId") || "")}
                onChange={(e) =>
                  userForm.setValue("empresaId", Number(e.target.value), {
                    shouldValidate: true,
                  })
                }
              >
                {empresas.map((emp) => (
                  <option key={emp.id} value={emp.id}>
                    {emp.nome}
                  </option>
                ))}
              </Select>
            </FormField>

            <FormField
              id="user-role"
              label="Perfil de acesso"
              error={userForm.formState.errors.codigoPerfil?.message}
            >
              <Select id="user-role" {...userForm.register("codigoPerfil")}>
                <option value="PROPRIETARIO">Proprietário</option>
                <option value="COLABORADOR">Colaborador</option>
              </Select>
            </FormField>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="user-phone"
              label="Telefone (opcional)"
              error={userForm.formState.errors.telefone?.message}
            >
              <Input
                id="user-phone"
                placeholder="(11) 99999-9999"
                {...userForm.register("telefone")}
              />
            </FormField>

            <FormField
              id="user-status"
              label="Status"
              error={userForm.formState.errors.ativo?.message}
            >
              <Select
                id="user-status"
                value={userForm.watch("ativo") ? "true" : "false"}
                onChange={(e) =>
                  userForm.setValue("ativo", e.target.value === "true", {
                    shouldValidate: true,
                  })
                }
              >
                <option value="true">Ativo</option>
                <option value="false">Inativo</option>
              </Select>
            </FormField>
          </div>

          <FormActions className="border-t border-outline-variant dark:border-dark-border pt-4">
            <Button variant="outline" onClick={() => setUserModalOpen(false)}>
              Cancelar
            </Button>
            <Button type="submit" disabled={criarUsuarioMutation.isPending}>
              {criarUsuarioMutation.isPending ? "Salvando..." : "Salvar usuário"}
            </Button>
          </FormActions>
        </form>
      </Dialog>

      <ConfirmDialog
        open={deleteTarget !== null}
        title="Excluir empresa?"
        message={
          deleteTarget
            ? `Deseja excluir "${deleteTarget.nome}" do sistema?`
            : "Esta ação removerá a empresa do sistema."
        }
        onConfirm={onConfirmDelete}
        onCancel={() => setDeleteTarget(null)}
      />

      <Toast visible={toastVisible} message={toastMessage} />
    </>
  );
}
