using WebApi.Domain.DTOs;
using WebApi.Domain.Model.EmployeeAggregate;

namespace WebApi.Application.Mapping
{
    /// <summary>
    /// Conversão de classes de domínio para DTOs.
    /// </summary>
    public static class DomainToDTOMapping
    {
        /// <summary>
        /// Converte um funcionário no DTO devolvido pela API.
        /// </summary>
        public static EmployeeDTO ToDTO(this Employee employee) => new()
        {
            Id = employee.id,
            NameEmployee = employee.name,
            Photo = employee.photo
        };
    }
}
