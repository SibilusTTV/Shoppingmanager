import {Component, inject, signal, WritableSignal} from '@angular/core';
import {
  Grocery, GroceryListService,
  GroceryService,
  ListItem,
  Measurement,
  MeasurementService,
  Product,
  ProductService, Store, StoreService
} from '../../../../../../api';
import {
  MAT_DIALOG_DATA,
  MatDialogActions,
  MatDialogContent,
  MatDialogRef,
  MatDialogTitle
} from '@angular/material/dialog';
import {MatFormField, MatInput, MatLabel} from '@angular/material/input';
import {FormControl, FormsModule} from '@angular/forms';
import {MatButton} from '@angular/material/button';
import {MatAutocomplete, MatAutocompleteTrigger, MatOption} from '@angular/material/autocomplete';
import {v4} from 'uuid';
import {MatCheckbox} from '@angular/material/checkbox';

@Component({
  selector: 'app-list-item-dialog',
  templateUrl: 'list-item-dialog.html',
  imports: [
    MatDialogTitle,
    MatDialogContent,
    MatFormField,
    MatLabel,
    MatInput,
    FormsModule,
    MatDialogActions,
    MatButton,
    MatAutocompleteTrigger,
    MatAutocomplete,
    MatOption,
    MatCheckbox
  ],
})
export class ListItemDialog {
  public readonly dialogRef = inject(MatDialogRef<ListItemDialog>);
  public readonly data = inject<ListItem>(MAT_DIALOG_DATA);
  public store: WritableSignal<Store | undefined> = signal(this.data.itemStore ?? undefined);
  public checked: WritableSignal<boolean> = signal(this.data.checked ?? false);
  public grocery: WritableSignal<Grocery | undefined> = signal(this.data.grocery);
  public groceryDescription: WritableSignal<string> = signal(this.data.grocery?.description ?? "");
  public product: WritableSignal<Product | undefined> = signal(this.data.product);
  public quantity: WritableSignal<number> = signal(this.data.quantity ?? 0);
  public measurement: WritableSignal<Measurement | undefined> = signal(this.data.product?.measurement);
  public description: WritableSignal<string> = signal(this.data.description ?? "");

  public groceries: WritableSignal<Grocery[]> = signal([]);
  public filteredGroceries: WritableSignal<Grocery[]> = signal([]);

  public possibleProducts: WritableSignal<Product[]> = signal([]);
  public filteredProducts: WritableSignal<Product[]> = signal([]);

  public measurements: WritableSignal<Measurement[]> = signal([]);
  public filteredMeasurements: WritableSignal<Measurement[]> = signal([]);

  public stores: WritableSignal<Store[]> = signal([]);
  public filteredStores: WritableSignal<Store[]> = signal([]);

  // public readonly storeSearchText = signal<Record<number, string>>({});
  // public readonly grocerySearchText = signal<Record<number, string>>({});
  // public readonly productSearchText = signal<Record<number, string>>({});

  constructor() {
    GroceryService.getApiGroceryGetAllByGroceryListId(this.data.groceryListId ?? "")
      .then(groceries => {
        this.groceries.set(groceries);
        this.filteredGroceries.set(groceries);
      })
      .catch(error => console.log(error));

    MeasurementService.getApiMeasurementGetAll()
      .then(measurements => {
        this.measurements.set(measurements);
        this.filteredMeasurements.set(measurements);
      })
      .catch(error => console.log(error));

    StoreService.getApiStoreGetAll()
      .then(stores => {
        this.stores.set(stores);
        this.filteredStores.set(stores);
      })
      .catch(error => console.log(error));

    this.UpdatePossibleProducts();
  }

  public UpdatePossibleProducts(){
    const grocery = this.grocery();
    if (grocery && grocery.id){
      ProductService.getApiProductGetAll(this.data.groceryListId ?? "", grocery.id)
        .then(products => {
          this.possibleProducts.set(products);
          this.filteredProducts.set(products);
        })
        .catch(error => console.log(error));
    }
    else{
      this.possibleProducts.set([]);
      this.filteredProducts.set([]);
    }
  }

  public onNoClick(): void {
    this.dialogRef.close();
  }

  public onOkClick(): void {
    if (this.data.productId != this.product()?.id ||
      this.data.groceryId != this.grocery()?.id ||
      this.data.quantity != this.quantity() ||
      this.data.description != this.description() ||
      this.data.product?.measurementId != this.measurement()?.id ||
      this.data.grocery?.description != this.description() ||
      this.data.storeId != this.store()?.id
    ) {
      const changedProduct: Product = {
        ...this.product(),
        measurementId: this.measurement()?.id,
        measurement: this.measurement()
      }

      const changedGrocery: Grocery = {
        ...this.grocery(),
        name: this.grocery()?.name,
        description: this.groceryDescription(),
        lastQuantity: this.quantity()
      }

      const changedListItem: ListItem = {
        ...this.data,
        groceryId: changedGrocery?.id,
        grocery: changedGrocery,
        productId: changedProduct?.id,
        product: changedProduct,
        quantity: this.quantity(),
        description: this.description(),
        checked: this.checked(),
        storeId: this.store()?.id,
        itemStore: this.store()
      }

      if (this.data.id == ""){
        changedListItem.id = v4().toLowerCase();
        GroceryListService.patchApiGroceryListAddListItem(changedListItem)
          .then()
          .catch(error => console.log(error))
          .finally(() => this.dialogRef.close());
      }
      else{
        GroceryListService.patchApiGroceryListUpdateListItem(changedListItem)
          .then()
          .catch(error => console.log(error))
          .finally(() => this.dialogRef.close());
      }
    }
    else {
      this.dialogRef.close();
    }
  }

  public OnRemoveClick(){
    if (this.data.id && this.data.groceryListId) {
      GroceryListService.patchApiGroceryListRemoveListItem(this.data.id, this.data.groceryListId)
        .then()
        .catch(error => console.log(error))
        .finally(() => this.dialogRef.close());
    }
    else {
      this.dialogRef.close();
    }
  }

  public OnGroceryChange(event: Grocery | string | undefined, element: HTMLInputElement){
    if (typeof event === 'string') {
      this.filteredGroceries.set(this.groceries().filter(grocery => grocery.name?.toLowerCase().includes(event.toLowerCase())));

      const newGrocery = this.groceries().find(grocery => grocery.name?.toLowerCase() === event.toLowerCase());
      if (newGrocery) {
        if (newGrocery.id != this.grocery()?.id) {
          this.product.set(undefined);
          this.measurement.set(undefined);
          this.quantity.set(1);
        }
        this.grocery.set(newGrocery);
        this.groceryDescription.set(newGrocery.description ?? "");
      }
      else {
        const createdGrocery: Grocery = {id: v4().toLowerCase(), name: event}
        this.grocery.set(createdGrocery);
        this.groceryDescription.set("");
        this.product.set(undefined);
        this.measurement.set(undefined);
        this.quantity.set(1);
      }
    }
    else {
      if (event?.id != this.grocery()?.id) {
        this.product.set(undefined);
        this.measurement.set(undefined);
        this.quantity.set(1);
      }
      this.grocery.set(event);
      this.groceryDescription.set(event?.description ?? "");
      element.value = event?.name ?? "";
    }

    this.UpdatePossibleProducts();
  }

  public OnProductChange(event: Product | string | undefined, element: HTMLInputElement){
    if (typeof event === 'string') {
      this.filteredProducts.set(this.possibleProducts().filter(product => product.name?.toLowerCase().includes(event.toLowerCase())));

      const newProduct = this.possibleProducts().find(product => product.name?.toLowerCase() === event.toLowerCase());
      if (newProduct) {
        this.product.set(newProduct);
      }
      else {
        const createdProduct: Product = {id: v4().toLowerCase(), name: event, groceryId: this.grocery()?.id}
        this.product.set(createdProduct);
      }
    }
    else {
      this.product.set(event);
      this.measurement.set(event?.measurement);
      element.value = event?.name ?? "";
    }
  }

  public OnMeasurementChange(event: Measurement | string | undefined, element: HTMLInputElement){
    if (typeof event === 'string') {
      this.filteredMeasurements.set(this.measurements().filter(measurement => measurement.name?.toLowerCase().includes(event.toLowerCase())));

      const newMeasurement = this.measurements().find(measurement => measurement.name?.toLowerCase() === event.toLowerCase());
      if (newMeasurement) {
        this.measurement.set(newMeasurement);
      }
      else {
        const createdMeasurement: Measurement = {id: v4().toLowerCase(), name: event}
        this.measurement.set(createdMeasurement);
      }
    }
    else {
      this.measurement.set(event);
      element.value = event?.name ?? "";
    }
  }

  public OnStoreChange(event: Store | string | undefined, element: HTMLInputElement){
    if (typeof event === 'string') {
      this.filteredStores.set(this.stores().filter(store => store.name?.toLowerCase().includes(event.toLowerCase())));

      const newStore = this.stores().find(grocery => grocery.name?.toLowerCase() === event.toLowerCase());
      if (newStore) {
        this.store.set(newStore);
      }
      else {
        const createdStore: Store = {id: v4().toLowerCase(), name: event}
        this.store.set(createdStore);
      }
    }
    else {
      this.store.set(event);
      element.value = event?.name ?? "";
    }
  }
}
