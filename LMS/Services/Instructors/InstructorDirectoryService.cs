using System;
using LMS.Data;
using LMS.Dtos.Instructors;
using Microsoft.EntityFrameworkCore;

namespace LMS.Services.Instructors
{
    public sealed class InstructorDirectoryService : IInstructorDirectoryService
    {
        private const string InstructorRoleName = "Instructor";

        private readonly AppDbContext _dbContext;

        public InstructorDirectoryService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<InstructorOptionResponse>>
            GetCourseAssignmentOptionsAsync(CancellationToken cancellationToken)
        {
            return await (
                from user in _dbContext.Users.AsNoTracking()
                join userRole in _dbContext.UserRoles.AsNoTracking()
                    on user.Id equals userRole.UserId
                join role in _dbContext.Roles.AsNoTracking()
                    on userRole.RoleId equals role.Id
                where role.Name == InstructorRoleName
                orderby user.Name
                select new InstructorOptionResponse(
                    user.Id,
                    user.Name,
                    user.Email)
            ).ToListAsync(cancellationToken);
        }
    }
}

