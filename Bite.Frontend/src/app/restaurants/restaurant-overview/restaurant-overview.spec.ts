import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RestaurantOverview } from './restaurant-overview';

describe('RestaurantOverview', () => {
  let component: RestaurantOverview;
  let fixture: ComponentFixture<RestaurantOverview>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RestaurantOverview],
    }).compileComponents();

    fixture = TestBed.createComponent(RestaurantOverview);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
