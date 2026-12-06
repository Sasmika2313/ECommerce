
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public interface ICategoryRepository
{
    Task AddAsync(Category category);
}
