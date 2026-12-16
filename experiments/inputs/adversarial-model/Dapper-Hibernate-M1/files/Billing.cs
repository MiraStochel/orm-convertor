using System;

namespace Billing;

public class Country
{
    public int CountryId { get; set; }
    public string Name { get; set; }
    public string IsoCode { get; set; }
}

public class Address
{
    public int AddressId { get; set; }
    public string City { get; set; }
    public int Country { get; set; }
}

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public int? Address { get; set; }
}

public class Invoice
{
    public int InvoiceId { get; set; }
    public int Customer { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public decimal Total { get; set; }
}
