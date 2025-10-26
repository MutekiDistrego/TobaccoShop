using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.Domain.Exceptions
{
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message) { }
        protected DomainException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class OrderNotFoundException : DomainException
    {
        public OrderNotFoundException(long orderId)
            : base($"Замовлення з ID '{orderId}' не знайдено.") { }

        public OrderNotFoundException(string message) : base(message) { }
    }

    public class OrderBusinessConflictException : DomainException
    {
        public OrderBusinessConflictException(string message) : base(message) { }
    }

    public class OrderValidationException : DomainException
    {
        public OrderValidationException(string message) : base(message) { }
    }

    public class ProductUnavailableException : DomainException
    {
        public ProductUnavailableException(long productId)
            : base($"Товар з ID '{productId}' недоступний для замовлення.") { }
    }
}
