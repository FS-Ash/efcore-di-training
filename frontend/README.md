# TrainingPlan — Frontend

A minimal Vue 3 application supporting the technical training plan's automated testing and CI/CD activities.

## Technology Stack

- Vue 3
- Vite
- Vitest
- Vue Test Utils
- jsdom

## Setup and Commands

| Command | Purpose |
|---|---|
| `npm ci` | Install dependencies using the lockfile. |
| `npm run dev` | Start the local development server. |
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