/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Grocery } from './Grocery';
import type { Product } from './Product';
import type { Store } from './Store';
export type ListItem = {
    id?: string | null;
    groceryListId?: string | null;
    checked?: boolean;
    storeId?: string | null;
    itemStore?: Store;
    description?: string | null;
    groceryId?: string | null;
    grocery?: Grocery;
    productId?: string | null;
    product?: Product;
    quantity?: number;
};

