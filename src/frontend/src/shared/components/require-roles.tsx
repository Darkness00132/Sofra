import type { ReactNode } from "react"
import { Link } from "react-router-dom"
import { PageLoader } from "@/shared/components/page-loader"
import { useAuthStore } from "@/shared/stores/auth.store"

interface RequireRolesProps {
  /** The roles that may see the children (any-of). */
  roles: readonly string[]
  /** True while the parent shell is still fetching the user's roles. */
  isLoading?: boolean
  children: ReactNode
}

/**
 * Role guard for role-scoped features (admin/owner pages). Relies on the
 * profile being synced into the auth store by the app shell's profile sync —
 * while roles are unknown it renders a loader instead of wrongly denying or
 * returning a blank page.
 */
export function RequireRoles({
  roles,
  isLoading = false,
  children,
}: RequireRolesProps) {
  const user = useAuthStore((state) => state.user)

  if (isLoading && (user === null || user.roles.length === 0)) {
    return (
      <main className="p-6">
        <PageLoader />
      </main>
    )
  }

  const userRoles = user?.roles ?? []
  const allowed = userRoles.some((role) => roles.includes(role))

  if (!allowed) {
    return (
      <main className="mx-auto flex min-h-svh max-w-md items-center justify-center p-4">
        <p className="text-muted-foreground">
          You do not have access to this page.
        </p>
        <Link to="/" className="ml-2 text-sm hover:underline">
          Back home
        </Link>
      </main>
    )
  }

  return children
}
