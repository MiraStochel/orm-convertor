FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Title", nullable = false)
    private String title;

    @Column(name = "ArtistId", nullable = false)
    private int artistId;

    public Album() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public Artist() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "FirstName", nullable = false)
    private String firstName;

    @Column(name = "LastName", nullable = false)
    private String lastName;

    @Column(name = "Company")
    private String company;

    @Column(name = "Address")
    private String address;

    @Column(name = "City")
    private String city;

    @Column(name = "State")
    private String state;

    @Column(name = "Country")
    private String country;

    @Column(name = "PostalCode")
    private String postalCode;

    @Column(name = "Phone")
    private String phone;

    @Column(name = "Fax")
    private String fax;

    @Column(name = "Email", nullable = false)
    private String email;

    @Column(name = "SupportRepId")
    private Integer supportRepId;

    public Customer() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    public String getCompany() { return company; }
    public void setCompany(String company) { this.company = company; }

    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }

    public String getState() { return state; }
    public void setState(String state) { this.state = state; }

    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }

    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }

    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    public Integer getSupportRepId() { return supportRepId; }
    public void setSupportRepId(Integer supportRepId) { this.supportRepId = supportRepId; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "LastName", nullable = false)
    private String lastName;

    @Column(name = "FirstName", nullable = false)
    private String firstName;

    @Column(name = "Title")
    private String title;

    @Column(name = "ReportsTo")
    private Integer reportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime birthDate;

    @Column(name = "HireDate")
    private LocalDateTime hireDate;

    @Column(name = "Address")
    private String address;

    @Column(name = "City")
    private String city;

    @Column(name = "State")
    private String state;

    @Column(name = "Country")
    private String country;

    @Column(name = "PostalCode")
    private String postalCode;

    @Column(name = "Phone")
    private String phone;

    @Column(name = "Fax")
    private String fax;

    @Column(name = "Email")
    private String email;

    public Employee() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public Integer getReportsTo() { return reportsTo; }
    public void setReportsTo(Integer reportsTo) { this.reportsTo = reportsTo; }

    public LocalDateTime getBirthDate() { return birthDate; }
    public void setBirthDate(LocalDateTime birthDate) { this.birthDate = birthDate; }

    public LocalDateTime getHireDate() { return hireDate; }
    public void setHireDate(LocalDateTime hireDate) { this.hireDate = hireDate; }

    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }

    public String getState() { return state; }
    public void setState(String state) { this.state = state; }

    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }

    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }

    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public Genre() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime invoiceDate;

    @Column(name = "BillingAddress")
    private String billingAddress;

    @Column(name = "BillingCity")
    private String billingCity;

    @Column(name = "BillingState")
    private String billingState;

    @Column(name = "BillingCountry")
    private String billingCountry;

    @Column(name = "BillingPostalCode")
    private String billingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal total;

    public Invoice() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public LocalDateTime getInvoiceDate() { return invoiceDate; }
    public void setInvoiceDate(LocalDateTime invoiceDate) { this.invoiceDate = invoiceDate; }

    public String getBillingAddress() { return billingAddress; }
    public void setBillingAddress(String billingAddress) { this.billingAddress = billingAddress; }

    public String getBillingCity() { return billingCity; }
    public void setBillingCity(String billingCity) { this.billingCity = billingCity; }

    public String getBillingState() { return billingState; }
    public void setBillingState(String billingState) { this.billingState = billingState; }

    public String getBillingCountry() { return billingCountry; }
    public void setBillingCountry(String billingCountry) { this.billingCountry = billingCountry; }

    public String getBillingPostalCode() { return billingPostalCode; }
    public void setBillingPostalCode(String billingPostalCode) { this.billingPostalCode = billingPostalCode; }

    public BigDecimal getTotal() { return total; }
    public void setTotal(BigDecimal total) { this.total = total; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "InvoiceId", nullable = false)
    private int invoiceId;

    @Column(name = "TrackId", nullable = false)
    private int trackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal unitPrice;

    @Column(name = "Quantity", nullable = false)
    private int quantity;

    public InvoiceLine() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public int getInvoiceId() { return invoiceId; }
    public void setInvoiceId(int invoiceId) { this.invoiceId = invoiceId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public MediaType() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public Playlist() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private int playlistId;
    private int trackId;

    public PlaylistTrackId() {
    }

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PlaylistTrackId that)) {
            return false;
        }
        return playlistId == that.playlistId && trackId == that.trackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(playlistId, trackId);
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(PlaylistTrackId.class)
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int playlistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int trackId;

    public PlaylistTrack() {
    }

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "AlbumId")
    private Integer albumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int mediaTypeId;

    @Column(name = "GenreId")
    private Integer genreId;

    @Column(name = "Composer")
    private String composer;

    @Column(name = "Milliseconds", nullable = false)
    private int milliseconds;

    @Column(name = "Bytes")
    private Integer bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal unitPrice;

    public Track() {
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Integer getAlbumId() { return albumId; }
    public void setAlbumId(Integer albumId) { this.albumId = albumId; }

    public int getMediaTypeId() { return mediaTypeId; }
    public void setMediaTypeId(int mediaTypeId) { this.mediaTypeId = mediaTypeId; }

    public Integer getGenreId() { return genreId; }
    public void setGenreId(Integer genreId) { this.genreId = genreId; }

    public String getComposer() { return composer; }
    public void setComposer(String composer) { this.composer = composer; }

    public int getMilliseconds() { return milliseconds; }
    public void setMilliseconds(int milliseconds) { this.milliseconds = milliseconds; }

    public Integer getBytes() { return bytes; }
    public void setBytes(Integer bytes) { this.bytes = bytes; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {

    public static TypedQuery<Album> albumGetAll(EntityManager em) {
        return em.createQuery("select a from Album a", Album.class);
    }
}
```

FILE: albumGetAll.jpql | JpqlQuery
```text
select a from Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {

    public static TypedQuery<Album> albumGetById(EntityManager em, Integer id) {
        return em.createQuery("select a from Album a where a.id = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: albumGetById.jpql | JpqlQuery
```text
select a from Album a where a.id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    public static TypedQuery<Album> albumGetByArtistId(EntityManager em, int id) {
        return em.createQuery("select a from Album a where a.artistId = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: albumGetByArtistId.jpql | JpqlQuery
```text
select a from Album a where a.artistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {

    public static TypedQuery<Artist> artistGetAll(EntityManager em) {
        return em.createQuery("select a from Artist a", Artist.class);
    }
}
```

FILE: artistGetAll.jpql | JpqlQuery
```text
select a from Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {

    public static TypedQuery<Artist> artistGetById(EntityManager em, int id) {
        return em.createQuery("select a from Artist a where a.id = :id", Artist.class)
                .setParameter("id", id);
    }
}
```

FILE: artistGetById.jpql | JpqlQuery
```text
select a from Artist a where a.id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {

    public static TypedQuery<Customer> customerGetAll(EntityManager em) {
        return em.createQuery("select c from Customer c", Customer.class);
    }
}
```

FILE: customerGetAll.jpql | JpqlQuery
```text
select c from Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {

    public static TypedQuery<Customer> customerGetById(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.id = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: customerGetById.jpql | JpqlQuery
```text
select c from Customer c where c.id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    public static TypedQuery<Customer> customerGetBySupportRepId(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.supportRepId = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: customerGetBySupportRepId.jpql | JpqlQuery
```text
select c from Customer c where c.supportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {

    public static TypedQuery<Employee> employeeGetAll(EntityManager em) {
        return em.createQuery("select e from Employee e", Employee.class);
    }
}
```

FILE: employeeGetAll.jpql | JpqlQuery
```text
select e from Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {

    public static TypedQuery<Employee> employeeGetById(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.id = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: employeeGetById.jpql | JpqlQuery
```text
select e from Employee e where e.id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    public static TypedQuery<Employee> employeeGetReportsTo(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.reportsTo = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: employeeGetReportsTo.jpql | JpqlQuery
```text
select e from Employee e where e.reportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    public static TypedQuery<Employee> employeeGetDirectReports(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.reportsTo = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: employeeGetDirectReports.jpql | JpqlQuery
```text
select e from Employee e where e.reportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {

    public static TypedQuery<Genre> genreGetAll(EntityManager em) {
        return em.createQuery("select g from Genre g", Genre.class);
    }
}
```

FILE: genreGetAll.jpql | JpqlQuery
```text
select g from Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {

    public static TypedQuery<Genre> genreGetById(EntityManager em, int id) {
        return em.createQuery("select g from Genre g where g.id = :id", Genre.class)
                .setParameter("id", id);
    }
}
```

FILE: genreGetById.jpql | JpqlQuery
```text
select g from Genre g where g.id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {

    public static TypedQuery<Invoice> invoiceGetAll(EntityManager em) {
        return em.createQuery("select i from Invoice i", Invoice.class);
    }
}
```

FILE: invoiceGetAll.jpql | JpqlQuery
```text
select i from Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {

    public static TypedQuery<Invoice> invoiceGetById(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.id = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: invoiceGetById.jpql | JpqlQuery
```text
select i from Invoice i where i.id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    public static TypedQuery<Invoice> invoiceGetByCustomerId(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.customerId = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: invoiceGetByCustomerId.jpql | JpqlQuery
```text
select i from Invoice i where i.customerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {

    public static TypedQuery<InvoiceLine> invoiceLineGetAll(EntityManager em) {
        return em.createQuery("select il from InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: invoiceLineGetAll.jpql | JpqlQuery
```text
select il from InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {

    public static TypedQuery<InvoiceLine> invoiceLineGetById(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.id = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: invoiceLineGetById.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    public static TypedQuery<InvoiceLine> invoiceLineGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.invoiceId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: invoiceLineGetByInvoiceId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.invoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    public static TypedQuery<InvoiceLine> invoiceLineGetByTrackId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.trackId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: invoiceLineGetByTrackId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.trackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {

    public static TypedQuery<MediaType> mediaTypeGetAll(EntityManager em) {
        return em.createQuery("select m from MediaType m", MediaType.class);
    }
}
```

FILE: mediaTypeGetAll.jpql | JpqlQuery
```text
select m from MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {

    public static TypedQuery<MediaType> mediaTypeGetById(EntityManager em, int id) {
        return em.createQuery("select m from MediaType m where m.id = :id", MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: mediaTypeGetById.jpql | JpqlQuery
```text
select m from MediaType m where m.id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {

    public static TypedQuery<Playlist> playlistGetAll(EntityManager em) {
        return em.createQuery("select p from Playlist p", Playlist.class);
    }
}
```

FILE: playlistGetAll.jpql | JpqlQuery
```text
select p from Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {

    public static TypedQuery<Playlist> playlistGetById(EntityManager em, int id) {
        return em.createQuery("select p from Playlist p where p.id = :id", Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: playlistGetById.jpql | JpqlQuery
```text
select p from Playlist p where p.id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {

    public static TypedQuery<Track> playlistGetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Playlist p join PlaylistTrack pt on pt.playlistId = p.id join Track t on t.id = pt.trackId where p.id = :id",
                        Track.class)
                .setParameter("id", id);
    }
}
```

FILE: playlistGetTrackByPlaylistId.jpql | JpqlQuery
```text
select t from Playlist p join PlaylistTrack pt on pt.playlistId = p.id join Track t on t.id = pt.trackId where p.id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    public static TypedQuery<Playlist> playlistGetByTrackId(EntityManager em, int id) {
        return em.createQuery(
                        "select p from Playlist p join PlaylistTrack pt on pt.playlistId = p.id where pt.trackId = :id",
                        Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: playlistGetByTrackId.jpql | JpqlQuery
```text
select p from Playlist p join PlaylistTrack pt on pt.playlistId = p.id where pt.trackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {

    public static TypedQuery<PlaylistTrack> playlistTrackGetAll(EntityManager em) {
        return em.createQuery("select pt from PlaylistTrack pt", PlaylistTrack.class);
    }
}
```

FILE: playlistTrackGetAll.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {

    public static TypedQuery<PlaylistTrack> playlistTrackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery("select pt from PlaylistTrack pt where pt.playlistId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: playlistTrackGetByPlaylistId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.playlistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {

    public static TypedQuery<PlaylistTrack> playlistTrackGetByTrackId(EntityManager em, int id) {
        return em.createQuery("select pt from PlaylistTrack pt where pt.trackId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: playlistTrackGetByTrackId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.trackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {

    public static TypedQuery<Track> trackGetAll(EntityManager em) {
        return em.createQuery("select t from Track t", Track.class);
    }
}
```

FILE: trackGetAll.jpql | JpqlQuery
```text
select t from Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {

    public static TypedQuery<Track> trackGetById(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.id = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: trackGetById.jpql | JpqlQuery
```text
select t from Track t where t.id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    public static TypedQuery<Track> trackGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Track t join InvoiceLine il on il.trackId = t.id where il.invoiceId = :id",
                        Track.class)
                .setParameter("id", id);
    }
}
```

FILE: trackGetByInvoiceId.jpql | JpqlQuery
```text
select t from Track t join InvoiceLine il on il.trackId = t.id where il.invoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    public static TypedQuery<Track> trackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Track t join PlaylistTrack plt on plt.trackId = t.id where plt.playlistId = :id",
                        Track.class)
                .setParameter("id", id);
    }
}
```

FILE: trackGetByPlaylistId.jpql | JpqlQuery
```text
select t from Track t join PlaylistTrack plt on plt.trackId = t.id where plt.playlistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    public static TypedQuery<Track> trackGetByArtistId(EntityManager em, int id) {
        return em.createQuery(
                        "select t from Track t join Album a on t.albumId = a.id where a.id = :id",
                        Track.class)
                .setParameter("id", id);
    }
}
```

FILE: trackGetByArtistId.jpql | JpqlQuery
```text
select t from Track t join Album a on t.albumId = a.id where a.id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    public static TypedQuery<Track> trackGetByAlbumId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.albumId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: trackGetByAlbumId.jpql | JpqlQuery
```text
select t from Track t where t.albumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    public static TypedQuery<Track> trackGetByGenreId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.genreId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: trackGetByGenreId.jpql | JpqlQuery
```text
select t from Track t where t.genreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    public static TypedQuery<Track> trackGetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.mediaTypeId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: trackGetByMediaTypeId.jpql | JpqlQuery
```text
select t from Track t where t.mediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes map only the columns of their tables; the C# navigation properties and collections (Album.Artist, Album.Tracks, Customer.SupportRep, Track.Album, and so on) are not mapped, because Dapper never fills them and the queries return the same rows without them.",
    "Java field names are camelCase (id, artistId, ...) and the bean properties are getId/setId and so on, the Java form of the C# names; the JPQL attribute names are these fields.",
    "Each query class is named <Entity><Query> and holds one static method named by lower-casing the first letter of the class name (for example AlbumGetAll.albumGetAll); the JPQL file is named after that method, so every file name is unique.",
    "The JPQL text is written both inline in the Java method and as the .jpql file; the Java method does not read the file.",
    "Each query method returns a TypedQuery without running it and without setMaxResults. Dapper's QueryFirstOrDefault queries (GetById, GetReportsTo) are translated as plain TypedQuery; the caller takes the first row, and must not use getSingleResult when several rows could match (EmployeeGetReportsTo, which filters on ReportsTo, can match several rows).",
    "Dapper's SQL semantics are kept, including the odd ones: EmployeeGetReportsTo and EmployeeGetDirectReports both filter on ReportsTo = :id as the source does.",
    "TrackGetByArtistId keeps the source's filter: it joins Album and tests a.id = :id, so the parameter is an album id although the method name says artist. This was not corrected.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query; it is not translated.",
    "The Dapper 'Exists', 'Add', 'Update' and 'Delete' methods are left out by the input, so no queries exist for them.",
    "Invoice.GetAll's Dapper form opens a second connection; no behaviour of that is carried over, only the returned rows.",
    "Row order is not specified in either form; no ORDER BY was added.",
    "The corrections the input documents (Customer.SupportRepId in GetBySupportRepId, Playlist.Id in GetTrackByPlaylistId and GetByTrackId) are kept as in the corrected source.",
    "The composite primary key of PlaylistTrack is mapped with @IdClass(PlaylistTrackId.class); PlaylistTrackId is a separate public class in its own file, because @IdClass needs a class of its own.",
    "No @GeneratedValue is used: the ids are assigned by the caller, as in the Dapper repositories, which never insert.",
    "DATETIME columns map to java.time.LocalDateTime and NUMERIC(10,2) columns to java.math.BigDecimal with precision 10 and scale 2; nullable INT columns map to java.lang.Integer; nullable NVARCHAR columns map to String with Hibernate's default string type for SQL Server.",
    "The schema is written as {{schema}} in every @Table annotation, as the rules require.",
    "Each JPQL join is written as an entity join with an ON clause (Hibernate 6 and later), since PlaylistTrack has no association mapping to Playlist or Track.",
    "No native SQL is used, so there are no SqlQuery files.",
    "Nothing was compiled or run; the translation was written by hand from the input and the schema in this message."
  ]
}
```