---
name: add-angular-view
description: Use when adding a new page (view) to the SolarGuard frontend (frontend/src), e.g. a new route reachable from the nav, or replacing an existing placeholder route with a real page. Follows the project's standalone-component + signals pattern.
---

# Add a frontend view

Views live in `frontend/src/views/<naziv>-view/` with three files: `<naziv>-view.ts`, `<naziv>-view.html`, `<naziv>-view.spec.ts`. See `forecast-view/` for a small, representative example.

## Steps

1. Create the folder and the three files. The component class:
   - `standalone` implicit (no `NgModule`), `imports: [...]` lists only what the template uses (`FormsModule`, `RouterLink`, shared components, etc.).
   - State is `signal()`/`computed()`, not RxJS subjects or class fields reassigned directly.
   - Data loading goes in `ngOnInit` via a service in `frontend/src/services/` (`inject(XService)`), subscribing and calling `.set(...)` on signals; errors go through `errorText(e)` from `shared/http/error-text`.
   - If the page needs a backend endpoint that doesn't exist yet, use the `add-api-endpoint` skill first (or in parallel) and add the matching method to the relevant `frontend/src/services/*-service.ts` + a DTO in `services/dtos/`.
2. Register the route in `frontend/src/app/app.routes.ts`, lazy-loaded (`loadComponent: () => import(...).then((m) => m.ViewName)`), with the right `canActivate`/`canActivateChild` guard (`roleGuard(...)` from `shared/guards/role-guard`, see existing routes for which roles see which page).
   - If you are replacing an existing `Placeholder` route (e.g. `porocila`), remove the `component: Placeholder, data: { ... }` and point the route at the new view instead.
3. Write `<naziv>-view.spec.ts` with Vitest (see any existing `*.spec.ts` for the Angular TestBed setup used in this repo) covering at least: initial load state, and the main user interaction (filtering, submitting a form, etc.).
4. Run `npm run lint` and `npx ng test --watch=false` from `frontend/` before considering the view done.
