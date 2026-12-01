export class ErrorMessage {
    constructor(
      public forControl: string,
      public forValidator: string,
      public text: string
    ) { }
  }
  
export const BookRFormErrorMessages = [
  new ErrorMessage("title", "required", "Ein Buchtitel muss angegeben werden"),
  new ErrorMessage(
    "year",
    "required",
    "Es muss ein Erscheinungsjahr angegeben werden"
  ),
  new ErrorMessage("author", "required", "Es muss ein Autor angegeben werden"),
  new ErrorMessage('publisher', 'required', 'Es muss ein Verlag angegeben werden'),
  new ErrorMessage('price', 'required', 'Es muss ein Preis angegeben werden'),      
  new ErrorMessage("isbn", "required", "Es muss eine ISBN angegeben werden"),
  new ErrorMessage(
    "isbn",
    "wea5IsbnValidator",
    "Die ISBN ist in einem ungültigen Format"
  )
];  