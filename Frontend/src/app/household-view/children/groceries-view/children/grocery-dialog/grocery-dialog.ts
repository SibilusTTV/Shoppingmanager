import {Component, inject, signal, WritableSignal} from '@angular/core';
import {
  MAT_DIALOG_DATA,
  MatDialogActions,
  MatDialogContent,
  MatDialogRef,
  MatDialogTitle
} from '@angular/material/dialog';
import {
  Grocery,
  GroceryListService,
  GroceryService,
  ListItem,
  Measurement,
  MeasurementService,
  Product
} from '../../../../../../api';
import {MatFormField, MatInput, MatLabel} from '@angular/material/input';
import {MatAutocomplete, MatAutocompleteTrigger, MatOption} from '@angular/material/autocomplete';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {v4} from 'uuid';
import {MatButton, MatFabButton, MatIconButton, MatMiniFabButton} from '@angular/material/button';
import {MatCheckbox} from '@angular/material/checkbox';
import {MatIcon} from '@angular/material/icon';


@Component({
  selector: 'app-grocery-dialog',
  templateUrl: './grocery-dialog.html',
  imports: [
    MatDialogTitle,
    MatDialogContent,
    MatFormField,
    MatLabel,
    MatAutocompleteTrigger,
    MatInput,
    ReactiveFormsModule,
    FormsModule,
    MatAutocomplete,
    MatOption,
    MatButton,
    MatCheckbox,
    MatDialogActions,
    MatIconButton,
    MatIcon,
    MatFabButton,
    MatMiniFabButton
  ]
})
export class GroceryDialog {
  public readonly dialogRef = inject(MatDialogRef<GroceryDialog>);
  public readonly data = inject<Grocery>(MAT_DIALOG_DATA);
  public name: WritableSignal<string> = signal(this.data.name ?? "");
  public description: WritableSignal<string> = signal(this.data.description ?? "");
  public lastQuantity: WritableSignal<number> = signal(this.data.lastQuantity ?? 0);
  public products: WritableSignal<Product[]> = signal(this.data.products ?? []);

  public measurements: WritableSignal<Measurement[]> = signal([]);
  public filteredMeasurements: WritableSignal<Measurement[]> = signal([]);

  constructor() {
    MeasurementService.getApiMeasurementGetAll()
      .then(measurements => {
        this.measurements.set(measurements);
        this.filteredMeasurements.set(measurements);
      })
      .catch(error => console.log(error));
  }

  public OnProductNameChange(event: string, id: string | undefined | null): void {
    this.products.update(products =>
      products.map(
        p => p.id == id ? {...p, name: event} : p
      )
    );
  }

  public OnPriceChange(event: number, id: string | undefined | null): void {
    console.log(event);
    this.products.update(products =>
      products.map(
        p => p.id == id ? {...p, price: event} : p
      )
    );
  }

  public OnMeasurementChange(event: Measurement | string | undefined, element: HTMLInputElement, productId: string | undefined | null): void {
    if (typeof event === 'string') {
      this.filteredMeasurements.set(this.measurements().filter(measurement => measurement.name?.toLowerCase().includes(event.toLowerCase())));

      const newMeasurement = this.measurements().find(measurement => measurement.name?.toLowerCase() === event.toLowerCase());
      if (newMeasurement) {
        this.products.update(products =>
          products.map(p =>
            p.id == productId ? {...p, measurement: newMeasurement, measurementId: newMeasurement.id } : p
          )
        );
      }
      else {
        const createdMeasurement: Measurement = {id: v4().toLowerCase(), name: event}
        this.products.update(products =>
          products.map(p =>
            p.id == productId ? {...p, measurement: createdMeasurement, measurementId: createdMeasurement.id } : p
          )
        );
      }
    }
    else {
      this.products.update(products =>
        products.map(p =>
          p.id == productId ? {...p, measurement: event, measurementId: event?.id } : p));
      element.value = event?.name ?? "";
    }
  }

  public OnRemoveProductClick(id: string | undefined | null): void {
    this.products.update(products =>
      products.filter(p => p.id != id));
  }

  public OnAddProductClick(): void {
    this.products.update(products => [...products, {id: v4(), groceryId: this.data.id}]);
  }

  public OnRemoveClick(){
    if (this.data.id) {
      GroceryService.deleteApiGroceryDelete(this.data.id)
        .then()
        .catch(error => console.log(error))
        .finally(() => this.dialogRef.close());
    }
    else {
      this.dialogRef.close();
    }
  }

  public onNoClick(): void {
    this.dialogRef.close();
  }

  public onOkClick(): void {
    const changedProducts: Product[] = this.products();

    const changedGrocery: Grocery = {
      ...this.data,
      name: this.name(),
      description: this.description(),
      lastQuantity: this.lastQuantity(),
      products: changedProducts
    }

    if (this.data.id == ""){
      changedGrocery.id = v4().toLowerCase();
      GroceryService.postApiGroceryCreate(changedGrocery)
        .then()
        .catch(error => console.log(error))
        .finally(() => this.dialogRef.close());
    }
    else{
      GroceryService.putApiGroceryUpdate(changedGrocery)
        .then()
        .catch(error => console.log(error))
        .finally(() => this.dialogRef.close());
    }
  }
}
