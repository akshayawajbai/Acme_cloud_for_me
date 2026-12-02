import { keepPreviousData, useQuery } from '@tanstack/react-query'
import type { SampleVoucherQuery } from '../types/ComponentLibrary.types'
import { loadSampleVoucherPage } from '../utils/componentLibraryUtils'

/** The query keys of the Component Library (the whole query is part of the key, F-14). */
export const componentLibraryKeys = {
  all: ['component-library'] as const,
  vouchers: (query: SampleVoucherQuery) => [...componentLibraryKeys.all, 'vouchers', query] as const,
}

/** One page of the sample vouchers, the way a list page reads one page of its API: the previous rows stay while the next page loads. */
export function useSampleVouchers(query: SampleVoucherQuery) {
  return useQuery({ queryKey: componentLibraryKeys.vouchers(query), queryFn: () => loadSampleVoucherPage(query), placeholderData: keepPreviousData })
}
