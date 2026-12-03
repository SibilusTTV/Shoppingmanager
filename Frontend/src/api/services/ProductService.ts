/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Product } from '../models/Product';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class ProductService {
    /**
     * @param groceryListId
     * @param groceryId
     * @returns Product OK
     * @throws ApiError
     */
    public static getApiProductGetAll(
        groceryListId?: string,
        groceryId?: string,
    ): CancelablePromise<Array<Product>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Product/GetAll',
            query: {
                'groceryListId': groceryListId,
                'groceryId': groceryId,
            },
        });
    }
}
