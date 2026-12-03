/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { ApplicationUser } from './ApplicationUser';
import type { HouseholdRole } from './HouseholdRole';
export type HouseholdMembership = {
    householdId?: string | null;
    userId?: string | null;
    user?: ApplicationUser;
    role?: HouseholdRole;
};

