using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using LMS.Data;
using LMS.Dtos.Courses;
using LMS.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LMS.Services.Courses
{
	public sealed class CourseService:ICourseService
	{
		private readonly AppDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;


        public CourseService(AppDbContext dbContext, UserManager<ApplicationUser> userManager)
		{
			_dbContext = dbContext;
            _userManager = userManager;
		}

		public async Task<List<CourseResponse>> GetAllAsync(CancellationToken cancellationToken)
		{
            return await _dbContext.Courses
               .AsNoTracking()
               .OrderBy(course => course.Title)
               .Select(course => new CourseResponse(
                   course.Id,
                   course.Title,
                   course.Price,
                   course.CategoryId,
                   course.AverageRating,
                   course.RatingCount))
               .ToListAsync(cancellationToken);
        }

        public async Task<CourseResponse?> GetByIdAsync(long id,CancellationToken cancellationToken)
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .Where(course => course.Id == id)
                .Select(course => new CourseResponse(
                    course.Id,
                    course.Title,
                    course.Price,
                    course.CategoryId,
                    course.AverageRating,
                    course.RatingCount))
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<CourseResponse> CreateAsync(CreateCourseRequest request,long instructorUserId,CancellationToken cancellationToken)
        {
            var categoryExists = await _dbContext.Categories
                .AnyAsync(category => category.Id == request.CategoryId, cancellationToken);      //Check Category


            //Does the requested category exist?
            if (!categoryExists)
            {
                throw new InvalidCourseReferenceException(
                    "The selected category does not exist.");
            }

            //Find Instructor
            //Does the Identity user exist?
            var instructor = await _userManager.FindByIdAsync(
                instructorUserId.ToString(CultureInfo.InvariantCulture));

            //Validate Role

            //Does the user have the Instructor role ?
            if (instructor is null || !await _userManager.IsInRoleAsync(instructor, "Instructor"))
            {
                throw new InvalidCourseReferenceException(
                    "The assigned user is not a valid Instructor.");
            }

            //Create Course Object

            //Prepare the course in application memory.
            var course = new Course
            {
                Title = request.Title.Trim(),
                Price = request.Price,
                CategoryId = request.CategoryId,
                AverageRating = 0,
                RatingCount = 0
            };


            //Begin Transaction

            //Start the database transaction.
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            //Save Course

            //Insert the course and obtain its generated ID.
            _dbContext.Courses.Add(course);
            await _dbContext.SaveChangesAsync(cancellationToken);

            //Save Instructor Assignment

            //Connect the instructor with the newly created course.
            _dbContext.Instructors.Add(new Instructor
            {
                UserId = instructorUserId,
                CourseId = course.Id
            });

            await _dbContext.SaveChangesAsync(cancellationToken);

            //Commit

            //Confirm both database operations.
            await transaction.CommitAsync(cancellationToken);

            //Return Response

            //Send the CourseResponse to the caller.
            return new CourseResponse(
                course.Id,
                course.Title,
                course.Price,
                course.CategoryId,
                course.AverageRating,
                course.RatingCount);
        }

        public async Task<CourseResponse?> UpdateAsync(
            long id,
            UpdateCourseRequest request,
            long requesterUserId,
            bool isAdmin,
            CancellationToken cancellationToken)
        {
            var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);

            if (course is null)
            {
                return null;
            }

            if (!isAdmin)
            {
                var instructorOwnsCourse = await _dbContext.Instructors
                    .AnyAsync(
                        assignment =>
                            assignment.CourseId == id &&
                            assignment.UserId == requesterUserId,
                        cancellationToken);

                if (!instructorOwnsCourse)
                {
                    return null;
                }
            }

            var categoryExists = await _dbContext.Categories
                .AnyAsync(category => category.Id == request.CategoryId, cancellationToken);

            if (!categoryExists)
            {
                throw new InvalidCourseReferenceException(
                    "The selected category does not exist.");
            }

            course.Title = request.Title.Trim();
            course.Price = request.Price;
            course.CategoryId = request.CategoryId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new CourseResponse(
                course.Id,
                course.Title,
                course.Price,
                course.CategoryId,
                course.AverageRating,
                course.RatingCount);
        }

        public async Task<CourseDeleteResult> DeleteAsync(
    long id,
    long requesterUserId,
    bool isAdmin,
    CancellationToken cancellationToken)
        {
            var course = await _dbContext.Courses
                .FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);

            if (course is null)
            {
                return CourseDeleteResult.NotFound;
            }

            if (!isAdmin)
            {
                var instructorOwnsCourse = await _dbContext.Instructors
                    .AnyAsync(
                        assignment =>
                            assignment.CourseId == id &&
                            assignment.UserId == requesterUserId,
                        cancellationToken);

                if (!instructorOwnsCourse)
                {
                    return CourseDeleteResult.NotFound;
                }
            }

            var hasModules = await _dbContext.Modules
                .AnyAsync(module => module.CourseId == id, cancellationToken);
            var hasEnrollments = await _dbContext.CourseEnrollments
                .AnyAsync(enrollment => enrollment.CourseId == id, cancellationToken);
            var hasRatings = await _dbContext.Ratings
                .AnyAsync(rating => rating.CourseId == id, cancellationToken);

            if (hasModules || hasEnrollments || hasRatings)
            {
                return CourseDeleteResult.InUse;
            }

            _dbContext.Courses.Remove(course);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (
                exception.InnerException is PostgresException postgresException &&
                postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation &&
                (postgresException.ConstraintName == "FK_Modules_Courses_CourseId" ||
                 postgresException.ConstraintName == "FK_CourseEnrollments_Courses_CourseId" ||
                 postgresException.ConstraintName == "FK_Ratings_Courses_CourseId"))
            {
                _dbContext.Entry(course).State = EntityState.Unchanged;
                return CourseDeleteResult.InUse;
            }

            return CourseDeleteResult.Deleted;
        }

    }
}

