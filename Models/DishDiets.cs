namespace FoodManager.Server.Models
{
    /// <summary>
    /// Диеты, которым соответствует блюдо. Одна строка на блюдо; каждый столбец — признак (true/false).
    /// </summary>
    public class DishDiets
    {
        public int Id { get; set; }

        /// <summary>Внешний ключ на таблицу блюд (Dishes).</summary>
        public int FoodId { get; set; }
        public Dish? Dish { get; set; }

        public bool Keto { get; set; }
        public bool Paleo { get; set; }
        public bool Mediterranean { get; set; }
        public bool DiabeticFriendly { get; set; }
        public bool LowGi { get; set; }
    }
}
