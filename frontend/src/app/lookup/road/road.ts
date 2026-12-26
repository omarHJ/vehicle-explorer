import { Component, input } from '@angular/core';
import { Params, RouterLink } from '@angular/router';
import { VehicleDrawing } from '../vehicle-drawing/vehicle-drawing';

export interface ParkedVehicle {
  typeId: number;
  name: string;
  note: string;
  queryParams: Params; // Where a click leads.
  selected?: boolean;
}

@Component({
  selector: 'app-road',
  imports: [RouterLink, VehicleDrawing],
  template: `
    @for (vehicle of vehicles(); track vehicle.typeId) {
      <a
        routerLink="/"
        [queryParams]="vehicle.queryParams"
        queryParamsHandling="merge"
        [attr.aria-current]="vehicle.selected ? 'true' : null"
        [attr.data-type]="vehicle.typeId"
      >
        <app-vehicle-drawing
          class="drives-in"
          [typeId]="vehicle.typeId"
          [style.--place]="$count - $index"
        />
        <strong>{{ vehicle.name }}</strong>
        {{ vehicle.note }}
      </a>
    } @empty {
      @if (loading()) {
        <span class="wheel"></span>
      }
    }
  `,
  styleUrl: './road.scss',
  host: { role: 'navigation' },
})
export class Road {
  readonly vehicles = input.required<ParkedVehicle[]>();
  readonly loading = input(false);
}
