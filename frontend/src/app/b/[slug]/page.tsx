"use client";

import { useCallback, useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { RefreshCw, SlidersHorizontal, WifiOff } from "lucide-react";
import {
  agendamentoPublicoService,
  type AgendamentoConfirmado,
  type ClientePublico,
  type ColaboradorPublico,
  type DiaAgenda,
  type EstabelecimentoPublico,
  type ModoAcessoCliente,
  type ServicoPublico,
} from "@/modules/agendamento-publico";
import { CabecalhoPublico } from "@/modules/agendamento-publico/components/CabecalhoPublico";
import { TelaAcessoCliente } from "@/modules/agendamento-publico/components/TelaAcessoCliente";
import { TelaPerfilCliente } from "@/modules/agendamento-publico/components/TelaPerfilCliente";
import { EtapaColaboradores } from "@/modules/agendamento-publico/components/EtapaColaboradores";
import { EtapaServicos } from "@/modules/agendamento-publico/components/EtapaServicos";
import { EtapaDataHorario } from "@/modules/agendamento-publico/components/EtapaDataHorario";
import { EtapaConfirmacao } from "@/modules/agendamento-publico/components/EtapaConfirmacao";
import { TelaSucessoAgendamento } from "@/modules/agendamento-publico/components/TelaSucessoAgendamento";

type PassoFluxo =
  | "acesso"
  | "etapa1"
  | "etapa2"
  | "etapa3"
  | "etapa4"
  | "sucesso"
  | "perfil";

export default function AgendamentoPublicoPage() {
  const params = useParams<{ slug: string }>();
  const slug = params?.slug ?? "empresa-exemplo";

  const [passo, setPasso] = useState<PassoFluxo>("acesso");
  const [passoAntesPerfil, setPassoAntesPerfil] = useState<PassoFluxo>("etapa1");

  // Controles de demonstração (front-end antes do backend de horários)
  const [modoParametro, setModoParametro] =
    useState<ModoAcessoCliente>("auto_cadastro");
  const [simularErroConexao, setSimularErroConexao] = useState(false);
  const [simularHorarioOcupado, setSimularHorarioOcupado] = useState(false);
  const [mostrarControlesDemo, setMostrarControlesDemo] = useState(false);

  // Dados do estabelecimento
  const [estabelecimento, setEstabelecimento] =
    useState<EstabelecimentoPublico | null>(null);
  const [carregandoEstab, setCarregandoEstab] = useState(true);
  const [erroEstab, setErroEstab] = useState<string | null>(null);

  // Cliente autenticado
  const [cliente, setCliente] = useState<ClientePublico | null>(null);

  // Etapa 1: Colaboradores
  const [colaboradores, setColaboradores] = useState<ColaboradorPublico[]>([]);
  const [carregandoColab, setCarregandoColab] = useState(false);
  const [erroColab, setErroColab] = useState<string | null>(null);
  const [colaboradorSelecionado, setColaboradorSelecionado] =
    useState<ColaboradorPublico | null>(null);

  // Etapa 2: Serviços
  const [servicos, setServicos] = useState<ServicoPublico[]>([]);
  const [carregandoServicos, setCarregandoServicos] = useState(false);
  const [erroServicos, setErroServicos] = useState<string | null>(null);
  const [servicosSelecionados, setServicosSelecionados] = useState<
    ServicoPublico[]
  >([]);

  // Etapa 3: Agenda 14 dias
  const [diasAgenda, setDiasAgenda] = useState<DiaAgenda[]>([]);
  const [carregandoAgenda, setCarregandoAgenda] = useState(false);
  const [erroAgenda, setErroAgenda] = useState<string | null>(null);
  const [dataSelecionada, setDataSelecionada] = useState<string | null>(null);
  const [horarioSelecionado, setHorarioSelecionado] = useState<string | null>(
    null
  );

  // Etapa 4: Confirmação
  const [confirmando, setConfirmando] = useState(false);
  const [erroConfirmacao, setErroConfirmacao] = useState<string | null>(null);
  const [horarioOcupadoErro, setHorarioOcupadoErro] = useState(false);

  // Sucesso
  const [agendamentoConfirmado, setAgendamentoConfirmado] =
    useState<AgendamentoConfirmado | null>(null);

  const carregarEstabelecimento = useCallback(async () => {
    setCarregandoEstab(true);
    setErroEstab(null);
    try {
      const dados = await agendamentoPublicoService.obterEstabelecimento(
        slug,
        modoParametro,
        simularErroConexao
      );
      setEstabelecimento(dados);
    } catch (err) {
      setErroEstab(
        err instanceof Error
          ? err.message
          : "Não foi possível carregar o estabelecimento."
      );
    } finally {
      setCarregandoEstab(false);
    }
  }, [slug, modoParametro, simularErroConexao]);

  useEffect(() => {
    carregarEstabelecimento();
  }, [carregarEstabelecimento]);

  const carregarColaboradores = useCallback(async () => {
    setCarregandoColab(true);
    setErroColab(null);
    try {
      const lista = await agendamentoPublicoService.listarColaboradores(
        simularErroConexao
      );
      setColaboradores(lista);
    } catch (err) {
      setErroColab(
        err instanceof Error
          ? err.message
          : "Não foi possível carregar os colaboradores."
      );
    } finally {
      setCarregandoColab(false);
    }
  }, [simularErroConexao]);

  const carregarServicos = useCallback(async () => {
    setCarregandoServicos(true);
    setErroServicos(null);
    try {
      const lista = await agendamentoPublicoService.listarServicos(
        simularErroConexao
      );
      setServicos(lista);
    } catch (err) {
      setErroServicos(
        err instanceof Error
          ? err.message
          : "Não foi possível carregar os serviços."
      );
    } finally {
      setCarregandoServicos(false);
    }
  }, [simularErroConexao]);

  const carregarAgenda = useCallback(
    async (colaboradorId: number) => {
      setCarregandoAgenda(true);
      setErroAgenda(null);
      try {
        const dias = await agendamentoPublicoService.listarAgenda14Dias(
          colaboradorId,
          simularErroConexao
        );
        setDiasAgenda(dias);
        setDataSelecionada((atual) =>
          atual && dias.some((d) => d.dataIso === atual)
            ? atual
            : (dias[0]?.dataIso ?? null)
        );
      } catch (err) {
        setErroAgenda(
          err instanceof Error
            ? err.message
            : "Não foi possível carregar os horários."
        );
      } finally {
        setCarregandoAgenda(false);
      }
    },
    [simularErroConexao]
  );

  function aoAutenticar(clienteAutenticado: ClientePublico) {
    setCliente(clienteAutenticado);
    setPasso("etapa1");
    carregarColaboradores();
  }

  function irParaEtapa2() {
    setPasso("etapa2");
    if (servicos.length === 0) {
      carregarServicos();
    }
  }

  function irParaEtapa3() {
    if (!colaboradorSelecionado) return;
    setPasso("etapa3");
    carregarAgenda(colaboradorSelecionado.id);
  }

  function alternarServico(servico: ServicoPublico) {
    setServicosSelecionados((prev) => {
      const existe = prev.some((s) => s.id === servico.id);
      return existe ? prev.filter((s) => s.id !== servico.id) : [...prev, servico];
    });
  }

  async function aoConfirmarAgendamento(dados: {
    nome: string;
    celular: string;
    observacao?: string;
  }) {
    if (
      !estabelecimento ||
      !colaboradorSelecionado ||
      servicosSelecionados.length === 0 ||
      !dataSelecionada ||
      !horarioSelecionado
    ) {
      return;
    }

    setConfirmando(true);
    setErroConfirmacao(null);
    setHorarioOcupadoErro(false);

    try {
      const confirmado = await agendamentoPublicoService.confirmarAgendamento({
        estabelecimento,
        colaborador: colaboradorSelecionado,
        servicos: servicosSelecionados,
        dataIso: dataSelecionada,
        horario: horarioSelecionado,
        clienteNome: dados.nome,
        clienteCelular: dados.celular,
        observacao: dados.observacao,
        simularHorarioOcupado,
        simularErro: simularErroConexao,
      });

      if (cliente && !cliente.nome) {
        setCliente({ ...cliente, nome: dados.nome });
      }

      setAgendamentoConfirmado(confirmado);
      setPasso("sucesso");
    } catch (err) {
      if (err instanceof Error && err.message === "HORARIO_OCUPADO") {
        setHorarioOcupadoErro(true);
      } else {
        setErroConfirmacao(
          err instanceof Error
            ? err.message
            : "Erro de conexão ao confirmar o agendamento."
        );
      }
    } finally {
      setConfirmando(false);
    }
  }

  function reiniciarParaReagendar() {
    setHorarioSelecionado(null);
    setAgendamentoConfirmado(null);
    setErroConfirmacao(null);
    setHorarioOcupadoErro(false);
    setPasso("etapa1");
    carregarColaboradores();
  }

  const diaAtualSelecionado =
    diasAgenda.find((d) => d.dataIso === dataSelecionada) ?? null;

  return (
    <div className="min-h-dvh bg-background dark:bg-dark-bg text-on-background dark:text-dark-text">
      {estabelecimento && (
        <CabecalhoPublico
          estabelecimento={estabelecimento}
          mostrarPerfil={Boolean(cliente) && passo !== "perfil"}
          onAbrirPerfil={() => {
            setPassoAntesPerfil(passo);
            setPasso("perfil");
          }}
        />
      )}

      <main className="mx-auto w-full max-w-[480px] px-4 py-6">
        {carregandoEstab && (
          <div className="flex flex-col gap-4" aria-label="Carregando página">
            <div className="h-8 w-48 rounded-xl bg-surface-container dark:bg-dark-card animate-pulse" />
            <div className="h-56 w-full rounded-2xl bg-surface-container dark:bg-dark-card animate-pulse" />
          </div>
        )}

        {!carregandoEstab && erroEstab && (
          <div className="flex flex-col items-center gap-3 rounded-2xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card p-6 text-center shadow-sm">
            <div className="flex h-12 w-12 items-center justify-center rounded-full bg-secondary-container text-on-secondary-container">
              <WifiOff className="h-6 w-6" aria-hidden="true" />
            </div>
            <p className="text-sm font-semibold">{erroEstab}</p>
            <button
              type="button"
              onClick={carregarEstabelecimento}
              className="inline-flex min-h-[44px] items-center gap-2 rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card-alt px-4 text-sm font-semibold cursor-pointer"
            >
              <RefreshCw className="h-4 w-4" aria-hidden="true" />
              <span>Tentar novamente</span>
            </button>
          </div>
        )}

        {!carregandoEstab && estabelecimento && (
          <>
            {passo === "acesso" && (
              <TelaAcessoCliente
                nomeEstabelecimento={estabelecimento.nome}
                modoAcesso={modoParametro}
                simularErro={simularErroConexao}
                onAutenticado={aoAutenticar}
              />
            )}

            {passo === "perfil" && cliente && (
              <TelaPerfilCliente
                cliente={cliente}
                onAtualizado={(atualizado) => setCliente(atualizado)}
                onVoltar={() => setPasso(passoAntesPerfil)}
              />
            )}

            {passo === "etapa1" && (
              <EtapaColaboradores
                colaboradores={colaboradores}
                carregando={carregandoColab}
                erro={erroColab}
                selecionado={colaboradorSelecionado}
                onSelecionar={(c) => {
                  setColaboradorSelecionado(c);
                  setHorarioSelecionado(null);
                }}
                onTentarNovamente={carregarColaboradores}
                onVoltar={() => setPasso("acesso")}
                onContinuar={irParaEtapa2}
              />
            )}

            {passo === "etapa2" && (
              <EtapaServicos
                servicos={servicos}
                carregando={carregandoServicos}
                erro={erroServicos}
                selecionados={servicosSelecionados}
                onAlternarServico={alternarServico}
                onTentarNovamente={carregarServicos}
                onVoltar={() => setPasso("etapa1")}
                onContinuar={irParaEtapa3}
              />
            )}

            {passo === "etapa3" && (
              <EtapaDataHorario
                dias={diasAgenda}
                carregando={carregandoAgenda}
                erro={erroAgenda}
                dataSelecionada={dataSelecionada}
                horarioSelecionado={horarioSelecionado}
                onSelecionarDia={(dataIso) => {
                  setDataSelecionada(dataIso);
                  setHorarioSelecionado(null);
                }}
                onSelecionarHorario={(hora) => {
                  setHorarioSelecionado(hora);
                  setHorarioOcupadoErro(false);
                }}
                onTentarNovamente={() =>
                  colaboradorSelecionado && carregarAgenda(colaboradorSelecionado.id)
                }
                onVoltar={() => setPasso("etapa2")}
                onContinuar={() => setPasso("etapa4")}
              />
            )}

            {passo === "etapa4" &&
              colaboradorSelecionado &&
              diaAtualSelecionado &&
              horarioSelecionado && (
                <EtapaConfirmacao
                  estabelecimento={estabelecimento}
                  colaborador={colaboradorSelecionado}
                  servicos={servicosSelecionados}
                  dia={diaAtualSelecionado}
                  horario={horarioSelecionado}
                  nomeInicial={cliente?.nome ?? ""}
                  celularInicial={cliente?.celular ?? ""}
                  confirmando={confirmando}
                  erroConexao={erroConfirmacao}
                  horarioOcupado={horarioOcupadoErro}
                  onTrocarHorarioSugerido={(novoHorario) => {
                    setHorarioSelecionado(novoHorario);
                    setHorarioOcupadoErro(false);
                    setSimularHorarioOcupado(false);
                  }}
                  onVoltar={() => setPasso("etapa3")}
                  onConfirmar={aoConfirmarAgendamento}
                />
              )}

            {passo === "sucesso" && agendamentoConfirmado && (
              <TelaSucessoAgendamento
                agendamento={agendamentoConfirmado}
                onReagendarOuCancelar={reiniciarParaReagendar}
              />
            )}

            {/* Painel discreto para testar parâmetros e estados extras no front-end */}
            <div className="mt-10 border-t border-outline-variant dark:border-dark-border pt-4">
              <button
                type="button"
                onClick={() => setMostrarControlesDemo((prev) => !prev)}
                className="inline-flex items-center gap-1.5 text-xs font-medium text-on-surface-variant dark:text-dark-muted hover:text-on-surface cursor-pointer"
              >
                <SlidersHorizontal className="h-3.5 w-3.5" aria-hidden="true" />
                <span>Simulação de parâmetros e estados (Front-end)</span>
              </button>

              {mostrarControlesDemo && (
                <div className="mt-3 flex flex-col gap-2.5 rounded-xl border border-outline-variant dark:border-dark-border bg-surface-container-low dark:bg-dark-card p-3.5 text-xs">
                  <div className="flex flex-col gap-1">
                    <span className="font-semibold text-on-surface dark:text-dark-text">
                      Parâmetro de acesso do cliente:
                    </span>
                    <div className="flex flex-wrap gap-2">
                      <button
                        type="button"
                        onClick={() => setModoParametro("auto_cadastro")}
                        className={`rounded-lg px-2.5 py-1.5 font-medium cursor-pointer ${
                          modoParametro === "auto_cadastro"
                            ? "bg-primary text-on-primary"
                            : "bg-surface dark:bg-dark-card-alt text-on-surface dark:text-dark-text"
                        }`}
                      >
                        Auto-cadastro (número + senha)
                      </button>
                      <button
                        type="button"
                        onClick={() => setModoParametro("somente_cadastrados")}
                        className={`rounded-lg px-2.5 py-1.5 font-medium cursor-pointer ${
                          modoParametro === "somente_cadastrados"
                            ? "bg-primary text-on-primary"
                            : "bg-surface dark:bg-dark-card-alt text-on-surface dark:text-dark-text"
                        }`}
                      >
                        Somente cadastrados
                      </button>
                    </div>
                  </div>

                  <label className="flex items-center gap-2 cursor-pointer">
                    <input
                      type="checkbox"
                      checked={simularErroConexao}
                      onChange={(e) => setSimularErroConexao(e.target.checked)}
                    />
                    <span>Simular erro de conexão</span>
                  </label>

                  <label className="flex items-center gap-2 cursor-pointer">
                    <input
                      type="checkbox"
                      checked={simularHorarioOcupado}
                      onChange={(e) => setSimularHorarioOcupado(e.target.checked)}
                    />
                    <span>Simular horário ocupado ao confirmar</span>
                  </label>
                </div>
              )}
            </div>
          </>
        )}
      </main>
    </div>
  );
}
