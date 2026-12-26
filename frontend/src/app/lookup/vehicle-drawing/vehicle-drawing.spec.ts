import { TestBed } from '@angular/core/testing';
import { VehicleDrawing } from './vehicle-drawing';

describe('VehicleDrawing', () => {
  async function draw(typeId: number): Promise<SVGElement | null> {
    const fixture = TestBed.createComponent(VehicleDrawing);
    fixture.componentRef.setInput('typeId', typeId);
    await fixture.whenStable();

    return fixture.nativeElement.querySelector('svg');
  }

  it('has a drawing for every vehicle type NHTSA uses', async () => {
    for (const typeId of [1, 2, 3, 5, 6, 7, 9, 10, 13]) {
      expect(await draw(typeId), `type ${typeId}`).not.toBeNull();
    }
  });

  it('stays empty for a type it does not know', async () => {
    expect(await draw(99)).toBeNull();
  });
});
