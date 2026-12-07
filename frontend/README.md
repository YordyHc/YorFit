# Frontend

This project was generated using [Angular CLI](https://github.com/angular/angular-cli) version 22.2.0.

## Development server

Create a local `.env` file from `.env.example`. During development, `NG_APP_API_URL=/api` uses MSW to mock the API locally; no backend URL is needed. `npm start` generates `public/runtime-config.js` from `.env`; if that file is missing during development, the app defaults to `/api`. The service worker script is served from `public/mockServiceWorker.js`, while request handlers and mock data live in `src/mocks`. For production, set `NG_APP_API_URL` to the backend API base URL.

```bash
cp .env.example .env
npm start
```

Once the server is running, open your browser and navigate to `http://localhost:4200/`. The application will automatically reload whenever you modify any of the source files.

## API requests

Inject `ApiClientService` into a page or feature service and pass paths relative to `NG_APP_API_URL` (for example, `socios/listado`). It exposes typed `get`, `post`, `put`, `patch`, and `delete` methods; GET/DELETE options accept `HttpParams` and `HttpHeaders`.

MSW starts automatically in Angular development mode and bypasses requests without a matching handler. The member mocks implement the current backend response shape for `GET /api/socios/listado`, `GET /api/socios/{id}`, and `DELETE /api/socios/{id}`.

## Styling

Use Tailwind utility classes in component templates. Keep global theme tokens, base styles, and Tailwind's import in `src/styles.scss`.

## Code scaffolding

Angular CLI includes powerful code scaffolding tools. To generate a new component, run:

```bash
ng generate component component-name
```

For a complete list of available schematics (such as `components`, `directives`, or `pipes`), run:

```bash
ng generate --help
```

## Building

To build the project, ensure `.env` contains the API URL and run:

```bash
npm run build
```

This will compile your project and store the build artifacts in the `dist/` directory. By default, the production build optimizes your application for performance and speed.

## Running unit tests

To execute unit tests with the [Vitest](https://vitest.dev/) test runner, use the following command:

```bash
npm test
```

## Running end-to-end tests

For end-to-end (e2e) testing, run:

```bash
ng e2e
```

Angular CLI does not come with an end-to-end testing framework by default. You can choose one that suits your needs.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
