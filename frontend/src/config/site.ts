export const siteConfig = {
  name: "Agenda ERP",
  description: "Gestão e Agendamentos",
  apiBaseUrl: process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5000",
  defaultPrimaryColor: "#163A66",
} as const;
