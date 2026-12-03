import {Component, inject, isDevMode, OnDestroy, OnInit, signal} from '@angular/core';
import {ActivatedRoute, Router, RouterLink, RouterOutlet} from '@angular/router';
import {MatToolbar} from '@angular/material/toolbar';
import {MatButton, MatIconButton} from '@angular/material/button';
import { AllCommunityModule, ModuleRegistry } from 'ag-grid-community';
import {AuthService, Household, HouseholdService, OpenAPI, UserService} from '../api';
import {HTTP_INTERCEPTORS} from '@angular/common/http';
import {AuthenticationInterceptor} from '../components/authentication-interceptor/authentication-interceptor';
import {MatMenu, MatMenuItem, MatMenuTrigger} from '@angular/material/menu';
import {MatIcon} from '@angular/material/icon';
import {MatFormField, MatLabel} from '@angular/material/input';
import {MatOption} from '@angular/material/core';
import {MatSelect} from '@angular/material/select';

// Register all Community features
ModuleRegistry.registerModules([AllCommunityModule]);

OpenAPI.WITH_CREDENTIALS = true;

if (isDevMode()){
  OpenAPI.BASE = "https://localhost:5150";
}
else{
  OpenAPI.BASE = ".";
}

@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet,
    MatToolbar,
    MatButton,
    MatMenuTrigger,
    MatMenu,
    MatMenuItem,
    MatIconButton,
    MatIcon,
    MatOption,
    MatSelect,
    RouterLink
  ],
  templateUrl: './app.html',
  styleUrl: './app.css',
  providers: [{
    provide: HTTP_INTERCEPTORS,
    useClass: AuthenticationInterceptor,
    multi: true
  }]
})
export class App implements OnInit, OnDestroy {
  protected readonly title = signal('Frontend');
  public router = inject(Router);
  public username = signal<string>("");
  private activatedRoute = inject(ActivatedRoute);
  public isAdmin = signal<boolean>(false);
  public households = signal<Household[]>([]);
  public selectedHouseholdId = signal<string>("");

  constructor() {
    this.LoadUsername();
    UserService.getApiUserIsAdmin().then(isAdmin => this.isAdmin.set(isAdmin)).catch(error => console.log(error));
    HouseholdService.getApiHouseholdGetHouseholdsForUser().then(value => {
      this.households.set(value);
      if (value.length > 0){
        this.selectedHouseholdId.set(value[0].id ?? "");
      }
      if (this.router.url.includes("/household/")){
        const id = this.router.url.split("/")[2];
        this.selectedHouseholdId.set(id);
      }
    }).catch(error => console.log(error));

  }
  ngOnInit() {
  }

  ngOnDestroy() {
  }

  public LoadUsername(){
    UserService.getApiUserGetName()
      .then(user => this.username.set(user))
      .catch(error => {
        console.log(error);
        if (error.status === 401) {
          if (this.router.url != '/login' && this.router.url != '/register' && this.router.url != '/forgot') {
            this.router.navigate(["/login"]).then();
          }
          this.username.set("");
          this.households.set([]);
          this.isAdmin.set(false);
        }
      });
  }

  public OnLogoutClick() {
    AuthService.getApiAuthLogout()
      .then(() => {
        this.LoadUsername();
      })
      .catch(error => console.log(error)).finally();
  }

  public OnDropdownChange(event: any){
    if (event && event.source && event.source.value && !this.router.url.includes("household")) this.router.navigate(["/household", event.source.value]).then();
  }
}
