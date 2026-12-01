import { Routes } from '@angular/router';
import { Home } from './home/home';
import { BookList } from './book-list/book-list';
import { BookDetails } from './book-details/book-details';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full'
    },
    {
        path: 'home',
        component: Home
    },
    {
        path: 'books',
        component: BookList
    },
    {
        path: 'books/:id',
        component: BookDetails
    }
];
