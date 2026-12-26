import { TestKey } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatAutocompleteHarness } from '@angular/material/autocomplete/testing';
import { Make } from '../vehicle-api';
import { MakeField } from './make-field';

describe('MakeField', () => {
  const honda = { id: 474, name: 'HONDA' };
  let fixture: ComponentFixture<MakeField>;
  let field: MatAutocompleteHarness;

  beforeEach(async () => {
    fixture = TestBed.createComponent(MakeField);
    fixture.componentRef.setInput('makes', [honda, { id: 460, name: 'FORD' }]);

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
});
