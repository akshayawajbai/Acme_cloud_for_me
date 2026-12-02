/**
 * Gateway route prefixes of the backend APIs (`Source/Backend`, YARP gateway). The list is the same in every app (rule F-15), so a module of any
 * app can call any API it needs. `apiPath('auth', '{Controller}', '{Action}')` gives `/auth/api/v1/{Controller}/{Action}`. Services never write a URL inline.
 */
export const API_PREFIX = {
  auth: 'auth',
  masters: 'masters',
  finance: 'finance',
  investments: 'investments',
  budget: 'budget',
  assets: 'assets',
  payroll: 'payroll',
  reports: 'reports',
  utilities: 'utilities',
  office: 'office',
  migration: 'migration',
  tools: 'tools',
  tickets: 'tickets',
  administration: 'administration',
  common: 'common',
  mapping: 'mapping',
} as const

export type ApiService = keyof typeof API_PREFIX

export const apiPath = (service: ApiService, controller: string, action?: string): string =>
  `/${API_PREFIX[service]}/api/v1/${controller}${action ? `/${action}` : ''}`
