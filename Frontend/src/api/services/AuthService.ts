/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { LoginProps } from '../models/LoginProps';
import type { RegisterProps } from '../models/RegisterProps';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class AuthService {
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static postApiAuthRegister(
        requestBody?: RegisterProps,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'POST',
            url: '/api/auth/register',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static postApiAuthLogin(
        requestBody?: LoginProps,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'POST',
            url: '/api/auth/login',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @returns boolean OK
     * @throws ApiError
     */
    public static getApiAuthHasLogin(): CancelablePromise<boolean> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/auth/has-login',
        });
    }
    /**
     * @returns boolean OK
     * @throws ApiError
     */
    public static getApiAuthHasRegistration(): CancelablePromise<boolean> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/auth/has-registration',
        });
    }
    /**
     * @returns boolean OK
     * @throws ApiError
     */
    public static getApiAuthHasOidc(): CancelablePromise<boolean> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/auth/has-oidc',
        });
    }
    /**
     * @param returnUrl
     * @returns any OK
     * @throws ApiError
     */
    public static getApiAuthOidc(
        returnUrl?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/auth/oidc',
            query: {
                'returnUrl': returnUrl,
            },
        });
    }
    /**
     * @param returnUrl
     * @returns any OK
     * @throws ApiError
     */
    public static getApiAuthOidcCallback(
        returnUrl?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/auth/oidc-callback',
            query: {
                'returnUrl': returnUrl,
            },
        });
    }
    /**
     * @returns any OK
     * @throws ApiError
     */
    public static getApiAuthLogout(): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/auth/logout',
        });
    }
}
