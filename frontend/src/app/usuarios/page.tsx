"use client";

import { useEffect, useMemo, useRef, useState } from "react";
import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  UserPlus,
  ShieldCheck,
  Pencil,
  KeyRound,
  Search,
  Plus,
} from "lucide-react";
import { AppShell } from "@/components/layout/AppShell";
import { PageHeader } from "@/components/layout/PageHeader";
import { navigationGroups } from "@/components/layout/Navigation";
import { Button } from "@/components/ui/button/Button";
import { Input } from "@/components/ui/input/Input";
import { Badge } from "@/components/ui/badge/Badge";
import { Dialog } from "@/components/ui/dialog/Dialog";
import { Checkbox } from "@/components/ui/checkbox/Checkbox";
import { Select } from "@/components/ui/select/Select";
import { FormField } from "@/components/forms/FormField";
import { FormActions } from "@/components/forms/FormActions";
import { DataTable, type DataTableColumn } from "@/components/tables/DataTable";
import { TableActions } from "@/components/tables/TableActions";
import { Loading } from "@/components/feedback/Loading";
import { ErrorState } from "@/components/feedback/ErrorState";
import { Alert } from "@/components/feedback/Alert";
import { Toast } from "@/components/feedback/Toast";
import { ApiError } from "@/services/api/httpClient";
import {
  temPermissao,
  useLogoutMutation,
  useSessaoAtual,
} from "@/modules/auth";
import {
  atualizarUsuarioSchema,
  criarUsuarioSchema,
  perfilFormSchema,
  useCatalogoPermissoes,
  usePerfisLista,
  usePermissoesUsuario,
  useUsuariosLista,
  useUsuariosMutations,
  type AtualizarUsuarioFormValues,
  type CriarUsuarioFormValues,
  type OrigemPermissao,
  type Perfil,
  type PerfilFormValues,
  type PermissaoSistema,
  type UsuarioBarbearia,
} from "@/modules/usuarios";

type AbaAtiva = "usuarios" | "perfis";

const origemLabel: Record<OrigemPermissao, { texto: string; variant: "confirmed" | "cancelled" | "pending" }> = {
  Proprietario: { texto: "Proprietário (total)", variant: "confirmed" },
  Perfil: { texto: "Via perfil", variant: "confirmed" },
  ExcecaoConcedida: { texto: "Exceção concedida", variant: "confirmed" },
  ExcecaoNegada: { texto: "Exceção negada", variant: "cancelled" },
  Negada: { texto: "Não concedida", variant: "pending" },
};

export default function UsuariosPage() {
  const router = useRouter();
  const sessaoQuery = useSessaoAtual();
  const logoutMutation = useLogoutMutation();
  const usuarioLogado = sessaoQuery.data;

  const [aba, setAba] = useState<AbaAtiva>("usuarios");
  const [busca, setBusca] = useState("");
  const [pagina] = useState(1);

  const [modalUsuarioAberto, setModalUsuarioAberto] = useState(false);
  const [editandoUsuario, setEditandoUsuario] = useState<UsuarioBarbearia | null>(null);
  const [erroModal, setErroModal] = useState<string | null>(null);

  const [usuarioExcecoesAlvo, setUsuarioExcecoesAlvo] = useState<UsuarioBarbearia | null>(null);
  const [excecoesEdicao, setExcecoesEdicao] = useState<Record<string, boolean | null>>({});

  const [modalPerfilAberto, setModalPerfilAberto] = useState(false);
  const [editandoPerfil, setEditandoPerfil] = useState<Perfil | null>(null);
  const [permissoesPerfilSelecionadas, setPermissoesPerfilSelecionadas] = useState<string[]>([]);

  const [toastVisible, setToastVisible] = useState(false);
  const [toastMessage, setToastMessage] = useState("");
  const timerRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  useEffect(() => {
    if (sessaoQuery.isError) {
      router.replace("/login");
    } else if (usuarioLogado?.ehAdmSistema) {
      router.replace("/admin");
    }
  }, [sessaoQuery.isError, usuarioLogado, router]);

  const podeVerUsuarios = temPermissao(usuarioLogado, "usuarios.visualizar");
  const podeCriarUsuario = temPermissao(usuarioLogado, "usuarios.criar");
  const podeEditarUsuario = temPermissao(usuarioLogado, "usuarios.editar");
  const podeGerenciarExcecoes = temPermissao(usuarioLogado, "usuarios.permissoes.gerenciar");
  const podeVerPerfis = temPermissao(usuarioLogado, "perfis.visualizar");
  const podeGerenciarPerfis = temPermissao(usuarioLogado, "perfis.gerenciar");

  const usuariosQuery = useUsuariosLista(pagina, busca, podeVerUsuarios);
  const perfisQuery = usePerfisLista(podeVerUsuarios || podeVerPerfis);
  const catalogoQuery = useCatalogoPermissoes(podeVerPerfis);
  const permissoesUsuarioQuery = usePermissoesUsuario(
    usuarioExcecoesAlvo?.usuarioEmpresaId ?? null,
    usuarioExcecoesAlvo !== null
  );

  const mutations = useUsuariosMutations();

  const criarForm = useForm<CriarUsuarioFormValues>({
    resolver: zodResolver(criarUsuarioSchema),
    defaultValues: {
      nome: "",
      email: "",
      telefone: "",
      senhaProvisoria: "",
      perfilIds: [],
    },
  });

  const editarForm = useForm<AtualizarUsuarioFormValues>({
    resolver: zodResolver(atualizarUsuarioSchema),
    defaultValues: {
      nome: "",
      telefone: "",
      perfilIds: [],
      ativo: true,
    },
  });

  const perfilForm = useForm<PerfilFormValues>({
    resolver: zodResolver(perfilFormSchema),
    defaultValues: {
      nome: "",
      descricao: "",
      ativo: true,
    },
  });

  useEffect(() => {
    if (permissoesUsuarioQuery.data) {
      const mapa: Record<string, boolean | null> = {};
      for (const item of permissoesUsuarioQuery.data) {
        mapa[item.codigo] = item.excecaoIndividual ?? null;
      }
      setExcecoesEdicao(mapa);
    }
  }, [permissoesUsuarioQuery.data]);

  function showToast(msg: string) {
    setToastMessage(msg);
    setToastVisible(true);
    if (timerRef.current) clearTimeout(timerRef.current);
    timerRef.current = setTimeout(() => setToastVisible(false), 2500);
  }

  function abrirNovoUsuario() {
    setEditandoUsuario(null);
    setErroModal(null);
    const perfilColab = perfisQuery.data?.itens.find(
      (p) => p.codigo === "COLABORADOR"
    );
    criarForm.reset({
      nome: "",
      email: "",
      telefone: "",
      senhaProvisoria: "",
      perfilIds: perfilColab ? [perfilColab.id] : [],
    });
    setModalUsuarioAberto(true);
  }

  function abrirEditarUsuario(item: UsuarioBarbearia) {
    setEditandoUsuario(item);
    setErroModal(null);
    editarForm.reset({
      nome: item.nome,
      telefone: item.telefone ?? "",
      perfilIds: item.perfis.map((p) => p.perfilId),
      ativo: item.ativo,
    });
    setModalUsuarioAberto(true);
  }

  function togglePerfilUsuario(
    perfilId: number,
    atual: number[],
    onChange: (ids: number[]) => void
  ) {
    if (atual.includes(perfilId)) {
      onChange(atual.filter((id) => id !== perfilId));
    } else {
      onChange([...atual, perfilId]);
    }
  }

  async function onSubmitCriarUsuario(values: CriarUsuarioFormValues) {
    setErroModal(null);
    try {
      await mutations.criarUsuario.mutateAsync(values);
      setModalUsuarioAberto(false);
      showToast(`Usuário "${values.nome}" cadastrado!`);
    } catch (err) {
      setErroModal(err instanceof ApiError ? err.message : "Erro ao cadastrar usuário.");
    }
  }

  async function onSubmitEditarUsuario(values: AtualizarUsuarioFormValues) {
    if (!editandoUsuario) return;
    setErroModal(null);
    try {
      await mutations.atualizarUsuario.mutateAsync({
        usuarioEmpresaId: editandoUsuario.usuarioEmpresaId,
        dados: values,
      });
      setModalUsuarioAberto(false);
      showToast(`Usuário "${values.nome}" atualizado!`);
    } catch (err) {
      setErroModal(err instanceof ApiError ? err.message : "Erro ao atualizar usuário.");
    }
  }

  async function salvarExcecoes() {
    if (!usuarioExcecoesAlvo) return;
    setErroModal(null);
    try {
      const excecoes = Object.entries(excecoesEdicao)
        .filter(([, concedida]) => concedida !== null)
        .map(([codigoPermissao, concedida]) => ({
          codigoPermissao,
          concedida,
        }));

      await mutations.salvarExcecoesUsuario.mutateAsync({
        usuarioEmpresaId: usuarioExcecoesAlvo.usuarioEmpresaId,
        excecoes,
      });
      setUsuarioExcecoesAlvo(null);
      showToast(`Permissões de "${usuarioExcecoesAlvo.nome}" atualizadas!`);
    } catch (err) {
      setErroModal(err instanceof ApiError ? err.message : "Erro ao salvar exceções.");
    }
  }

  function abrirNovoPerfil() {
    setEditandoPerfil(null);
    setErroModal(null);
    perfilForm.reset({ nome: "", descricao: "", ativo: true });
    setPermissoesPerfilSelecionadas([]);
    setModalPerfilAberto(true);
  }

  function abrirEditarPerfil(perfil: Perfil) {
    setEditandoPerfil(perfil);
    setErroModal(null);
    perfilForm.reset({
      nome: perfil.nome,
      descricao: perfil.descricao ?? "",
      ativo: perfil.ativo,
    });
    setPermissoesPerfilSelecionadas(perfil.codigosPermissoes);
    setModalPerfilAberto(true);
  }

  async function onSubmitPerfil(values: PerfilFormValues) {
    setErroModal(null);
    try {
      let perfilId = editandoPerfil?.id;
      if (editandoPerfil) {
        await mutations.atualizarPerfil.mutateAsync({
          perfilId: editandoPerfil.id,
          dados: values,
        });
      } else {
        const criado = await mutations.criarPerfil.mutateAsync({
          nome: values.nome,
          descricao: values.descricao,
        });
        perfilId = criado.id;
      }

      if (perfilId && editandoPerfil?.codigo !== "PROPRIETARIO") {
        await mutations.definirPermissoesPerfil.mutateAsync({
          perfilId,
          codigosPermissoes: permissoesPerfilSelecionadas,
        });
      }

      setModalPerfilAberto(false);
      showToast(editandoPerfil ? "Perfil atualizado!" : "Perfil criado!");
    } catch (err) {
      setErroModal(err instanceof ApiError ? err.message : "Erro ao salvar perfil.");
    }
  }

  const catalogoPorModulo = useMemo(() => {
    const mapa = new Map<string, PermissaoSistema[]>();
    for (const p of catalogoQuery.data ?? []) {
      const lista = mapa.get(p.modulo) ?? [];
      lista.push(p);
      mapa.set(p.modulo, lista);
    }
    return Array.from(mapa.entries());
  }, [catalogoQuery.data]);

  const filteredNavGroups = useMemo(() => {
    if (!usuarioLogado) return navigationGroups;
    return navigationGroups
      .map((group) =>
        group.filter((item) => !item.permissao || temPermissao(usuarioLogado, item.permissao))
      )
      .filter((group) => group.length > 0);
  }, [usuarioLogado]);

  async function handleLogout() {
    await logoutMutation.mutateAsync();
    router.replace("/login");
  }

  if (sessaoQuery.isLoading || !usuarioLogado) {
    return (
      <div className="min-h-dvh flex items-center justify-center bg-background dark:bg-dark-bg">
        <Loading label="Carregando sessão..." />
      </div>
    );
  }

  const usuarioColumns: DataTableColumn<UsuarioBarbearia>[] = [
    {
      key: "usuario",
      header: "Usuário",
      render: (item) => (
        <div className="flex flex-col">
          <span className="text-[13px] font-semibold text-on-surface dark:text-dark-text">
            {item.nome}
          </span>
          <span className="text-xs text-on-surface-variant dark:text-dark-muted">
            {item.email}
          </span>
        </div>
      ),
    },
    {
      key: "perfis",
      header: "Perfis",
      render: (item) => (
        <div className="flex flex-wrap gap-1">
          {item.perfis.map((p) => (
            <Badge key={p.perfilId} variant="confirmed">
              {p.nome}
            </Badge>
          ))}
        </div>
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
    {
      key: "acoes",
      header: "Ações",
      className: "text-right",
      render: (item) => (
        <TableActions>
          {podeEditarUsuario && (
            <Button
              variant="outline"
              size="sm"
              onClick={() => abrirEditarUsuario(item)}
              className="h-8 px-2.5 text-xs"
            >
              <Pencil className="h-3.5 w-3.5" aria-hidden="true" />
              <span>Editar</span>
            </Button>
          )}
          {podeGerenciarExcecoes && (
            <Button
              variant="outline"
              size="sm"
              onClick={() => {
                setErroModal(null);
                setUsuarioExcecoesAlvo(item);
              }}
              className="h-8 px-2.5 text-xs"
            >
              <KeyRound className="h-3.5 w-3.5" aria-hidden="true" />
              <span>Permissões</span>
            </Button>
          )}
        </TableActions>
      ),
    },
  ];

  const perfilColumns: DataTableColumn<Perfil>[] = [
    {
      key: "nome",
      header: "Perfil",
      render: (item) => (
        <div className="flex flex-col">
          <span className="text-[13px] font-semibold text-on-surface dark:text-dark-text">
            {item.nome}
          </span>
          {item.descricao && (
            <span className="text-xs text-on-surface-variant dark:text-dark-muted">
              {item.descricao}
            </span>
          )}
        </div>
      ),
    },
    {
      key: "permissoes",
      header: "Permissões",
      render: (item) => (
        <span className="text-xs text-on-surface-variant dark:text-dark-muted tabular-nums">
          {item.codigo === "PROPRIETARIO"
            ? "Todas (acesso completo)"
            : `${item.codigosPermissoes.length} permissões`}
        </span>
      ),
    },
    {
      key: "usuarios",
      header: "Usuários",
      render: (item) => (
        <span className="text-xs text-on-surface dark:text-dark-text tabular-nums">
          {item.quantidadeUsuarios}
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
    {
      key: "acoes",
      header: "Ações",
      className: "text-right",
      render: (item) =>
        podeGerenciarPerfis ? (
          <TableActions>
            <Button
              variant="outline"
              size="sm"
              onClick={() => abrirEditarPerfil(item)}
              className="h-8 px-2.5 text-xs"
            >
              <Pencil className="h-3.5 w-3.5" aria-hidden="true" />
              <span>Configurar</span>
            </Button>
          </TableActions>
        ) : null,
    },
  ];

  return (
    <>
      <AppShell
        usuario={usuarioLogado}
        activeKey="usuarios"
        navGroups={filteredNavGroups}
        onLogout={handleLogout}
        onSelectItem={(key) => {
          if (key === "inicio") router.push("/");
          else if (key === "usuarios") router.push("/usuarios");
        }}
      >
        <div className="flex flex-col gap-6">
          <PageHeader
            title="Usuários e permissões"
            subtitle="Gerencie colaboradores, perfis de acesso e exceções individuais"
            actions={
              aba === "usuarios" ? (
                podeCriarUsuario ? (
                  <Button onClick={abrirNovoUsuario}>
                    <UserPlus className="h-[18px] w-[18px]" aria-hidden="true" />
                    <span>Novo usuário</span>
                  </Button>
                ) : null
              ) : podeGerenciarPerfis ? (
                <Button onClick={abrirNovoPerfil}>
                  <Plus className="h-[18px] w-[18px]" aria-hidden="true" />
                  <span>Novo perfil</span>
                </Button>
              ) : null
            }
          />

          <div className="flex items-center gap-2 border-b border-outline-variant dark:border-dark-border pb-2">
            {podeVerUsuarios && (
              <Button
                variant={aba === "usuarios" ? "primary" : "ghost"}
                size="sm"
                onClick={() => setAba("usuarios")}
              >
                Usuários
              </Button>
            )}
            {podeVerPerfis && (
              <Button
                variant={aba === "perfis" ? "primary" : "ghost"}
                size="sm"
                onClick={() => setAba("perfis")}
              >
                <ShieldCheck className="h-4 w-4" aria-hidden="true" />
                <span>Perfis e permissões</span>
              </Button>
            )}
          </div>

          {!podeVerUsuarios && !podeVerPerfis ? (
            <Alert
              variant="error"
              message="Você não possui permissão para visualizar usuários ou perfis neste estabelecimento."
            />
          ) : aba === "usuarios" ? (
            <>
              <div className="relative max-w-md">
                <Search
                  className="pointer-events-none absolute left-3 top-1/2 h-[18px] w-[18px] -translate-y-1/2 text-on-surface-variant dark:text-dark-muted"
                  aria-hidden="true"
                />
                <Input
                  type="search"
                  value={busca}
                  onChange={(e) => setBusca(e.target.value)}
                  placeholder="Buscar por nome ou e-mail..."
                  className="pl-9"
                />
              </div>

              {usuariosQuery.isLoading ? (
                <Loading label="Carregando usuários..." />
              ) : usuariosQuery.isError ? (
                <ErrorState
                  message="Não foi possível carregar os usuários."
                  onRetry={() => usuariosQuery.refetch()}
                />
              ) : (
                <DataTable
                  columns={usuarioColumns}
                  data={usuariosQuery.data?.itens ?? []}
                  keyExtractor={(item) => String(item.usuarioEmpresaId)}
                  emptyTitle="Nenhum usuário cadastrado neste estabelecimento."
                />
              )}
            </>
          ) : perfisQuery.isLoading ? (
            <Loading label="Carregando perfis..." />
          ) : perfisQuery.isError ? (
            <ErrorState
              message="Não foi possível carregar os perfis."
              onRetry={() => perfisQuery.refetch()}
            />
          ) : (
            <DataTable
              columns={perfilColumns}
              data={perfisQuery.data?.itens ?? []}
              keyExtractor={(item) => String(item.id)}
              emptyTitle="Nenhum perfil encontrado."
            />
          )}
        </div>
      </AppShell>

      {/* Modal Criar / Editar Usuário */}
      <Dialog
        open={modalUsuarioAberto}
        onClose={() => setModalUsuarioAberto(false)}
        title={editandoUsuario ? "Editar usuário" : "Novo usuário"}
        className="max-w-lg"
      >
        {erroModal && (
          <div className="mb-4">
            <Alert variant="error" message={erroModal} />
          </div>
        )}

        {!editandoUsuario ? (
          <form
            onSubmit={criarForm.handleSubmit(onSubmitCriarUsuario)}
            className="flex flex-col gap-4"
            noValidate
          >
            <FormField
              id="u-nome"
              label="Nome completo"
              required
              error={criarForm.formState.errors.nome?.message}
            >
              <Input id="u-nome" {...criarForm.register("nome")} />
            </FormField>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <FormField
                id="u-email"
                label="E-mail"
                required
                error={criarForm.formState.errors.email?.message}
              >
                <Input id="u-email" type="email" {...criarForm.register("email")} />
              </FormField>
              <FormField
                id="u-tel"
                label="Telefone"
                error={criarForm.formState.errors.telefone?.message}
              >
                <Input id="u-tel" {...criarForm.register("telefone")} />
              </FormField>
            </div>

            <FormField
              id="u-senha"
              label="Senha provisória"
              required
              error={criarForm.formState.errors.senhaProvisoria?.message}
            >
              <Input
                id="u-senha"
                type="password"
                placeholder="Mínimo 8 caracteres (letras e números)"
                {...criarForm.register("senhaProvisoria")}
              />
            </FormField>

            <FormField
              id="u-perfis"
              label="Perfis de acesso"
              required
              error={criarForm.formState.errors.perfilIds?.message}
            >
              <div className="flex flex-col gap-2 rounded-lg border border-outline-variant dark:border-dark-border p-3">
                {(perfisQuery.data?.itens ?? [])
                  .filter((p) => p.ativo)
                  .map((perfil) => {
                    const selecionados = criarForm.watch("perfilIds");
                    const marcado = selecionados.includes(perfil.id);
                    return (
                      <label
                        key={perfil.id}
                        className="flex items-center gap-2 text-sm cursor-pointer"
                      >
                        <Checkbox
                          checked={marcado}
                          onChange={() =>
                            togglePerfilUsuario(perfil.id, selecionados, (ids) =>
                              criarForm.setValue("perfilIds", ids, {
                                shouldValidate: true,
                              })
                            )
                          }
                        />
                        <span>{perfil.nome}</span>
                      </label>
                    );
                  })}
              </div>
            </FormField>

            <FormActions>
              <Button
                variant="outline"
                onClick={() => setModalUsuarioAberto(false)}
              >
                Cancelar
              </Button>
              <Button type="submit">Cadastrar</Button>
            </FormActions>
          </form>
        ) : (
          <form
            onSubmit={editarForm.handleSubmit(onSubmitEditarUsuario)}
            className="flex flex-col gap-4"
            noValidate
          >
            <FormField
              id="ue-nome"
              label="Nome completo"
              required
              error={editarForm.formState.errors.nome?.message}
            >
              <Input id="ue-nome" {...editarForm.register("nome")} />
            </FormField>

            <FormField
              id="ue-tel"
              label="Telefone"
              error={editarForm.formState.errors.telefone?.message}
            >
              <Input id="ue-tel" {...editarForm.register("telefone")} />
            </FormField>

            <FormField
              id="ue-perfis"
              label="Perfis de acesso"
              required
              error={editarForm.formState.errors.perfilIds?.message}
            >
              <div className="flex flex-col gap-2 rounded-lg border border-outline-variant dark:border-dark-border p-3">
                {(perfisQuery.data?.itens ?? [])
                  .filter((p) => p.ativo)
                  .map((perfil) => {
                    const selecionados = editarForm.watch("perfilIds");
                    const marcado = selecionados.includes(perfil.id);
                    return (
                      <label
                        key={perfil.id}
                        className="flex items-center gap-2 text-sm cursor-pointer"
                      >
                        <Checkbox
                          checked={marcado}
                          onChange={() =>
                            togglePerfilUsuario(perfil.id, selecionados, (ids) =>
                              editarForm.setValue("perfilIds", ids, {
                                shouldValidate: true,
                              })
                            )
                          }
                        />
                        <span>{perfil.nome}</span>
                      </label>
                    );
                  })}
              </div>
            </FormField>

            <label className="flex items-center gap-2 text-sm cursor-pointer">
              <Checkbox {...editarForm.register("ativo")} />
              <span>Usuário ativo neste estabelecimento</span>
            </label>

            <FormActions>
              <Button
                variant="outline"
                onClick={() => setModalUsuarioAberto(false)}
              >
                Cancelar
              </Button>
              <Button type="submit">Salvar alterações</Button>
            </FormActions>
          </form>
        )}
      </Dialog>

      {/* Modal Exceções de Permissão do Usuário */}
      <Dialog
        open={usuarioExcecoesAlvo !== null}
        onClose={() => setUsuarioExcecoesAlvo(null)}
        title={`Permissões de ${usuarioExcecoesAlvo?.nome ?? ""}`}
        className="max-w-2xl"
      >
        {erroModal && (
          <div className="mb-4">
            <Alert variant="error" message={erroModal} />
          </div>
        )}

        <p className="mb-4 text-xs text-on-surface-variant dark:text-dark-muted">
          As exceções individuais prevalecem sobre os perfis. Se um perfil concede
          a permissão, mas a exceção estiver marcada como <strong>Negar</strong>,
          a negação vence.
        </p>

        {permissoesUsuarioQuery.isLoading ? (
          <Loading label="Carregando permissões..." />
        ) : (
          <div className="max-h-[55vh] overflow-y-auto flex flex-col gap-2 pr-1">
            {(permissoesUsuarioQuery.data ?? []).map((perm) => {
              const valorExcecao = excecoesEdicao[perm.codigo];
              const valorSelect =
                valorExcecao === true
                  ? "conceder"
                  : valorExcecao === false
                    ? "negar"
                    : "perfil";
              const infoOrigem = origemLabel[perm.origem];

              return (
                <div
                  key={perm.codigo}
                  className="flex flex-col sm:flex-row sm:items-center justify-between gap-2 rounded-lg border border-outline-variant dark:border-dark-border p-3"
                >
                  <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="text-sm font-semibold text-on-surface dark:text-dark-text">
                        {perm.nome}
                      </span>
                      <Badge variant={infoOrigem.variant}>
                        {infoOrigem.texto}
                      </Badge>
                    </div>
                    <p className="text-xs text-on-surface-variant dark:text-dark-muted">
                      {perm.modulo} · {perm.codigo}
                      {perm.perfis.length > 0
                        ? ` · Perfis: ${perm.perfis.join(", ")}`
                        : ""}
                    </p>
                  </div>

                  <Select
                    value={valorSelect}
                    onChange={(e) => {
                      const v = e.target.value;
                      setExcecoesEdicao((prev) => ({
                        ...prev,
                        [perm.codigo]:
                          v === "conceder" ? true : v === "negar" ? false : null,
                      }));
                    }}
                    className="w-full sm:w-44 shrink-0"
                  >
                    <option value="perfil">Seguir perfil</option>
                    <option value="conceder">Conceder (exceção)</option>
                    <option value="negar">Negar (exceção)</option>
                  </Select>
                </div>
              );
            })}
          </div>
        )}

        <FormActions className="mt-4 border-t border-outline-variant dark:border-dark-border pt-4">
          <Button variant="outline" onClick={() => setUsuarioExcecoesAlvo(null)}>
            Cancelar
          </Button>
          <Button onClick={salvarExcecoes}>Salvar exceções</Button>
        </FormActions>
      </Dialog>

      {/* Modal Criar / Editar Perfil */}
      <Dialog
        open={modalPerfilAberto}
        onClose={() => setModalPerfilAberto(false)}
        title={editandoPerfil ? `Configurar perfil: ${editandoPerfil.nome}` : "Novo perfil"}
        className="max-w-2xl"
      >
        {erroModal && (
          <div className="mb-4">
            <Alert variant="error" message={erroModal} />
          </div>
        )}

        <form
          onSubmit={perfilForm.handleSubmit(onSubmitPerfil)}
          className="flex flex-col gap-4"
          noValidate
        >
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <FormField
              id="p-nome"
              label="Nome do perfil"
              required
              error={perfilForm.formState.errors.nome?.message}
            >
              <Input id="p-nome" {...perfilForm.register("nome")} />
            </FormField>

            <FormField
              id="p-desc"
              label="Descrição"
              error={perfilForm.formState.errors.descricao?.message}
            >
              <Input id="p-desc" {...perfilForm.register("descricao")} />
            </FormField>
          </div>

          {editandoPerfil?.codigo !== "PROPRIETARIO" && (
            <div className="max-h-[45vh] overflow-y-auto flex flex-col gap-3 rounded-lg border border-outline-variant dark:border-dark-border p-3">
              {catalogoPorModulo.map(([modulo, itens]) => (
                <div key={modulo} className="flex flex-col gap-1.5">
                  <h4 className="text-xs font-bold uppercase tracking-wider text-on-surface-variant dark:text-dark-muted">
                    {modulo}
                  </h4>
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-1.5">
                    {itens.map((perm) => {
                      const marcado = permissoesPerfilSelecionadas.includes(perm.codigo);
                      return (
                        <label
                          key={perm.codigo}
                          className="flex items-center gap-2 text-xs cursor-pointer"
                        >
                          <Checkbox
                            checked={marcado}
                            onChange={() => {
                              setPermissoesPerfilSelecionadas((prev) =>
                                marcado
                                  ? prev.filter((c) => c !== perm.codigo)
                                  : [...prev, perm.codigo]
                              );
                            }}
                          />
                          <span>{perm.nome}</span>
                        </label>
                      );
                    })}
                  </div>
                </div>
              ))}
            </div>
          )}

          <FormActions>
            <Button variant="outline" onClick={() => setModalPerfilAberto(false)}>
              Cancelar
            </Button>
            <Button type="submit">Salvar perfil</Button>
          </FormActions>
        </form>
      </Dialog>

      <Toast visible={toastVisible} message={toastMessage} />
    </>
  );
}
