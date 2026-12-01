import { httpResource } from '@angular/common/http';
import { Service } from '@angular/core';
import { RestaurantDto } from './restaurant';
import { environment } from '../../environments/environment';

@Service()
export class RestaurantService {
  private readonly apiUrl = `${environment.server}/restaurants`;

  allRestaurants() {
    return httpResource<RestaurantDto[]>(
      () => this.apiUrl,
      { defaultValue: [] }
    );
  }
}
