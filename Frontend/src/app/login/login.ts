import {Component, inject, isDevMode, OnDestroy, OnInit, signal} from '@angular/core';
import {MatFormField, MatInput, MatLabel, MatSuffix} from '@angular/material/input';
import {Router, RouterLink} from '@angular/router';
import {AuthService, OpenAPI} from '../../api';
import {MatIcon} from '@angular/material/icon';
import {MatButton, MatIconButton} from '@angular/material/button';
import {FormsModule} from '@angular/forms';
import {MatDivider} from '@angular/material/list';

@Component({
  selector: 'app-login',
  imports: [
    MatFormField,
    MatIcon,
    MatIconButton,
    MatInput,
    MatLabel,
    MatSuffix,
    FormsModule,
    MatButton,
    MatDivider,
    RouterLink
  ],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class Login {
  public hasLogin = signal<boolean>(true);
  public hasRegistration = signal<boolean>(false);
  public hasOidc = signal<boolean>(false);
  public hide = signal(true);
  public username = signal("");
  public password = signal("");

  constructor() {
    AuthService.getApiAuthHasLogin().then(hasLogin => this.hasLogin.set(hasLogin)).catch(error => console.log(error));
    AuthService.getApiAuthHasRegistration().then(hasRegistration => this.hasRegistration.set(hasRegistration)).catch(error => console.log(error));
    AuthService.getApiAuthHasOidc().then(hasOidc => this.hasOidc.set(hasOidc)).catch(error => console.log(error));
  }

  public onPasswordVisibilityClick(event: MouseEvent) {
    this.hide.set(!this.hide());
    event.stopPropagation();
  }

  public onLoginClick() {
    AuthService.postApiAuthLogin({password: this.password(), userNameOrEmail: this.username()}).then().catch(error => console.log(error));
  }

  public onOIDCClick() {
    const returnUrl = "http://localhost:4200/";
    const url = new URL("/api/auth/oidc", OpenAPI.BASE);
    url.searchParams.set("returnUrl", returnUrl);
    window.location.assign(url.toString());
  }
}
