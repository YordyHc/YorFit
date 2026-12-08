import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Pagination } from './pagination';

describe('Pagination', () => {
  let component: Pagination;
  let fixture: ComponentFixture<Pagination>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Pagination],
    }).compileComponents();

    fixture = TestBed.createComponent(Pagination);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('pagination', { pageIndex: 0, pageSize: 10 });
    fixture.componentRef.setInput('total', 0);
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('keeps the page index valid when there are no results', () => {
    const emittedPages: number[] = [];
    component.paginationChange.subscribe((pagination) => emittedPages.push(pagination.pageIndex));

    component.lastPage();

    expect(emittedPages).toEqual([0]);
  });
});
