import { Component, input } from '@angular/core';
import { RestaurantDto } from '../restaurant';

@Component({
  imports: [],
  selector: 'bite-restaurant-list-item',
  styleUrl: './restaurant-list-item.css',
  templateUrl: './restaurant-list-item.html',
})
export class RestaurantListItem {
  restaurant = input.required<RestaurantDto>();
}
