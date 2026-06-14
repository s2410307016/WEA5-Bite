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

        public static List<MenuItem> ToMenuItemList(
            this IEnumerable<MenuItemForCreateDto> dtos)
        {
            return dtos.Select(dto => dto.ToMenuItem()).ToList();
        }

        public static List<MenuItem> ToMenuItemList(
            this IEnumerable<MenuItemForUpdateDto> dtos)
        {
            return dtos.Select(dto => dto.ToMenuItem()).ToList();
        }

        public static List<MenuItemDto> ToMenuItemDtoList(
            this IEnumerable<MenuItem> items)
        {
            return items.Select(item => item.ToMenuItemDto()).ToList();
        }
    }
}