using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping
{
    public static class IngredientMapper
    {
        public static Ingredient ToIngredient(this IngredientForCreateDto dto)
        {
            return new Ingredient
            {
                Name = dto.Name
            };
        }

        public static Ingredient ToIngredient(this IngredientForUpdateDto dto)
        {
            return new Ingredient
            {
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

        public static List<Ingredient> ToIngredientList(
            this IEnumerable<IngredientForCreateDto> dtos)
        {
            return dtos.Select(dto => dto.ToIngredient()).ToList();
        }

        public static List<Ingredient> ToIngredientList(
            this IEnumerable<IngredientForUpdateDto> dtos)
        {
            return dtos.Select(dto => dto.ToIngredient()).ToList();
        }

        public static List<IngredientDto> ToIngredientDtoList(
            this IEnumerable<Ingredient> ingredients)
        {
            return ingredients.Select(ingredient => ingredient.ToIngredientDto()).ToList();
        }
    }
}