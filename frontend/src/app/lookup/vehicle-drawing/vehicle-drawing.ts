import { Component, input } from '@angular/core';

@Component({
  selector: 'app-vehicle-drawing',
  templateUrl: './vehicle-drawing.html',
  styleUrl: './vehicle-drawing.scss',
  host: { 'aria-hidden': 'true', '[attr.data-type]': 'typeId()' },
})
export class VehicleDrawing {
  readonly typeId = input.required<number>();
}
