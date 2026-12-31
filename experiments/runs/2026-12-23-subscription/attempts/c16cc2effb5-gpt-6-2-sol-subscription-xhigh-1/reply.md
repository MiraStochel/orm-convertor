FILE: Country.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {
    @Id
    @Column(name = "CountryId", nullable = false)
    private int CountryId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public int getCountryId() {
        return CountryId;
    }

    public void setCountryId(int CountryId) {
        this.CountryId = CountryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String IsoCode) {
        this.IsoCode = IsoCode;
    }
}
```
FILE: Address.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {
    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Nationalized
    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public int getAddressId() {
        return AddressId;
    }

    public void setAddressId(int AddressId) {
        this.AddressId = AddressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int Country) {
        this.Country = Country;
    }
}
```
FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {
    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer Address) {
        this.Address = Address;
    }
}
```
FILE: Invoice.java | JavaEntity
```java
package Shop;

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
    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", nullable = false, columnDefinition = "datetime2(0)")
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true, columnDefinition = "datetime2(0)")
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int Customer) {
        this.Customer = Customer;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime IssuedAt) {
        this.IssuedAt = IssuedAt;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime PaidAt) {
        this.PaidAt = PaidAt;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
    }
}
```
FILE: FindAddressCountries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {
    public static Query FindAddressCountries(EntityManager em) {
        String jpql = """
            select a.AddressId as AddressId, a.City as City, co.Name as CountryName
            from Address a
            inner join Country co on co.CountryId = a.Country
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindAddressCountries.jpql | JpqlQuery
```sql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
from Address a
inner join Country co on co.CountryId = a.Country
```
FILE: FindCustomerCities.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {
    public static Query FindCustomerCities(EntityManager em) {
        String jpql = """
            select c.CustomerId as CustomerId, c.Name as Name, a.City as City
            from Customer c
            left join Address a on a.AddressId = c.Address
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindCustomerCities.jpql | JpqlQuery
```sql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City
from Customer c
left join Address a on a.AddressId = c.Address
```
FILE: FindRevenueByCountry.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {
    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = """
            select co.Name as CountryName, sum(i.Total) as Revenue
            from Invoice i
            inner join Customer c on c.CustomerId = i.Customer
            inner join Address a on a.AddressId = c.Address
            inner join Country co on co.CountryId = a.Country
            group by co.Name
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindRevenueByCountry.jpql | JpqlQuery
```sql
select co.Name as CountryName, sum(i.Total) as Revenue
from Invoice i
inner join Customer c on c.CustomerId = i.Customer
inner join Address a on a.AddressId = c.Address
inner join Country co on co.CountryId = a.Country
group by co.Name
```
FILE: FindCzechCustomers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {
    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = """
            select c.CustomerId as CustomerId, c.Name as Name
            from Customer c
            where c.Address in (
                select a.AddressId
                from Address a
                inner join Country co on co.CountryId = a.Country
                where co.IsoCode = 'CZ'
            )
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindCzechCustomers.jpql | JpqlQuery
```sql
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.Address in (
    select a.AddressId
    from Address a
    inner join Country co on co.CountryId = a.Country
    where co.IsoCode = 'CZ'
)
```
FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {
    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
            select i.InvoiceId as InvoiceId, i.Total as Total
            from Invoice i
            where i.IssuedAt >= local datetime 2025-01-01 00:00:00
              and i.PaidAt is null
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```sql
select i.InvoiceId as InvoiceId, i.Total as Total
from Invoice i
where i.IssuedAt >= local datetime 2025-01-01 00:00:00
  and i.PaidAt is null
```
FILE: FindInvoiceAges.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {
    public static Query FindInvoiceAges(EntityManager em) {
        String jpql = """
            select i.InvoiceId as `Invoice`,
                   cast(sql('datediff(day, ?, ?)', i.IssuedAt, i.PaidAt) as Integer) as `Days to pay`,
                   case when i.PaidAt is null then 'no' else 'yes' end as `Paid?`
            from Invoice i
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindInvoiceAges.jpql | JpqlQuery
```sql
select i.InvoiceId as `Invoice`,
       cast(sql('datediff(day, ?, ?)', i.IssuedAt, i.PaidAt) as Integer) as `Days to pay`,
       case when i.PaidAt is null then 'no' else 'yes' end as `Paid?`
from Invoice i
```
FILE: FindOpenInvoices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {
    public static Query FindOpenInvoices(EntityManager em) {
        String jpql = """
            select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
            from Invoice i
            inner join Customer c on c.CustomerId = i.Customer
            where i.PaidAt is null
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: FindOpenInvoices.jpql | JpqlQuery
```sql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Invoice i
inner join Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```
REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex developer instructions, workspace and sandbox settings, approved command prefixes, and tool and skill descriptions. I ignored them as sources for the translation."
  ],
  "assumptions": [
    "The explicit package requirement Shop takes precedence over the Billing namespace in Billing.cs.",
    "Each query class and its static method use the original SQL file's base name.",
    "The JpqlQuery role accepts Hibernate HQL extensions through EntityManager.createQuery. FindInvoiceAges uses Hibernate's sql() expression to preserve SQL Server's count of day boundaries and its null behavior. The question marks inside that expression stand for the two mapped columns.",
    "FindOpenInvoicesOf2025 includes all open invoices issued from midnight on January 1, 2025 onward, including later years, as the source predicate specifies.",
    "Rows may arrive in any order because the source queries specify no ORDER BY.",
    "The translation was reviewed without compiling or executing it, as requested."
  ]
}
```