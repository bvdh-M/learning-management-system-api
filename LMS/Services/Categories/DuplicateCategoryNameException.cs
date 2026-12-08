using System;
namespace LMS.Services.Categories
{
    public sealed class DuplicateCategoryNameException : Exception
    {
        public DuplicateCategoryNameException()
            : base("A category with this name already exists.")
        {
        }

        public DuplicateCategoryNameException(Exception innerException)
            : base("A category with this name already exists.", innerException)
        {
        }
    }
}

