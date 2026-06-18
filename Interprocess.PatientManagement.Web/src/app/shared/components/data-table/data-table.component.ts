import { Component, input, signal, computed, OnChanges } from '@angular/core';
import { TableColumn, TableAction } from '../../interfaces/table.interface';

@Component({
  selector: 'app-data-table',
  standalone: true,
  templateUrl: './data-table.component.html',
  styleUrl: './data-table.component.scss'
})
export class DataTableComponent implements OnChanges {
  columns = input.required<TableColumn[]>();
  data = input.required<unknown[]>();
  actions = input<TableAction[]>([]);
  loading = input(false);
  pageSize = input(10);

  private readonly currentPage = signal(1);

  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.data().length / this.pageSize())));
  readonly page = computed(() => Math.min(this.currentPage(), this.totalPages()));

  readonly pagedData = computed(() => {
    const start = (this.page() - 1) * this.pageSize();
    return this.data().slice(start, start + this.pageSize());
  });

  readonly pages = computed(() =>
    Array.from({ length: this.totalPages() }, (_, i) => i + 1)
  );

  ngOnChanges(): void {
    this.currentPage.set(1);
  }

  goToPage(p: number): void {
    if (p >= 1 && p <= this.totalPages()) this.currentPage.set(p);
  }

  getCellValue(row: unknown, col: TableColumn): string {
    const r = row as Record<string, unknown>;
    const val = r[col.key];
    if (col.format) return col.format(val, row);
    return val !== null && val !== undefined ? String(val) : '—';
  }
}
