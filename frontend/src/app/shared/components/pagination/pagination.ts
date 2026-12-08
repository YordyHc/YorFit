import { Component, input, output } from '@angular/core';

import type { PaginationState } from '@tanstack/angular-table';

@Component({
  selector: 'app-pagination',
  standalone: true,
  templateUrl: './pagination.html',
})
export class Pagination {
  pagination = input.required<PaginationState>();

  total = input.required<number>();

  paginationChange = output<PaginationState>();

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.total() / this.pagination().pageSize));
  }

  get currentPage(): number {
    return this.pagination().pageIndex + 1;
  }

  get startRecord(): number {
    if (this.total() === 0) return 0;

    return this.pagination().pageIndex * this.pagination().pageSize + 1;
  }

  get endRecord(): number {
    return Math.min(this.currentPage * this.pagination().pageSize, this.total());
  }

  previousPage(): void {
    if (this.pagination().pageIndex > 0) {
      this.updatePage(this.pagination().pageIndex - 1);
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.updatePage(this.pagination().pageIndex + 1);
    }
  }

  firstPage(): void {
    this.updatePage(0);
  }

  lastPage(): void {
    this.updatePage(Math.max(this.totalPages - 1, 0));
  }

  changePageSize(event: Event): void {
    const pageSize = Number((event.target as HTMLSelectElement).value);

    this.paginationChange.emit({
      pageIndex: 0,
      pageSize,
    });
  }

  private updatePage(pageIndex: number): void {
    this.paginationChange.emit({
      ...this.pagination(),
      pageIndex: Math.max(0, Math.min(pageIndex, this.totalPages - 1)),
    });
  }
}
