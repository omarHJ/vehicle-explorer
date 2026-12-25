import { HttpErrorResponse } from '@angular/common/http';

export function toErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong. Please try again.';
  }

  if (error.status === 0) {
    return 'We could not reach the server. Check your connection and try again.';
  }

  // Our API explains its errors (ProblemDetails). A proxy in front of it may send HTML instead.
  const problem = error.error;
  const validationMessage = Object.values<string[]>(problem?.errors ?? {})[0]?.[0];

  return (
    validationMessage ??
    problem?.detail ??
    'The server had a problem answering. Please try again in a moment.'
  );
}
