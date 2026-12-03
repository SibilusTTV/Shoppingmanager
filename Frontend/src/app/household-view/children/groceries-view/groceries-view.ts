import {Component, inject, signal, WritableSignal} from '@angular/core';
import {AgGridAngular} from 'ag-grid-angular';
import {Grocery, GroceryListService, GroceryService} from '../../../../api';
import {ActivatedRoute} from '@angular/router';
import {AutoSizeStrategy, ColDef} from 'ag-grid-community';
import {ListItemDialog} from '../list-view/children/list-item-dialog/list-item-dialog';
import {MatDialog} from '@angular/material/dialog';
import {GroceryDialog} from './children/grocery-dialog/grocery-dialog';


@Component({
  selector: 'app-groceries-view',
  templateUrl: './groceries-view.html',
  imports: [
    AgGridAngular
  ]
})
export class GroceriesView {
  public groceries: WritableSignal<Grocery[]> = signal([]);
  public id: WritableSignal<string> = signal("");
  public loading: WritableSignal<boolean> = signal(true);
  readonly dialog = inject(MatDialog);

  public columns: ColDef[] =[
    {
      field: "name"
    },
    {
      field: "description"
    },
    {
      field: "lastQuantity"
    }
  ]

  public autoSizeStrategy: AutoSizeStrategy ={
    type: "fitGridWidth"
  };

  constructor(private route: ActivatedRoute) {
    this.route.params.subscribe(params => {
      const id = params['householdId'];
      if (id){
        this.id.set(id);
        this.LoadGroceries();
      }
    })
  }

  public OnDoubleClick(event: any): void {
    const dialogRef = this.dialog.open(GroceryDialog, {
      data: event.data
    });

    dialogRef.afterClosed().subscribe(() => {
      this.LoadGroceries();
    });
  }

  public LoadGroceries(){
    this.loading.set(true);
    GroceryService.getApiGroceryGetAllByHouseholdId(this.id())
      .then(groceries => this.groceries.set(groceries))
      .catch(error => console.log(error))
      .finally(() => this.loading.set(false));
  }
}
