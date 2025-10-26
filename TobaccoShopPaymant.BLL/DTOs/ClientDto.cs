using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.BLL.DTOs
{
    public record ClientDto(
        long Id,
        string FirstName,
        string LastName,
        string Email,
        string? Phone,
        DateTime CreatedAt
    );
}
