"use client";

import { useQuery } from "@tanstack/react-query";
import { dashboardService } from "../services/dashboardService";

export const dashboardQueryKey = ["dashboard", "resumo"] as const;

export function useDashboard() {
  return useQuery({
    queryKey: dashboardQueryKey,
    queryFn: () => dashboardService.obterResumo(),
  });
}
