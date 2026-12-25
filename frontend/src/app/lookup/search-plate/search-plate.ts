import { DecimalPipe } from '@angular/common';
import { Component, computed, effect, input, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { RouterLink } from '@angular/router';
import { oneLineSize } from '../vehicle-plate/letter-size';
import { Make } from '../vehicle-api';
import { findMakes } from './find-makes';

const MaxOptions = 50; // The full list has over 12,000 makes, too many to draw at once.
const Placeholder = 'Type a make';

/** The big plate: the make is typed onto it, and the sticker sets the year. */
@Component({
  selector: 'app-search-plate',
  imports: [DecimalPipe, MatAutocompleteModule, ReactiveFormsModule, RouterLink],
  templateUrl: './search-plate.html',
  styleUrl: './search-plate.scss',
})
export class SearchPlate {
  readonly makes = input<Make[]>(); // Undefined while they are loading.
  readonly years = input.required<number[]>();
  readonly make = input<Make>();
  readonly year = input.required<number>();
  readonly makeSelected = output<Make>();
  readonly yearSelected = output<number>();

  protected readonly placeholder = Placeholder;

  // Holds the typed text, or the make itself once one is picked.
  protected readonly control = new FormControl<string | Make>('', { nonNullable: true });
  private readonly value = toSignal(this.control.valueChanges, { initialValue: '' });

  protected readonly matches = computed(() => {
    const value = this.value();
    return findMakes(this.makes() ?? [], typeof value === 'string' ? value : '');
  });
  protected readonly options = computed(() => this.matches().slice(0, MaxOptions));
  protected readonly size = computed(() => oneLineSize(this.showName(this.value()) || Placeholder));

  constructor() {
    effect(() => this.control.setValue(this.make() ?? ''));
  }

  protected showName(make: Make | string): string {
    return typeof make === 'string' ? make : make.name;
  }

  /** Selects the whole name of a picked make, so typing replaces it. */
  protected selectPickedName(field: HTMLInputElement): void {
    if (typeof this.control.value !== 'string') {
      setTimeout(() => field.select()); // After the browser has placed its own cursor.
    }
  }

  protected pick(make: Make, field: HTMLInputElement): void {
    this.makeSelected.emit(make);
    // Closes the keyboard of a phone, which would cover the results. Material gives the field
    // the focus back right after this event, so we wait until it has done that.
    setTimeout(() => field.blur());
  }

  /** Text that was typed but not picked is dropped, so the plate always shows the make in use. */
  protected dropUnpickedText(): void {
    if (typeof this.control.value === 'string') {
      this.control.setValue(this.make() ?? '');
    }
  }
}
