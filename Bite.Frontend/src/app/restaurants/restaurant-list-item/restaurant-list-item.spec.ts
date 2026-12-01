import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RestaurantListItem } from './restaurant-list-item';

describe('RestaurantListItem', () => {
  let component: RestaurantListItem;
  let fixture: ComponentFixture<RestaurantListItem>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RestaurantListItem],
    }).compileComponents();

    fixture = TestBed.createComponent(RestaurantListItem);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
