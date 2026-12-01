import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'wea5-root',
  styles: [],
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('BookShop');
}
