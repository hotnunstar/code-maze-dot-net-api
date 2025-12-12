using Shared.DataTransferObjects.Employee;
using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.Company
{
    public abstract record CompanyForManipulationDto
    {
        [Required(ErrorMessage = "Name is a required field.")]
        [MaxLength(30, ErrorMessage = "Maximum length for the Name is 30 characters.")]
        public string? Name { get; init; }

        [Required(ErrorMessage = "Address is a required field.")]
        [MaxLength(50, ErrorMessage = "Maximum length for the Address is 50 characters.")]
        public string? Address { get; init; }

        [Required(ErrorMessage = "Country is a required field.")]
        [MaxLength(20, ErrorMessage = "Maximum length for the Country is 20 characters.")]
        public string? Country { get; init; }

        IEnumerable<EmployeeForCreationDto>? Employees { get; init; }
    }
}