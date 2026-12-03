import {Component, inject, signal, WritableSignal} from '@angular/core';
import {GroceryList, GroceryListService, ListItem} from '../../../../api';
import {ActivatedRoute, Router} from '@angular/router';
import {AgGridAngular} from 'ag-grid-angular';
import {ColDef, ValueGetterParams, AutoSizeStrategy, NewValueParams} from 'ag-grid-community'
import {MatDialog} from '@angular/material/dialog';
import {ListItemDialog} from './children/list-item-dialog/list-item-dialog';
import {MatMiniFabButton} from '@angular/material/button';
import {v4} from 'uuid';
import {MatIcon} from '@angular/material/icon';
import {ListGridActionsCell} from './children/list-grid-actions-cell/list-grid-actions-cell';

@Component({
  selector: 'app-list-view',
  templateUrl: './list-view.html',
  imports: [
    AgGridAngular,
    MatMiniFabButton,
    MatIcon
  ]
})
export class ListView {
  public groceryList: WritableSignal<GroceryList> = signal({});
  public readonly id: WritableSignal<string> = signal("");
  readonly dialog = inject(MatDialog);
  public loading: WritableSignal<boolean> = signal(false);

  public columns: ColDef[] = [
    {
      field: "checked",
      headerName: "",
      editable: true,
      onCellValueChanged: (event: NewValueParams) => {
        this.OnCheckedChanged(event.data);
      }
    },
    {
      field: "store",
      valueGetter: (p: ValueGetterParams<ListItem>) => {
        return p.data?.itemStore?.name;
      }
    },
    {
      headerName: "Grocery",
      valueGetter: (p: ValueGetterParams<ListItem>) => {
        return p.data?.grocery?.name;
      }
    },
    {
      headerName: "Grocery Description",
      valueGetter: (p: ValueGetterParams<ListItem>) => {
        return p.data?.grocery?.description;
      }
    },
    {
      headerName: "Brand",
      valueGetter: (p: ValueGetterParams<ListItem>) => {
        return p.data?.product?.name
      }
    },
    {
      headerName: "Price",
      valueGetter: (p: ValueGetterParams<ListItem>) => {
        return p.data?.product?.price
      }
    },
    {
      field: "quantity"
    },
    {
      headerName: "Measurement",
      valueGetter: (p: ValueGetterParams<ListItem>) => {
        return p.data?.product?.measurement?.name
      }
    },
    {
      field: "description"
    },
    {
      field: "id",
      cellRenderer: ListGridActionsCell,
      cellRendererParams: {
        reloadGroceryList: this.LoadGroceryList.bind(this),
      }
    }
  ];

  public autoSizeStrategy: AutoSizeStrategy ={
    type: "fitGridWidth"
  };

  constructor(private route: ActivatedRoute) {
    this.route.params.subscribe(params => {
      const id = params['id'];
      if (id){
        this.id.set(id);
        this.LoadGroceryList();
      }
    })
  }

  public OnCheckedChanged(data: ListItem) {
    GroceryListService.patchApiGroceryListUpdateListItem(data).then().catch((error) => console.log(error));
  }

  public OnDoubleClick(event: any): void {
    const dialogRef = this.dialog.open(ListItemDialog, {
      data: event.data
    });

    dialogRef.afterClosed().subscribe(() => {
      this.LoadGroceryList();
    });
  }

  public OnAddClick(): void {
    const newListItem: ListItem = {
      id: "",
      groceryListId: this.groceryList().id,
      checked: false,
      description: "",
      quantity: 1
    }

    const dialogRef = this.dialog.open(ListItemDialog, {
      data: newListItem
    });

    dialogRef.afterClosed().subscribe(() => {
      this.LoadGroceryList();
    });
  }

  private LoadGroceryList(): void {
    this.loading.set(true);
    GroceryListService.getApiGroceryListGet(this.id())
      .then((groceryList) => this.groceryList.set(groceryList))
      .catch((error) => console.log(error))
      .finally(() => this.loading.set(false));
  }
}
