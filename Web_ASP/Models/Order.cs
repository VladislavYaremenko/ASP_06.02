namespace Web_ASP.Models
{
    public class Order
    {
        /// <summary>
        /// id замовлення
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Номер замовлення
        /// </summary>
        public string Number { get; set; } = string.Empty;
        /// <summary>
        /// сума замовлення
        /// </summary>
        public decimal Total { get; set; }
        /// <summary>
        /// Дата створення замовлення
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
