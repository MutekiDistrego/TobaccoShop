using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace TabaccoShopPayment.Domain.Exceptions // Замініть на ваш простір імен
{
    /// <summary>
    /// Базовий клас для всіх винятків домену 'Замовлення'.
    /// </summary>
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message) { }
        protected DomainException(string message, Exception innerException) : base(message, innerException) { }
    }

    // ----------------------------------------------------------------------
    // Специфічні винятки для роботи із Замовленнями
    // ----------------------------------------------------------------------

    /// <summary>
    /// Виняток, що виникає, коли сутність (Замовлення, Клієнт, Позиція) не знайдена.
    /// </summary>
    public class OrderNotFoundException : DomainException
    {
        public OrderNotFoundException(long orderId)
            : base($"Замовлення з ID '{orderId}' не знайдено.") { }

        public OrderNotFoundException(string message) : base(message) { }
    }

    /// <summary>
    /// Виняток, що виникає, коли бізнес-логіка порушена (наприклад, спроба оплатити скасоване замовлення).
    /// </summary>
    public class OrderBusinessConflictException : DomainException
    {
        public OrderBusinessConflictException(string message) : base(message) { }
    }

    /// <summary>
    /// Виняток, що виникає, коли дані, передані для створення/оновлення, невалідні 
    /// (наприклад, невірна кількість товару, або вік клієнта не відповідає вимогам).
    /// </summary>
    public class OrderValidationException : DomainException
    {
        public OrderValidationException(string message) : base(message) { }
    }

    /// <summary>
    /// Виняток, що виникає, коли спроба додавання товару порушує правило наявності/віку.
    /// </summary>
    public class ProductUnavailableException : DomainException
    {
        public ProductUnavailableException(long productId)
            : base($"Товар з ID '{productId}' недоступний для замовлення.") { }
    }
}
