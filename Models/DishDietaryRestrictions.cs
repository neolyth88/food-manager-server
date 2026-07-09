namespace FoodManager.Server.Models
{
    /// <summary>
    /// Диетические ограничения блюда. Одна строка на блюдо; каждый столбец — признак (true/false).
    /// </summary>
    public class DishDietaryRestrictions
    {
        public int Id { get; set; }

        /// <summary>Внешний ключ на таблицу блюд (Dishes).</summary>
        public int FoodId { get; set; }
        public Dish? Dish { get; set; }

        public bool Vegetarian { get; set; }
        public bool Vegan { get; set; }
        public bool Pescatarian { get; set; }
        public bool Halal { get; set; }
        public bool Kosher { get; set; }
    }
}
