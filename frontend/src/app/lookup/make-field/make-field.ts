import { Component, computed, effect, input, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { Make } from '../vehicle-api';
import { findMakes } from './find-makes';

const MaxOptions = 50;
const Placeholder = 'Type a make';

@Component({
  selector: 'app-make-field',
  imports: [MatAutocompleteModule, ReactiveFormsModule],
  templateUrl: './make-field.html',
  styleUrl: './make-field.scss',
})
export class MakeField {
  readonly makes = input<Make[]>();
  readonly make = input<Make>();
  readonly makeSelected = output<Make>();

  protected readonly placeholder = Placeholder;

  protected readonly control = new FormControl<string | Make>('', { nonNullable: true });
  private readonly value = toSignal(this.control.valueChanges, { initialValue: '' });

  protected readonly matches = computed(() => {
    const value = this.value();
    return findMakes(this.makes() ?? [], typeof value === 'string' ? value : '');
  });
  protected readonly options = computed(() => this.matches().slice(0, MaxOptions));
  protected readonly letters = computed(() => (this.showName(this.value()) || Placeholder).length);

  constructor() {
    effect(() => this.control.setValue(this.make() ?? ''));
  }

  protected showName(make: Make | string): string {
    return typeof make === 'string' ? make : make.name;
  }

  protected selectPickedName(field: HTMLInputElement): void {
    if (typeof this.control.value !== 'string') {
      setTimeout(() => field.select());
    }
  }

  protected pick(make: Make, field: HTMLInputElement): void {
    this.makeSelected.emit(make);
    setTimeout(() => field.blur());
  }

  protected dropUnpickedText(): void {
    if (typeof this.control.value === 'string') {
      this.control.setValue(this.make() ?? '');
    }
  }
}
