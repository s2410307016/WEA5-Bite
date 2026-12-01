import { Routes } from '@angular/router';
import { RestaurantOverview } from './restaurants/restaurant-overview/restaurant-overview';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'restaurants',
    pathMatch: 'full'
  },
  {
    path: 'restaurants',
    component: RestaurantOverview
  },
  {
    path: '**',
    redirectTo: 'restaurants'
  }
];
