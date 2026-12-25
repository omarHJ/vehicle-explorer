import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, input, output } from '@angular/core';
import { toErrorMessage } from './error-message';

@Component({
  selector: 'app-error-notice',
  template: `
    <p>{{ message() }}</p>
    @if (canRetry()) {
      <button type="button" (click)="retry.emit()">Try again</button>
    }
  `,
  styleUrl: './error-notice.scss',
  host: { role: 'alert' },
})
export class ErrorNotice {
  readonly error = input.required<unknown>();
  readonly retry = output<void>();

  protected readonly message = computed(() => toErrorMessage(this.error()));

  // A 400 means the input was wrong, so sending it again cannot help.
  protected readonly canRetry = computed(() => {
    const error = this.error();
    return !(error instanceof HttpErrorResponse && error.status === 400);
  });
}
