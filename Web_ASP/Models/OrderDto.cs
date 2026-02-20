namespace Web_ASP.Models
{
    /// <summary>
    /// DTO для роботи з замовленням
    /// </summary>
    public class OrderDto
    {
        /// <summary>
        /// Номер замовлення
        /// </summary>
        public string Number { get; set; } = string.Empty;
        /// <summary>
        /// сума замовлення
        /// </summary>
        public decimal Total { get; set; }
    }
}
