import { TestBed } from '@angular/core/testing';
import { ModelTile } from './model-tile';

describe('ModelTile', () => {
  it('writes every type of the model, and draws the first one', async () => {
    const fixture = TestBed.createComponent(ModelTile);
    fixture.componentRef.setInput('name', 'Transit');
    fixture.componentRef.setInput('types', [
      { id: 7, name: 'Multipurpose Passenger Vehicle (MPV)' },
      { id: 5, name: 'Bus' },
    ]);
    await fixture.whenStable();

    const tile: HTMLElement = fixture.nativeElement;
    expect(tile.querySelector('p')!.textContent).toBe('MPV, Bus');
    expect(tile.querySelector('[data-type]')!.getAttribute('data-type')).toBe('7');
  });
});
