FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId")
    private Integer CountryId;

    @Column(name = "Name", length = 50, nullable = false)
    @Nationalized
    private String Name;

    @Column(name = "IsoCode", length = 2, nullable = false)
    private String IsoCode;

    public Integer getCountryId() {
        return CountryId;
    }

    public void setCountryId(Integer value) {
        this.CountryId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String value) {
        this.IsoCode = value;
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId")
    private Integer AddressId;

    @Column(name = "City", length = 50, nullable = false)
    @Nationalized
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public Integer getAddressId() {
        return AddressId;
    }

    public void setAddressId(Integer value) {
        this.AddressId = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int value) {
        this.Country = value;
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", length = 100, nullable = false)
    @Nationalized
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer value) {
        this.Address = value;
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
    private Integer InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", secondPrecision = 0, nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", secondPrecision = 0, nullable = true)
    private LocalDateTime PaidAt;

    @Column(name = "Total", precision = 18, scale = 2, nullable = false)
    private BigDecimal Total;

    public Integer getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(Integer value) {
        this.InvoiceId = value;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int value) {
        this.Customer = value;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime value) {
        this.IssuedAt = value;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime value) {
        this.PaidAt = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }
}
```

FILE: FindAddressCountriesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindAddressCountriesQuery {
public static Query findAddressCountries(EntityManager em) {
    return em.createQuery("""
        select a.AddressId as AddressId, a.City as City, co.Name as CountryName
        from Address a
            join Billing.Country co on co.CountryId = a.Country
        """);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
from Address a
    join Billing.Country co on co.CountryId = a.Country
```

FILE: FindCustomerCitiesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerCitiesQuery {
public static Query findCustomerCities(EntityManager em) {
    return em.createQuery("""
        select c.CustomerId as CustomerId, c.Name as Name, a.City as City
        from Customer c
            left join Billing.Address a on a.AddressId = c.Address
        """);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City
from Customer c
    left join Billing.Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountryQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindRevenueByCountryQuery {
public static Query findRevenueByCountry(EntityManager em) {
    return em.createQuery("""
        select co.Name as CountryName, sum(i.Total) as Revenue
        from Invoice i
            join Billing.Customer c on c.CustomerId = i.Customer
            join Billing.Address a on a.AddressId = c.Address
            join Billing.Country co on co.CountryId = a.Country
        group by co.Name
        """);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select co.Name as CountryName, sum(i.Total) as Revenue
from Invoice i
    join Billing.Customer c on c.CustomerId = i.Customer
    join Billing.Address a on a.AddressId = c.Address
    join Billing.Country co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomersQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCzechCustomersQuery {
public static Query findCzechCustomers(EntityManager em) {
    return em.createQuery("""
        select c.CustomerId as CustomerId, c.Name as Name
        from Customer c
        where c.Address in (select a.AddressId from Address a join Billing.Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
        """);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.Address in (select a.AddressId from Address a join Billing.Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025Query.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public final class FindOpenInvoicesOf2025Query {
public static Query findOpenInvoicesOf2025(EntityManager em) {
    return em.createQuery("""
        select i.InvoiceId as InvoiceId, i.Total as Total
        from Invoice i
        where i.IssuedAt >= cast('2025-01-01T00:00:00' as LocalDateTime) and i.PaidAt is null
        """);
}
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total
from Invoice i
where i.IssuedAt >= cast('2025-01-01T00:00:00' as LocalDateTime) and i.PaidAt is null
```

FILE: FindInvoiceAgesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindInvoiceAgesQuery {
public static Query findInvoiceAges(EntityManager em) {
    return em.createNativeQuery("""
        SELECT i.InvoiceId AS [Invoice], DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid\\?]
        FROM {{schema}}.Invoice AS i
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice], DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoicesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindOpenInvoicesQuery {
public static Query findOpenInvoices(EntityManager em) {
    return em.createQuery("""
        select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
        from Invoice i
            join Billing.Customer c on c.CustomerId = i.Customer
        where i.PaidAt is null
        """);
}
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Invoice i
    join Billing.Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Country): Table name 'Country' supplied by the database catalog.",
    "Supplied (Country): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Country.CountryId): Database type Integer supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country.CountryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country.Name): Length 50 supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country.IsoCode): Database type VarChar supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country.IsoCode): Length 2 supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country.IsoCode): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Country): Primary key (CountryId) supplied by the database catalog from '{{schema}}.Country'.",
    "Supplied (Address): Table name 'Address' supplied by the database catalog.",
    "Supplied (Address): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Address.AddressId): Database type Integer supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Address.AddressId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Address.City): Database type VarChar supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Address.City): Length 50 supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Address.City): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Address.Country): Database type Integer supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Address.Country): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Address): Primary key (AddressId) supplied by the database catalog from '{{schema}}.Address'.",
    "Supplied (Customer): Table name 'Customer' supplied by the database catalog.",
    "Supplied (Customer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Customer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Name): Length 100 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer): Primary key (CustomerId) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Invoice): Table name 'Invoice' supplied by the database catalog.",
    "Supplied (Invoice): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Invoice.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Customer): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Customer): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.IssuedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.IssuedAt): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.IssuedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.PaidAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.PaidAt): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.PaidAt): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Database type Decimal supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Precision and scale (18, 2) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice): Primary key (InvoiceId) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Incompleteness (Address): The catalog states the foreign key FK_Address_Country towards 'Country', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Customer): The catalog states the foreign key FK_Customer_Address towards 'Address', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Invoice): The catalog states the foreign key FK_Invoice_Customer towards 'Customer', but the entity has no navigation property of that type; the relation is not generated.",
    "Fallback (query FindInvoiceAges, unit FindInvoiceAges.sql, artifact JavaQuery): The alias 'Days to pay' is no identifier - the source had to delimit it - and JavaQuery has no member name for it, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
