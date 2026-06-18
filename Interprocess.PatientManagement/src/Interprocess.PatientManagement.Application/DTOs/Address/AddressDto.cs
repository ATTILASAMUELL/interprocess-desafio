namespace Interprocess.PatientManagement.Application.DTOs.Address;

public record AddressDto(
    string ZipCode,
    string Street,
    string District,
    string City,
    string State
);
