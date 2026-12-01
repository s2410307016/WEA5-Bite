import { AfterViewInit, Component, DestroyRef, inject, viewChild } from '@angular/core';
import { BookFormErrorMessages } from './book-form-error-messages';
import { Book } from '../shared/book';
import { BookStore } from '../shared/book-store';
import { FormsModule, NgForm } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { IsbnValidator } from '../shared/isbn-validator';

@Component({
  selector: 'wea5-book-form',
  imports: [FormsModule, IsbnValidator],
  templateUrl: './book-form.html',
  styles: ``,
})
export class BookForm implements AfterViewInit {

  book = new Book();

  private readonly myForm = viewChild<NgForm>('myForm');
  private readonly bookStore = inject(BookStore);
  private readonly destroyRef = inject(DestroyRef);
  errors: { [key: string]: string } = {};

  ngAfterViewInit() {
    this.myForm()?.statusChanges?.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.updateErrorMessages());
    this.updateErrorMessages();
  }

  submitForm() {
    this.book.author = this.myForm()?.value.author;

    this.bookStore.save(this.book).subscribe(res => {
      this.book = new Book();
      this.myForm()?.reset();
    });
  }

  updateErrorMessages() {
    this.errors = {};
    for (const message of BookFormErrorMessages) {
      const control = this.myForm()?.form.get(message.forControl) || { dirty: false, invalid: false, errors: [] };

      if (control &&
        control.dirty &&
        control.invalid &&
        control.errors != null &&
        control.errors[message.forValidator] &&
        !this.errors[message.forControl]) {
        this.errors[message.forControl] = message.text;
      }
    }
  }

}
