import {Component, inject, signal} from '@angular/core';
import {ActivatedRoute, Router, RouterLink, RouterOutlet} from '@angular/router';
import {GroceryList, Household, HouseholdService} from '../../api';
import {MatExpansionPanel, MatExpansionPanelHeader, MatExpansionPanelTitle} from '@angular/material/expansion';
import {MatButton, MatFabButton, MatMiniFabButton} from '@angular/material/button';
import {MatDivider} from '@angular/material/list';



@Component({
  selector: 'app-household-view',
  templateUrl: './household-view.html',
  imports: [
    MatExpansionPanel,
    MatExpansionPanelHeader,
    MatExpansionPanelTitle,
    RouterOutlet,
    RouterLink,
    MatMiniFabButton,
    MatDivider,
    MatButton
  ],
  styleUrls: ['./household-view.css']
})
export class HouseholdView {
  public household = signal<Household>({});
  public router = inject(Router);

  constructor(private route: ActivatedRoute) {
    this.route.params.subscribe(params => {
      const id = params['householdId'];
      HouseholdService.getApiHouseholdGet(id).then(res => {
        this.household.set(res);
      }).catch(error => console.log(error));
    });
  }
}
