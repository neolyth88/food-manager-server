namespace FoodManager.Server.Models
{
    /// <summary>
    /// Непереносимости, связанные с блюдом. Одна строка на блюдо; каждый столбец — признак (true/false).
    /// </summary>
    public class DishIntolerances
    {
        public int Id { get; set; }

        /// <summary>Внешний ключ на таблицу блюд (Dishes).</summary>
        public int FoodId { get; set; }
        public Dish? Dish { get; set; }

        public bool Lactose { get; set; }
        public bool Gluten { get; set; }
        public bool Fructose { get; set; }
        public bool Histamine { get; set; }
    }
}
