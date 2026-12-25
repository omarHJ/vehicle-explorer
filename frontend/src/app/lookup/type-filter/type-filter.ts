import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TypeCount } from '../count-by-type';

/** One link per vehicle type. The swatch has the colours of its plates. */
@Component({
  selector: 'app-type-filter',
  imports: [RouterLink],
  template: `
    <a
      routerLink="/"
      [queryParams]="{ type: null }"
      queryParamsHandling="merge"
      [attr.aria-current]="selected() ? null : 'true'"
    >
      All types <strong>{{ total() }}</strong>
    </a>
    @for (type of types(); track type.id) {
      <a
        routerLink="/"
        [queryParams]="{ type: type.id }"
        queryParamsHandling="merge"
        [attr.aria-current]="selected() === type.id ? 'true' : null"
        [attr.data-type]="type.id"
      >
        <span class="swatch"></span>
        {{ type.name }} <strong>{{ type.count }}</strong>
      </a>
    }
  `,
  styleUrl: './type-filter.scss',
  host: { role: 'navigation', 'aria-label': 'Vehicle types' },
})
export class TypeFilter {
  readonly types = input.required<TypeCount[]>();
  readonly total = input.required<number>();
  readonly selected = input<number>();
}
