/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { GroceryList } from '../models/GroceryList';
import type { ListItem } from '../models/ListItem';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class GroceryListService {
    /**
     * @param id
     * @returns GroceryList OK
     * @throws ApiError
     */
    public static getApiGroceryListGet(
        id?: string,
    ): CancelablePromise<GroceryList> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/GroceryList/Get',
            query: {
                'id': id,
            },
        });
    }
    /**
     * @param name
     * @param householdId
     * @returns any OK
     * @throws ApiError
     */
    public static postApiGroceryListCreate(
        name?: string,
        householdId?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'POST',
            url: '/api/GroceryList/Create',
            query: {
                'name': name,
                'householdId': householdId,
            },
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static putApiGroceryListUpdate(
        requestBody?: GroceryList,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PUT',
            url: '/api/GroceryList/Update',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param id
     * @returns any OK
     * @throws ApiError
     */
    public static deleteApiGroceryListDelete(
        id?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'DELETE',
            url: '/api/GroceryList/Delete',
            query: {
                'id': id,
            },
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static patchApiGroceryListAddListItem(
        requestBody?: ListItem,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PATCH',
            url: '/api/GroceryList/AddListItem',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static patchApiGroceryListUpdateListItem(
        requestBody?: ListItem,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PATCH',
            url: '/api/GroceryList/UpdateListItem',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param id
     * @param groceryListId
     * @returns any OK
     * @throws ApiError
     */
    public static patchApiGroceryListRemoveListItem(
        id?: string,
        groceryListId?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'PATCH',
            url: '/api/GroceryList/RemoveListItem',
            query: {
                'id': id,
                'groceryListId': groceryListId,
            },
        });
    }
}
