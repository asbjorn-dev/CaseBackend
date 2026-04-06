using System;
using InfinityElectronics.Shared.Models;

namespace InfinityElectronics.Api.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);

}
