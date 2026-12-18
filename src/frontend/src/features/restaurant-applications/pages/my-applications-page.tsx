import { Link } from "react-router-dom"
import { PageLoader } from "@/shared/components/page-loader"
import { buttonVariants } from "@/shared/components/ui/button"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/shared/components/ui/card"
import { useMyApplicationsQuery } from "../service/api"
import {
  formatDateTime,
  restaurantStatusLabel,
} from "@/shared/lib/format"

/**
 * Tracks the signed-in user's own applications and their review status
 * (FR-47 tracking side).
 */
export function MyApplicationsPage() {
  const applications = useMyApplicationsQuery()
  const hasApproved = applications.data?.some((app) => app.status === "Approved") ?? false
  const hasPending = applications.data?.some((app) => app.status === "PendingApproval") ?? false

  return (
    <main className="mx-auto flex min-h-svh max-w-2xl flex-col gap-4 p-4">
      <div className="flex items-center justify-between gap-2">
        <h1 className="text-2xl font-semibold">My applications</h1>
        <div className="flex items-center gap-2">
          {hasApproved ? (
            <Link to="/restaurant/dashboard" className={buttonVariants({})}>
              Open kitchen portal
            </Link>
          ) : !hasPending ? (
            <Link to="/restaurants/apply" className={buttonVariants({})}>
              New application
            </Link>
          ) : null}
        </div>
      </div>

      {applications.isLoading ? (
        <PageLoader />
      ) : applications.isError ? (
        <p className="text-destructive">Could not load your applications.</p>
      ) : (applications.data?.length ?? 0) === 0 ? (
        <p className="text-muted-foreground">
          You have not applied yet. Submit an application to open a storefront.
        </p>
      ) : (
        applications.data!.map((application) => (
          <Card key={application.id}>
            <CardHeader>
              <CardTitle>{application.restaurantName}</CardTitle>
              <CardDescription>
                Submitted {formatDateTime(application.createdAt)} ·{" "}
                {restaurantStatusLabel(application.status)}
              </CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col gap-1 text-sm">
              <p>{application.description}</p>
              {application.rejectionReason ? (
                <p className="text-destructive">
                  Rejection reason: {application.rejectionReason}
                </p>
              ) : null}
              {application.reviewedAt ? (
                <p className="text-muted-foreground">
                  Reviewed {formatDateTime(application.reviewedAt)}
                </p>
              ) : null}
            </CardContent>
          </Card>
        ))
      )}
    </main>
  )
}
