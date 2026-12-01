import { Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'wea5-rating',
  imports: [],
  templateUrl: './rating.html',
  styles: ``,
})
export class Rating {
  maxRating = input<number>(5);
  rating = input<number>(0);

  ratingChanged = output<number>();

  ratings = computed(() => {
    const ratings = [];
    for (let i = 1; i <= this.maxRating(); i++) {
      ratings.push(i);
    }
    return ratings;
  });

  rate(rating: number) {
    this.ratingChanged.emit(rating);
  }
}
