import {
  HttpErrorResponse,
  HttpInterceptorFn,
  HttpResponse,
  provideHttpClient,
  withInterceptors,
} from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of, throwError } from 'rxjs';
import { routes } from '../app.routes';

const HondaModels = '/api/makes/474/models?year=2015';

describe('LookupPage', () => {
  let answers: Record<string, unknown>;
  let requestedUrls: string[];
  let page: HTMLElement;
  let harness: RouterTestingHarness;

  /** Answers every request from the `answers` object instead of the network. */
  const fakeApi: HttpInterceptorFn = (request) => {
    requestedUrls.push(request.urlWithParams);
    const answer = answers[request.urlWithParams];

    return answer instanceof HttpErrorResponse
      ? throwError(() => answer)
      : of(new HttpResponse({ body: answer }));
  };

  beforeEach(() => {
    requestedUrls = [];
    answers = {
      '/api/makes': [{ id: 474, name: 'HONDA' }],
      '/api/model-years': [2016, 2015],
      [HondaModels]: [
        { id: 1, name: 'Civic', vehicleTypes: [{ id: 2, name: 'Passenger Car' }] },
        {
          id: 2,
          name: 'Ridgeline',
          vehicleTypes: [
            { id: 3, name: 'Truck' },
            { id: 10, name: 'Incomplete Vehicle' },
          ],
        },
      ],
    };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([fakeApi])),
        provideRouter(routes, withComponentInputBinding()),
      ],
    });
  });

  async function open(url: string): Promise<void> {
    harness = await RouterTestingHarness.create(url);
    page = harness.fixture.nativeElement;
    await harness.fixture.whenStable();
  }

  async function click(selector: string): Promise<void> {
    page.querySelector<HTMLElement>(selector)!.click();
    await harness.fixture.whenStable();
  }

  async function findModel(text: string): Promise<void> {
    const field = page.querySelector<HTMLInputElement>('input[type=search]')!;
    field.value = text;
    field.dispatchEvent(new Event('input'));
    await harness.fixture.whenStable();
  }

  function modelsShown(): string[] {
    return [...page.querySelectorAll('.wall h3')].map((name) => name.textContent);
  }

  it('asks for no models until a make is chosen', async () => {
    await open('/');

    expect(requestedUrls).toEqual(['/api/makes', '/api/model-years']);
    expect(page.textContent).toContain('Or start with one of these');
  });

  it('shows a plate for every model of the make and year in the URL', async () => {
    await open('/?make=474&year=2015');

    expect(modelsShown()).toEqual(['Civic', 'Ridgeline']);
  });

  it('names the browser tab after the make and year', async () => {
    await open('/');
    expect(document.title).toBe('Vehicle Explorer');

    await harness.navigateByUrl('/?make=474&year=2015');
    expect(document.title).toBe('HONDA 2015 | Vehicle Explorer');
  });

  it('filters by vehicle type through the URL, without a new request', async () => {
    await open('/?make=474&year=2015');
    const requestsBefore = requestedUrls.length;

    await click('app-type-filter a[data-type="10"]');

    expect(TestBed.inject(Router).url).toBe('/?make=474&year=2015&type=10');
    expect(modelsShown()).toEqual(['Ridgeline']);
    // The plate takes the colour of the selected type, although it is a truck first.
    expect(page.querySelector('.wall .plate')!.getAttribute('data-type')).toBe('10');
    expect(requestedUrls.length).toBe(requestsBefore);
  });

  it('finds a model by part of its name, and can show all again', async () => {
    await open('/?make=474&year=2015');

    await findModel('CIV');
    expect(modelsShown()).toEqual(['Civic']);

    await findModel('xyz');
    expect(modelsShown()).toEqual([]);

    await click('main > p button');
    expect(modelsShown()).toEqual(['Civic', 'Ridgeline']);
  });

  it('explains a failure and loads again on request', async () => {
    const models = answers[HondaModels];
    answers[HondaModels] = new HttpErrorResponse({
      status: 502,
      error: { detail: 'NHTSA is down.' },
    });

    await open('/?make=474&year=2015');
    expect(page.textContent).toContain('NHTSA is down.');

    answers[HondaModels] = models;
    await click('app-error-notice button');
    expect(modelsShown()).toEqual(['Civic', 'Ridgeline']);
  });

  it('says so when NHTSA lists no models', async () => {
    answers[HondaModels] = [];

    await open('/?make=474&year=2015');

    expect(page.textContent).toContain('NHTSA has no 2015 models for this make');
  });
});
