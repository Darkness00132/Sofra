import { useState } from "react"
import { Users } from "lucide-react"
import { toast } from "sonner"
import { isApiError } from "@/shared/api/client"
import { SurfaceHeader } from "@/shared/components/surface-header"
import { Skeleton } from "@/shared/components/ui/skeleton"
import { Alert, AlertDescription } from "@/shared/components/ui/alert"
import { Badge } from "@/shared/components/ui/badge"
import { Button } from "@/shared/components/ui/button"
import { Input } from "@/shared/components/ui/input"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/shared/components/ui/select"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/shared/components/ui/table"
import { useAccountsQuery, useSetAccountLockMutation } from "../service/api"

export function AdminAccountsPage() {
  const [role, setRole] = useState<string | null>(null)
  const [search, setSearch] = useState("")
  const [pageNumber, setPageNumber] = useState(1)
  const accounts = useAccountsQuery(role, search, pageNumber, 10)
  const setLock = useSetAccountLockMutation()
  const pageCount = accounts.data
    ? Math.max(1, Math.ceil(accounts.data.totalCount / accounts.data.pageSize))
    : 1

  return (
    <div className="mx-auto flex w-full max-w-5xl flex-col gap-6">
      <SurfaceHeader
        icon={Users}
        kicker="Administrator"
        title="Accounts"
        description="Customers, restaurant owners, and the locks that keep the platform safe."
      />

      <div className="flex flex-col gap-3 sm:flex-row">
        <Select
          value={role ?? "all"}
          onValueChange={(value) => {
            setRole(value === "all" ? null : value)
            setPageNumber(1)
          }}
        >
          <SelectTrigger className="w-full sm:w-48">
            <SelectValue placeholder="All roles" />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value="all">All roles</SelectItem>
            <SelectItem value="Customer">Customer</SelectItem>
            <SelectItem value="Restaurant">Restaurant</SelectItem>
            <SelectItem value="Administrator">Administrator</SelectItem>
          </SelectContent>
        </Select>
        <Input
          className="sm:max-w-sm"
          placeholder="Search by email…"
          value={search}
          onChange={(event) => {
            setSearch(event.target.value)
            setPageNumber(1)
          }}
        />
      </div>

      {accounts.isLoading ? (
        <div className="flex flex-col gap-2">
          {Array.from({ length: 5 }).map((_, i) => (
            <Skeleton key={i} className="h-12 w-full" />
          ))}
        </div>
      ) : accounts.isError ? (
        <Alert variant="destructive">
          <AlertDescription>Could not load accounts.</AlertDescription>
        </Alert>
      ) : (accounts.data?.items.length ?? 0) === 0 ? (
        <p className="text-sm text-muted-foreground">No accounts in this view.</p>
      ) : (
        <div className="rounded-md border">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Email</TableHead>
                <TableHead>Roles</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Action</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {accounts.data!.items.map((account) => (
                <TableRow key={account.id}>
                  <TableCell className="font-medium">{account.email}</TableCell>
                  <TableCell>
                    {account.roles.length
                      ? account.roles.join(", ")
                      : "no roles"}
                  </TableCell>
                  <TableCell>
                    {account.locked ? (
                      <Badge variant="destructive">Locked</Badge>
                    ) : (
                      <Badge variant="secondary">Active</Badge>
                    )}
                  </TableCell>
                  <TableCell className="text-right">
                    {account.locked ? (
                      <Button
                        variant="outline"
                        size="sm"
                        disabled={setLock.isPending}
                        onClick={() =>
                          setLock.mutate(
                            { accountId: account.id, locked: false },
                            {
                              onSuccess: () =>
                                toast.success(`${account.email} unlocked.`),
                              onError: (error) =>
                                toast.error(
                                  isApiError(error)
                                    ? error.detail
                                    : "Could not unlock account."
                                ),
                            }
                          )
                        }
                      >
                        Unlock
                      </Button>
                    ) : (
                      <Button
                        variant="destructive"
                        size="sm"
                        disabled={setLock.isPending}
                        onClick={() =>
                          setLock.mutate(
                            { accountId: account.id, locked: true },
                            {
                              onSuccess: () =>
                                toast.success(`${account.email} locked.`),
                              onError: (error) =>
                                toast.error(
                                  isApiError(error)
                                    ? error.detail
                                    : "Could not lock account."
                                ),
                            }
                          )
                        }
                      >
                        Lock
                      </Button>
                    )}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}

      {accounts.data ? (
        <div className="flex items-center justify-between">
          <Button
            variant="outline"
            disabled={pageNumber <= 1}
            onClick={() => setPageNumber((page) => page - 1)}
          >
            Previous
          </Button>
          <span className="text-sm text-muted-foreground">
            Page {accounts.data.pageNumber} of {pageCount}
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
