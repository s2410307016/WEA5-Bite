import { Component, inject, signal } from '@angular/core';
import { Book } from '../shared/book';
import { BookListItem } from '../book-list-item/book-list-item';
import { Rating } from "../rating/rating";
import { BookStore } from '../shared/book-store';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'wea5-book-list',
  imports: [BookListItem, Rating, RouterLink],
  templateUrl: './book-list.html',
  styles: ``,
})
export class BookList {
  ratingEnabled = signal<boolean>(true);

  private readonly bookStore = inject(BookStore);
  private readonly booksResource = this.bookStore.allBooks();
  books = this.booksResource.value;
  isLoading = this.booksResource.isLoading;

  ratingChanged(rating: number, changed: Book) {
    this.books.update(books =>
      books
        .map(book => (book === changed ? { ...book, rating } : book))
        .sort((a, b) => b.rating - a.rating)
    );
  }

}
