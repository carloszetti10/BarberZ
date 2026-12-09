// Tipos simples dos cadastros base da Etapa 1 (apenas Frontend, sem backend ainda).

// Representa um cliente da empresa (equivalente a tabela "cliente").
export interface Cliente {
  id: number; // Identificador unico do cliente
  nome: string; // Nome completo do cliente
  telefone: string; // Telefone/WhatsApp apenas com digitos (ex: 5563999990000)
  email: string; // E-mail opcional
  dataNascimento: string; // Data de nascimento no formato YYYY-MM-DD (opcional)
  observacao: string; // Observacoes internas da equipe
  ativo: boolean; // Define se o cliente pode fazer novos agendamentos
}

// Representa um profissional que atende na empresa (equivalente a tabela "profissional").
export interface Profissional {
  id: number; // Identificador unico do profissional
  nome: string; // Nome exibido na agenda e no link publico
  telefone: string; // Telefone de contato (opcional)
  fotoUrl: string; // URL da foto exibida no agendamento online (opcional)
  aceitaAgendamentoOnline: boolean; // Se aparece para o cliente final na pagina publica
  ativo: boolean; // Define se o profissional esta ativo no sistema
}

// Representa um servico oferecido pela empresa (equivalente a tabela "servico").
export interface Servico {
  id: number; // Identificador unico do servico
  nome: string; // Nome do servico (ex: Corte masculino)
  descricao: string; // Descricao curta do servico (opcional)
  duracaoMinutos: number; // Duracao em minutos (maior que zero)
  valor: number; // Preco atual em reais
  permiteAgendamentoOnline: boolean; // Se aparece na pagina publica
  ativo: boolean; // Define se o servico esta disponivel para novos agendamentos
}

// Representa os dados da empresa e configuracoes gerais da agenda (equivalente a tabela "empresa").
export interface ConfiguracaoEmpresa {
  nome: string; // Nome da empresa/estabelecimento
  slug: string; // Slug da URL publica (ex: studio-exemplo)
  documento: string; // CPF ou CNPJ (opcional)
  telefone: string; // Telefone de contato da empresa
  email: string; // E-mail de contato da empresa
  cep: string; // CEP do endereco
  logradouro: string; // Rua ou avenida
  numero: string; // Numero do endereco
  complemento: string; // Complemento (opcional)
  bairro: string; // Bairro
  cidade: string; // Cidade
  uf: string; // Sigla do estado (2 letras)
  fusoHorario: string; // Fuso horario IANA (ex: America/Araguaina)
  intervaloAgendamentoMinutos: 15 | 20 | 30; // Grade de horarios (15, 20 ou 30)
  diasAntecedenciaAgendamento: number; // Maximo de dias a frente (inicial: 30)
  minutosAntecedenciaMinima: number; // Antecedencia minima em minutos (inicial: 60)
  ativa: boolean; // Se a empresa esta ativa
}
