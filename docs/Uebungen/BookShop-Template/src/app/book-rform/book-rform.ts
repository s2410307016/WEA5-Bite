import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Book } from '../shared/book';
import { ActivatedRoute, Router } from '@angular/router';
import { BookStore } from '../shared/book-store';
import { isbnValidator } from '../shared/isbn-validator';
import { BookRFormErrorMessages } from './book-rform-error-messages';
import { Subscription } from 'rxjs';

@Component({
  selector: 'wea5-book-rform',
  imports: [ReactiveFormsModule],
  templateUrl: './book-rform.html',
  styles: ``
})
export class BookRform implements OnInit, OnDestroy {

  myForm = signal<FormGroup>(new FormGroup({}));
  book = signal<Book>(new Book());
  errors: { [key: string]: string } = {};

  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly bookStore = inject(BookStore);

  private sub?: Subscription;

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (id) {
      this.bookStore.getBookById(id)
        .subscribe(book => {
          this.book.set(book);
          this.initForm();
        });
    }
    this.initForm();
  }

  ngOnDestroy(): void {
    if (this.sub) {
      this.sub.unsubscribe();
    }
  }

  initForm() {
    this.myForm.set(this.fb.group({
      title: [this.book().title, Validators.required],
      publisher: this.book().publisher,
      description: this.book().description,
      author: this.book().author,
      year: this.book().year,
      price: this.book().price,
      picture: this.book().picture,
      isbn: [this.book().isbn, [Validators.required, isbnValidator()]]
    }));

    this.sub = this.myForm()?.statusChanges
      .subscribe(() => this.updateErrorMessages());
  }

  submitForm() {
    const book = Object.assign(this.book(), this.myForm()?.value);

    this.bookStore.update(book).subscribe(res => {
      this.router.navigate(['../../books', book.id],
        { relativeTo: this.route }
      );
    });
  }

  updateErrorMessages() {
    this.errors = {};

    for (const message of BookRFormErrorMessages) {
      const control = this.myForm()?.get(message.forControl);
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
