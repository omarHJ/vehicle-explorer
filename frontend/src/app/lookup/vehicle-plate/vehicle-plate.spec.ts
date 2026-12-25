import { TestBed } from '@angular/core/testing';
import { VehiclePlate } from './vehicle-plate';

describe('VehiclePlate', () => {
  it('shortens the year to two digits and long type names to their abbreviation', async () => {
    const fixture = TestBed.createComponent(VehiclePlate);
    fixture.componentRef.setInput('top', 'FORD');
    fixture.componentRef.setInput('text', 'Escape');
    fixture.componentRef.setInput('types', [
      { id: 7, name: 'Multipurpose Passenger Vehicle (MPV)' },
      { id: 3, name: 'Truck' },
    ]);
    fixture.componentRef.setInput('year', 2005);
    await fixture.whenStable();

    const plate: HTMLElement = fixture.nativeElement;
    expect(plate.querySelector('.plate-sticker')!.textContent).toBe('05');
    expect(plate.querySelector('.plate-bottom')!.textContent).toBe('MPV, Truck');
  });
});
