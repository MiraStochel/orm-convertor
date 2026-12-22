FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "Title")
    public String Title;

    @Column(name = "ArtistId")
    public int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id")
    public Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    public Set<Track> Tracks = new HashSet<>();

    // Default constructor required by JPA
    public Album() {
        this.Tracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getTitle() { return Title; }
    public void setTitle(String title) { this.Title = title; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int artistId) { this.ArtistId = artistId; }

    public Artist getArtist() { return Artist; }
    public void setArtist(Artist artist) { this.Artist = artist; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> tracks) { this.Tracks = tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "Name")
    public String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    public Set<Album> Albums = new HashSet<>();

    // Default constructor required by JPA
    public Artist() {
        this.Albums = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public Set<Album> getAlbums() { return Albums; }
    public void setAlbums(Set<Album> albums) { this.Albums = albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "FirstName")
    public String FirstName;

    @Column(name = "LastName")
    public String LastName;

    @Column(name = "Company")
    public String Company;

    @Column(name = "Address")
    public String Address;

    @Column(name = "City")
    public String City;

    @Column(name = "State")
    public String State;

    @Column(name = "Country")
    public String Country;

    @Column(name = "PostalCode")
    public String PostalCode;

    @Column(name = "Phone")
    public String Phone;

    @Column(name = "Fax")
    public String Fax;

    @Column(name = "Email")
    public String Email;

    @Column(name = "SupportRepId")
    public Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id")
    public Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    public Set<Invoice> Invoices = new HashSet<>();

    // Default constructor required by JPA
    public Customer() {
        this.Invoices = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { this.FirstName = firstName; }

    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { this.LastName = lastName; }

    public String getCompany() { return Company; }
    public void setCompany(String company) { this.Company = company; }

    public String getAddress() { return Address; }
    public void setAddress(String address) { this.Address = address; }

    public String getCity() { return City; }
    public void setCity(String city) { this.City = city; }

    public String getState() { return State; }
    public void setState(String state) { this.State = state; }

    public String getCountry() { return Country; }
    public void setCountry(String country) { this.Country = country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String postalCode) { this.PostalCode = postalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String phone) { this.Phone = phone; }

    public String getFax() { return Fax; }
    public void setFax(String fax) { this.Fax = fax; }

    public String getEmail() { return Email; }
    public void setEmail(String email) { this.Email = email; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer supportRepId) { this.SupportRepId = supportRepId; }

    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee supportRep) { this.SupportRep = supportRep; }

    public Set<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Set<Invoice> invoices) { this.Invoices = invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "LastName")
    public String LastName;

    @Column(name = "FirstName")
    public String FirstName;

    @Column(name = "Title")
    public String Title;

    @Column(name = "ReportsTo")
    public Integer ReportsTo;

    @Column(name = "BirthDate")
    public java.time.LocalDateTime BirthDate;

    @Column(name = "HireDate")
    public java.time.LocalDateTime HireDate;

    @Column(name = "Address")
    public String Address;

    @Column(name = "City")
    public String City;

    @Column(name = "State")
    public String State;

    @Column(name = "Country")
    public String Country;

    @Column(name = "PostalCode")
    public String PostalCode;

    @Column(name = "Phone")
    public String Phone;

    @Column(name = "Fax")
    public String Fax;

    @Column(name = "Email")
    public String Email;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id")
    public Employee ReportsToNavigation;

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    public Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    public Set<Employee> InverseReportsToNavigation = new HashSet<>();

    // Default constructor required by JPA
    public Employee() {
        this.Customers = new HashSet<>();
        this.InverseReportsToNavigation = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { this.LastName = lastName; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { this.FirstName = firstName; }

    public String getTitle() { return Title; }
    public void setTitle(String title) { this.Title = title; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer reportsTo) { this.ReportsTo = reportsTo; }

    public java.time.LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(java.time.LocalDateTime birthDate) { this.BirthDate = birthDate; }

    public java.time.LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(java.time.LocalDateTime hireDate) { this.HireDate = hireDate; }

    public String getAddress() { return Address; }
    public void setAddress(String address) { this.Address = address; }

    public String getCity() { return City; }
    public void setCity(String city) { this.City = city; }

    public String getState() { return State; }
    public void setState(String state) { this.State = state; }

    public String getCountry() { return Country; }
    public void setCountry(String country) { this.Country = country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String postalCode) { this.PostalCode = postalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String phone) { this.Phone = phone; }

    public String getFax() { return Fax; }
    public void setFax(String fax) { this.Fax = fax; }

    public String getEmail() { return Email; }
    public void setEmail(String email) { this.Email = email; }

    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee reportsToNavigation) { this.ReportsToNavigation = reportsToNavigation; }

    public Set<Customer> getCustomers() { return Customers; }
    public void setCustomers(Set<Customer> customers) { this.Customers = customers; }

    public Set<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) { this.InverseReportsToNavigation = inverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "Name")
    public String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    public Set<Track> Tracks = new HashSet<>();

    // Default constructor required by JPA
    public Genre() {
        this.Tracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> tracks) { this.Tracks = tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "CustomerId")
    public int CustomerId;

    @Column(name = "InvoiceDate")
    public java.time.LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress")
    public String BillingAddress;

    @Column(name = "BillingCity")
    public String BillingCity;

    @Column(name = "BillingState")
    public String BillingState;

    @Column(name = "BillingCountry")
    public String BillingCountry;

    @Column(name = "BillingPostalCode")
    public String BillingPostalCode;

    @Column(name = "Total")
    public java.math.BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id")
    public Customer Customer;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    public Set<InvoiceLine> InvoiceLines = new HashSet<>();

    // Default constructor required by JPA
    public Invoice() {
        this.InvoiceLines = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public java.time.LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(java.time.LocalDateTime invoiceDate) { this.InvoiceDate = invoiceDate; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String billingAddress) { this.BillingAddress = billingAddress; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String billingCity) { this.BillingCity = billingCity; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String billingState) { this.BillingState = billingState; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String billingCountry) { this.BillingCountry = billingCountry; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String billingPostalCode) { this.BillingPostalCode = billingPostalCode; }

    public java.math.BigDecimal getTotal() { return Total; }
    public void setTotal(java.math.BigDecimal total) { this.Total = total; }

    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer customer) { this.Customer = customer; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.InvoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "InvoiceId")
    public int InvoiceId;

    @Column(name = "TrackId")
    public int TrackId;

    @Column(name = "UnitPrice")
    public java.math.BigDecimal UnitPrice;

    @Column(name = "Quantity")
    public int Quantity;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id")
    public Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id")
    public Track Track;

    // Default constructor required by JPA
    public InvoiceLine() {}

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int invoiceId) { this.InvoiceId = invoiceId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }

    public java.math.BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(java.math.BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int quantity) { this.Quantity = quantity; }

    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice invoice) { this.Invoice = invoice; }

    public Track getTrack() { return Track; }
    public void setTrack(Track track) { this.Track = track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "Name")
    public String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    public Set<Track> Tracks = new HashSet<>();

    // Default constructor required by JPA
    public MediaType() {
        this.Tracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> tracks) { this.Tracks = tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "Name")
    public String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    public Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    // Default constructor required by JPA
    public Playlist() {
        this.PlaylistTracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.PlaylistTracks = playlistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id")
    public int PlaylistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id")
    public int TrackId;

    // Default constructor required by JPA
    public PlaylistTrack() {}

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int playlistId) { this.PlaylistId = playlistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    public int Id;

    @Column(name = "Name")
    public String Name;

    @Column(name = "AlbumId")
    public Integer AlbumId;

    @Column(name = "MediaTypeId")
    public int MediaTypeId;

    @Column(name = "GenreId")
    public Integer GenreId;

    @Column(name = "Composer")
    public String Composer;

    @Column(name = "Milliseconds")
    public int Milliseconds;

    @Column(name = "Bytes")
    public Integer Bytes;

    @Column(name = "UnitPrice")
    public java.math.BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id")
    public Album? Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id")
    public Genre? Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id")
    public MediaType? MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    public Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @ManyToMany(fetch = FetchType.LAZY)
    @JoinTable(
        name = "PlaylistTrack",
        schema = "{{schema}}",
        joinColumns = @JoinColumn(name = "TrackId"),
        inverseJoinColumns = @JoinColumn(name = "PlaylistId")
    )
    public Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    // Default constructor required by JPA
    public Track() {
        this.InvoiceLines = new HashSet<>();
        this.PlaylistTracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer albumId) { this.AlbumId = albumId; }

    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int mediaTypeId) { this.MediaTypeId = mediaTypeId; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer genreId) { this.GenreId = genreId; }

    public String getComposer() { return Composer; }
    public void setComposer(String composer) { this.Composer = composer; }

    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int milliseconds) { this.Milliseconds = milliseconds; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer bytes) { this.Bytes = bytes; }

    public java.math.BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(java.math.BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

    public Album? getAlbum() { return Album; }
    public void setAlbum(Album? album) { this.Album = album; }

    public Genre? getGenre() { return Genre; }
    public void setGenre(Genre? genre) { this.Genre = genre; }

    public MediaType? getMediaType() { return MediaType; }
    public void setMediaType(MediaType? mediaType) { this.MediaType = mediaType; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.InvoiceLines = invoiceLines; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.PlaylistTracks = playlistTracks; }
}
```

FILE: AlbumQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class AlbumQuery {

    public static TypedQuery<Album> getAll(EntityManager em) {
        return em.createQuery("SELECT a FROM {{schema}}.Album a", Album.class);
    }

    public static TypedQuery<Album> getById(Integer id) {
        return em.createQuery("SELECT a FROM {{schema}}.Album a WHERE a.Id = :id", Album.class).setParameter("id", id);
    }

    public static TypedQuery<Album> getByArtistId(Integer artistId) {
        return em.createQuery("SELECT a FROM {{schema}}.Album a WHERE a.ArtistId = :artistId", Album.class).setParameter("artistId", artistId);
    }
}
```

FILE: ArtistQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class ArtistQuery {

    public static TypedQuery<Artist> getAll(EntityManager em) {
        return em.createQuery("SELECT a FROM {{schema}}.Artist a", Artist.class);
    }

    public static TypedQuery<Artist> getById(Integer id) {
        return em.createQuery("SELECT a FROM {{schema}}.Artist a WHERE a.Id = :id", Artist.class).setParameter("id", id);
    }
}
```

FILE: CustomerQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class CustomerQuery {

    public static TypedQuery<Customer> getAll(EntityManager em) {
        return em.createQuery("SELECT c FROM {{schema}}.Customer c", Customer.class);
    }

    public static TypedQuery<Customer> getById(Integer id) {
        return em.createQuery("SELECT c FROM {{schema}}.Customer c WHERE c.Id = :id", Customer.class).setParameter("id", id);
    }

    public static TypedQuery<Customer> getBySupportRepId(Integer supportRepId) {
        return em.createQuery("SELECT c FROM {{schema}}.Customer c WHERE c.SupportRepId = :supportRepId", Customer.class).setParameter("supportRepId", supportRepId);
    }
}
```

FILE: EmployeeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class EmployeeQuery {

    public static TypedQuery<Employee> getAll(EntityManager em) {
        return em.createQuery("SELECT e FROM {{schema}}.Employee e", Employee.class);
    }

    public static TypedQuery<Employee> getById(Integer id) {
        return em.createQuery("SELECT e FROM {{schema}}.Employee e WHERE e.Id = :id", Employee.class).setParameter("id", id);
    }

    public static TypedQuery<Employee> getReportsTo(Integer id) {
        return em.createQuery("SELECT e FROM {{schema}}.Employee e WHERE e.ReportsTo = :id", Employee.class).setParameter("id", id);
    }

    public static TypedQuery<Employee> getDirectReports(Integer id) {
        return em.createQuery("SELECT e FROM {{schema}}.Employee e WHERE e.Id = :id", Employee.class).setParameter("id", id);
    }
}
```

FILE: GenreQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GenreQuery {

    public static TypedQuery<Genre> getAll(EntityManager em) {
        return em.createQuery("SELECT g FROM {{schema}}.Genre g", Genre.class);
    }

    public static TypedQuery<Genre> getById(Integer id) {
        return em.createQuery("SELECT g FROM {{schema}}.Genre g WHERE g.Id = :id", Genre.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class InvoiceLineQuery {

    public static TypedQuery<InvoiceLine> getAll(EntityManager em) {
        return em.createQuery("SELECT i FROM {{schema}}.InvoiceLine i", InvoiceLine.class);
    }

    public static TypedQuery<InvoiceLine> getById(Integer id) {
        return em.createQuery("SELECT i FROM {{schema}}.InvoiceLine i WHERE i.Id = :id", InvoiceLine.class).setParameter("id", id);
    }

    public static TypedQuery<InvoiceLine> getByInvoiceId(Integer invoiceId) {
        return em.createQuery("SELECT i FROM {{schema}}.InvoiceLine i WHERE i.InvoiceId = :invoiceId", InvoiceLine.class).setParameter("invoiceId", invoiceId);
    }

    public static TypedQuery<InvoiceLine> getByTrackId(Integer trackId) {
        return em.createQuery("SELECT i FROM {{schema}}.InvoiceLine i WHERE i.TrackId = :trackId", InvoiceLine.class).setParameter("trackId", trackId);
    }
}
```

FILE: InvoiceQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class InvoiceQuery {

    public static TypedQuery<Invoice> getAll(EntityManager em) {
        return em.createQuery("SELECT i FROM {{schema}}.Invoice i", Invoice.class);
    }

    public static TypedQuery<Invoice> getById(Integer id) {
        return em.createQuery("SELECT i FROM {{schema}}.Invoice i WHERE i.Id = :id", Invoice.class).setParameter("id", id);
    }

    public static TypedQuery<Invoice> getByCustomerId(Integer customerId) {
        return em.createQuery("SELECT i FROM {{schema}}.Invoice i WHERE i.CustomerId = :customerId", Invoice.class).setParameter("customerId", customerId);
    }
}
```

FILE: MediaTypeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class MediaTypeQuery {

    public static TypedQuery<MediaType> getAll(EntityManager em) {
        return em.createQuery("SELECT m FROM {{schema}}.MediaType m", MediaType.class);
    }

    public static TypedQuery<MediaType> getById(Integer id) {
        return em.createQuery("SELECT m FROM {{schema}}.MediaType m WHERE m.Id = :id", MediaType.class).setParameter("id", id);
    }
}
```

FILE: PlaylistQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class PlaylistQuery {

    public static TypedQuery<Playlist> getAll(EntityManager em) {
        return em.createQuery("SELECT p FROM {{schema}}.Playlist p", Playlist.class);
    }

    public static TypedQuery<Playlist> getById(Integer id) {
        return em.createQuery("SELECT p FROM {{schema}}.Playlist p WHERE p.Id = :id", Playlist.class).setParameter("id", id);
    }

    public static TypedQuery<Track> getTrackByPlaylistId(Integer playlistId) {
        return em.createQuery(
            "SELECT t FROM {{schema}}.Track t " +
            "INNER JOIN {{schema}}.PlaylistTrack pt ON t.Id = pt.TrackId " +
            "WHERE pt.PlaylistId = :playlistId", Track.class)
            .setParameter("playlistId", playlistId);
    }

    public static TypedQuery<Playlist> getByTrackId(Integer trackId) {
        return em.createQuery(
            "SELECT p FROM {{schema}}.Playlist p " +
            "INNER JOIN {{schema}}.PlaylistTrack pt ON p.Id = pt.PlaylistId " +
            "WHERE pt.TrackId = :trackId", Playlist.class)
            .setParameter("trackId", trackId);
    }
}
```

FILE: PlaylistTrackQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class PlaylistTrackQuery {

    public static TypedQuery<PlaylistTrack> getAll(EntityManager em) {
        return em.createQuery("SELECT pt FROM {{schema}}.PlaylistTrack pt", PlaylistTrack.class);
    }

    public static TypedQuery<PlaylistTrack> getByPlaylistId(Integer playlistId) {
        return em.createQuery("SELECT pt FROM {{schema}}.PlaylistTrack pt WHERE pt.PlaylistId = :playlistId", PlaylistTrack.class).setParameter("playlistId", playlistId);
    }

    public static TypedQuery<PlaylistTrack> getByTrackId(Integer trackId) {
        return em.createQuery("SELECT pt FROM {{schema}}.PlaylistTrack pt WHERE pt.TrackId = :trackId", PlaylistTrack.class).setParameter("trackId", trackId);
    }
}
```

FILE: TrackQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class TrackQuery {

    public static TypedQuery<Track> getAll(EntityManager em) {
        return em.createQuery("SELECT t FROM {{schema}}.Track t", Track.class);
    }

    public static TypedQuery<Track> getById(Integer id) {
        return em.createQuery("SELECT t FROM {{schema}}.Track t WHERE t.Id = :id", Track.class).setParameter("id", id);
    }

    public static TypedQuery<Track> getByInvoiceId(Integer invoiceId) {
        return em.createQuery(
            "SELECT t FROM {{schema}}.Track t " +
            "INNER JOIN {{schema}}.InvoiceLine il ON t.Id = il.TrackId " +
            "WHERE il.InvoiceId = :invoiceId", Track.class)
            .setParameter("invoiceId", invoiceId);
    }

    public static TypedQuery<Track> getByPlaylistId(Integer playlistId) {
        return em.createQuery(
            "SELECT t FROM {{schema}}.Track t " +
            "INNER JOIN {{schema}}.PlaylistTrack pt ON t.Id = pt.TrackId " +
            "WHERE pt.PlaylistId = :playlistId", Track.class)
            .setParameter("playlistId", playlistId);
    }

    public static TypedQuery<Track> getByArtistId(Integer artistId) {
        return em.createQuery(
            "SELECT t FROM {{schema}}.Track t " +
            "INNER JOIN {{schema}}.Album a ON t.AlbumId = a.Id " +
            "WHERE a.ArtistId = :artistId", Track.class)
            .setParameter("artistId", artistId);
    }

    public static TypedQuery<Track> getByAlbumId(Integer albumId) {
        return em.createQuery("SELECT t FROM {{schema}}.Track t WHERE t.AlbumId = :albumId", Track.class).setParameter("albumId", albumId);
    }

    public static TypedQuery<Track> getByGenreId(Integer genreId) {
        return em.createQuery("SELECT t FROM {{schema}}.Track t WHERE t.GenreId = :genreId", Track.class).setParameter("genreId", genreId);
    }

    public static TypedQuery<Track> getByMediaTypeId(Integer mediaTypeId) {
        return em.createQuery("SELECT t FROM {{schema}}.Track t WHERE t.MediaTypeId = :mediaTypeId", Track.class).setParameter("mediaTypeId", mediaTypeId);
    }
}
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input C# nullable reference types (e.g., string?, int?) are mapped to Java as primitive wrappers (Integer, String) where nullability is implicit in the absence of a wrapper or via Optional in newer contexts, but here standard primitives/wrappers are used for direct mapping compatibility with SQL NULLs.",
    "The C# DateTime type maps to java.time.LocalDateTime for modern Java 25 compatibility and T-SQL DATETIME handling.",
    "The C# decimal type maps to java.math.BigDecimal for high precision financial data.",
    "The C# nullable int (int?) maps to Integer in Java.",
    "The C# nullable reference types are treated as standard objects, with nullability managed by the database schema constraints and JPA fetch strategies.",
    "The foreign key relationships defined in Dapper via JOINs in repository methods are converted to JPQL inner joins in queries.",
    "The schema placeholder {{schema}} is preserved exactly as requested for all table references.",
    "The 'Tracks' collection in Album is initialized as a HashSet in the default constructor, matching the C# implementation style.",
    "The 'PlaylistTracks' relationship in Track is mapped as a ManyToMany with an explicit join table 'PlaylistTrack' to match the Dapper logic of joining PlaylistTrack on both sides.",
    "The 'ReportsToNavigation' field in Employee is treated as the inverse side for the relationship,