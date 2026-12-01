import { Component, inject } from '@angular/core';
import { RestaurantService } from '../restaurant-service';
import { RestaurantListItem } from '../restaurant-list-item/restaurant-list-item';

@Component({
  imports: [RestaurantListItem],
  selector: 'bite-restaurant-overview',
  styleUrl: './restaurant-overview.css',
  templateUrl: './restaurant-overview.html',
})
export class RestaurantOverview {
  private readonly restaurantService = inject(RestaurantService);
  private readonly restaurantsResource = this.restaurantService.allRestaurants();

  restaurants = this.restaurantsResource.value;
  isLoading = this.restaurantsResource.isLoading;
  error = this.restaurantsResource.error;
}
