/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Household } from '../models/Household';
import type { HouseholdRole } from '../models/HouseholdRole';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class HouseholdService {
    /**
     * @param id
     * @returns Household OK
     * @throws ApiError
     */
    public static getApiHouseholdGet(
        id?: string,
    ): CancelablePromise<Household> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Household/Get',
            query: {
                'id': id,
            },
        });
    }
    /**
     * @returns Household OK
     * @throws ApiError
     */
    public static getApiHouseholdGetAll(): CancelablePromise<Array<Household>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Household/GetAll',
        });
    }
    /**
     * @returns Household OK
     * @throws ApiError
     */
    public static getApiHouseholdGetHouseholdsForUser(): CancelablePromise<Array<Household>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Household/GetHouseholdsForUser',
        });
    }
    /**
     * @param householdId
     * @param userId
     * @param role
     * @returns any OK
     * @throws ApiError
     */
    public static patchApiHouseholdAddToHousehold(
        householdId?: string,
        userId?: string,
        role?: HouseholdRole,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PATCH',
            url: '/api/Household/AddToHousehold',
            query: {
                'householdId': householdId,
                'userId': userId,
                'role': role,
            },
        });
    }
    /**
     * @param householdId
     * @param userId
     * @returns any OK
     * @throws ApiError
     */
    public static patchApiHouseholdRemoveFromHousehold(
        householdId?: string,
        userId?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PATCH',
            url: '/api/Household/RemoveFromHousehold',
            query: {
                'householdId': householdId,
                'userId': userId,
            },
        });
    }
    /**
     * @param name
     * @returns any OK
     * @throws ApiError
     */
    public static postApiHouseholdCreate(
        name?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'POST',
            url: '/api/Household/Create',
            query: {
                'name': name,
            },
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static putApiHouseholdUpdate(
        requestBody?: Household,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PUT',
            url: '/api/Household/Update',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param householdId
     * @returns any OK
     * @throws ApiError
     */
    public static deleteApiHouseholdDelete(
        householdId?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'DELETE',
            url: '/api/Household/Delete',
            query: {
                'householdId': householdId,
            },
        });
    }
}
