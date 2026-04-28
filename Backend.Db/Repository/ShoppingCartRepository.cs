using Backend.Db.Models;
using Backend.Db.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Backend.Db.Repository;


public static class ShoppingCartRepository
{
    public static async Task<ShoppingCart?> GetCustomerActiveCart(this IRepository<ShoppingCart> repository, int customerId)
    {
        var queryResult = await repository.GetAsync(
                filter: x => x.UserId == customerId && !x.IsCheckedOut,
                includeProperties: nameof(ShoppingCart.CartItems)
            );
        return queryResult.FirstOrDefault(); 
    }
}