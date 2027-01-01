FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int value) { ArtistId = value; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "FirstName", nullable = false)
    private String FirstName;

    @Column(name = "LastName", nullable = false)
    private String LastName;

    @Column(name = "Company")
    private String Company;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email", nullable = false)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    public String getCompany() { return Company; }
    public void setCompany(String value) { Company = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { City = value; }

    public String getState() { return State; }
    public void setState(String value) { State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer value) { SupportRepId = value; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "LastName", nullable = false)
    private String LastName;

    @Column(name = "FirstName", nullable = false)
    private String FirstName;

    @Column(name = "Title")
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email")
    private String Email;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer value) { ReportsTo = value; }

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime value) { BirthDate = value; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime value) { HireDate = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { City = value; }

    public String getState() { return State; }
    public void setState(String value) { State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress")
    private String BillingAddress;

    @Column(name = "BillingCity")
    private String BillingCity;

    @Column(name = "BillingState")
    private String BillingState;

    @Column(name = "BillingCountry")
    private String BillingCountry;

    @Column(name = "BillingPostalCode")
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int value) { CustomerId = value; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime value) { InvoiceDate = value; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String value) { BillingAddress = value; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String value) { BillingCity = value; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String value) { BillingState = value; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String value) { BillingCountry = value; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String value) { BillingPostalCode = value; }

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal value) { Total = value; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int value) { InvoiceId = value; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int value) { TrackId = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { UnitPrice = value; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int value) { Quantity = value; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PlaylistTrackKey.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private Integer PlaylistId;

    @Id
    @Column(name = "TrackId")
    private Integer TrackId;

    public Integer getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(Integer value) { PlaylistId = value; }

    public Integer getTrackId() { return TrackId; }
    public void setTrackId(Integer value) { TrackId = value; }

    public static class PlaylistTrackKey implements Serializable {
        private Integer PlaylistId;
        private Integer TrackId;

        public PlaylistTrackKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PlaylistTrackKey other
                && Objects.equals(PlaylistId, other.PlaylistId)
                && Objects.equals(TrackId, other.TrackId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PlaylistId, TrackId);
        }
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer")
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer value) { AlbumId = value; }

    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int value) { MediaTypeId = value; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer value) { GenreId = value; }

    public String getComposer() { return Composer; }
    public void setComposer(String value) { Composer = value; }

    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int value) { Milliseconds = value; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer value) { Bytes = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { UnitPrice = value; }
}
```

FILE: AlbumGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumGetAllQuery {

    public static TypedQuery<Album> AlbumGetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Album a", Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Album a
```

FILE: AlbumGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumGetByIdQuery {

    public static TypedQuery<Album> AlbumGetById(EntityManager em, Integer id) {
        return em.createQuery("SELECT a FROM Album a WHERE a.Id = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumGetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumGetByArtistIdQuery {

    public static TypedQuery<Album> AlbumGetByArtistId(EntityManager em, int id) {
        return em.createQuery("SELECT a FROM Album a WHERE a.ArtistId = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistGetAllQuery {

    public static TypedQuery<Artist> ArtistGetAll(EntityManager em) {
        return em.createQuery("SELECT ar FROM Artist ar", Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```jpql
SELECT ar FROM Artist ar
```

FILE: ArtistGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistGetByIdQuery {

    public static TypedQuery<Artist> ArtistGetById(EntityManager em, int id) {
        return em.createQuery("SELECT ar FROM Artist ar WHERE ar.Id = :id", Artist.class)
                .setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```jpql
SELECT ar FROM Artist ar WHERE ar.Id = :id
```

FILE: CustomerGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerGetAllQuery {

    public static TypedQuery<Customer> CustomerGetAll(EntityManager em) {
        return em.createQuery("SELECT c FROM Customer c", Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c
```

FILE: CustomerGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerGetByIdQuery {

    public static TypedQuery<Customer> CustomerGetById(EntityManager em, int id) {
        return em.createQuery("SELECT c FROM Customer c WHERE c.Id = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerGetBySupportRepIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerGetBySupportRepIdQuery {

    public static TypedQuery<Customer> CustomerGetBySupportRepId(EntityManager em, int id) {
        return em.createQuery("SELECT c FROM Customer c WHERE c.SupportRepId = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetAllQuery {

    public static TypedQuery<Employee> EmployeeGetAll(EntityManager em) {
        return em.createQuery("SELECT e FROM Employee e", Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e
```

FILE: EmployeeGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetByIdQuery {

    public static TypedQuery<Employee> EmployeeGetById(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.Id = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetReportsToQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetReportsToQuery {

    public static TypedQuery<Employee> EmployeeGetReportsTo(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeGetDirectReportsQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetDirectReportsQuery {

    public static TypedQuery<Employee> EmployeeGetDirectReports(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreGetAllQuery {

    public static TypedQuery<Genre> GenreGetAll(EntityManager em) {
        return em.createQuery("SELECT g FROM Genre g", Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g
```

FILE: GenreGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreGetByIdQuery {

    public static TypedQuery<Genre> GenreGetById(EntityManager em, int id) {
        return em.createQuery("SELECT g FROM Genre g WHERE g.Id = :id", Genre.class)
                .setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceLineGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetAllQuery {

    public static TypedQuery<InvoiceLine> InvoiceLineGetAll(EntityManager em) {
        return em.createQuery("SELECT il FROM InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetByIdQuery {

    public static TypedQuery<InvoiceLine> InvoiceLineGetById(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.Id = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineGetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetByInvoiceIdQuery {

    public static TypedQuery<InvoiceLine> InvoiceLineGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetByTrackIdQuery {

    public static TypedQuery<InvoiceLine> InvoiceLineGetByTrackId(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.TrackId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: InvoiceGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceGetAllQuery {

    public static TypedQuery<Invoice> InvoiceGetAll(EntityManager em) {
        return em.createQuery("SELECT i FROM Invoice i", Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i
```

FILE: InvoiceGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceGetByIdQuery {

    public static TypedQuery<Invoice> InvoiceGetById(EntityManager em, int id) {
        return em.createQuery("SELECT i FROM Invoice i WHERE i.Id = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceGetByCustomerIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceGetByCustomerIdQuery {

    public static TypedQuery<Invoice> InvoiceGetByCustomerId(EntityManager em, int id) {
        return em.createQuery("SELECT i FROM Invoice i WHERE i.CustomerId = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: MediaTypeGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeGetAllQuery {

    public static TypedQuery<MediaType> MediaTypeGetAll(EntityManager em) {
        return em.createQuery("SELECT mt FROM MediaType mt", MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```jpql
SELECT mt FROM MediaType mt
```

FILE: MediaTypeGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeGetByIdQuery {

    public static TypedQuery<MediaType> MediaTypeGetById(EntityManager em, int id) {
        return em.createQuery("SELECT mt FROM MediaType mt WHERE mt.Id = :id", MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```jpql
SELECT mt FROM MediaType mt WHERE mt.Id = :id
```

FILE: PlaylistGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetAllQuery {

    public static TypedQuery<Playlist> PlaylistGetAll(EntityManager em) {
        return em.createQuery("SELECT p FROM Playlist p", Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p
```

FILE: PlaylistGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetByIdQuery {

    public static TypedQuery<Playlist> PlaylistGetById(EntityManager em, int id) {
        return em.createQuery("SELECT p FROM Playlist p WHERE p.Id = :id", Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetTrackByPlaylistIdQuery {

    public static TypedQuery<Track> PlaylistGetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM Playlist p, PlaylistTrack plt, Track t WHERE p.Id = plt.PlaylistId AND plt.TrackId = t.Id AND p.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Playlist p, PlaylistTrack plt, Track t WHERE p.Id = plt.PlaylistId AND plt.TrackId = t.Id AND p.Id = :id
```

FILE: PlaylistGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetByTrackIdQuery {

    public static TypedQuery<Playlist> PlaylistGetByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT p FROM Playlist p, PlaylistTrack plt WHERE p.Id = plt.PlaylistId AND plt.TrackId = :id",
                Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p, PlaylistTrack plt WHERE p.Id = plt.PlaylistId AND plt.TrackId = :id
```

FILE: PlaylistTrackGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackGetAllQuery {

    public static TypedQuery<PlaylistTrack> PlaylistTrackGetAll(EntityManager em) {
        return em.createQuery("SELECT plt FROM PlaylistTrack plt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt
```

FILE: PlaylistTrackGetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackGetByPlaylistIdQuery {

    public static TypedQuery<PlaylistTrack> PlaylistTrackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery("SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackGetByTrackIdQuery {

    public static TypedQuery<PlaylistTrack> PlaylistTrackGetByTrackId(EntityManager em, int id) {
        return em.createQuery("SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id
```

FILE: TrackGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetAllQuery {

    public static TypedQuery<Track> TrackGetAll(EntityManager em) {
        return em.createQuery("SELECT t FROM Track t", Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```jpql
SELECT t FROM Track t
```

FILE: TrackGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByIdQuery {

    public static TypedQuery<Track> TrackGetById(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.Id = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackGetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByInvoiceIdQuery {

    public static TypedQuery<Track> TrackGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id
```

FILE: TrackGetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByPlaylistIdQuery {

    public static TypedQuery<Track> TrackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM Track t, PlaylistTrack plt WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, PlaylistTrack plt WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id
```

FILE: TrackGetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByArtistIdQuery {

    public static TypedQuery<Track> TrackGetByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM Track t, Album al WHERE t.AlbumId = al.Id AND al.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, Album al WHERE t.AlbumId = al.Id AND al.Id = :id
```

FILE: TrackGetByAlbumIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByAlbumIdQuery {

    public static TypedQuery<Track> TrackGetByAlbumId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.AlbumId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackGetByGenreIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByGenreIdQuery {

    public static TypedQuery<Track> TrackGetByGenreId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.GenreId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackGetByMediaTypeIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByMediaTypeIdQuery {

    public static TypedQuery<Track> TrackGetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.MediaTypeId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in the package Chinook.Domain.Entities, the namespace of the entity input, because the rules require one package for all classes.",
    "Only the scalar columns of each table are mapped. Navigation properties (Album.Artist, Artist.Albums, Customer.SupportRep, Track.Album and the other virtual properties) are not mapped, because the queries return the same rows without them; the joins are written explicitly in JPQL.",
    "The Convert and ConvertAsync methods, the ApiModel and Converter types, the repository interfaces, DbInfo, and the Dispose and connection handling are not translated: they are not data access, and the caller supplies the EntityManager.",
    "No table has an IDENTITY column, so no key has @GeneratedValue. PlaylistTrack has the composite key (PlaylistId, TrackId) mapped with @IdClass; the other entities have a single @Id.",
    "Query methods are named by the entity and the input method (AlbumGetAll, TrackGetById, ...), so that the file names of the query methods are unique; each query class is named after its method with the suffix Query, and each JPQL file after its method. The method names keep the PascalCase of the input.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and has no SQL, so it has no query file.",
    "TrackRepository.GetByArtistId filters on A.Id = @Id, that is on the album id, not on an artist id. The translation keeps this filter as the source has it, so the rows are the same; the name does not match the filter.",
    "Dapper's QueryFirstOrDefault returns one row or null. The translated queries return a TypedQuery without setMaxResults and without ORDER BY; the caller takes the first row of getResultList, because EmployeeGetReportsTo can return several rows and the input has no order.",
    "The join queries keep their duplicate rows, as the SQL does: no DISTINCT is added.",
    "The nullable parameter of AlbumGetById (int? id) is an Integer; the other parameters are int, as in the input.",
    "Mapping of types: NVARCHAR to String, INT NOT NULL to int, nullable INT to Integer, NUMERIC(10,2) to BigDecimal with precision 10 and scale 2, DATETIME to LocalDateTime. The nullable and precision attributes are not checked, because the caller creates no schema.",
    "The InvoiceRepository.GetAll method in the input opens a second connection; that has no effect on the rows, so the translation does not repeat it.",
    "The query for PlaylistGetByTrackId selects the Playlist entity, which has only the columns Id and Name, so it returns the same columns as the input SELECT PL.Id, PL.Name.",
    "Native SQL is not needed, so there are no SqlQuery files.",
    "The {{schema}} placeholder is written as the schema of every table in the annotations and no SQL text contains a table name outside JPQL."
  ]
}
```