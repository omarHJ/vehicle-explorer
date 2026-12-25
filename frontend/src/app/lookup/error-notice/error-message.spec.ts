import { HttpErrorResponse } from '@angular/common/http';
import { toErrorMessage } from './error-message';

function failedRequest(status: number, body: unknown = null): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: body });
}

describe('toErrorMessage', () => {
  it('shows the reason our API gives', () => {
    const error = failedRequest(502, { detail: 'NHTSA is not responding.' });

    expect(toErrorMessage(error)).toBe('NHTSA is not responding.');
  });

  it('shows the validation message for invalid input', () => {
    const error = failedRequest(400, { errors: { year: ['The year is out of range.'] } });

    expect(toErrorMessage(error)).toBe('The year is out of range.');
  });

  it('never shows the HTML error page of a proxy', () => {
    const error = failedRequest(502, '<html>Bad Gateway</html>');

    expect(toErrorMessage(error)).toContain('The server had a problem');
  });

  it('explains a lost connection', () => {
    expect(toErrorMessage(failedRequest(0))).toContain('could not reach the server');
  });
});
