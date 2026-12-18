import { LogOut } from "lucide-react"
import { useNavigate } from "react-router-dom"
import { useQueryClient } from "@tanstack/react-query"
import { useLogoutMutation } from "@/features/auth/service/api"
import { Button } from "@/shared/components/ui/button"
import { useAuthStore } from "@/shared/stores/auth.store"

export function SignOutButton({
  variant = "outline",
  className,
}: {
  variant?: "outline" | "ghost" | "secondary"
  className?: string
}) {
  const refreshToken = useAuthStore((state) => state.refreshToken)
  const clearSession = useAuthStore((state) => state.clearSession)
  const queryClient = useQueryClient()
  const logout = useLogoutMutation()
  const navigate = useNavigate()

  return (
    <Button
      variant={variant}
      size="sm"
      className={className}
      disabled={logout.isPending}
      onClick={async () => {
        try {
          if (refreshToken) {
            await logout.mutateAsync({ refreshToken })
          } else {
            clearSession()
            queryClient.removeQueries()
          }
        } catch {
          // useLogoutMutation's onSettled clears local session even on error.
        } finally {
          navigate("/login", { replace: true })
        }
      }}
    >
      <LogOut />
      {logout.isPending ? "Signing out…" : "Sign out"}
    </Button>
  )
}
