import type { Metadata } from "next";
import { Inter, Source_Code_Pro } from "next/font/google";
import { AppProviders } from "@/components/providers/AppProviders";
import "./globals.css";

const inter = Inter({
  subsets: ["latin"],
  weight: ["400", "500", "600", "700"],
  variable: "--font-inter",
});

const sourceCodePro = Source_Code_Pro({
  subsets: ["latin"],
  weight: ["500"],
  variable: "--font-source-code-pro",
});

export const metadata: Metadata = {
  title: "Início — Barber ERP",
  description: "Gestão para Barbearias",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html
      lang="pt-BR"
      suppressHydrationWarning
      className={`${inter.variable} ${sourceCodePro.variable}`}
    >
      <body className="bg-background dark:bg-dark-bg text-on-background dark:text-dark-text antialiased">
        <AppProviders>{children}</AppProviders>
      </body>
    </html>
  );
}
