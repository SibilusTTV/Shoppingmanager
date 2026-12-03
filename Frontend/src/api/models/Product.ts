/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Measurement } from './Measurement';
export type Product = {
    id?: string | null;
    groceryId?: string | null;
    name?: string | null;
    shoppingListNames?: Array<string> | null;
    price?: number;
    measurementId?: string | null;
    measurement?: Measurement;
};

