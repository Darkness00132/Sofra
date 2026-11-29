import { Button, buttonVariants } from "@/shared/components/ui/button"
import { useState } from "react"
import { Link, useParams } from "react-router-dom"
import { PageLoader } from "@/shared/components/page-loader"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/shared/components/ui/card"
import {
  deliveryStatusLabel,
  formatDateTime,
  formatMoney,
  paymentMethodLabel,
  paymentStatusLabel,
} from "@/shared/lib/format"
import { useCancelOrderMutation, useOrderDetailsQuery } from "../service/api"

/**
 * Full details of one customer order: items, totals, payment, delivery and the
 * status history (FR-36, FR-43) — plus the cancellation action (FR-39…FR-41).
 */
export function OrderDetailsPage() {
  const { orderId = "" } = useParams()
  const order = useOrderDetailsQuery(orderId)
  const cancel = useCancelOrderMutation()
  const [actionError, setActionError] = useState<string | null>(null)
  const [confirming, setConfirming] = useState(false)

  if (order.isLoading) {
    return (
      <main className="p-4">
        <PageLoader />
      </main>
    )
  }

  if (order.isError || !order.data) {
    return (
      <main className="p-4">
        <p className="text-destructive">The order was not found.</p>
        <Link to="/orders" className={buttonVariants({ variant: "outline" })}>
          Back to my orders
        </Link>
      </main>
    )
  }

  const details = order.data
  const cancellable = details.status === "Pending"
  const cancelled = details.status === "Cancelled"

  return (
    <main className="mx-auto flex min-h-svh max-w-2xl flex-col gap-4 p-4">
      <Link
        to="/orders"
        className={buttonVariants({ variant: "outline", className: "w-fit" })}
      >
        Back to my orders
      </Link>

      <Card>
        <CardHeader>
          <CardTitle>
            {details.restaurantName} — order #{details.id.slice(0, 8)} ·{" "}
            {details.status}
          </CardTitle>
          <CardDescription>
            {details.restaurantName} · {details.fulfilmentType}
            {!cancelled ? ` · ${deliveryStatusLabel(details.deliveryStatus)}` : ""}
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-2 text-sm">
          <p>
            <span className="text-muted-foreground">Payment: </span>
            {paymentMethodLabel(details.paymentMethod)} (
            {paymentStatusLabel(details.paymentStatus)})
          </p>
          {details.deliveryAddress ? (
            <p>
              <span className="text-muted-foreground">Deliver to: </span>
              {details.deliveryAddress}
            </p>
          ) : null}
          <p>
            <span className="text-muted-foreground">Placed: </span>
            {formatDateTime(details.createdAt)}
          </p>
          {details.completedAt ? (
            <p>
              <span className="text-muted-foreground">Completed: </span>
              {formatDateTime(details.completedAt)}
            </p>
          ) : null}
          <div className="mt-2 flex flex-col gap-1">
            {details.items.map((item) => (
              <p key={item.foodItemId}>
                {item.quantity} × {item.foodItemName} @{" "}
                {formatMoney(item.unitPrice)} = {formatMoney(item.lineTotal)}
              </p>
            ))}
          </div>
          <p>
            <span className="text-muted-foreground">Subtotal: </span>
            {formatMoney(details.subtotal)}
          </p>
          <p>
            <span className="text-muted-foreground">Tax: </span>
            {formatMoney(details.tax)}
          </p>
          <p>
            <span className="text-muted-foreground">Delivery fee: </span>
            {formatMoney(details.deliveryFee)}
          </p>
          <p className="text-base font-medium">
            <span className="text-muted-foreground">Total: </span>
            {formatMoney(details.total)}
          </p>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Status history</CardTitle>
        </CardHeader>
        <CardContent className="flex flex-col gap-1 text-sm">
          {details.statusHistory.map((entry, index) => (
            <p key={`${entry.status}-${index}`}>
              {formatDateTime(entry.changedAt)} · {entry.status}
              {entry.reason ? ` — ${entry.reason}` : ""}
            </p>
          ))}
        </CardContent>
      </Card>

      {cancellable ? (
        <Card>
          <CardHeader>
            <CardTitle>Cancel this order</CardTitle>
            <CardDescription>
              Pending orders can be cancelled. After the restaurant accepts,
              cancellation follows the restaurant's policy.
            </CardDescription>
          </CardHeader>
          <CardContent className="flex flex-col gap-2">
            {actionError ? (
              <p className="text-sm text-destructive">{actionError}</p>
            ) : null}
            <Button
              variant="destructive"
              disabled={cancel.isPending}
              onClick={() => {
                if (!confirming) {
                  setConfirming(true)
                  return
                }
                cancel.mutate(
                  {
                    orderId: details.id,
                    request: { reason: "CustomerRequested", note: null },
                  },
                  {
                    onSuccess: () => {
                      setActionError(null)
                      setConfirming(false)
                    },
                    onError: (error) => setActionError(error.message),
                  }
                )
              }}
            >
              {cancel.isPending
                ? "Cancelling…"
                : confirming
                  ? "Click again to confirm cancellation"
                  : "Cancel order"}
            </Button>
          </CardContent>
        </Card>
      ) : null}
    </main>
  )
}
