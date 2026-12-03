/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Grocery } from './Grocery';
import type { GroceryList } from './GroceryList';
import type { HouseholdMembership } from './HouseholdMembership';
export type Household = {
    id?: string | null;
    name?: string | null;
    description?: string | null;
    memberships?: Array<HouseholdMembership> | null;
    groceryLists?: Array<GroceryList> | null;
    groceries?: Array<Grocery> | null;
};

