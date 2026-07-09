namespace FoodManager.Server.Models
{
    /// <summary>
    /// Аллергены блюда. Одна строка на блюдо; каждый столбец — признак наличия аллергена (true/false).
    /// </summary>
    public class DishAllergens
    {
        public int Id { get; set; }

        /// <summary>Внешний ключ на таблицу блюд (Dishes).</summary>
        public int FoodId { get; set; }
        public Dish? Dish { get; set; }

        public bool Milk { get; set; }        // молоко (лактоза)
        public bool Eggs { get; set; }        // яйца
        public bool Peanuts { get; set; }     // арахис
        public bool TreeNuts { get; set; }    // орехи
        public bool Soy { get; set; }         // соя
        public bool Wheat { get; set; }       // пшеница
        public bool Gluten { get; set; }      // глютен
        public bool Fish { get; set; }        // рыба
        public bool Shellfish { get; set; }   // креветки, крабы и т.д.
        public bool Sesame { get; set; }      // кунжут
        public bool Mustard { get; set; }     // горчица
        public bool Celery { get; set; }      // сельдерей
        public bool Lupin { get; set; }       // люпин
        public bool Molluscs { get; set; }    // моллюски
        public bool Sulfites { get; set; }    // сульфиты
    }
}
