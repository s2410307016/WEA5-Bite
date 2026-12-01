import { form, required, validate, FormField, FormRoot } from '@angular/forms/signals';
import { Component, inject, input, linkedSignal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { BookStore } from '../shared/book-store';
import { Book } from '../shared/book';
import { ISBN_REGEXP } from '../shared/isbn-validator';

@Component({
  selector: 'wea5-book-sform',
  imports: [FormField, FormRoot],
  templateUrl: './book-sform.html',
})
export class BookSform {
  readonly id = input.required<string>();

  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly bookStore = inject(BookStore);

  private readonly bookResource = this.bookStore.bookById(this.id);

  // linkedSignal: editierbare Kopie, die sich zurücksetzt, sobald ein neues
  // Buch geladen wird. 
  private readonly model = linkedSignal(() => {
    const b = this.bookResource.value();
    return {
      title: b.title ?? '', author: b.author ?? '', publisher: b.publisher ?? '',
      price: b.price ?? '', year: b.year ?? '', description: b.description ?? '',
      picture: b.picture ?? '', isbn: b.isbn ?? ''
    };
  });

  // Signal Form + deklaratives Validierungs-Schema. Fehlermeldungen am Feld.
  myForm = form(
    this.model,
    (path) => {
      required(path.title, {message: "Ein Buchtitel muss angegeben werden."});
      validate(path.isbn, ({value}) => 
        ISBN_REGEXP.test(value() ?? '') ? null :
        { kind: 'isbn', message: 'Die ISBN ist in einem ungültigen Format.'});
    },
    {
      submission: {
        action: async () => {
            const book: Book = {...this.bookResource.value(), 
              ...this.model() };
            await firstValueFrom(this.bookStore.update(book));
            this.router.navigate(["../../books", book.id],
              { relativeTo: this.route });
        }
      }
    }
  );
}