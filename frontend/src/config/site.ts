export const siteConfig = {
  name: "Barber ERP",
  description: "Gestão para Barbearias",
  apiBaseUrl: process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5000",
  defaultPrimaryColor: "#163A66",
} as const;
