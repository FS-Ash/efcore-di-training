# TrainingPlan — Frontend

A minimal Vue 3 application supporting the technical training plan's automated testing and CI/CD activities.

## Technology Stack

- Vue 3
- Vite
- Vitest
- Vue Test Utils
- jsdom
- ESLint

## Prerequisites

- Node.js (version specified in `.nvmrc`)
- npm

Use the Node.js version specified in `.nvmrc` to remain consistent with the GitHub Actions CI environment.

## Setup and Commands

Execute the following commands from the `frontend` directory.

| Command | Purpose |
|---|---|
| `npm ci` | Install dependencies using the lockfile. |
| `npm run dev` | Start the local development server. |
| `npm run lint` | Run ESLint with zero warnings permitted. |
| `npm test` | Run all frontend automated tests. |
| `npm run build` | Generate a production build. |
| `npm run preview` | Preview the production build. |

## Day 6 — Automated Testing

The `CartSubtotal` component demonstrates reactive state management and computed subtotal calculations.

The automated tests cover:

- Empty cart subtotal.
- Adding an item.
- Updating item quantities.
- Removing an item.
- Accumulating multiple items.
- Removing the final item.
- Updating quantities to zero.
- Fractional monetary values and display formatting.

The tests verify component reactivity and rendered output through exposed component methods. They do not cover end-to-end browser interactions, backend integration, unsupported input validation, or production-grade financial calculations.

Tests explicitly import their required APIs from Vitest. Global Vitest test APIs are not enabled.

## Continuous Integration

The `Frontend` GitHub Actions job is a required status check for pull requests targeting `main`.

The job uses the Node.js version specified in `.nvmrc` and the committed `package-lock.json` for reproducible dependency installation.

To reproduce the frontend CI verification locally, execute:

```powershell
npm ci
npm run lint
npm test
npm run build
```

All commands must complete successfully before requesting a pull request review.

See the [root README](../README.md) for the complete CI workflow and backend verification instructions.