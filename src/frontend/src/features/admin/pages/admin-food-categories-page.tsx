import { useState } from "react"
import { Tags } from "lucide-react"
import { toast } from "sonner"
import { useFoodCategoriesQuery, type FoodCategory } from "@/features/discovery"
import { isApiError } from "@/shared/api/client"
import { PageLoader } from "@/shared/components/page-loader"
import { SurfaceHeader } from "@/shared/components/surface-header"
import { Alert, AlertDescription } from "@/shared/components/ui/alert"
import { Button } from "@/shared/components/ui/button"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/shared/components/ui/card"
import { Input } from "@/shared/components/ui/input"
import {
  useAddFoodCategoryMutation,
  useRemoveFoodCategoryMutation,
  useUpdateFoodCategoryMutation,
} from "../service/api"

function apiErrorMessage(error: unknown, fallback: string): string {
  return isApiError(error) ? error.detail : fallback
}

/**
 * Platform food category catalog management (FR-52 / PRD §5): admins create,
 * rename, and delete the categories that restaurants attach menu types to.
 */
export function AdminFoodCategoriesPage() {
  const [search, setSearch] = useState("")
  const [name, setName] = useState("")
  const [description, setDescription] = useState("")
  const [formError, setFormError] = useState<string | null>(null)

  const categories = useFoodCategoriesQuery(search.trim() || null)
  const addCategory = useAddFoodCategoryMutation()

  return (
    <div className="mx-auto flex w-full max-w-3xl flex-col gap-4">
      <SurfaceHeader
        icon={Tags}
        kicker="Administrator"
        title="Food categories"
        description="Manage platform food categories used by restaurants and customer filters."
      />

      <Card>
        <CardHeader>
          <CardTitle>Add food category</CardTitle>
          <CardDescription>
            Create a category such as Burgers, Pizza, or Desserts.
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-2">
          {formError ? (
            <Alert variant="destructive">
              <AlertDescription>{formError}</AlertDescription>
            </Alert>
          ) : null}
          <Input
            placeholder="Category name"
            value={name}
            onChange={(event) => setName(event.target.value)}
          />
          <Input
            placeholder="Description (optional)"
            value={description}
            onChange={(event) => setDescription(event.target.value)}
          />
          <Button
            disabled={name.trim() === "" || addCategory.isPending}
            onClick={() => {
              setFormError(null)
              addCategory.mutate(
                {
                  name: name.trim(),
                  description: description.trim() || null,
                },
                {
                  onSuccess: () => {
                    setName("")
                    setDescription("")
                    toast.success("Food category added.")
                  },
                  onError: (error) =>
                    setFormError(
                      apiErrorMessage(error, "Could not add food category.")
                    ),
                }
              )
            }}
          >
            {addCategory.isPending ? "Adding…" : "Add category"}
          </Button>
        </CardContent>
      </Card>

      <Input
        placeholder="Search categories…"
        value={search}
        onChange={(event) => setSearch(event.target.value)}
      />

      {categories.isLoading ? (
        <PageLoader />
      ) : categories.isError ? (
        <Alert variant="destructive">
          <AlertDescription>Could not load food categories.</AlertDescription>
        </Alert>
      ) : (categories.data?.items.length ?? 0) === 0 ? (
        <p className="text-sm text-muted-foreground">
          No food categories found.
        </p>
      ) : (
        categories.data!.items.map((category) => (
          <CategoryRow key={category.id} category={category} />
        ))
      )}
    </div>
  )
}

function CategoryRow({ category }: { category: FoodCategory }) {
  const [editing, setEditing] = useState(false)
  const [editName, setEditName] = useState(category.name)
  const [editDescription, setEditDescription] = useState(
    category.description ?? ""
  )
  const updateCategory = useUpdateFoodCategoryMutation()
  const removeCategory = useRemoveFoodCategoryMutation()

  return (
    <Card>
      <CardHeader className="flex flex-row items-start justify-between gap-4">
        <div className="min-w-0 flex-1">
          {editing ? (
            <div className="flex flex-col gap-2">
              <Input
                aria-label="Edit category name"
                value={editName}
                onChange={(event) => setEditName(event.target.value)}
              />
              <Input
                aria-label="Edit category description"
                placeholder="Description (optional)"
                value={editDescription}
                onChange={(event) => setEditDescription(event.target.value)}
              />
              <div className="flex gap-2">
                <Button
                  size="sm"
                  disabled={
                    editName.trim() === "" || updateCategory.isPending
                  }
                  onClick={() =>
                    updateCategory.mutate(
                      {
                        categoryId: category.id,
                        request: {
                          name: editName.trim(),
                          description: editDescription.trim() || null,
                        },
                      },
                      {
                        onSuccess: () => {
                          setEditing(false)
                          toast.success("Category updated.")
                        },
                        onError: (error) =>
                          toast.error(
                            apiErrorMessage(
                              error,
                              "Could not update category."
                            )
                          ),
                      }
                    )
                  }
                >
                  {updateCategory.isPending ? "Saving…" : "Save"}
                </Button>
                <Button
                  size="sm"
                  variant="ghost"
                  disabled={updateCategory.isPending}
                  onClick={() => {
                    setEditName(category.name)
                    setEditDescription(category.description ?? "")
                    setEditing(false)
                  }}
                >
                  Cancel
                </Button>
              </div>
            </div>
          ) : (
            <>
              <CardTitle>{category.name}</CardTitle>
              {category.description ? (
                <CardDescription>{category.description}</CardDescription>
              ) : null}
            </>
          )}
        </div>
        {!editing ? (
          <div className="flex shrink-0 gap-2">
            <Button
              size="sm"
              variant="outline"
              onClick={() => {
                setEditName(category.name)
                setEditDescription(category.description ?? "")
                setEditing(true)
              }}
            >
              Edit
            </Button>
            <Button
              size="sm"
              variant="outline"
              disabled={removeCategory.isPending}
              onClick={() =>
                removeCategory.mutate(category.id, {
                  onSuccess: () => toast.success("Category removed."),
                  onError: (error) =>
                    toast.error(
                      apiErrorMessage(error, "Could not remove category.")
                    ),
                })
              }
            >
              Remove
            </Button>
          </div>
        ) : null}
      </CardHeader>
    </Card>
  )
}
