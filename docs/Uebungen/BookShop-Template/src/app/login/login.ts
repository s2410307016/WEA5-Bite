import { Component, inject } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthenticationService } from '../shared/authentication-service';
declare const google: any;

@Component({
  selector: 'wea5-login',
  imports: [],
  templateUrl: './login.html',
  styles: ``,
})
export class Login {
  private returnTo: string = '';

  private readonly auth = inject(AuthenticationService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  ngOnInit() {
    // for IdentityServer and KeyCloak
    this.route.queryParams.subscribe(params => this.returnTo = params['returnUrl']);
    // for Google Sign-In
    this.initializeGoogleSignIn();
  }

  login() {
    if (this.auth.login()) {
      this.router.navigateByUrl(this.returnTo);
    } else {
      // TODO error message
    }
  }

  private initializeGoogleSignIn() {
    google.accounts.id.initialize({
      client_id: '798028939795-0dpa50v8ntml807s6hupa785j6kb20hm.apps.googleusercontent.com',
      callback: this.handleCredentialResponse.bind(this),
      auto_select: false,
      cancel_on_tap_outside: true,
    });

    google.accounts.id.renderButton(
      document.getElementById('google-button'),
      { theme: 'outline', size: 'large', width: '100%' }
    );
  }

  private handleCredentialResponse(response: any) {
    sessionStorage.setItem('login', JSON.stringify(response));
    this.router.navigateByUrl(this.returnTo);
  }

}
