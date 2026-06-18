using Interprocess.PatientManagement.Application.DTOs.Address;

namespace Interprocess.PatientManagement.Application.Interfaces.Services;

public interface IAddressService
{
    Task<AddressDto?> GetByZipCodeAsync(string zipCode, CancellationToken cancellationToken = default);
}
