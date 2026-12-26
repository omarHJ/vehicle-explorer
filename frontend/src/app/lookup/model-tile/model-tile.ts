import { Component, computed, input } from '@angular/core';
import { VehicleType } from '../vehicle-api';
import { VehicleDrawing } from '../vehicle-drawing/vehicle-drawing';

@Component({
  selector: 'app-model-tile',
  imports: [VehicleDrawing],
  template: `
    <h3>{{ name() }}</h3>
    <p>{{ typeNames() }}</p>
    <app-vehicle-drawing [typeId]="types()[0].id" />
  `,
  styleUrl: './model-tile.scss',
})
export class ModelTile {
  readonly name = input.required<string>();
  readonly types = input.required<VehicleType[]>();

  protected readonly typeNames = computed(() =>
    this.types()
      .map((type) => shortName(type.name))
      .join(', '),
  );
}

/** "Multipurpose Passenger Vehicle (MPV)" is too long for a tile, "MPV" is not. */
function shortName(typeName: string): string {
  return /\((.+)\)/.exec(typeName)?.[1] ?? typeName;
}
