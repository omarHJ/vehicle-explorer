import { Component, computed, effect, inject, input, linkedSignal } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { Router, RouterLink } from '@angular/router';
import { countByType } from './count-by-type';
import { ErrorNotice } from './error-notice/error-notice';
import { Examples } from './examples';
import { SearchPlate } from './search-plate/search-plate';
import { TypeFilter } from './type-filter/type-filter';
import { VehicleApi, VehicleModel, VehicleType } from './vehicle-api';
import { VehiclePlate } from './vehicle-plate/vehicle-plate';

/**
 * The URL holds the selection (?make=474&year=2015&type=3), so a view can be shared, refreshed
 * and reached with the back button. The page reads it through inputs and changes it by navigating.
 */
@Component({
  selector: 'app-lookup-page',
  imports: [ErrorNotice, RouterLink, SearchPlate, TypeFilter, VehiclePlate],
  templateUrl: './lookup-page.html',
  styleUrl: './lookup-page.scss',
})
export class LookupPage {
  private readonly api = inject(VehicleApi);
  private readonly router = inject(Router);
  private readonly title = inject(Title);

  readonly make = input(undefined, { transform: toId });
  readonly year = input(thisYear(), { transform: (value?: string) => toId(value) ?? thisYear() });
  readonly type = input(undefined, { transform: toId });

  protected readonly makes = this.api.getMakes();
  protected readonly modelYears = this.api.getModelYears();
  protected readonly models = this.api.getModels(this.make, this.year);

  protected readonly failed = computed(() =>
    [this.makes, this.modelYears, this.models].filter((resource) => resource.error()),
  );

  // Text to find a model by. It stays when the year changes, to follow one model through the years.
  protected readonly search = linkedSignal({ source: this.make, computation: () => '' });

  protected readonly examples = Examples;
  protected readonly blankPlates = Array(15);

  // A resource throws when it is read after a failure, so hasValue() is checked first.
  protected readonly years = computed(() =>
    this.modelYears.hasValue() ? this.modelYears.value() : [],
  );
  protected readonly selectedMake = computed(() =>
    this.makes.hasValue() ? this.makes.value().find((make) => make.id === this.make()) : undefined,
  );
  protected readonly allModels = computed(() =>
    this.models.hasValue() ? this.models.value() : [],
  );

  protected readonly typeCounts = computed(() => countByType(this.allModels()));
  protected readonly shownModels = computed(() => {
    const text = this.search().trim().toLowerCase();

    return this.allModels()
      .filter((model) => model.name.toLowerCase().includes(text) && this.hasSelectedType(model))
      .map((model) => ({ ...model, vehicleTypes: this.selectedFirst(model.vehicleTypes) }));
  });
  protected readonly heading = computed(() => {
    if (this.models.isLoading()) {
      return 'Loading…';
    }

    const count = this.shownModels().length;
    return count === 1 ? '1 model' : `${count} models`;
  });

  constructor() {
    // Names the browser tab, so tabs, bookmarks and the history can be told apart.
    effect(() => {
      const make = this.selectedMake();
      this.title.setTitle(
        make ? `${make.name} ${this.year()} | Vehicle Explorer` : 'Vehicle Explorer',
      );
    });
  }

  /** Changes part of the selection and keeps the rest. Null removes a value. */
  protected select(selection: { make?: number; year?: number; type?: number | null }): void {
    this.router.navigate([], { queryParams: selection, queryParamsHandling: 'merge' });
  }

  protected retry(): void {
    this.failed().forEach((resource) => resource.reload());
  }

  protected showAll(): void {
    this.search.set('');
    this.select({ type: null });
  }

  private hasSelectedType(model: VehicleModel): boolean {
    return !this.type() || model.vehicleTypes.some((type) => type.id === this.type());
  }

  /** The first type decides the colour of a plate, so all plates get the colour of the selected type. */
  private selectedFirst(types: VehicleType[]): VehicleType[] {
    return [
      ...types.filter((type) => type.id === this.type()),
      ...types.filter((type) => type.id !== this.type()),
    ];
  }
}

function toId(value: string | undefined): number | undefined {
  const id = Number(value);
  return Number.isInteger(id) && id > 0 ? id : undefined;
}

function thisYear(): number {
  return new Date().getFullYear();
}
