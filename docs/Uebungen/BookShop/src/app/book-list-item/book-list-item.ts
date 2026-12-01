import { Component, input } from '@angular/core';
import { Book } from '../shared/book';

@Component({
  imports: [],
  selector: 'a.wea5-book-list-item',
  styles: ``,
  templateUrl: './book-list-item.html',
})
export class BookListItem {

  book = input.required<Book>();

}
