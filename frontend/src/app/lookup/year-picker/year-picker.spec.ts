import { ComponentFixture, TestBed } from '@angular/core/testing';
import { YearPicker } from './year-picker';

describe('YearPicker', () => {
  let fixture: ComponentFixture<YearPicker>;
  let picker: HTMLElement;
  let picked: number[];

  beforeEach(async () => {
    fixture = TestBed.createComponent(YearPicker);
    fixture.componentRef.setInput('years', [2016, 2015, 2014]);
    fixture.componentRef.setInput('year', 2015);
    await fixture.whenStable();

    picker = fixture.nativeElement;
    picked = [];
    fixture.componentInstance.yearSelected.subscribe((year) => picked.push(year));
  });

  function button(name: string): HTMLButtonElement {
    return picker.querySelector(`button[aria-label="${name}"]`)!;
  }

  it('reports a year from the list', () => {
    const list = picker.querySelector('select')!;
    list.value = '2014';
    list.dispatchEvent(new Event('change'));

    expect(picked).toEqual([2014]);
  });

  it('goes one year back or forward, but not past the list', async () => {
    button('Previous year').click();
    button('Next year').click();
    expect(picked).toEqual([2014, 2016]);

    fixture.componentRef.setInput('year', 2016);
    await fixture.whenStable();
    expect(button('Next year').disabled).toBe(true);
    expect(button('Previous year').disabled).toBe(false);
  });
});
