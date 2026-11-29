/**
 * Shared display formatting: money, timestamps and the human-readable labels
 * for the enums the API carries as bare identifiers (e.g. "CashOnDelivery").
 * Change CURRENCY in one place if the marketplace currency changes.
 */

export const CURRENCY = "EGP"

/** "11" → "EGP 11.00" — money always shows the currency and two decimals. */
export function formatMoney(value: number): string {
  return `${CURRENCY} ${value.toFixed(2)}`
}

/** "2026-11-29T13:39:49" → "29 Nov 2026, 13:39" — no seconds, stable locale. */
export function formatDateTime(value: string): string {
  return new Intl.DateTimeFormat("en-GB", {
    day: "numeric",
    month: "short",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  }).format(new Date(value))
}

/** API enum identifier → user-facing text; falls back to the raw value. */
function withLabels(labels: Record<string, string>, value: string | null): string {
  if (!value) return "unknown"
  return labels[value] ?? value
}

export function paymentMethodLabel(value: string | null): string {
  return withLabels(
    { CashOnDelivery: "Cash on delivery", OnlinePayment: "Online payment" },
    value
  )
}

export function paymentStatusLabel(value: string | null): string {
  return withLabels(
    {
      Pending: "Pending",
      Completed: "Completed",
      Failed: "Failed",
      Refunded: "Refunded",
      Cancelled: "Cancelled",
    },
    value
  )
}

export function deliveryStatusLabel(value: string | null): string {
  return withLabels(
    {
      NotApplicable: "Not applicable",
      Pending: "Pending",
      Collected: "Collected",
      InTransit: "In transit",
      Delivered: "Delivered",
    },
    value
  )
}

export function restaurantStatusLabel(value: string | null): string {
  return withLabels(
    {
      PendingApproval: "Pending approval",
      Approved: "Approved",
      Rejected: "Rejected",
      Suspended: "Suspended",
    },
    value
  )
}
