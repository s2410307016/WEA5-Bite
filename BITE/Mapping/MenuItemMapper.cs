using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping
{
    public static class MenuItemMapper
    {
        public static MenuItem ToMenuItem(this MenuItemDto dto)
        {
            return new MenuItem
            {
                Id = dto.Id,
                MenuId = dto.MenuId,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Ingredients = dto.Ingredients.ToIngredientList(),
                Categories = dto.Categories.ToCategoryList()
            };
        }

        public static MenuItemDto ToMenuItemDto(this MenuItem item)
        {
            return new MenuItemDto
            {
                Id = item.Id,
                MenuId = item.MenuId,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                Ingredients = item.Ingredients.ToIngredientDtoList(),
                Categories = item.Categories.ToMenuItemCategoryDtoList()
            };
        }


        public static Ingredient ToIngredient(this IngredientDto dto)
        {
            return new Ingredient
            {
                Id = dto.Id,
                Name = dto.Name
            };
        }

        public static IngredientDto ToIngredientDto(this Ingredient ingredient)
        {
            return new IngredientDto
            {
                Id = ingredient.Id,
                Name = ingredient.Name
            };
        }

        public static Category ToCategory(this MenuItemCategoryDto dto)
        {
            return new Category
            {
                Id = dto.Id,
                Name = dto.Name
            };
        }

        public static MenuItemCategoryDto ToMenuItemCategoryDto(this Category category)
        {
            return new MenuItemCategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public static List<MenuItem> ToMenuItemList(this IEnumerable<MenuItemDto> dtos)
        {
            return dtos.Select(d => d.ToMenuItem()).ToList();
        }

        public static List<MenuItemDto> ToMenuItemDtoList(this IEnumerable<MenuItem> items)
        {
            return items.Select(i => i.ToMenuItemDto()).ToList();
        }

        public static List<Ingredient> ToIngredientList(this IEnumerable<IngredientDto> dtos)
        {
            return dtos.Select(d => d.ToIngredient()).ToList();
        }

        public static List<IngredientDto> ToIngredientDtoList(this IEnumerable<Ingredient> ingredients)
        {
            return ingredients.Select(i => i.ToIngredientDto()).ToList();  
        }

        public static List<Category> ToCategoryList(this IEnumerable<MenuItemCategoryDto> dtos)
        {
            return dtos.Select(d => d.ToCategory()).ToList(); 
        }

        public static List<MenuItemCategoryDto> ToMenuItemCategoryDtoList(this IEnumerable<Category> categories)
        {
            return categories.Select(c => c.ToMenuItemCategoryDto()).ToList();
        }
    }
}
