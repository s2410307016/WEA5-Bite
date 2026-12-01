import { Component, inject, input, OnInit, signal } from '@angular/core';
import { Book } from '../shared/book';
import { BookStore } from '../shared/book-store';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  imports: [],
  selector: 'wea5-book-details',
  styles: ``,
  templateUrl: './book-details.html',
})
export class BookDetails implements OnInit {

  // book = signal<Book>(new Book());

  private readonly bookStore = inject(BookStore);
  id = input.required<string>();

  private readonly bookResource = this.bookStore.bookById(this.id);
  book = this.bookResource.value;

  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);


  ngOnInit(): void {
    // const params = this.route.snapshot.params;
    // this.book.set(this.bookStore.getBookById(params['id']));

    // this.book.set(this.bookStore.getBookById(this.id()));

    // this.bookStore.getBookById(this.id()).subscribe(book => {
    //   this.book.set(book);
    // });
  }
  
  showBookList() {
    this.router.navigateByUrl('/books');
  }

}
