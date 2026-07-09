namespace FoodManager.Server.Models
{
    /// <summary>
    /// Особенности блюда. Одна строка на блюдо; каждый столбец — признак (true/false).
    /// </summary>
    public class DishFeatures
    {
        public int Id { get; set; }

        /// <summary>Внешний ключ на таблицу блюд (Dishes).</summary>
        public int FoodId { get; set; }
        public Dish? Dish { get; set; }

        public bool Spicy { get; set; }         // острое
        public bool VerySpicy { get; set; }     // очень острое
        public bool LowCarb { get; set; }       // низкоуглеводное
        public bool HighProtein { get; set; }   // высокобелковое
        public bool LowFat { get; set; }        // низкожировое
        public bool LowCalorie { get; set; }    // низкокалорийное
        public bool HighFiber { get; set; }     // с высоким содержанием клетчатки
        public bool HighSugar { get; set; }     // с высоким содержанием сахара
        public bool HighSodium { get; set; }    // с высоким содержанием натрия
    }
}
