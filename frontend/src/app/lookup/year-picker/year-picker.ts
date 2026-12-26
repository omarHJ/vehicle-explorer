import { Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-year-picker',
  templateUrl: './year-picker.html',
  styleUrl: './year-picker.scss',
})
export class YearPicker {
  readonly years = input.required<number[]>();
  readonly year = input.required<number>();
  readonly yearSelected = output<number>();

  protected readonly digits = computed(() => this.year().toString().split(''));
}
