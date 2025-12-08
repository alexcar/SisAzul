namespace SisAzul.Domain.Entities;

public record Address
{
    public string Street { get; init; }
    public string Number { get; init; }
    public string? Complement { get; init; }
    public string Neighborhood { get; init; }
    public string City { get; init; }
    public string State { get; init; }
    public string ZipCode { get; init; }
    public string Country { get; init; }

    public Address(
        string street,
        string number,
        string? complement,
        string neighborhood,
        string city,
        string state,
        string zipCode,
        string country = "Brasil")
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty", nameof(street));

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty", nameof(city));

        if (!IsValidZipCode(zipCode))
            throw new ArgumentException("Invalid ZIP code", nameof(zipCode));

        Street = street.Trim();
        Number = number?.Trim() ?? throw new ArgumentNullException(nameof(number));
        Complement = complement?.Trim();
        Neighborhood = neighborhood?.Trim() ?? throw new ArgumentNullException(nameof(neighborhood));
        City = city.Trim();
        State = state?.Trim()?.ToUpper() ?? throw new ArgumentNullException(nameof(state));
        ZipCode = zipCode.Trim();
        Country = country?.Trim() ?? "Brasil";
    }

    private static bool IsValidZipCode(string zipCode)
    {
        return !string.IsNullOrWhiteSpace(zipCode) &&
               zipCode.Length >= 8;
    }

    public string ToFullString() =>
        $"{Street}, {Number}" +
        (string.IsNullOrEmpty(Complement) ? "" : $", {Complement}") +
        $" - {Neighborhood}, {City} - {State}, {ZipCode}, {Country}";
}
