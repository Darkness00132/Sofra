/**
 * Public surface of the discovery feature — other features (e.g. owner menus,
 * admin food categories) may import only from this file.
 */
export {
  discoveryQueryKeys,
  fetchFoodCategories,
  useFoodCategoriesQuery,
} from "./service/api"
export {
  foodCategorySchema,
  pagedFoodCategoriesSchema,
  type FoodCategory,
  type FoodCategoriesPage,
} from "./models/schemas"
