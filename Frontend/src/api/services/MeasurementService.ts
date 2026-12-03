/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Measurement } from '../models/Measurement';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class MeasurementService {
    /**
     * @returns Measurement OK
     * @throws ApiError
     */
    public static getApiMeasurementGetAll(): CancelablePromise<Array<Measurement>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Measurement/GetAll',
        });
    }
    /**
     * @param id
     * @returns Measurement OK
     * @throws ApiError
     */
    public static getApiMeasurementGet(
        id?: string,
    ): CancelablePromise<Measurement> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Measurement/Get',
            query: {
                'id': id,
            },
        });
    }
}
