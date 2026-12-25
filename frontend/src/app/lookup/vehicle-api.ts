import { httpResource } from '@angular/common/http';
import { Injectable, Signal } from '@angular/core';

export interface Make {
  id: number;
  name: string;
}

export interface VehicleType {
  id: number;
  name: string;
}

export interface VehicleModel {
  id: number;
  name: string;
  vehicleTypes: VehicleType[];
}

/** Each method returns a resource: it loads again when a signal it reads changes, and cancels the old request. */
@Injectable({ providedIn: 'root' })
export class VehicleApi {
  getMakes() {
    return httpResource<Make[]>(() => '/api/makes');
  }

  getModelYears() {
    return httpResource<number[]>(() => '/api/model-years');
  }

  getModels(makeId: Signal<number | undefined>, year: Signal<number>) {
    return httpResource<VehicleModel[]>(() =>
      makeId() === undefined ? undefined : `/api/makes/${makeId()}/models?year=${year()}`,
    );
  }
}
