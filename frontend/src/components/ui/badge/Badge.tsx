import * as React from "react";
import { cva, type VariantProps } from "class-variance-authority";
import { cn } from "@/lib/utils";

const badgeVariants = cva(
  "inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-xs font-semibold",
  {
    variants: {
      variant: {
        default:
          "bg-primary-container dark:bg-dark-card-alt text-on-primary-container dark:text-dark-text",
        confirmed:
          "bg-confirmed-container dark:bg-confirmed/20 text-on-confirmed-container dark:text-emerald-200",
        pending:
          "bg-pending-container dark:bg-pending/20 text-on-pending-container dark:text-amber-200",
        cancelled:
          "bg-cancelled-container dark:bg-cancelled/30 text-on-cancelled-container dark:text-rose-200",
      },
    },
    defaultVariants: {
      variant: "default",
    },
  }
);

export interface BadgeProps
  extends React.HTMLAttributes<HTMLSpanElement>,
    VariantProps<typeof badgeVariants> {}

export function Badge({ className, variant, ...props }: BadgeProps) {
  return <span className={cn(badgeVariants({ variant }), className)} {...props} />;
}
