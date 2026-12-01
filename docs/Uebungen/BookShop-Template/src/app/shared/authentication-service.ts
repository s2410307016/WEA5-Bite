import { inject, Service } from '@angular/core';
import { OAuthService } from 'angular-oauth2-oidc';

@Service()
export class AuthenticationService {
    
    private readonly oauthService = inject(OAuthService);

    login(): boolean {
        // for IdentityServer and KeyCloak
        this.oauthService.initCodeFlow();

        return true;
    }

    isLoggedIn() {
        // for IdentityServer and KeyCloak
        return this.oauthService.hasValidAccessToken() &&
            this.oauthService.hasValidIdToken();

        // for Google Sign-In
        // return sessionStorage.getItem('login');
    }
}
