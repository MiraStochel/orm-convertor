FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Title")
    private String Title;

    @Column(name = "ArtistId")
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks;

    public Album() {
        Tracks = new HashSet<>();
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums;

    public Artist() {
        Albums = new HashSet<>();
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "LastName")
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

    @Column(name = "Email")
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices;

    public Customer() {
        Invoices = new HashSet<>();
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "FirstName")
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers;

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation;

    public Employee() {
        Customers = new HashSet<>();
        InverseReportsToNavigation = new HashSet<>();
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

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime birthDate) { this.BirthDate = birthDate; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime hireDate) { this.HireDate = hireDate; }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks;

    public Genre() {
        Tracks = new HashSet<>();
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "InvoiceDate")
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

    @Column(name = "Total")
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines;

    public Invoice() {
        InvoiceLines = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime invoiceDate) { this.InvoiceDate = invoiceDate; }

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

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal total) { this.Total = total; }

    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer customer) { this.Customer = customer; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.InvoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "InvoiceId")
    private int InvoiceId;

    @Column(name = "TrackId")
    private int TrackId;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "Quantity")
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track Track;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int invoiceId) { this.InvoiceId = invoiceId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks;

    public MediaType() {
        Tracks = new HashSet<>();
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks;

    public Playlist() {
        PlaylistTracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.PlaylistTracks = playlistTracks; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private int PlaylistId;
    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int PlaylistId, int TrackId) {
        this.PlaylistId = PlaylistId;
        this.TrackId = TrackId;
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int playlistId) { this.PlaylistId = playlistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PlaylistTrackId)) return false;
        PlaylistTrackId that = (PlaylistTrackId) o;
        return PlaylistId == that.PlaylistId && TrackId == that.TrackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PlaylistId, TrackId);
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PlaylistTrackId.class)
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private int PlaylistId;

    @Id
    @Column(name = "TrackId")
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int playlistId) { this.PlaylistId = playlistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }

    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist playlist) { this.Playlist = playlist; }

    public Track getTrack() { return Track; }
    public void setTrack(Track track) { this.Track = track; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId")
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer")
    private String Composer;

    @Column(name = "Milliseconds")
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks;

    public Track() {
        InvoiceLines = new HashSet<>();
        PlaylistTracks = new HashSet<>();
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

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

    public Album getAlbum() { return Album; }
    public void setAlbum(Album album) { this.Album = album; }

    public Genre getGenre() { return Genre; }
    public void setGenre(Genre genre) { this.Genre = genre; }

    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType mediaType) { this.MediaType = mediaType; }

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.InvoiceLines = invoiceLines; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.PlaylistTracks = playlistTracks; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Album a", Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```text
SELECT a FROM Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        TypedQuery<Album> query = em.createQuery("SELECT a FROM Album a WHERE a.Id = :id", Album.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```text
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        TypedQuery<Album> query = em.createQuery("SELECT a FROM Album a WHERE a.ArtistId = :id", Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```text
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Artist a", Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```text
SELECT a FROM Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        TypedQuery<Artist> query = em.createQuery("SELECT a FROM Artist a WHERE a.Id = :id", Artist.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```text
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        return em.createQuery("SELECT c FROM Customer c", Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```text
SELECT c FROM Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        TypedQuery<Customer> query = em.createQuery("SELECT c FROM Customer c WHERE c.Id = :id", Customer.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```text
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        TypedQuery<Customer> query = em.createQuery("SELECT c FROM Customer c WHERE c.SupportRepId = :id", Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```text
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        return em.createQuery("SELECT e FROM Employee e", Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```text
SELECT e FROM Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        TypedQuery<Employee> query = em.createQuery("SELECT e FROM Employee e WHERE e.Id = :id", Employee.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```text
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        TypedQuery<Employee> query = em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```text
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        TypedQuery<Employee> query = em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```text
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        return em.createQuery("SELECT g FROM Genre g", Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```text
SELECT g FROM Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        TypedQuery<Genre> query = em.createQuery("SELECT g FROM Genre g WHERE g.Id = :id", Genre.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```text
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        return em.createQuery("SELECT i FROM Invoice i", Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```text
SELECT i FROM Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        TypedQuery<Invoice> query = em.createQuery("SELECT i FROM Invoice i WHERE i.Id = :id", Invoice.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```text
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        TypedQuery<Invoice> query = em.createQuery("SELECT i FROM Invoice i WHERE i.CustomerId = :id", Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```text
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        return em.createQuery("SELECT il FROM InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.Id = :id", InvoiceLine.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.TrackId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        return em.createQuery("SELECT mt FROM MediaType mt", MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```text
SELECT mt FROM MediaType mt
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        TypedQuery<MediaType> query = em.createQuery("SELECT mt FROM MediaType mt WHERE mt.Id = :id", MediaType.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```text
SELECT mt FROM MediaType mt WHERE mt.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        return em.createQuery("SELECT p FROM Playlist p", Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```text
SELECT p FROM Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        TypedQuery<Playlist> query = em.createQuery("SELECT p FROM Playlist p WHERE p.Id = :id", Playlist.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```text
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "SELECT t FROM Playlist p JOIN PlaylistTrack pt ON p.Id = pt.PlaylistId JOIN Track t ON pt.TrackId = t.Id WHERE p.Id = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```text
SELECT t FROM Playlist p JOIN PlaylistTrack pt ON p.Id = pt.PlaylistId JOIN Track t ON pt.TrackId = t.Id WHERE p.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        TypedQuery<Playlist> query = em.createQuery(
                "SELECT p FROM Playlist p JOIN PlaylistTrack plt ON p.Id = plt.PlaylistId WHERE plt.TrackId = :id",
                Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```text
SELECT p FROM Playlist p JOIN PlaylistTrack plt ON p.Id = plt.PlaylistId WHERE plt.TrackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {

    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        return em.createQuery("SELECT pt FROM PlaylistTrack pt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```text
SELECT pt FROM PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {

    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        TypedQuery<PlaylistTrack> query = em.createQuery("SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id", PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```text
SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        TypedQuery<PlaylistTrack> query = em.createQuery("SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id", PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```text
SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        return em.createQuery("SELECT t FROM Track t", Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```text
SELECT t FROM Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.Id = :id", Track.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "SELECT t FROM Track t JOIN InvoiceLine il ON t.Id = il.TrackId WHERE il.InvoiceId = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```text
SELECT t FROM Track t JOIN InvoiceLine il ON t.Id = il.TrackId WHERE il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "SELECT t FROM Track t JOIN PlaylistTrack pt ON t.Id = pt.TrackId WHERE pt.PlaylistId = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```text
SELECT t FROM Track t JOIN PlaylistTrack pt ON t.Id = pt.TrackId WHERE pt.PlaylistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "SELECT t FROM Track t JOIN Album a ON t.AlbumId = a.Id WHERE a.Id = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```text
SELECT t FROM Track t JOIN Album a ON t.AlbumId = a.Id WHERE a.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.AlbumId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.GenreId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.MediaTypeId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the C# property names as Java field names (Id, Title, ArtistId, ...), with getX/setX accessors; field access is used because the annotations sit on the fields.",
    "Every table is mapped with @Table(name, schema = \"{{schema}}\"); every column is mapped with @Column using the exact column name of the input.",
    "Scalar foreign-key columns (ArtistId, CustomerId, SupportRepId, ReportsTo, InvoiceId, TrackId, AlbumId, GenreId, MediaTypeId, PlaylistId) are mapped read-write as basic attributes; the navigation properties are mapped as LAZY read-only associations (insertable = false, updatable = false) so no write path is created and the mapping never changes the FK values. The queries never populate navigation properties, as in Dapper, so the returned rows and their column values are the same.",
    "Collections (ICollection) are mapped as java.util.Set initialised to HashSet in the constructor, as the input does; the input's HashSet initialisation is kept.",
    "Type mapping: int -> int, int? -> Integer, string and string? -> String, DateTime and DateTime? -> java.time.LocalDateTime (the columns are assumed to be datetime or datetime2), decimal -> java.math.BigDecimal.",
    "No @GeneratedValue is used because the translation only reads; no insert or update is produced.",
    "PlaylistTrack has a composite key mapped with @IdClass(PlaylistTrackId.class); PlaylistTrackId is a separate public class in its own file, with fields named as the entity id attributes, equals and hashCode.",
    "The Convert and ConvertAsync methods and the IConvertModel interface are not translated: they build ApiModel types and use Converters types that are not part of the input; their usings are dropped with them.",
    "The Dapper repositories' Connection property, Dispose methods, DbInfo constructor parameter and the SqlConnection handling are not translated; the entity manager is supplied by the caller through the first parameter of each query method.",
    "Query files are named <Repository prefix><Method> (for example AlbumGetAll) because method names such as GetAll repeat across repositories and the class of each file must be unique in package Shop; the JPQL file carries the same base name (for example AlbumGetAll.jpql) instead of the bare method name, so that the file names do not collide.",
    "Each query method takes EntityManager em first and then the parameter of the source query under its source name (id); int id is used for int parameters and Integer id for the nullable parameter of AlbumRepository.GetById.",
    "Methods whose Dapper call is QueryFirstOrDefault (or QueryFirstOrDefaultAsync) call setMaxResults(1) so that the first row is returned, as in Dapper; the caller reads the result through getResultList(). Methods that return a list do not limit the result.",
    "The result of each query is a TypedQuery of the entity type; no projection query was needed, because every Dapper query selects the full column set of one entity (Track columns in the join queries, Playlist Id and Name in PlaylistGetByTrackId).",
    "Joins are written as JPQL entity joins with an ON condition, which keeps the duplicate rows that the Dapper join queries return, since no DISTINCT is used in either form.",
    "Neither the SQL nor the JPQL has an ORDER BY, as in the source; the row order is unspecified in both.",
    "TrackRepository.GetByArtistId filters on Album.Id (WHERE A.Id = @Id) as its SQL does, although its name suggests an artist filter; the translation keeps the SQL behaviour.",
    "TrackRepository.GetByPlaylistId uses the column PlayListId in the source; the translation uses the column PlaylistId of the table, which is the name the schema and PlaylistTrack class use.",
    "The corrections recorded in the input excerpt notes (CustomerRepository.GetBySupportRepId uses SupportRepId; PlaylistRepository.GetTrackByPlaylistId and GetByTrackId use Playlist.Id) are applied in the translation.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and contains no SQL; it is not translated into a query.",
    "The Dapper method InvoiceRepository.GetAll uses the Connection property rather than cn; the same query is translated.",
    "The source annotations [Key] and the Dapper.Contrib write methods are not translated; only the read-only methods of the repositories are translated, as the excerpt note says.",
    "No native SQL is used, so no SqlQuery file is written.",
    "The entity name of each class equals its Java class name, so the JPQL uses the class names directly (Album, Track, PlaylistTrack, ...).",
    "The table names and column names are the exact spellings of the input SQL; SQL Server compares identifiers case-insensitively, so the mapped spellings are used as written in the C# classes.",
    "Only the hibernate-core classpath is assumed; the query files use only jakarta.persistence.EntityManager and jakarta.persistence.TypedQuery, and the entity files use jakarta.persistence annotations and java.util and java.time, java.math types.",
    "The JPQL JOIN ... ON form for entity joins is assumed to be accepted by Hibernate ORM 7.4.5.Final."
  ]
}
```