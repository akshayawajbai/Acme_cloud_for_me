import type { RouteObject } from 'react-router-dom'

/**
 * The development-only Component Library (`/components`, frontend-standards F-5). The app router adds these routes only when `isDevBuild` is true. The
 * list itself is also empty outside a development build: the bundler leaves a lazy page out of the build only when the `import()` sits behind a literal
 * condition, and an imported constant (`isDevBuild`) is not one, so this is the one place besides `config/env.ts` that reads `import.meta.env` (F-8).
 */
export const componentLibraryRoutes: RouteObject[] = import.meta.env.DEV
  ? [{ path: '/components', lazy: async () => ({ Component: (await import('../pages/ComponentLibraryPage')).default }) }]
  : []
