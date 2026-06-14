using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping
{
    public static class MenuItemMapper
    {
        public static MenuItem ToMenuItem(this MenuItemForCreateDto dto)
        {
            return new MenuItem
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Ingredients = dto.Ingredients.ToIngredientList(),
                Categories = dto.Categories.ToCategoryList()
            };
        }

        public static MenuItem ToMenuItem(this MenuItemForUpdateDto dto)
        {
            return new MenuItem
            {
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
                Categories = item.Categories.ToCategoryDtoList()
            };
        }

        public static Ingredient ToIngredient(this IngredientForCreateDto dto)
        {
            return new Ingredient { Name = dto.Name };
        }

        public static Ingredient ToIngredient(this IngredientForUpdateDto dto)
        {
            return new Ingredient { Name = dto.Name };
        }

        public static IngredientDto ToIngredientDto(this Ingredient ingredient)
        {
            return new IngredientDto
            {
                Id = ingredient.Id,
                Name = ingredient.Name
            };
        }

        public static Category ToCategory(this CategoryForCreateDto category)
        {
            return new Category { Name = category.Name };
        }

        public static Category ToCategory(this CategoryForUpdateDto category)
        {
            return new Category { Name = category.Name };
        }
        public static CategoryDto ToCategoryDto(this Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public static List<MenuItem> ToMenuItemList(this IEnumerable<MenuItemForCreateDto> dtos)
        {
            return dtos.Select(d => d.ToMenuItem()).ToList();
        }

        public static List<MenuItem> ToMenuItemList(this IEnumerable<MenuItemForUpdateDto> dtos)
        {
            return dtos.Select(d => d.ToMenuItem()).ToList();
        }

        public static List<MenuItemDto> ToMenuItemDtoList(this IEnumerable<MenuItem> items)
        {
            return items.Select(i => i.ToMenuItemDto()).ToList();
        }

        public static List<Ingredient> ToIngredientList(this IEnumerable<IngredientForCreateDto> dtos)
        {
            return dtos.Select(d => d.ToIngredient()).ToList();
        }

        public static List<Ingredient> ToIngredientList(this IEnumerable<IngredientForUpdateDto> dtos)
        {
            return dtos.Select(d => d.ToIngredient()).ToList();
        }

        public static List<IngredientDto> ToIngredientDtoList(this IEnumerable<Ingredient> ingredients)
        {
            return ingredients.Select(i => i.ToIngredientDto()).ToList();  
        }

        public static List<Category> ToCategoryList(this IEnumerable<CategoryForCreateDto> dtos)
        {
            return dtos.Select(d => d.ToCategory()).ToList(); 
        }

        public static List<Category> ToCategoryList(this IEnumerable<CategoryForUpdateDto> dtos)
        {
            return dtos.Select(d => d.ToCategory()).ToList(); 
        }

        public static List<CategoryDto> ToCategoryDtoList(this IEnumerable<Category> categories)
        {
            return categories.Select(c => c.ToCategoryDto()).ToList();
        }
    }
}
