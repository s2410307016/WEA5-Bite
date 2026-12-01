import { Directive } from "@angular/core";
import {
  AbstractControl,
  NG_VALIDATORS,
  ValidationErrors,
  Validator,
  ValidatorFn,
} from "@angular/forms";

export const ISBN_REGEXP = new RegExp(
  "(ISBN[-]*(1[03])*[ ]*(: ){0,1})*(([0-9Xx][- ]*){13}|([0-9Xx][- ]*){10})"
);

@Directive({
  selector: "[wea5IsbnValidator]",
  providers: [
    { provide: NG_VALIDATORS, useExisting: IsbnValidator, multi: true },
  ],
  standalone: true,
})
export class IsbnValidator implements Validator {
  constructor() {}

  validate(control: AbstractControl): ValidationErrors | null {
    return isbnValidator()(control);
  }
}

export function isbnValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const isbn = control.value;
    return !ISBN_REGEXP.test(isbn)
      ? { wea5IsbnValidator: { value: control.value } }
      : null;
  };
}