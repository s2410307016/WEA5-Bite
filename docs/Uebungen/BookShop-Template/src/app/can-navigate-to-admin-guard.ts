import { CanActivateFn, Router } from '@angular/router';
import { AuthenticationService } from './shared/authentication-service';
import { inject } from '@angular/core';

export const canNavigateToAdminGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthenticationService)
  const router = inject(Router);

  if (!auth.isLoggedIn()) {
    router.navigate(['/login'],
    { queryParams: { returnUrl: state.url } });
    return false;
  } else {
    return true;
  }
};
