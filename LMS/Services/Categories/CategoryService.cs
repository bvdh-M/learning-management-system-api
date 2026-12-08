using System;
using Npgsql;
using LMS.Data;
using LMS.Dtos.Categories;
using LMS.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Services.Categories
{
	public class CategoryService:ICategoryService
	{
        private readonly AppDbContext _dbContext;
        public CategoryService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Categories
                .OrderBy(category => category.Name)
                .Select(category => new CategoryResponse
                (
                    category.Id,
                    category.Name
                ))
                .ToListAsync(cancellationToken);
        }

        public async Task<CategoryResponse?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if(category is null)
            {
                return null;
            }

            return new CategoryResponse(category.Id, category.Name);
        }

        public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();

            var nameExists = await _dbContext.Categories
                .AnyAsync(category => category.Name == name, cancellationToken);

            if (nameExists)
            {
                throw new DuplicateCategoryNameException();
            }

            var category = new Category
            {
                Name = name
            };

            _dbContext.Categories.Add(category);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is PostgresException postgresException &&
                postgresException.SqlState == PostgresErrorCodes.UniqueViolation &&
                postgresException.ConstraintName == "IX_Categories_Name")
            {
                throw new DuplicateCategoryNameException(exception);
            }

            return new CategoryResponse
            (
                category.Id,
                category.Name

            );

        }

        public async Task<CategoryResponse?> UpdateAsync(long id, UpdateCategoryRequest request, CancellationToken cancellationToken)
        {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);


            

            if (category is null)
            {
                return null;
            }

            var name = request.Name.Trim();

            var nameExists = await _dbContext.Categories
                .AnyAsync(existing => existing.Id != id && existing.Name == name, cancellationToken);

            if (nameExists)
            {
                throw new DuplicateCategoryNameException();
            }

            category.Name = name;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is PostgresException postgresException &&
                postgresException.SqlState == PostgresErrorCodes.UniqueViolation &&
                postgresException.ConstraintName == "IX_Categories_Name")
            {
                throw new DuplicateCategoryNameException(exception);
            }

            return new CategoryResponse
            (
                category.Id,
                category.Name
            );
        }

        public async Task<CategoryDeleteResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if(category is null)
            {
                return CategoryDeleteResult.NotFound;
            }

            var hasCourses = await _dbContext.Courses.AnyAsync(c => c.CategoryId == id, cancellationToken);

            if (hasCourses)
            {
                return CategoryDeleteResult.InUse;
            }

            _dbContext.Categories.Remove(category);
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is PostgresException postgresException &&
                postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation &&
                postgresException.ConstraintName == "FK_Courses_Categories_CategoryId")
            {
                _dbContext.Entry(category).State = EntityState.Unchanged;
                return CategoryDeleteResult.InUse;
            }

            return CategoryDeleteResult.Deleted;
        }
    }

    
}

