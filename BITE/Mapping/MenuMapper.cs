using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping
{
    public static class MenuMapper
    {
        public static MenuDto ToMenuDto(this Menu menu)
        {
            return new MenuDto
            {
                Id = menu.Id,
                Title = menu.Title,
                MenuItemList = menu.MenuItemList.ToMenuItemDtoList()
            };
        }

        public static Menu ToMenu(this MenuForCreateDto dto)
        {
            return new Menu
            {
                Title = dto.Title,
                MenuItemList = dto.MenuItemList.ToMenuItemList()
            };
        }

        public static Menu ToMenu(this MenuForUpdateDto dto)
        {
            return new Menu
            {
                Title = dto.Title,
                MenuItemList = dto.MenuItemList.ToMenuItemList()
            };
        }

        public static List<MenuDto> ToMenuDtoList(this IEnumerable<Menu> menus)
        {
            return menus.Select(m => m.ToMenuDto()).ToList();
        }

        //public static List<Menu> ToMenuList(this IEnumerable<MenuDto> dtos)
        //{
        //    return dtos.Select(d => d.ToMenu()).ToList();
        //}
    }
}