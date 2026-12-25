import { provideHttpClient } from '@angular/common/http';
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import {
  provideRouter,
  withComponentInputBinding,
  withEnabledBlockingInitialNavigation,
} from '@angular/router';
import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(),
    provideRouter(
      routes,
      // Turns ?make=474 into the page's `make` input.
      withComponentInputBinding(),
      // Reads the URL before the first draw, so a shared link does not start with an empty page.
      withEnabledBlockingInitialNavigation(),
    ),
  ],
};
