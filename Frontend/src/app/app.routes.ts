import { Routes } from '@angular/router';
import {Login} from './login/login';
import {HouseholdView} from './household-view/household-view';
import {ListView} from './household-view/children/list-view/list-view';
import {GroceriesView} from './household-view/children/groceries-view/groceries-view';
import {MembersView} from './household-view/children/members-view/members-view';

export const routes: Routes = [
  {
    path: 'login',
    component: Login
  },
  {
    path: "household/:householdId",
    component: HouseholdView,
    children: [
      {
        path: "list/:id",
        component: ListView
      },
      {
        path: "groceries",
        component: GroceriesView
      },
      {
        path: "members",
        component: MembersView
      }
    ]
  }
];
