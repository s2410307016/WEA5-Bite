import { Component, computed, inject, input } from '@angular/core';
import { Book } from '../shared/book';
import { BookStore } from '../shared/book-store';

@Component({
  selector: 'a.wea5-book-list-item',
  imports: [],
  templateUrl: './book-list-item.html',
  styles: ``,
})
export class BookListItem {
  book = input.required<Book>();

  private readonly bookStore = inject(BookStore);
  readonly imageUrl = computed(() => this.bookStore.imageUrl(this.book().picture));
}
