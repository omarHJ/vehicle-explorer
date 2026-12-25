import { TestKey } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatAutocompleteHarness } from '@angular/material/autocomplete/testing';
import { provideRouter } from '@angular/router';
import { Make } from '../vehicle-api';
import { SearchPlate } from './search-plate';

describe('SearchPlate', () => {
  const honda = { id: 474, name: 'HONDA' };
  let fixture: ComponentFixture<SearchPlate>;
  let field: MatAutocompleteHarness;

  beforeEach(async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });

    fixture = TestBed.createComponent(SearchPlate);
    fixture.componentRef.setInput('makes', [honda, { id: 460, name: 'FORD' }]);
    fixture.componentRef.setInput('years', [2016, 2015]);
    fixture.componentRef.setInput('year', 2015);

    field = await TestbedHarnessEnvironment.loader(fixture).getHarness(MatAutocompleteHarness);
  });

  it('offers the makes that match the typed text and reports the picked one', async () => {
    let picked: Make | undefined;
    fixture.componentInstance.makeSelected.subscribe((make) => (picked = make));

    await field.enterText('hon');
    await field.selectOption({ text: 'HONDA' });

    expect(picked).toEqual(honda);
  });

  it('goes back to the make in use when the text is not picked', async () => {
    fixture.componentRef.setInput('make', honda);
    await fixture.whenStable();

    await field.clear();
    await field.enterText('for');
    expect(await field.getValue()).toBe('for');

    await (await field.host()).sendKeys(TestKey.ESCAPE);

    expect(await field.getValue()).toBe('HONDA');
  });

  it('reports the year from the sticker', () => {
    let picked: number | undefined;
    fixture.componentInstance.yearSelected.subscribe((year) => (picked = year));

    const sticker: HTMLSelectElement = fixture.nativeElement.querySelector('select');
    sticker.value = '2016';
    sticker.dispatchEvent(new Event('change'));

    expect(picked).toBe(2016);
  });
});
