import { Routes } from '@angular/router';
import { Home } from './home/home';
import { BookList } from './book-list/book-list';
import { BookDetails } from './book-details/book-details';
import { BookForm } from './book-form/book-form';
import { BookRform } from './book-rform/book-rform';
import { BookSform } from './book-sform/book-sform';
import { Login } from './login/login';
import { canNavigateToAdminGuard } from './can-navigate-to-admin-guard';

export const routes: Routes = [
  {
    path: "",
    redirectTo: "home",
    pathMatch: "full",
  },
  {
    path: "home",
    component: Home,
  },
  {
    path: "books",
    component: BookList,
  },
  {
    path: "books/:id",
    component: BookDetails
  },
  {
    path: 'index.html',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: "admin",
    component: BookForm,
    canActivate: [canNavigateToAdminGuard]
  },
  {
    path: "adminR/:id",
    component: BookRform
  }, 
  {
    path: "adminS/:id",
    component: BookSform
  },
  {
    path: "login",
    component: Login
  }
];
