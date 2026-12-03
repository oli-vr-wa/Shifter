import apiClient from '@/lib/client';
import type { ClientListItem, ClientQueryFilter, ClientRequest } from '@/features/clients/types';
import type { PageResult } from '@/shared/types';
import { toQueryParams } from '@/lib/query/query-params';



export const clientService = {
  getAll: (filter: ClientQueryFilter = {}) => apiClient.get<PageResult<ClientListItem>>('/clients', { params: toQueryParams(filter), }),
  getById: (id: string) => apiClient.get<ClientRequest>(`/clients/${id}`),
  create: (data: ClientRequest) => apiClient.post('/clients', data),
  update: (id: string, data: ClientRequest) => apiClient.patch(`/clients/${id}`, data),
};
