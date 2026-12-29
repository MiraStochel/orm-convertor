FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Title")
    private String title;

    @Column(name = "ArtistId")
    private int artistId;

    @Transient
    private Artist artist;

    @Transient
    private Collection<Track> tracks = new HashSet<>();

    public Album() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public int getArtistId() {
        return artistId;
    }

    public void setArtistId(int artistId) {
        this.artistId = artistId;
    }

    public Artist getArtist() {
        return artist;
    }

    public void setArtist(Artist artist) {
        this.artist = artist;
    }

    public Collection<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @Transient
    private Collection<Album> albums = new HashSet<>();

    public Artist() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<Album> getAlbums() {
        return albums;
    }

    public void setAlbums(Collection<Album> albums) {
        this.albums = albums;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "FirstName")
    private String firstName;

    @Column(name = "LastName")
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

    @Column(name = "Email")
    private String email;

    @Column(name = "SupportRepId")
    private Integer supportRepId;

    @Transient
    private Employee supportRep;

    @Transient
    private Collection<Invoice> invoices = new HashSet<>();

    public Customer() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPostalCode() {
        return postalCode;
    }

    public void setPostalCode(String postalCode) {
        this.postalCode = postalCode;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Integer getSupportRepId() {
        return supportRepId;
    }

    public void setSupportRepId(Integer supportRepId) {
        this.supportRepId = supportRepId;
    }

    public Employee getSupportRep() {
        return supportRep;
    }

    public void setSupportRep(Employee supportRep) {
        this.supportRep = supportRep;
    }

    public Collection<Invoice> getInvoices() {
        return invoices;
    }

    public void setInvoices(Collection<Invoice> invoices) {
        this.invoices = invoices;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "LastName")
    private String lastName;

    @Column(name = "FirstName")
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

    @Transient
    private Employee reportsToNavigation;

    @Transient
    private Collection<Customer> customers = new HashSet<>();

    @Transient
    private Collection<Employee> inverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getReportsTo() {
        return reportsTo;
    }

    public void setReportsTo(Integer reportsTo) {
        this.reportsTo = reportsTo;
    }

    public LocalDateTime getBirthDate() {
        return birthDate;
    }

    public void setBirthDate(LocalDateTime birthDate) {
        this.birthDate = birthDate;
    }

    public LocalDateTime getHireDate() {
        return hireDate;
    }

    public void setHireDate(LocalDateTime hireDate) {
        this.hireDate = hireDate;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPostalCode() {
        return postalCode;
    }

    public void setPostalCode(String postalCode) {
        this.postalCode = postalCode;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Employee getReportsToNavigation() {
        return reportsToNavigation;
    }

    public void setReportsToNavigation(Employee reportsToNavigation) {
        this.reportsToNavigation = reportsToNavigation;
    }

    public Collection<Customer> getCustomers() {
        return customers;
    }

    public void setCustomers(Collection<Customer> customers) {
        this.customers = customers;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return inverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> inverseReportsToNavigation) {
        this.inverseReportsToNavigation = inverseReportsToNavigation;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @Transient
    private Collection<Track> tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "InvoiceDate")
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

    @Column(name = "Total")
    private BigDecimal total;

    @Transient
    private Customer customer;

    @Transient
    private Collection<InvoiceLine> invoiceLines = new HashSet<>();

    public Invoice() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getInvoiceDate() {
        return invoiceDate;
    }

    public void setInvoiceDate(LocalDateTime invoiceDate) {
        this.invoiceDate = invoiceDate;
    }

    public String getBillingAddress() {
        return billingAddress;
    }

    public void setBillingAddress(String billingAddress) {
        this.billingAddress = billingAddress;
    }

    public String getBillingCity() {
        return billingCity;
    }

    public void setBillingCity(String billingCity) {
        this.billingCity = billingCity;
    }

    public String getBillingState() {
        return billingState;
    }

    public void setBillingState(String billingState) {
        this.billingState = billingState;
    }

    public String getBillingCountry() {
        return billingCountry;
    }

    public void setBillingCountry(String billingCountry) {
        this.billingCountry = billingCountry;
    }

    public String getBillingPostalCode() {
        return billingPostalCode;
    }

    public void setBillingPostalCode(String billingPostalCode) {
        this.billingPostalCode = billingPostalCode;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }

    public Customer getCustomer() {
        return customer;
    }

    public void setCustomer(Customer customer) {
        this.customer = customer;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "InvoiceId")
    private int invoiceId;

    @Column(name = "TrackId")
    private int trackId;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    @Column(name = "Quantity")
    private int quantity;

    @Transient
    private Invoice invoice;

    @Transient
    private Track track;

    public InvoiceLine() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public int getTrackId() {
        return trackId;
    }

    public void setTrackId(int trackId) {
        this.trackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public Invoice getInvoice() {
        return invoice;
    }

    public void setInvoice(Invoice invoice) {
        this.invoice = invoice;
    }

    public Track getTrack() {
        return track;
    }

    public void setTrack(Track track) {
        this.track = track;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @Transient
    private Collection<Track> tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @Transient
    private Collection<PlaylistTrack> playlistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
    }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int playlistId;

    private int trackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        this.playlistId = playlistId;
        this.trackId = trackId;
    }

    public int getPlaylistId() {
        return playlistId;
    }

    public void setPlaylistId(int playlistId) {
        this.playlistId = playlistId;
    }

    public int getTrackId() {
        return trackId;
    }

    public void setTrackId(int trackId) {
        this.trackId = trackId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PlaylistTrackId)) {
            return false;
        }
        PlaylistTrackId other = (PlaylistTrackId) o;
        return playlistId == other.playlistId && trackId == other.trackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(playlistId, trackId);
    }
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
import jakarta.persistence.Transient;

@Entity
@IdClass(PlaylistTrackId.class)
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private int playlistId;

    @Id
    @Column(name = "TrackId")
    private int trackId;

    @Transient
    private Playlist playlist;

    @Transient
    private Track track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return playlistId;
    }

    public void setPlaylistId(int playlistId) {
        this.playlistId = playlistId;
    }

    public int getTrackId() {
        return trackId;
    }

    public void setTrackId(int trackId) {
        this.trackId = trackId;
    }

    public Playlist getPlaylist() {
        return playlist;
    }

    public void setPlaylist(Playlist playlist) {
        this.playlist = playlist;
    }

    public Track getTrack() {
        return track;
    }

    public void setTrack(Track track) {
        this.track = track;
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
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @Column(name = "AlbumId")
    private Integer albumId;

    @Column(name = "MediaTypeId")
    private int mediaTypeId;

    @Column(name = "GenreId")
    private Integer genreId;

    @Column(name = "Composer")
    private String composer;

    @Column(name = "Milliseconds")
    private int milliseconds;

    @Column(name = "Bytes")
    private Integer bytes;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    @Transient
    private Album album;

    @Transient
    private Genre genre;

    @Transient
    private MediaType mediaType;

    @Transient
    private Collection<InvoiceLine> invoiceLines = new HashSet<>();

    @Transient
    private Collection<PlaylistTrack> playlistTracks = new HashSet<>();

    public Track() {
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getAlbumId() {
        return albumId;
    }

    public void setAlbumId(Integer albumId) {
        this.albumId = albumId;
    }

    public int getMediaTypeId() {
        return mediaTypeId;
    }

    public void setMediaTypeId(int mediaTypeId) {
        this.mediaTypeId = mediaTypeId;
    }

    public Integer getGenreId() {
        return genreId;
    }

    public void setGenreId(Integer genreId) {
        this.genreId = genreId;
    }

    public String getComposer() {
        return composer;
    }

    public void setComposer(String composer) {
        this.composer = composer;
    }

    public int getMilliseconds() {
        return milliseconds;
    }

    public void setMilliseconds(int milliseconds) {
        this.milliseconds = milliseconds;
    }

    public Integer getBytes() {
        return bytes;
    }

    public void setBytes(Integer bytes) {
        this.bytes = bytes;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public Album getAlbum() {
        return album;
    }

    public void setAlbum(Album album) {
        this.album = album;
    }

    public Genre getGenre() {
        return genre;
    }

    public void setGenre(Genre genre) {
        this.genre = genre;
    }

    public MediaType getMediaType() {
        return mediaType;
    }

    public void setMediaType(MediaType mediaType) {
        this.mediaType = mediaType;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
    }
}
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetAll {

    public static TypedQuery<Album> getAll(EntityManager em) {
        String jpql = "SELECT a FROM Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Album a
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetById {

    public static TypedQuery<Album> getById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.id = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: AlbumRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.id = :id
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetByArtistId {

    public static TypedQuery<Album> getByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.artistId = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.artistId = :id
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetAll {

    public static TypedQuery<Artist> getAll(EntityManager em) {
        String jpql = "SELECT a FROM Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetById {

    public static TypedQuery<Artist> getById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.id = :id";
        return em.createQuery(jpql, Artist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: ArtistRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a WHERE a.id = :id
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetAll {

    public static TypedQuery<Customer> getAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetById {

    public static TypedQuery<Customer> getById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.id = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: CustomerRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetBySupportRepId {

    public static TypedQuery<Customer> getBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.supportRepId = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.supportRepId = :id
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetAll {

    public static TypedQuery<Employee> getAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetById {

    public static TypedQuery<Employee> getById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.id = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.id = :id
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetReportsTo {

    public static TypedQuery<Employee> getReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.reportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.reportsTo = :id
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetDirectReports {

    public static TypedQuery<Employee> getDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.reportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.reportsTo = :id
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetAll {

    public static TypedQuery<Genre> getAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetById {

    public static TypedQuery<Genre> getById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.id = :id";
        return em.createQuery(jpql, Genre.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.id = :id
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetAll {

    public static TypedQuery<InvoiceLine> getAll(EntityManager em) {
        String jpql = "SELECT il FROM InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetById {

    public static TypedQuery<InvoiceLine> getById(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.id = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByInvoiceId {

    public static TypedQuery<InvoiceLine> getByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByTrackId {

    public static TypedQuery<InvoiceLine> getByTrackId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.trackId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.trackId = :id
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetAll {

    public static TypedQuery<Invoice> getAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetById {

    public static TypedQuery<Invoice> getById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.id = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.id = :id
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByCustomerId {

    public static TypedQuery<Invoice> getByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.customerId = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.customerId = :id
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetAll {

    public static TypedQuery<MediaType> getAll(EntityManager em) {
        String jpql = "SELECT m FROM MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetById {

    public static TypedQuery<MediaType> getById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.id = :id";
        return em.createQuery(jpql, MediaType.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m WHERE m.id = :id
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetAll {

    public static TypedQuery<Playlist> getAll(EntityManager em) {
        String jpql = "SELECT p FROM Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetById {

    public static TypedQuery<Playlist> getById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE p.id = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE p.id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetTrackByPlaylistId {

    public static TypedQuery<Track> getTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack pt, Playlist p WHERE p.id = pt.playlistId AND pt.trackId = t.id AND p.id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, PlaylistTrack pt, Playlist p WHERE p.id = pt.playlistId AND pt.trackId = t.id AND p.id = :id
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetByTrackId {

    public static TypedQuery<Playlist> getByTrackId(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p, PlaylistTrack pt WHERE p.id = pt.playlistId AND pt.trackId = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p, PlaylistTrack pt WHERE p.id = pt.playlistId AND pt.trackId = :id
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetAll {

    public static TypedQuery<PlaylistTrack> getAll(EntityManager em) {
        String jpql = "SELECT pt FROM PlaylistTrack pt";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT pt FROM PlaylistTrack pt
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByPlaylistId {

    public static TypedQuery<PlaylistTrack> getByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.playlistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT pt FROM PlaylistTrack pt WHERE pt.playlistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByTrackId {

    public static TypedQuery<PlaylistTrack> getByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.trackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT pt FROM PlaylistTrack pt WHERE pt.trackId = :id
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetAll {

    public static TypedQuery<Track> getAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT t FROM Track t
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetById {

    public static TypedQuery<Track> getById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.id = :id
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByInvoiceId {

    public static TypedQuery<Track> getByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, InvoiceLine il WHERE t.id = il.trackId AND il.invoiceId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, InvoiceLine il WHERE t.id = il.trackId AND il.invoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByPlaylistId {

    public static TypedQuery<Track> getByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack pt WHERE t.id = pt.trackId AND pt.playlistId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, PlaylistTrack pt WHERE t.id = pt.trackId AND pt.playlistId = :id
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByArtistId {

    public static TypedQuery<Track> getByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, Album a WHERE t.albumId = a.id AND a.id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, Album a WHERE t.albumId = a.id AND a.id = :id
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByAlbumId {

    public static TypedQuery<Track> getByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.albumId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.albumId = :id
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByGenreId {

    public static TypedQuery<Track> getByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.genreId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.genreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByMediaTypeId {

    public static TypedQuery<Track> getByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.mediaTypeId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.mediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) supplied the user's email address; it was ignored and is not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, operating system, current date, model name, general instructions); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and from knowledge of Dapper, Jakarta Persistence and EclipseLink.",
    "The namespace of the input entities, Chinook.Domain.Entities, is used as the Java package of the entities and of the query classes.",
    "Several repositories declare methods of the same name (GetAll, GetById, GetByTrackId and others), so each query class and file is named <Repository><Method>, for example AlbumRepositoryGetAll; the static method inside keeps the source name in Java casing (getAll).",
    "Property names keep their spelling with a lower-case first letter, as JavaBeans naming expects (Id becomes id with getId/setId); every column name is written explicitly as in the source.",
    "Table names equal the class names and column names equal the property names, as in the SQL texts and Dapper's name-based mapping.",
    "Id is the primary key of every table except PlaylistTrack, whose key is assumed to be (PlaylistId, TrackId); the class PlaylistTrackId was added because EclipseLink needs an id class for a composite key.",
    "Navigation properties are kept under their names but marked @Transient: Dapper never fills them in these queries (references stay null, collections stay empty), and with weaving off EclipseLink would load every to-one reference eagerly with additional queries.",
    "Because no relationships are mapped, the INNER JOINs are written as JPQL range variables joined by equality in the WHERE clause; this is equivalent to an inner join and keeps duplicate rows, for example a track that occurs twice on one invoice.",
    "QueryFirstOrDefault / QueryFirstOrDefaultAsync is translated with setMaxResults(1), which is set in the Java file and is not visible in the .jpql text. An empty result list corresponds to the null the source returns.",
    "EmployeeRepository.GetReportsTo takes the first row of an unordered result; no ORDER BY was added, so the row chosen among several matches is as undefined as in the source.",
    "TrackRepository.GetByArtistId filters on Album.Id and not on Album.ArtistId in the source; this looks like a mistake, but it was kept so that the same rows are returned.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so no query file was written for it.",
    "The parameter of AlbumRepository.GetById is nullable in the source (int?) and is an Integer here; a null value returns no row, as in the source, because the key column is not nullable. All other parameters are int.",
    "The parameter is written @id or @Id in the SQL; it is named id everywhere, after the C# method parameter.",
    "C# int maps to int, int? to Integer, decimal to java.math.BigDecimal, and DateTime / DateTime? to java.time.LocalDateTime.",
    "Convert, ConvertAsync and the interface IConvertModel were not translated: the ApiModel classes and the interface are not part of the input, and the methods do not access the database.",
    "The connection handling, constructors, Dispose methods and async wrappers of the repositories were not translated, because the caller supplies the EntityManager and runs the queries.",
    "No query needed native SQL, so there is no SqlQuery file."
  ]
}
```