FILE: FindAddressCountriesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindAddressCountriesQuery {
public static Query findAddressCountries(EntityManager em) {
    return em.createNativeQuery("""
        SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
        FROM {{schema}}.Address AS a
        INNER JOIN {{schema}}.Country co ON co.CountryId = a.Country
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
FROM {{schema}}.Address AS a
INNER JOIN {{schema}}.Country co ON co.CountryId = a.Country
```

FILE: FindCustomerCitiesQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerCitiesQuery {
public static Query findCustomerCities(EntityManager em) {
    return em.createNativeQuery("""
        SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
        FROM {{schema}}.Customer AS c
        LEFT JOIN {{schema}}.Address a ON a.AddressId = c.Address
        """);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
FROM {{schema}}.Customer AS c
LEFT JOIN {{schema}}.Address a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountryQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindRevenueByCountryQuery {
public static Query findRevenueByCountry(EntityManager em) {
    return em.createNativeQuery("""
        SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
        FROM {{schema}}.Invoice AS i
        INNER JOIN {{schema}}.Customer c ON c.CustomerId = i.Customer
        INNER JOIN {{schema}}.Address a ON a.AddressId = c.Address
        INNER JOIN {{schema}}.Country co ON co.CountryId = a.Country
        GROUP BY co.Name
        """);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
FROM {{schema}}.Invoice AS i
INNER JOIN {{schema}}.Customer c ON c.CustomerId = i.Customer
INNER JOIN {{schema}}.Address a ON a.AddressId = c.Address
INNER JOIN {{schema}}.Country co ON co.CountryId = a.Country
GROUP BY co.Name
```

FILE: FindCzechCustomersQuery.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCzechCustomersQuery {
public static Query findCzechCustomers(EntityManager em) {
    return em.createNativeQuery("""
        SELECT c.CustomerId AS CustomerId, c.Name AS Name
        FROM {{schema}}.Customer AS c
        WHERE c.Address IN (SELECT a.AddressId FROM {{schema}}.Address AS a INNER JOIN {{schema}}.Country co ON co.CountryId = a.Country WHERE co.IsoCode = 'CZ')
        """);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customer AS c
WHERE c.Address IN (SELECT a.AddressId FROM {{schema}}.Address AS a INNER JOIN {{schema}}.Country co ON co.CountryId = a.Country WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025Query.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindOpenInvoicesOf2025Query {
public static Query findOpenInvoicesOf2025(EntityManager em) {
    return em.createNativeQuery("""
        SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
        FROM {{schema}}.Invoice AS i
        WHERE i.IssuedAt >= '2025-01-01T00:00:00' AND i.PaidAt IS NULL
        """);
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM {{schema}}.Invoice AS i
WHERE i.IssuedAt >= '2025-01-01T00:00:00' AND i.PaidAt IS NULL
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

FILE: SqlQuery6.sql | SqlQuery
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
    return em.createNativeQuery("""
        SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
        FROM {{schema}}.Invoice AS i
        INNER JOIN {{schema}}.Customer c ON c.CustomerId = i.Customer
        WHERE i.PaidAt IS NULL
        """);
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
FROM {{schema}}.Invoice AS i
INNER JOIN {{schema}}.Customer c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Failure (Country): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Address): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Customer): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Invoice): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Fallback (query FindAddressCountries, unit FindAddressCountries.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Address', for which the output declares none: the target did not generate the entity 'Address' the table '{{schema}}.Address' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindAddressCountries, unit FindAddressCountries.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Country', for which the output declares none: the target did not generate the entity 'Country' the table '{{schema}}.Country' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerCities, unit FindCustomerCities.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Customer', for which the output declares none: the target did not generate the entity 'Customer' the table '{{schema}}.Customer' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerCities, unit FindCustomerCities.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Address', for which the output declares none: the target did not generate the entity 'Address' the table '{{schema}}.Address' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindRevenueByCountry, unit FindRevenueByCountry.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Invoice', for which the output declares none: the target did not generate the entity 'Invoice' the table '{{schema}}.Invoice' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindRevenueByCountry, unit FindRevenueByCountry.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Customer', for which the output declares none: the target did not generate the entity 'Customer' the table '{{schema}}.Customer' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindRevenueByCountry, unit FindRevenueByCountry.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Address', for which the output declares none: the target did not generate the entity 'Address' the table '{{schema}}.Address' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindRevenueByCountry, unit FindRevenueByCountry.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Country', for which the output declares none: the target did not generate the entity 'Country' the table '{{schema}}.Country' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCzechCustomers, unit FindCzechCustomers.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Customer', for which the output declares none: the target did not generate the entity 'Customer' the table '{{schema}}.Customer' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCzechCustomers, unit FindCzechCustomers.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Country', for which the output declares none: the target did not generate the entity 'Country' the table '{{schema}}.Country' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCzechCustomers, unit FindCzechCustomers.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Address', for which the output declares none: the target did not generate the entity 'Address' the table '{{schema}}.Address' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindOpenInvoicesOf2025, unit FindOpenInvoicesOf2025.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Invoice', for which the output declares none: the target did not generate the entity 'Invoice' the table '{{schema}}.Invoice' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindInvoiceAges, unit FindInvoiceAges.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Invoice', for which the output declares none: the target did not generate the entity 'Invoice' the table '{{schema}}.Invoice' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindOpenInvoices, unit FindOpenInvoices.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Invoice', for which the output declares none: the target did not generate the entity 'Invoice' the table '{{schema}}.Invoice' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindOpenInvoices, unit FindOpenInvoices.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.Customer', for which the output declares none: the target did not generate the entity 'Customer' the table '{{schema}}.Customer' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
