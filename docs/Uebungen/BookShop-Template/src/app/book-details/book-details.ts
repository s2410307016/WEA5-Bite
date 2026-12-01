import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { Book } from '../shared/book';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { BookStore } from '../shared/book-store';

@Component({
  selector: 'wea5-book-details',
  imports: [RouterLink],
  templateUrl: './book-details.html',
  styles: ``,
})
export class BookDetails {

  private readonly router = inject(Router);
  private readonly bookStore = inject(BookStore);
  private readonly activatedRoute = inject(ActivatedRoute);

  readonly imageUrl = computed(() => this.bookStore.imageUrl(this.book().picture));

  id = input.required<string>();

  private readonly bookResource = this.bookStore.bookById(this.id);
  book = this.bookResource.value;

  shoppingCart = signal<Array<Book>>([]);
  totalPrice = computed(() => {
    let sum = 0.0;
    for (const book of this.shoppingCart()) {
      if (book.price) {
        sum += Number(book.price);
      }
    }
    return sum;
  });

  addToShoppingCart() {
    const data = localStorage.getItem('WEA5.shoppingCart') || '[]';
    const items = JSON.parse(data);

    items.push(this.book().id);
    this.shoppingCart.set([this.book(), ...this.shoppingCart()]);
    localStorage.setItem('WEA5.shoppingCart', JSON.stringify(items));
  }

  showBookList() {
    this.router.navigateByUrl("/books");
  }
}
