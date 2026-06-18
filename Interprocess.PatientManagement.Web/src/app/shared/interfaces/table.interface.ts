export interface TableColumn {
  key: string;
  label: string;
  format?: (value: unknown, row: unknown) => string;
  class?: string;
}

export interface TableAction {
  label: string;
  class?: string;
  visible?: (row: unknown) => boolean;
  handler: (row: unknown) => void;
}
