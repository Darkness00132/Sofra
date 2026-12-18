import { z } from "zod"
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"
import {
  foodCategorySchema,
  type FoodCategory,
} from "@/features/discovery"
import {
  orderDetailsResponseSchema,
  pagedOrderSummariesSchema,
  type OrderDetails,
  type OrderSummariesPage,
} from "@/features/orders"
import { api } from "@/shared/api/client"
import { selectIsAuthenticated, useAuthStore } from "@/shared/stores/auth.store"
import {
  adminAccountSchema,
  adminApplicationSchema,
  adminDashboardSchema,
  adminRestaurantSchema,
  pagedAdminAccountsSchema,
  pagedAdminApplicationsSchema,
  pagedAdminRestaurantsSchema,
  type AdminAccount,
  type AdminAccountsPage,
  type AdminApplication,
  type AdminApplicationsPage,
  type AdminDashboard,
  type AdminOrderFilter,
  type AdminRestaurant,
  type AdminRestaurantsPage,
  type DecideApplicationRequest,
  type SaveFoodCategoryRequest,
  type UpdateRestaurantStatusRequest,
} from "../models/schemas"

/**
 * The admin feature's data module: application review (FR-47, FR-48),
 * restaurant policing (FR-49), order oversight (FR-45, FR-51), accounts
 * (FR-50), platform food categories and the platform dashboard.
 */
// ─── Query keys ──────────────────────────────────────────────────────────────

export const adminQueryKeys = {
  applications: (
    status: string | null,
    search: string | null,
    pageNumber = 1,
    pageSize = 10
  ) => ["admin", "applications", status, search, pageNumber, pageSize] as const,
  restaurants: (
    status: string | null,
    search: string | null,
    pageNumber = 1,
    pageSize = 10
  ) => ["admin", "restaurants", status, search, pageNumber, pageSize] as const,
  orders: (filter: AdminOrderFilter) => ["admin", "orders", filter] as const,
  orderDetails: (orderId: string) => ["admin", "orders", orderId] as const,
  accounts: (
    role: string | null,
    search: string | null,
    pageNumber = 1,
    pageSize = 10
  ) => ["admin", "accounts", role, search, pageNumber, pageSize] as const,
  dashboard: () => ["admin", "dashboard"] as const,
  payments: (
    status: string | null,
    method: string | null,
    pageNumber = 1,
    pageSize = 20
  ) => ["admin", "payments", status, method, pageNumber, pageSize] as const,
}

// ─── Endpoint functions ──────────────────────────────────────────────────────

export async function fetchApplications(
  status: string | null,
  search: string | null,
  pageNumber = 1,
  pageSize = 10
): Promise<AdminApplicationsPage> {
  const params = new URLSearchParams()
  if (status) params.set("status", status)
  if (search) params.set("search", search)
  params.set("pageNumber", String(pageNumber))
  params.set("pageSize", String(pageSize))
  const response = await api.get(
    `/admin/restaurant-applications?${params.toString()}`
  )
  return pagedAdminApplicationsSchema.parse(response.data)
}

export async function decideApplication(
  applicationId: string,
  request: DecideApplicationRequest
): Promise<AdminApplication> {
  const response = await api.post(
    `/admin/restaurant-applications/${applicationId}/status`,
    request
  )
  return adminApplicationSchema.parse(response.data)
}

export async function fetchAdminRestaurants(
  status: string | null,
  search: string | null,
  pageNumber = 1,
  pageSize = 10
): Promise<AdminRestaurantsPage> {
  const params = new URLSearchParams()
  if (status) params.set("status", status)
  if (search) params.set("search", search)
  params.set("pageNumber", String(pageNumber))
  params.set("pageSize", String(pageSize))
  const response = await api.get(`/admin/restaurants?${params.toString()}`)
  return pagedAdminRestaurantsSchema.parse(response.data)
}

export async function updateRestaurantStatus(
  restaurantId: string,
  request: UpdateRestaurantStatusRequest
): Promise<AdminRestaurant> {
  const response = await api.post(
    `/admin/restaurants/${restaurantId}/status`,
    request
  )
  return adminRestaurantSchema.parse(response.data)
}

export async function fetchAdminOrders(
  filter: AdminOrderFilter
): Promise<OrderSummariesPage> {
  const params = new URLSearchParams()
  if (filter.restaurantId) params.set("restaurantId", filter.restaurantId)
  if (filter.customerId) params.set("customerId", filter.customerId)
  if (filter.status) params.set("status", filter.status)
  if (filter.from) params.set("from", filter.from)
  if (filter.to) params.set("to", filter.to)
  params.set("pageNumber", String(filter.pageNumber))
  params.set("pageSize", String(filter.pageSize))

  const response = await api.get(`/admin/orders?${params.toString()}`)
  return pagedOrderSummariesSchema.parse(response.data)
}

export async function fetchAdminOrderDetails(
  orderId: string
): Promise<OrderDetails> {
  const response = await api.get(`/admin/orders/${orderId}`)
  return orderDetailsResponseSchema.parse(response.data)
}

export async function fetchAccounts(
  role: string | null,
  search: string | null,
  pageNumber = 1,
  pageSize = 10
): Promise<AdminAccountsPage> {
  const params = new URLSearchParams()
  if (role) params.set("role", role)
  if (search) params.set("search", search)
  params.set("pageNumber", String(pageNumber))
  params.set("pageSize", String(pageSize))
  const response = await api.get(`/admin/accounts?${params.toString()}`)
  return pagedAdminAccountsSchema.parse(response.data)
}

export async function setAccountLock(
  accountId: string,
  locked: boolean
): Promise<void> {
  await api.patch(`/admin/accounts/${accountId}/lock`, { locked })
}

export async function fetchPlatformDashboard(): Promise<AdminDashboard> {
  const response = await api.get("/admin/dashboard")
  return adminDashboardSchema.parse(response.data)
}

export async function addFoodCategory(
  request: SaveFoodCategoryRequest
): Promise<FoodCategory> {
  const response = await api.post("/admin/food-categories", request)
  return foodCategorySchema.parse(response.data)
}

export async function updateFoodCategory(
  categoryId: string,
  request: SaveFoodCategoryRequest
): Promise<FoodCategory> {
  const response = await api.put(`/admin/food-categories/${categoryId}`, request)
  return foodCategorySchema.parse(response.data)
}

export async function removeFoodCategory(categoryId: string): Promise<void> {
  await api.delete(`/admin/food-categories/${categoryId}`)
}

// ─── Queries ─────────────────────────────────────────────────────────────────

/** Admin applications list (status + search filters). Disabled when signed out. */
export function useApplicationsQuery(
  status: string | null,
  search: string | null,
  pageNumber = 1,
  pageSize = 10
) {
  const authenticated = useAuthStore(selectIsAuthenticated)

  return useQuery({
    queryKey: adminQueryKeys.applications(status, search, pageNumber, pageSize),
    queryFn: () => fetchApplications(status, search, pageNumber, pageSize),
    enabled: authenticated,
  })
}

/** Admin restaurants list (status + search filters). */
export function useAdminRestaurantsQuery(
  status: string | null,
  search: string | null,
  pageNumber = 1,
  pageSize = 10
) {
  const authenticated = useAuthStore(selectIsAuthenticated)

  return useQuery({
    queryKey: adminQueryKeys.restaurants(status, search, pageNumber, pageSize),
    queryFn: () => fetchAdminRestaurants(status, search, pageNumber, pageSize),
    enabled: authenticated,
  })
}

/** Admin platform-wide orders list. */
export function useAdminOrdersQuery(filter: AdminOrderFilter) {
  const authenticated = useAuthStore(selectIsAuthenticated)

  return useQuery({
    queryKey: adminQueryKeys.orders(filter),
    queryFn: () => fetchAdminOrders(filter),
    enabled: authenticated,
  })
}

/** Admin accounts list (role filter + search). */
export function useAccountsQuery(
  role: string | null,
  search: string | null,
  pageNumber = 1,
  pageSize = 10
) {
  const authenticated = useAuthStore(selectIsAuthenticated)

  return useQuery({
    queryKey: adminQueryKeys.accounts(role, search, pageNumber, pageSize),
    queryFn: () => fetchAccounts(role, search, pageNumber, pageSize),
    enabled: authenticated,
  })
}

/** One order's full details for administrator oversight. */
export function useAdminOrderDetails(orderId: string) {
  const authenticated = useAuthStore(selectIsAuthenticated)

  return useQuery({
    queryKey: adminQueryKeys.orderDetails(orderId),
    queryFn: () => fetchAdminOrderDetails(orderId),
    enabled: authenticated && orderId !== "",
  })
}

/** Platform dashboard statistics. */
export function useAdminDashboardQuery() {
  const authenticated = useAuthStore(selectIsAuthenticated)

  return useQuery({
    queryKey: adminQueryKeys.dashboard(),
    queryFn: fetchPlatformDashboard,
    enabled: authenticated,
  })
}

// ─── Mutations ───────────────────────────────────────────────────────────────

/** Decide an application: approve or reject with a reason (FR-48). */
export function useDecideApplicationMutation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      applicationId,
      request,
    }: {
      applicationId: string
      request: DecideApplicationRequest
    }) => decideApplication(applicationId, request),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["admin", "applications"] })
      queryClient.invalidateQueries({ queryKey: ["admin", "restaurants"] })
      queryClient.invalidateQueries({ queryKey: adminQueryKeys.dashboard() })
    },
  })
}

/** Suspend or reinstate a restaurant (FR-49, BR-09). */
export function useUpdateRestaurantStatusMutation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      restaurantId,
      request,
    }: {
      restaurantId: string
      request: UpdateRestaurantStatusRequest
    }) => updateRestaurantStatus(restaurantId, request),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["admin", "restaurants"] })
      queryClient.invalidateQueries({ queryKey: adminQueryKeys.dashboard() })
    },
  })
}

/** Lock or unlock a user account (FR-50). */
export function useSetAccountLockMutation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      accountId,
      locked,
    }: {
      accountId: string
      locked: boolean
    }) => setAccountLock(accountId, locked),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["admin", "accounts"] })
    },
  })
}

export function useAddFoodCategoryMutation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: SaveFoodCategoryRequest) => addFoodCategory(request),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["discovery", "food-categories"],
      })
    },
  })
}

export function useUpdateFoodCategoryMutation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      categoryId,
      request,
    }: {
      categoryId: string
      request: SaveFoodCategoryRequest
    }) => updateFoodCategory(categoryId, request),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["discovery", "food-categories"],
      })
    },
  })
}

export function useRemoveFoodCategoryMutation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (categoryId: string) => removeFoodCategory(categoryId),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["discovery", "food-categories"],
      })
    },
  })
}

// ─── Payments oversight (read models) ────────────────────────────────────────

const adminPaymentSchema = z.object({
  id: z.guid(),
  orderId: z.guid(),
  amount: z.number(),
  paymentMethod: z.string(),
  status: z.string(),
  paidAt: z.iso.datetime().nullable(),
})

const adminPaymentPageSchema = z.object({
  items: z.array(adminPaymentSchema),
  pageNumber: z.number().int(),
  pageSize: z.number().int(),
  totalCount: z.number().int(),
})

export type AdminPayment = z.infer<typeof adminPaymentSchema>
export type AdminPaymentPage = z.infer<typeof adminPaymentPageSchema>

export async function fetchAdminPayments(
  status: string | null,
  method: string | null,
  pageNumber = 1,
  pageSize = 20
): Promise<AdminPaymentPage> {
  const params = new URLSearchParams()
  if (status) params.set("status", status)
  if (method) params.set("method", method)
  params.set("pageNumber", String(pageNumber))
  params.set("pageSize", String(pageSize))

  const response = await api.get(`/admin/payments?${params.toString()}`)
  return adminPaymentPageSchema.parse(response.data)
}

/** Admin payments list (status + method filters). */
export function useAdminPaymentsQuery(
  status: string | null,
  method: string | null,
  pageNumber = 1,
  pageSize = 20
) {
  const authenticated = useAuthStore(selectIsAuthenticated)

  return useQuery({
    queryKey: adminQueryKeys.payments(status, method, pageNumber, pageSize),
    queryFn: () => fetchAdminPayments(status, method, pageNumber, pageSize),
    enabled: authenticated,
  })
}

// payments filter state lives in the page (plain client state)
export interface AdminPaymentFilter {
  status: string | null
  method: string | null
}

export type { AdminAccount, AdminApplication, AdminRestaurant }
export { adminAccountSchema, adminApplicationSchema }
