/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Grocery } from '../models/Grocery';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class GroceryService {
    /**
     * @param id
     * @param householdId
     * @returns Grocery OK
     * @throws ApiError
     */
    public static getApiGroceryGet(
        id?: string,
        householdId?: string,
    ): CancelablePromise<Grocery> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Grocery/Get',
            query: {
                'id': id,
                'householdId': householdId,
            },
        });
    }
    /**
     * @param groceryListId
     * @returns Grocery OK
     * @throws ApiError
     */
    public static getApiGroceryGetAllByGroceryListId(
        groceryListId?: string,
    ): CancelablePromise<Array<Grocery>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Grocery/GetAllByGroceryListId',
            query: {
                'groceryListId': groceryListId,
            },
        });
    }
    /**
     * @param householdId
     * @returns Grocery OK
     * @throws ApiError
     */
    public static getApiGroceryGetAllByHouseholdId(
        householdId?: string,
    ): CancelablePromise<Array<Grocery>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Grocery/GetAllByHouseholdId',
            query: {
                'householdId': householdId,
            },
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static postApiGroceryCreate(
        requestBody?: Grocery,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'POST',
            url: '/api/Grocery/Create',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static putApiGroceryUpdate(
        requestBody?: Grocery,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PUT',
            url: '/api/Grocery/Update',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param id
     * @returns any OK
     * @throws ApiError
     */
    public static deleteApiGroceryDelete(
        id?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'DELETE',
            url: '/api/Grocery/Delete',
            query: {
                'id': id,
            },
        });
    }
}
