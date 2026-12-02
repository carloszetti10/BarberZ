import * as React from "react";
import { cn } from "@/lib/utils";
import { EmptyState } from "@/components/feedback/EmptyState";

export interface DataTableColumn<T> {
  key: string;
  header: string;
  render: (item: T) => React.ReactNode;
  className?: string;
}

export interface DataTableProps<T> {
  columns: DataTableColumn<T>[];
  data: T[];
  keyExtractor: (item: T) => string | number;
  emptyTitle?: string;
  className?: string;
}

export function DataTable<T>({
  columns,
  data,
  keyExtractor,
  emptyTitle,
  className,
}: DataTableProps<T>) {
  if (data.length === 0) {
    return <EmptyState title={emptyTitle} />;
  }

  return (
    <div
      className={cn(
        "w-full overflow-x-auto rounded-xl border border-outline-variant dark:border-dark-border bg-surface dark:bg-dark-card",
        className
      )}
    >
      <table className="w-full border-collapse text-left text-sm">
        <thead className="border-b border-outline-variant dark:border-dark-border bg-surface-container-low dark:bg-dark-card-alt text-xs font-semibold text-on-surface-variant dark:text-dark-muted">
          <tr>
            {columns.map((col) => (
              <th key={col.key} className={cn("px-4 py-3", col.className)}>
                {col.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y divide-outline-variant dark:divide-dark-border">
          {data.map((item) => (
            <tr
              key={keyExtractor(item)}
              className="hover:bg-surface-container-low dark:hover:bg-dark-card-alt/60 transition-colors"
            >
              {columns.map((col) => (
                <td key={col.key} className={cn("px-4 py-3", col.className)}>
                  {col.render(item)}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
