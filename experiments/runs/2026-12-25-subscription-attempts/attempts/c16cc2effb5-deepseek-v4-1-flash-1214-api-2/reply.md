FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId")
    private int CountryId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsoCode")
    private String IsoCode;

    public int getCountryId() {
        return CountryId;
    }

    public void setCountryId(int countryId) {
        CountryId = countryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String isoCode) {
        IsoCode = isoCode;
    }
}
```

FILE: Address.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId")
    private int AddressId;

    @Column(name = "City")
    private String City;

    @Column(name = "Country")
    private int Country;

    public int getAddressId() {
        return AddressId;
    }

    public void setAddressId(int addressId) {
        AddressId = addressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int country) {
        Country = country;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Address")
    private Integer Address;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer address) {
        Address = address;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId")
    private int InvoiceId;

    @Column(name = "Customer")
    private int Customer;

    @Column(name = "IssuedAt")
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total")
    private BigDecimal Total;

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        InvoiceId = invoiceId;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int customer) {
        Customer = customer;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime issuedAt) {
        IssuedAt = issuedAt;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime paidAt) {
        PaidAt = paidAt;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        Total = total;
    }
}
```

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery(
            "SELECT a.AddressId, a.City, co.Name FROM Address a, Country co WHERE co.CountryId = a.Country"
        );
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
SELECT a.AddressId, a.City, co.Name FROM Address a, Country co WHERE co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery(
            "SELECT c.CustomerId, c.Name, a.City FROM Customer c LEFT JOIN Address a ON a.AddressId = c.Address"
        );
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
SELECT c.CustomerId, c.Name, a.City FROM Customer c LEFT JOIN Address a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery(
            "SELECT co.Name, SUM(i.Total) FROM Invoice i, Customer c, Address a, Country co WHERE c.CustomerId = i.Customer AND a.AddressId = c.Address AND co.CountryId = a.Country GROUP BY co.Name"
        );
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
SELECT co.Name, SUM(i.Total) FROM Invoice i, Customer c, Address a, Country co WHERE c.CustomerId = i.Customer AND a.AddressId = c.Address AND co.CountryId = a.Country GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery(
            "SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a, Country co WHERE co.CountryId = a.Country AND co.IsoCode = 'CZ')"
        );
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
SELECT c.CustomerId, c.Name FROM Customer c WHERE c.Address IN (SELECT a.AddressId FROM Address a, Country co WHERE co.CountryId = a.Country AND co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        Query query = em.createQuery(
            "SELECT i.InvoiceId, i.Total FROM Invoice i WHERE i.IssuedAt >= :cutoff AND i.PaidAt IS NULL"
        );
        query.setParameter("cutoff", LocalDateTime.of(2025, 1, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId, i.Total FROM Invoice i WHERE i.IssuedAt >= :cutoff AND i.PaidAt IS NULL
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query FindInvoiceAges(EntityManager em) {
        return em.createNativeQuery(
            "SELECT i.InvoiceId, DATEDIFF(day, i.IssuedAt, i.PaidAt), CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END FROM {{schema}}.Invoice AS i"
        );
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId, DATEDIFF(day, i.IssuedAt, i.PaidAt), CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery(
            "SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i, Customer c WHERE c.CustomerId = i.Customer AND i.PaidAt IS NULL"
        );
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
SELECT i.InvoiceId, c.Name, i.Total FROM Invoice i, Customer c WHERE c.CustomerId = i.Customer AND i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Used package Billing because the input declares namespace Billing; interpreted the mention of package Shop as a template placeholder and used the input namespace as instructed.",
    "Mapped the foreign-key columns as scalar basic attributes with the same capitalized names as the input properties rather than adding association properties, and joined those attributes in HQL.",
    "Used native SQL for FindInvoiceAges to preserve SQL Server DATEDIFF(day, ...) boundary semantics exactly.",
    "Bound the fixed 2025-01-01 cutoff as an internal LocalDateTime query parameter in FindOpenInvoicesOf2025; the public method has no parameter, as required.",
    "Treated {{schema}} as the literal placeholder to be replaced before compilation, including in annotations and native SQL."
  ]
}
```