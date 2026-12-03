/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { ListItem } from './ListItem';
export type GroceryList = {
    id?: string | null;
    householdId?: string | null;
    name?: string | null;
    description?: string | null;
    color?: string | null;
    listPrice?: number;
    listItems?: Array<ListItem> | null;
};

