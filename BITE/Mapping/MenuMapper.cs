using BITE.Api.Dtos;
using BITE.Core.Entities;
using System.Runtime.CompilerServices;

namespace BITE.Api.Mapping
{
    public static class MenuMapper
    {
        public static MenuDto ToMenuDto(this Menu menu)
        {
            return new MenuDto
            {
                Id = menu.Id,
                RestaurantId = menu.RestaurantId,
                Title = menu.Title,

                MenuItemList = menu.MenuItemList
                    .Select(m => m.ToMenuItemDto())
                    .ToList()
            };
        }

        public static Menu ToMenu(this MenuDto menuDto)
        {
            return new Menu
            {
                Id = menuDto.Id,
                RestaurantId = menuDto.RestaurantId,
                Title = menuDto.Title,

                MenuItemList = menuDto.MenuItemList
                    .Select(m => m.ToMenuItem())
                    .ToList()
            };
        }

        public static IEnumerable<MenuDto> ToMenuDtoEnumeration(this IEnumerable<Menu> menus)
        {
            IEnumerable<MenuDto> menuDtos = [];
            
            foreach(Menu menu in menus)
            {
                MenuDto menuDto = menu.ToMenuDto();
                menuDtos.Append(menuDto);
            }

            return menuDtos;
        }

        public static IEnumerable<Menu> ToMenuEnumeration(this IEnumerable<MenuDto> menuDtos)
        {
            IEnumerable<Menu> menus = [];

            foreach (MenuDto menuDto in menuDtos)
            {
                Menu menu = menuDto.ToMenu();
                menus.Append(menu);
            }

            return menus;
        }
    }
}