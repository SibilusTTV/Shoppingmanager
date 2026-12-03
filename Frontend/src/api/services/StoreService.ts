/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Store } from '../models/Store';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class StoreService {
    /**
     * @returns Store OK
     * @throws ApiError
     */
    public static getApiStoreGetAll(): CancelablePromise<Array<Store>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Store/GetAll',
        });
    }
}
