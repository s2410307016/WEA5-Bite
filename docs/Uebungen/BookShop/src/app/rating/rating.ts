import { Component, computed, input, output } from '@angular/core';

@Component({
  imports: [],
  selector: 'wea5-rating',
  styles: ``,
  templateUrl: './rating.html',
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
