import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router } from '@angular/router';
import { of } from 'rxjs';
import { BookRform } from './book-rform';
import { BookStore } from '../shared/book-store';
import { Book } from '../shared/book';

describe('BookRform', () => {
  let component: BookRform;
  let fixture: ComponentFixture<BookRform>;
  let bookStoreSpy: { getBookById: ReturnType<typeof vi.fn>; update: ReturnType<typeof vi.fn> };
  let routerSpy: { navigate: ReturnType<typeof vi.fn> };
  let routeParams: Record<string, string>;

  const existingBook = new Book(
    '1', 'Autor', 'Titel', '9,90', 'Verlag', '2020', 'Beschreibung', 'bild.jpg', '978-3-16-148410-0'
  );

  beforeEach(async () => {
    routeParams = {};

    bookStoreSpy = {
      getBookById: vi.fn().mockReturnValue(of(existingBook)),
      update: vi.fn().mockReturnValue(of({}))
    };
    routerSpy = { navigate: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [BookRform],
      providers: [
        { provide: BookStore, useValue: bookStoreSpy },
        { provide: Router, useValue: routerSpy },
        { provide: ActivatedRoute, useValue: { snapshot: { params: routeParams } } }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(BookRform);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    fixture.detectChanges();

    expect(component).toBeTruthy();
  });

  it('should initialize an empty form when no id is present in the route', () => {
    fixture.detectChanges();

    expect(bookStoreSpy.getBookById).not.toHaveBeenCalled();
    expect(component.myForm().get('title')?.value).toBeNull();
    expect(component.myForm().get('isbn')?.value).toBeNull();
  });

  it('should load the book and populate the form when an id is present in the route', () => {
    routeParams['id'] = '1';

    fixture.detectChanges();

    expect(bookStoreSpy.getBookById).toHaveBeenCalledWith('1');
    expect(component.book()).toBe(existingBook);
    expect(component.myForm().get('title')?.value).toBe('Titel');
    expect(component.myForm().get('isbn')?.value).toBe('978-3-16-148410-0');
  });

  it('should mark the title control as required', () => {
    fixture.detectChanges();

    const title = component.myForm().get('title');
    title?.setValue('');

    expect(title?.hasError('required')).toBe(true);
  });

  it('should mark the isbn control invalid for a malformed isbn', () => {
    fixture.detectChanges();

    const isbn = component.myForm().get('isbn');
    isbn?.setValue('not-an-isbn');

    expect(isbn?.hasError('wea5IsbnValidator')).toBe(true);
  });

  it('should populate errors for dirty, invalid controls', () => {
    fixture.detectChanges();

    const title = component.myForm().get('title');
    title?.setValue('');
    title?.markAsDirty();
    title?.updateValueAndValidity();

    expect(component.errors['title']).toBe('Ein Buchtitel muss angegeben werden');
  });

  it('should not report errors for controls that are not dirty', () => {
    fixture.detectChanges();

    expect(component.errors['title']).toBeUndefined();
  });

  it('should update the book, call bookStore.update and navigate on submit', () => {
    routeParams['id'] = '1';
    fixture.detectChanges();

    component.myForm().patchValue({ title: 'Neuer Titel' });
    component.submitForm();

    expect(bookStoreSpy.update).toHaveBeenCalledTimes(1);
    const savedBook = bookStoreSpy.update.mock.calls[0][0];
    expect(savedBook.title).toBe('Neuer Titel');
    expect(savedBook.id).toBe('1');
    expect(routerSpy.navigate).toHaveBeenCalledWith(
      ['../../books', '1'],
      { relativeTo: expect.anything() }
    );
  });

  it('should unsubscribe from status changes on destroy', () => {
    fixture.detectChanges();

    const sub = (component as any).sub;
    expect(sub.closed).toBe(false);

    fixture.destroy();

    expect(sub.closed).toBe(true);
  });
});
