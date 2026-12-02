"use client";

import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useState,
  type ReactNode,
} from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { applyPrimaryColor, defaultPrimaryColor } from "@/lib/theme";

interface ThemeContextValue {
  isDark: boolean;
  toggleTheme: () => void;
  corPrimaria: string;
  setCorPrimaria: (cor?: string | null) => void;
}

const ThemeContext = createContext<ThemeContextValue | null>(null);

export function useTheme(): ThemeContextValue {
  const ctx = useContext(ThemeContext);
  if (!ctx) {
    throw new Error("useTheme deve ser utilizado dentro de AppProviders.");
  }
  return ctx;
}

export function AppProviders({ children }: { children: ReactNode }) {
  const [queryClient] = useState(
    () =>
      new QueryClient({
        defaultOptions: {
          queries: {
            staleTime: 60 * 1000,
            refetchOnWindowFocus: false,
          },
        },
      })
  );

  const [isDark, setIsDark] = useState(false);
  const [corPrimaria, setCorPrimariaState] = useState(defaultPrimaryColor);

  useEffect(() => {
    const savedTheme = window.localStorage.getItem("barber_tema");
    const dark = savedTheme === "dark";
    document.documentElement.classList.toggle("dark", dark);
    setIsDark(dark);

    const savedColor = window.localStorage.getItem("barber_cor_primaria");
    setCorPrimariaState(applyPrimaryColor(savedColor));
  }, []);

  const toggleTheme = useCallback(() => {
    setIsDark((prev) => {
      const next = !prev;
      document.documentElement.classList.toggle("dark", next);
      window.localStorage.setItem("barber_tema", next ? "dark" : "light");
      return next;
    });
  }, []);

  const setCorPrimaria = useCallback((cor?: string | null) => {
    const applied = applyPrimaryColor(cor);
    setCorPrimariaState(applied);
    if (cor) {
      window.localStorage.setItem("barber_cor_primaria", applied);
    } else {
      window.localStorage.removeItem("barber_cor_primaria");
    }
  }, []);

  return (
    <QueryClientProvider client={queryClient}>
      <ThemeContext.Provider
        value={{ isDark, toggleTheme, corPrimaria, setCorPrimaria }}
      >
        {children}
      </ThemeContext.Provider>
    </QueryClientProvider>
  );
}
