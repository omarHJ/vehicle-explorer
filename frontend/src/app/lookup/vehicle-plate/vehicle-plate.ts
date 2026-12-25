import { Component, computed, input } from '@angular/core';
import { VehicleType } from '../vehicle-api';
import { letterSize } from './letter-size';

/** A vehicle as a licence plate: make on top, model in the middle, type below, year on the sticker. */
@Component({
  selector: 'app-vehicle-plate',
  template: `
    <p class="plate-top" aria-hidden="true">{{ top() }}</p>
    <h3 class="plate-text" [style.font-size.cqw]="size()">{{ text() }}</h3>
    <p class="plate-bottom" [title]="typeNames()">{{ typeNames() }}</p>
    <span class="plate-sticker" [style.--year]="year()" aria-hidden="true">{{ shortYear() }}</span>
  `,
  styleUrl: './vehicle-plate.scss',
  host: { class: 'plate', '[attr.data-type]': 'types()[0].id' },
})
export class VehiclePlate {
  readonly top = input.required<string>();
  readonly text = input.required<string>();
  readonly types = input.required<VehicleType[]>(); // The first one decides the colour.
  readonly year = input.required<number>();

  protected readonly size = computed(() => letterSize(this.text()));
  protected readonly shortYear = computed(() => this.year().toString().slice(-2));
  protected readonly typeNames = computed(() =>
    this.types()
      .map((type) => shortName(type.name))
      .join(', '),
  );
}

/** "Multipurpose Passenger Vehicle (MPV)" is too long for a plate, "MPV" is not. */
function shortName(typeName: string): string {
  return /\((.+)\)/.exec(typeName)?.[1] ?? typeName;
}
