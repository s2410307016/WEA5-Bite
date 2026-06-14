using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping
{
    public static class CategoryMapper
    {
        public static Category ToCategory(this CategoryForCreateDto dto)
        {
            return new Category
            {
                Name = dto.Name
            };
        }

        public static Category ToCategory(this CategoryForUpdateDto dto)
        {
            return new Category
            {
                Name = dto.Name
            };
        }

        public static CategoryDto ToCategoryDto(this Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public static List<Category> ToCategoryList(
            this IEnumerable<CategoryForCreateDto> dtos)
        {
            return dtos.Select(dto => dto.ToCategory()).ToList();
        }

        public static List<Category> ToCategoryList(
            this IEnumerable<CategoryForUpdateDto> dtos)
        {
            return dtos.Select(dto => dto.ToCategory()).ToList();
        }

        public static List<CategoryDto> ToCategoryDtoList(
            this IEnumerable<Category> categories)
        {
            return categories.Select(category => category.ToCategoryDto()).ToList();
        }
    }
}