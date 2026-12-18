import { useState } from "react"
import { FileCheck2 } from "lucide-react"
import { toast } from "sonner"
import { isApiError } from "@/shared/api/client"
import { PageLoader } from "@/shared/components/page-loader"
import { SurfaceHeader } from "@/shared/components/surface-header"
import { Button } from "@/shared/components/ui/button"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/shared/components/ui/card"
import { Input } from "@/shared/components/ui/input"
import { formatDateTime, restaurantStatusLabel } from "@/shared/lib/format"
import { useApplicationsQuery, useDecideApplicationMutation } from "../service/api"

/**
 * Administrator review of restaurant applications (FR-47, FR-48): approve
 * materializes the restaurant and grants the owner the Restaurant role;
 * rejection records a reason.
 */
export function ApplicationsReviewPage() {
  const [status, setStatus] = useState<string | null>("PendingApproval")
  const [search, setSearch] = useState("")
  const [pageNumber, setPageNumber] = useState(1)
  const [reasons, setReasons] = useState<Record<string, string>>({})

  const applications = useApplicationsQuery(status, search, pageNumber, 10)
  const decide = useDecideApplicationMutation()
  const pageCount = applications.data
    ? Math.max(
        1,
        Math.ceil(applications.data.totalCount / applications.data.pageSize)
      )
    : 1

  return (
    <div className="mx-auto flex w-full max-w-3xl flex-col gap-4">
      <SurfaceHeader
        icon={FileCheck2}
        kicker="Administrator"
        title="Applications"
        description="Approve a kitchen onto the marketplace, or reject it with a reason."
      />

      <div className="flex flex-col gap-2">
        <select
          className="rounded-md border bg-background px-3 py-2 text-sm"
          value={status ?? ""}
          onChange={(event) => {
            setStatus(event.target.value || null)
            setPageNumber(1)
          }}
          aria-label="Filter by status"
        >
          <option value="">All statuses</option>
          <option value="PendingApproval">Pending approval</option>
          <option value="Approved">Approved</option>
          <option value="Rejected">Rejected</option>
        </select>
        <Input
          placeholder="Search by restaurant name…"
          value={search}
          onChange={(event) => {
            setSearch(event.target.value)
            setPageNumber(1)
          }}
        />
      </div>

      {applications.isLoading ? (
        <PageLoader />
      ) : applications.isError ? (
        <p className="text-destructive">Could not load applications.</p>
      ) : (applications.data?.items.length ?? 0) === 0 ? (
        <p className="text-muted-foreground">No applications in this view.</p>
      ) : (
        applications.data!.items.map((application) => (
          <Card key={application.id}>
            <CardHeader>
              <CardTitle>{application.restaurantName}</CardTitle>
              <CardDescription>
                {application.applicantEmail} ·{" "}
                {restaurantStatusLabel(application.status)} ·{" "}
                {formatDateTime(application.createdAt)}
              </CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col gap-2">
              <p className="text-sm">{application.description}</p>
              <p className="text-sm text-muted-foreground">
                {application.address} · {application.phone}
              </p>
              {application.rejectionReason ? (
                <p className="text-sm text-destructive">
                  Rejection reason: {application.rejectionReason}
                </p>
              ) : null}
              {application.status === "PendingApproval" ? (
                <div className="flex flex-col gap-2 pt-1">
                  <Input
                    placeholder="Rejection reason (optional)"
                    value={reasons[application.id] ?? ""}
                    onChange={(event) =>
                      setReasons((prev) => ({
                        ...prev,
                        [application.id]: event.target.value,
                      }))
                    }
                  />
                  <div className="flex gap-2">
                    <Button
                      disabled={decide.isPending}
                      onClick={() =>
                        decide.mutate(
                          {
                            applicationId: application.id,
                            request: { status: "Approved", reason: null },
                          },
                          {
                            onSuccess: () =>
                              toast.success(
                                `${application.restaurantName} approved.`
                              ),
                            onError: (error) =>
                              toast.error(
                                isApiError(error)
                                  ? error.detail
                                  : "Could not approve application."
                              ),
                          }
                        )
                      }
                    >
                      Approve
                    </Button>
                    <Button
                      variant="destructive"
                      disabled={decide.isPending}
                      onClick={() =>
                        decide.mutate(
                          {
                            applicationId: application.id,
                            request: {
                              status: "Rejected",
                              reason:
                                (reasons[application.id] ?? "").trim() ||
                                "Rejected by administrator",
                            },
                          },
                          {
                            onSuccess: () =>
                              toast.success(
                                `${application.restaurantName} rejected.`
                              ),
                            onError: (error) =>
                              toast.error(
                                isApiError(error)
                                  ? error.detail
                                  : "Could not reject application."
                              ),
                          }
                        )
                      }
                    >
                      Reject
                    </Button>
                  </div>
                </div>
              ) : null}
            </CardContent>
          </Card>
        ))
      )}

      {applications.data ? (
        <div className="flex items-center justify-between">
          <Button
            variant="outline"
            disabled={pageNumber <= 1}
            onClick={() => setPageNumber((page) => page - 1)}
          >
            Previous
          </Button>
          <span className="text-sm text-muted-foreground">
            Page {applications.data.pageNumber} of {pageCount}
          </span>
          <Button
            variant="outline"
            disabled={pageNumber >= pageCount}
            onClick={() => setPageNumber((page) => page + 1)}
          >
            Next
          </Button>
        </div>
      ) : null}
    </div>
  )
}
