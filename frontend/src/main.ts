import { bootstrapApplication } from '@angular/platform-browser';
import { isDevMode } from '@angular/core';
import { appConfig } from './app/app.config';
import { App } from './app/app';

async function startApplication(): Promise<void> {
  await bootstrapApplication(App, appConfig);
}

startApplication().catch((error: unknown) => console.error(error));
