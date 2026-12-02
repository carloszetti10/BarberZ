import * as React from "react";
import { cn } from "@/lib/utils";

export function PageContainer({
  className,
  children,
}: {
  className?: string;
  children: React.ReactNode;
}) {
  return (
    <main
      className={cn(
        "flex-1 p-4 lg:p-8 pb-24 flex flex-col gap-6 max-w-6xl mx-auto w-full min-w-0",
        className
      )}
    >
      {children}
    </main>
  );
}
