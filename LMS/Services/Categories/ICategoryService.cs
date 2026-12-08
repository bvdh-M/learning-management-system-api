using System;
using LMS.Dtos.Categories;

namespace LMS.Services.Categories
{
	
	public interface ICategoryService
	{
		Task<List<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken);

		Task<CategoryResponse?> GetByIdAsync(long id, CancellationToken cancellationToken);

		Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken);

		Task<CategoryResponse?> UpdateAsync(long id, UpdateCategoryRequest request, CancellationToken cancellationToken);

        Task<CategoryDeleteResult> DeleteAsync(long id, CancellationToken cancellationToken);
    }
}

