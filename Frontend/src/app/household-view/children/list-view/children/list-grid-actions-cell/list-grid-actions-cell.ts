import {Component} from '@angular/core';
import {ICellRendererAngularComp} from 'ag-grid-angular';
import {ICellRendererParams} from 'ag-grid-community';
import {MatIconButton} from '@angular/material/button';
import {GroceryListService, ListItem} from '../../../../../../api';
import {MatIcon} from '@angular/material/icon';
import {RouterLink} from '@angular/router';


@Component({
  selector: 'app-list-grid-actions-cell',
  templateUrl: './list-grid-actions-cell.html',
  imports: [
    MatIconButton,
    MatIcon
  ]
})
export class ListGridActionsCell implements ICellRendererAngularComp {
  public id: string = "";
  public groceryListId: string = "";
  private params: any;

  agInit(params: ICellRendererParams) {
    this.params = params;
    this.id = params.valueFormatted ? params.valueFormatted : params.value;
    this.groceryListId = params.data.groceryListId;
  }

  refresh(params: ICellRendererParams) {
    this.params = params;
    this.id = params.valueFormatted ? params.valueFormatted : params.value;
    this.groceryListId = params.data.groceryListId;
    return true;
  }

  public OnDeleteClick(){
    GroceryListService.patchApiGroceryListRemoveListItem(this.id, this.groceryListId)
      .then()
      .catch(error => console.log(error))
      .finally(()=> {
        this.params.reloadGroceryList();
      })
  }
}
