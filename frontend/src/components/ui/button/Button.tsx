import * as React from "react";
import { cva, type VariantProps } from "class-variance-authority";
import { cn } from "@/lib/utils";

const buttonVariants = cva(
  "inline-flex items-center justify-center gap-2 rounded-lg font-semibold transition-colors duration-150 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary dark:focus-visible:ring-topbar-muted disabled:pointer-events-none disabled:opacity-60 active:scale-[0.99] cursor-pointer",
  {
    variants: {
      variant: {
        primary: "bg-primary text-on-primary shadow-sm hover:opacity-90",
        secondary: "bg-secondary text-on-secondary shadow-sm hover:opacity-90",
        outline:
          "border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card text-on-surface dark:text-dark-text hover:bg-surface-container-low dark:hover:bg-dark-card-alt",
        ghost:
          "text-on-surface-variant dark:text-dark-muted hover:bg-surface-container-low dark:hover:bg-dark-card-alt hover:text-on-surface dark:hover:text-dark-text",
      },
      size: {
        sm: "h-9 px-3 text-xs",
        md: "min-h-[44px] px-4 py-2 text-sm",
        icon: "h-9 w-9 p-0",
      },
    },
    defaultVariants: {
      variant: "primary",
      size: "md",
    },
  }
);

export interface ButtonProps
  extends React.ButtonHTMLAttributes<HTMLButtonElement>,
    VariantProps<typeof buttonVariants> {}

export const Button = React.forwardRef<HTMLButtonElement, ButtonProps>(
  ({ className, variant, size, type = "button", ...props }, ref) => (
    <button
      ref={ref}
      type={type}
      className={cn(buttonVariants({ variant, size }), className)}
      {...props}
    />
  )
);
Button.displayName = "Button";
