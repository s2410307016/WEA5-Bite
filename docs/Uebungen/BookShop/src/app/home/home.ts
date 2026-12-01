import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'wea5-home',
  styles: ``,
  template: `
    <div class="ui container">
      <h1>Home</h1>

      <p>Willkommen im WEA5 BookShop</p>

      <a routerLink="../books" class="ui red button">
        Bücherliste ansehen
        <i class="right arrow icon"></i>
      </a>
    </div>
  `,
})
export class Home {}
