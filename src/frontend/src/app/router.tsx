import { useEffect } from "react"
import { Outlet, createBrowserRouter, Navigate, useLocation } from "react-router-dom"
import { AdminLayout } from "./admin-layout"
import { AppLayout } from "./app-layout"
import { AuthLayout } from "./auth-layout"
import { OwnerLayout } from "./owner-layout"
import { RoleHome } from "./role-home"
import { useProfileQuery } from "@/features/auth/service/api"
import { guestAuthRoutes, profileRoute } from "@/features/auth/routes"
import { cartRoutes } from "@/features/carts/routes"
import { discoveryRoutes } from "@/features/discovery/routes"
import { menuRoutes } from "@/features/menus/routes"
import { orderRoutes } from "@/features/orders/routes"
import { myRestaurantRoutes } from "@/features/my-restaurant/routes"
import { restaurantApplicationRoutes } from "@/features/restaurant-applications/routes"
import { restaurantOrderRoutes } from "@/features/restaurant-orders/routes"
import { adminRoutes } from "@/features/admin/routes"
import { RequireAuth } from "@/shared/components/require-auth"
import { RequireRoles } from "@/shared/components/require-roles"
import { Roles } from "@/shared/constants/roles"

/**
 * Syncs the signed-in profile before admitting role-gated layouts so a direct
 * visit with an unhydrated role list resolves instead of rendering blank.
 */
function RoleProtectedLayout({
  roles,
  children,
}: {
  roles: readonly string[]
  children: React.ReactNode
}) {
  const profile = useProfileQuery()

  return (
    <RequireRoles roles={roles} isLoading={profile.isLoading}>
      {children}
    </RequireRoles>
  )
}

/** Every route change starts at the top — SPA navigation keeps the old scroll otherwise. */
function ScrollToTop() {
  const { pathname } = useLocation()

  useEffect(() => {
    window.scrollTo(0, 0)
  }, [pathname])

  return <Outlet />
}

export const router = createBrowserRouter([
  // Pathless parent: renders ScrollToTop around every matched route
  {
    element: <ScrollToTop />,
    children: [
      // Guest auth routes (login, register, forgot password)
      {
        element: <AuthLayout />, // public auth pages
        children: guestAuthRoutes,
      },
  // Root redirects based on role
  { path: "/", element: <RoleHome /> },
  // Customer marketplace layout
  {
    element: <AppLayout />, // provides header, footer, navigation for customers
    children: [
      ...discoveryRoutes,
      {
        element: <RequireAuth><Outlet /></RequireAuth>,
        children: [profileRoute, ...cartRoutes, ...orderRoutes, ...restaurantApplicationRoutes],
      },
    ],
  },
  // Restaurant owner layout
  {
    element: (
      <RequireAuth>
        <RoleProtectedLayout roles={[Roles.Restaurant]}>
          <OwnerLayout />
        </RoleProtectedLayout>
      </RequireAuth>
    ),
    children: [...myRestaurantRoutes, ...menuRoutes, ...restaurantOrderRoutes],
  },
  // Admin layout
  {
    element: (
      <RequireAuth>
        <RoleProtectedLayout roles={[Roles.Administrator]}>
          <AdminLayout />
        </RoleProtectedLayout>
      </RequireAuth>
    ),
    children: adminRoutes,
  },
      // Catch‑all redirect
      { path: "*", element: <Navigate to="/" replace /> },
    ],
  },
]);