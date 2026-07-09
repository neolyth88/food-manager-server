using System.ComponentModel.DataAnnotations;

namespace FoodManager.Server.Models
{
    /// <summary>
    /// Основная таблица блюд. Не содержит внешних ключей на зависимые таблицы.
    /// Зависимые таблицы (лайки, КБЖУ, теги-ярлыки и т.д.) сами ссылаются на неё через FoodId.
    /// Ссылки на "конечные" таблицы (изображения и т.п.) допустимы.
    /// </summary>
    public class Dish
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        /// <summary>
        /// Мягкая ссылка на будущую таблицу изображений (конечная, не зависимая таблица).
        /// FK пока не навязывается, т.к. таблица изображений ещё не создана.
        /// </summary>
        public int? ImageId { get; set; }

        /// <summary>Блюдо можно заказать.</summary>
        public bool IsOrderable { get; set; } = true;

        /// <summary>Блюдо можно приготовить дома.</summary>
        public bool IsCookable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Навигационные свойства к таблицам-ярлыкам (связь один-к-одному).
        public DishAllergens? Allergens { get; set; }
        public DishDietaryRestrictions? DietaryRestrictions { get; set; }
        public DishIntolerances? Intolerances { get; set; }
        public DishFeatures? Features { get; set; }
        public DishDiets? Diets { get; set; }
    }
}
