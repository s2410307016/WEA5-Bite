import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Search } from "../search/search";
import { Book } from '../shared/book';

@Component({
  selector: 'wea5-home',
  imports: [RouterLink, Search],
  template: `
    <div class="ui container two column grid">
      <div class="ui container column">
        <h1>Home</h1>
          
        <p>Willkommen im WEA5 BookShop.</p>
          
        <a routerLink="../books" class="ui red button">
          Buchliste ansehen
          <i class="right arrow icon"></i>
        </a>
      </div>
      
      <!-- START_SEARCH_INTEGRATION -->
      <wea5-search (bookSelected)="bookSelected($event)" class="column" />

    </div>
  `,
  styles: ``,
})
export class Home {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  bookSelected(book: Book) {
    this.router.navigate(['../books', book.id], { relativeTo: this.route });
  }
}
