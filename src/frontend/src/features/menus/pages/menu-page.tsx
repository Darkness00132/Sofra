import { useRef, useState } from "react"
import { UtensilsCrossed } from "lucide-react"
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
import { formatMoney } from "@/shared/lib/format"
import type { MenuItem, MenuType } from "../models/schemas"
import {
  useAddMenuItemMutation,
  useAddMenuTypeMutation,
  useMyMenuQuery,
  useRemoveMenuItemImageMutation,
  useRemoveMenuItemMutation,
  useRemoveMenuTypeMutation,
  useSetMenuItemAvailabilityMutation,
  useUpdateMenuItemMutation,
  useUpdateMenuTypeMutation,
  useUploadMenuItemImageMutation,
} from "../service/api"

function apiErrorMessage(error: unknown, fallback: string): string {
  return isApiError(error) ? error.detail : fallback
}

/**
 * The owner's menu management (FR-13…FR-16): menu types under platform
 * categories, food items with prices, availability toggles and pictures.
 * Every mutation invalidates the menu query.
 */
export function MenuPage() {
  const menu = useMyMenuQuery()
  const categories = useFoodCategoriesQuery(null)

  if (menu.isLoading) {
    return (
      <main className="p-4">
        <PageLoader />
      </main>
    )
  }

  if (menu.isError || !menu.data) {
    return (
      <main className="mx-auto flex min-h-svh max-w-md items-center justify-center p-4">
        <Card className="w-full">
          <CardHeader>
            <CardTitle>No restaurant yet</CardTitle>
            <CardDescription>
              Your menu appears once your application is approved.
            </CardDescription>
          </CardHeader>
        </Card>
      </main>
    )
  }

  const categoryList = categories.data?.items ?? []
  const categoryNames = new Map(categoryList.map((c) => [c.id, c.name]))

  return (
    <div className="mx-auto flex w-full max-w-3xl flex-col gap-4">
      <SurfaceHeader
        icon={UtensilsCrossed}
        kicker="Restaurant"
        title="Menu"
        description="Group dishes, set prices, and show what is available tonight."
      />

      <AddMenuTypeCard
        categories={categoryList}
        isLoadingCategories={categories.isLoading}
        isCategoriesError={categories.isError}
      />

      {menu.data.menuTypes.length === 0 ? (
        <p className="text-muted-foreground">
          No menu types yet — add your first one above.
        </p>
      ) : (
        menu.data.menuTypes.map((type) => (
          <MenuTypeCard
            key={type.id}
            menuType={type}
            categoryName={categoryNames.get(type.foodCategoryId)}
          />
        ))
      )}
    </div>
  )
}

function AddMenuTypeCard({
  categories,
  isLoadingCategories,
  isCategoriesError,
}: {
  categories: readonly FoodCategory[]
  isLoadingCategories: boolean
  isCategoriesError: boolean
}) {
  const [selectedCategoryId, setSelectedCategoryId] = useState("")
  const [newTypeName, setNewTypeName] = useState("")
  const [newTypeDescription, setNewTypeDescription] = useState("")
  const [formError, setFormError] = useState<string | null>(null)
  const addMenuType = useAddMenuTypeMutation()

  const effectiveCategoryId =
    selectedCategoryId && categories.some((c) => c.id === selectedCategoryId)
      ? selectedCategoryId
      : (categories[0]?.id ?? "")

  return (
    <Card>
      <CardHeader>
        <CardTitle>Add a menu section</CardTitle>
        <CardDescription>
          A grouping under a platform category (e.g. &quot;Beef Burgers&quot;
          under &quot;Burgers&quot;).
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-2">
        {formError ? (
          <Alert variant="destructive">
            <AlertDescription>{formError}</AlertDescription>
          </Alert>
        ) : null}
        {isCategoriesError ? (
          <Alert variant="destructive">
            <AlertDescription>
              Could not load platform food categories.
            </AlertDescription>
          </Alert>
        ) : null}
        {!isLoadingCategories && !isCategoriesError && categories.length === 0 ? (
          <p className="text-sm text-muted-foreground">
            No platform food categories are available yet. Ask an administrator
            to create food categories first.
          </p>
        ) : (
          <select
            aria-label="Food category"
            className="rounded-md border bg-background px-3 py-2 text-sm"
            disabled={isLoadingCategories || addMenuType.isPending}
            value={effectiveCategoryId}
            onChange={(event) => setSelectedCategoryId(event.target.value)}
          >
            {categories.length === 0 ? (
              <option value="">Loading categories…</option>
            ) : (
              categories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))
            )}
          </select>
        )}
        <Input
          placeholder="Menu type name"
          value={newTypeName}
          onChange={(event) => setNewTypeName(event.target.value)}
        />
        <Input
          placeholder="Description (optional)"
          value={newTypeDescription}
          onChange={(event) => setNewTypeDescription(event.target.value)}
        />
        <Button
          disabled={
            effectiveCategoryId === "" ||
            newTypeName.trim() === "" ||
            addMenuType.isPending
          }
          onClick={() => {
            setFormError(null)
            const trimmedDescription = newTypeDescription.trim()
            addMenuType.mutate(
              {
                foodCategoryId: effectiveCategoryId,
                name: newTypeName.trim(),
                description: trimmedDescription || null,
              },
              {
                onSuccess: () => {
                  setNewTypeName("")
                  setNewTypeDescription("")
                  toast.success("Menu type added.")
                },
                onError: (error) => {
                  setFormError(
                    apiErrorMessage(error, "Could not add menu type.")
                  )
                },
              }
            )
          }}
        >
          {addMenuType.isPending ? "Adding…" : "Add menu type"}
        </Button>
      </CardContent>
    </Card>
  )
}

function MenuTypeCard({
  menuType,
  categoryName,
}: {
  menuType: MenuType
  categoryName?: string
}) {
  const [editing, setEditing] = useState(false)
  const [editName, setEditName] = useState(menuType.name)
  const [editDescription, setEditDescription] = useState(
    menuType.description ?? ""
  )
  const updateMenuType = useUpdateMenuTypeMutation()
  const removeMenuType = useRemoveMenuTypeMutation()

  return (
    <Card>
      <CardHeader className="flex flex-row items-start justify-between gap-4">
        <div className="min-w-0 flex-1">
          {editing ? (
            <div className="flex flex-col gap-2">
              <Input
                aria-label="Edit menu type name"
                value={editName}
                onChange={(event) => setEditName(event.target.value)}
              />
              <Input
                aria-label="Edit menu type description"
                placeholder="Description (optional)"
                value={editDescription}
                onChange={(event) => setEditDescription(event.target.value)}
              />
              <div className="flex gap-2">
                <Button
                  size="sm"
                  disabled={
                    editName.trim() === "" || updateMenuType.isPending
                  }
                  onClick={() =>
                    updateMenuType.mutate(
                      {
                        menuTypeId: menuType.id,
                        request: {
                          name: editName.trim(),
                          description: editDescription.trim() || null,
                        },
                      },
                      {
                        onSuccess: () => {
                          setEditing(false)
                          toast.success("Menu type updated.")
                        },
                        onError: (error) =>
                          toast.error(
                            apiErrorMessage(
                              error,
                              "Could not update menu type."
                            )
                          ),
                      }
                    )
                  }
                >
                  {updateMenuType.isPending ? "Saving…" : "Save"}
                </Button>
                <Button
                  size="sm"
                  variant="ghost"
                  disabled={updateMenuType.isPending}
                  onClick={() => {
                    setEditName(menuType.name)
                    setEditDescription(menuType.description ?? "")
                    setEditing(false)
                  }}
                >
                  Cancel
                </Button>
              </div>
            </div>
          ) : (
            <>
              <CardTitle>
                {menuType.name}
                {categoryName ? (
                  <span className="ml-2 text-xs font-normal text-muted-foreground">
                    ({categoryName})
                  </span>
                ) : null}
              </CardTitle>
              {menuType.description ? (
                <CardDescription>{menuType.description}</CardDescription>
              ) : null}
            </>
          )}
        </div>
        {!editing ? (
          <div className="flex shrink-0 gap-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => {
                setEditName(menuType.name)
                setEditDescription(menuType.description ?? "")
                setEditing(true)
              }}
            >
              Edit
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={removeMenuType.isPending}
              onClick={() =>
                removeMenuType.mutate(menuType.id, {
                  onSuccess: () => toast.success("Menu type removed."),
                  onError: (error) =>
                    toast.error(
                      apiErrorMessage(error, "Could not remove menu type.")
                    ),
                })
              }
            >
              Remove type
            </Button>
          </div>
        ) : null}
      </CardHeader>
      <CardContent className="flex flex-col gap-3">
        {menuType.items.map((item) => (
          <MenuItemRow key={item.id} item={item} />
        ))}

        <AddItemInlineForm menuTypeId={menuType.id} />
      </CardContent>
    </Card>
  )
}

function MenuItemRow({ item }: { item: MenuItem }) {
  const [editing, setEditing] = useState(false)
  const [name, setName] = useState(item.name)
  const [description, setDescription] = useState(item.description)
  const [price, setPrice] = useState(String(item.price))
  const [editError, setEditError] = useState<string | null>(null)

  const updateItem = useUpdateMenuItemMutation()
  const removeItem = useRemoveMenuItemMutation()
  const setAvailability = useSetMenuItemAvailabilityMutation()

  const parsedPrice = Number(price)
  const priceValid = Number.isFinite(parsedPrice) && parsedPrice > 0

  return (
    <div className="flex flex-col gap-2 border-b pb-3 last:border-b-0">
      {editing ? (
        <div className="flex flex-col gap-2 rounded-md border p-3">
          {editError ? (
            <p className="text-sm text-destructive">{editError}</p>
          ) : null}
          <Input
            aria-label="Edit item name"
            placeholder="Item name"
            value={name}
            onChange={(event) => setName(event.target.value)}
          />
          <Input
            aria-label="Edit item description"
            placeholder="Description"
            value={description}
            onChange={(event) => setDescription(event.target.value)}
          />
          <Input
            aria-label="Edit item price"
            placeholder="Price"
            inputMode="decimal"
            value={price}
            onChange={(event) => setPrice(event.target.value)}
          />
          <div className="flex gap-2">
            <Button
              size="sm"
              disabled={
                name.trim() === "" ||
                description.trim() === "" ||
                !priceValid ||
                updateItem.isPending
              }
              onClick={() => {
                setEditError(null)
                updateItem.mutate(
                  {
                    foodItemId: item.id,
                    request: {
                      name: name.trim(),
                      description: description.trim(),
                      price: parsedPrice,
                    },
                  },
                  {
                    onSuccess: () => {
                      setEditing(false)
                      toast.success("Item updated.")
                    },
                    onError: (error) =>
                      setEditError(
                        apiErrorMessage(error, "Could not update item.")
                      ),
                  }
                )
              }}
            >
              {updateItem.isPending ? "Saving…" : "Save"}
            </Button>
            <Button
              size="sm"
              variant="ghost"
              disabled={updateItem.isPending}
              onClick={() => {
                setName(item.name)
                setDescription(item.description)
                setPrice(String(item.price))
                setEditError(null)
                setEditing(false)
              }}
            >
              Cancel
            </Button>
          </div>
        </div>
      ) : (
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div className="flex items-center gap-3">
            {item.imageUrl ? (
              <img
                src={item.imageUrl}
                alt={item.name}
                className="size-14 shrink-0 rounded-md object-cover"
              />
            ) : null}
            <div>
              <p className="font-medium">
                {item.name} · {formatMoney(item.price)}
              </p>
              <p className="text-sm text-muted-foreground">
                {item.description}
              </p>
              <p className="text-sm">
                {item.isAvailable ? (
                  <span className="text-green-600">{item.availability}</span>
                ) : (
                  <span className="text-destructive">{item.availability}</span>
                )}
              </p>
            </div>
          </div>
          <div className="flex flex-wrap gap-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => {
                setName(item.name)
                setDescription(item.description)
                setPrice(String(item.price))
                setEditError(null)
                setEditing(true)
              }}
            >
              Edit
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={setAvailability.isPending}
              onClick={() =>
                setAvailability.mutate(
                  {
                    foodItemId: item.id,
                    request: { available: !item.isAvailable },
                  },
                  {
                    onError: (error) =>
                      toast.error(
                        apiErrorMessage(error, "Could not update availability.")
                      ),
                  }
                )
              }
            >
              Toggle availability
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={removeItem.isPending}
              onClick={() =>
                removeItem.mutate(item.id, {
                  onSuccess: () => toast.success("Item removed."),
                  onError: (error) =>
                    toast.error(
                      apiErrorMessage(error, "Could not remove item.")
                    ),
                })
              }
            >
              Remove
            </Button>
          </div>
        </div>
      )}
      <MenuItemImageControls foodItemId={item.id} imageUrl={item.imageUrl} />
    </div>
  )
}

/** Inline add-item form for one menu type. */
function AddItemInlineForm({ menuTypeId }: { menuTypeId: string }) {
  const [name, setName] = useState("")
  const [description, setDescription] = useState("")
  const [price, setPrice] = useState("")
  const [errorText, setErrorText] = useState<string | null>(null)
  const addMenuItem = useAddMenuItemMutation()

  const parsedPrice = Number(price)
  const priceValid =
    price.trim() !== "" && Number.isFinite(parsedPrice) && parsedPrice > 0

  return (
    <div className="flex flex-col gap-2 rounded-md border p-3">
      {errorText ? (
        <p className="text-sm text-destructive">{errorText}</p>
      ) : null}
      <Input
        placeholder="Item name"
        value={name}
        onChange={(event) => setName(event.target.value)}
      />
      <Input
        placeholder="Description"
        value={description}
        onChange={(event) => setDescription(event.target.value)}
      />
      <Input
        placeholder="Price (greater than 0)"
        inputMode="decimal"
        value={price}
        onChange={(event) => setPrice(event.target.value)}
      />
      <Button
        disabled={
          name.trim() === "" ||
          description.trim() === "" ||
          !priceValid ||
          addMenuItem.isPending
        }
        onClick={() => {
          setErrorText(null)
          addMenuItem.mutate(
            {
              menuTypeId,
              name: name.trim(),
              description: description.trim(),
              price: parsedPrice,
              availability: "Available",
            },
            {
              onSuccess: () => {
                setName("")
                setDescription("")
                setPrice("")
                toast.success("Item added.")
              },
              onError: (error) =>
                setErrorText(apiErrorMessage(error, "Could not add item.")),
            }
          )
        }}
      >
        {addMenuItem.isPending ? "Adding…" : "Add item"}
      </Button>
    </div>
  )
}

/** Picture upload / remove controls for one food item. */
function MenuItemImageControls({
  foodItemId,
  imageUrl,
}: {
  foodItemId: string
  imageUrl: string | null
}) {
  const fileInputRef = useRef<HTMLInputElement>(null)
  const [selectedFile, setSelectedFile] = useState<File | null>(null)
  const uploadImage = useUploadMenuItemImageMutation()
  const removeImage = useRemoveMenuItemImageMutation()
  const busy = uploadImage.isPending || removeImage.isPending

  return (
    <div className="flex flex-wrap items-center gap-2">
      <input
        ref={fileInputRef}
        type="file"
        accept=".jpg,.jpeg,.png,.webp"
        className="text-sm"
        onChange={(event) => setSelectedFile(event.target.files?.[0] ?? null)}
      />
      <Button
        variant="outline"
        size="sm"
        disabled={busy || !selectedFile}
        onClick={() => {
          if (!selectedFile) return
          uploadImage.mutate(
            { foodItemId, image: selectedFile },
            {
              onSuccess: () => {
                setSelectedFile(null)
                if (fileInputRef.current) fileInputRef.current.value = ""
                toast.success("Item picture uploaded.")
              },
              onError: (error) =>
                toast.error(
                  apiErrorMessage(error, "Could not upload item picture.")
                ),
            }
          )
        }}
      >
        {uploadImage.isPending ? "Uploading…" : "Upload picture"}
      </Button>
      {imageUrl ? (
        <Button
          variant="outline"
          size="sm"
          disabled={busy}
          onClick={() =>
            removeImage.mutate(foodItemId, {
              onSuccess: () => toast.success("Item picture removed."),
              onError: (error) =>
                toast.error(
                  apiErrorMessage(error, "Could not remove item picture.")
                ),
            })
          }
        >
          Remove picture
        </Button>
      ) : null}
    </div>
  )
}
