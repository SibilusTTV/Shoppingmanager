/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class UserService {
    /**
     * @returns string OK
     * @throws ApiError
     */
    public static getApiUserGetName(): CancelablePromise<string> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/User/GetName',
        });
    }
    /**
     * @returns boolean OK
     * @throws ApiError
     */
    public static getApiUserIsAdmin(): CancelablePromise<boolean> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/User/IsAdmin',
        });
    }
}
