import { Component, inject, OnInit, signal } from '@angular/core';
import { Book } from '../shared/book';
import { BookListItem } from '../book-list-item/book-list-item';
import { Rating } from '../rating/rating';
import { BookStore } from '../shared/book-store';
import { RouterLink } from '@angular/router';

@Component({
  imports: [BookListItem, Rating, RouterLink],
  selector: 'wea5-book-list',
  styles: ``,
  templateUrl: './book-list.html',
})
export class BookList implements OnInit {

  // books = signal<Book[]>([]);
  private readonly bookStore = inject(BookStore);

  ratingEnabled = signal<boolean>(false);

  private readonly booksResource = this.bookStore.allBooks();
  isLoading = this.booksResource.isLoading;
  books = this.booksResource.value;

  ngOnInit(): void {
    // this.books.set(this.bookStore.getAll());
    // this.bookStore.getAll().subscribe(books => {
    //   this.books.set(books);
    // }); 
  }

  ratingChanged(rating: number, changed: Book) {
    this.books.update(books => {
      return books.map(book => (book === changed ? {...book, rating} : book))
        .sort((a, b) => b.rating - a.rating);
    });
  }



}
