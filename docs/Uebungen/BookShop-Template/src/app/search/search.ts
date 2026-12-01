import { Component, debounced, inject, output, signal } from '@angular/core';
import { BookStore } from '../shared/book-store';
import { Book } from '../shared/book';

@Component({
  selector: 'wea5-search',
  imports: [],
  templateUrl: './search.html',
  styles: ``,
})
export class Search {
  private readonly bookStore = inject(BookStore);

  readonly bookSelected = output<Book>();
  // readonly foundBooks = signal<Book[]>([]);

  readonly searchTerm = signal('');

  private readonly debouncedTerm = debounced(this.searchTerm, 500);

  private readonly searchResource = 
    this.bookStore.searchBooks(this.debouncedTerm.value);
  readonly foundBooks = this.searchResource.value;
  readonly isLoading = this.searchResource.isLoading;
}
