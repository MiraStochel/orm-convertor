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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Album", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @Transient
    private Artist Artist;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int artistId) {
        this.ArtistId = artistId;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist artist) {
        this.Artist = artist;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.Tracks = tracks;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<Album> Albums = new HashSet<>();

    public Artist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Collection<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Collection<Album> albums) {
        this.Albums = albums;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Customer {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "FirstName", nullable = false, length = 40)
    private String FirstName;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "Company", length = 80)
    private String Company;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", nullable = false, length = 60)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    @Transient
    private Employee SupportRep;

    @Transient
    private Collection<Invoice> Invoices = new HashSet<>();

    public Customer() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String company) {
        this.Company = company;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        this.Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        this.State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        this.PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        this.Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        this.Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        this.Email = email;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer supportRepId) {
        this.SupportRepId = supportRepId;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee supportRep) {
        this.SupportRep = supportRep;
    }

    public Collection<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Collection<Invoice> invoices) {
        this.Invoices = invoices;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Employee {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "FirstName", nullable = false, length = 20)
    private String FirstName;

    @Column(name = "Title", length = 30)
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", length = 60)
    private String Email;

    @Transient
    private Employee ReportsToNavigation;

    @Transient
    private Collection<Customer> Customers = new HashSet<>();

    @Transient
    private Collection<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer reportsTo) {
        this.ReportsTo = reportsTo;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime birthDate) {
        this.BirthDate = birthDate;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime hireDate) {
        this.HireDate = hireDate;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        this.Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        this.State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        this.PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        this.Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        this.Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        this.Email = email;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee reportsToNavigation) {
        this.ReportsToNavigation = reportsToNavigation;
    }

    public Collection<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Collection<Customer> customers) {
        this.Customers = customers;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> inverseReportsToNavigation) {
        this.InverseReportsToNavigation = inverseReportsToNavigation;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.Tracks = tracks;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Invoice {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress", length = 70)
    private String BillingAddress;

    @Column(name = "BillingCity", length = 40)
    private String BillingCity;

    @Column(name = "BillingState", length = 40)
    private String BillingState;

    @Column(name = "BillingCountry", length = 40)
    private String BillingCountry;

    @Column(name = "BillingPostalCode", length = 10)
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    @Transient
    private Customer Customer;

    @Transient
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime invoiceDate) {
        this.InvoiceDate = invoiceDate;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String billingAddress) {
        this.BillingAddress = billingAddress;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String billingCity) {
        this.BillingCity = billingCity;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String billingState) {
        this.BillingState = billingState;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String billingCountry) {
        this.BillingCountry = billingCountry;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String billingPostalCode) {
        this.BillingPostalCode = billingPostalCode;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer customer) {
        this.Customer = customer;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) {
        this.InvoiceLines = invoiceLines;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class InvoiceLine {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Transient
    private Invoice Invoice;

    @Transient
    private Track Track;

    public InvoiceLine() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.InvoiceId = invoiceId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        this.Quantity = quantity;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice invoice) {
        this.Invoice = invoice;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        this.Track = track;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.Tracks = tracks;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @Transient
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) {
        this.PlaylistTracks = playlistTracks;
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

    private int PlaylistId;

    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        this.PlaylistId = playlistId;
        this.TrackId = trackId;
    }

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int playlistId) {
        this.PlaylistId = playlistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PlaylistTrackId)) {
            return false;
        }
        PlaylistTrackId that = (PlaylistTrackId) other;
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
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrackId.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Transient
    private Playlist Playlist;

    @Transient
    private Track Track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int playlistId) {
        this.PlaylistId = playlistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist playlist) {
        this.Playlist = playlist;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        this.Track = track;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Track", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Track {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = false, length = 200)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer", length = 220)
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Transient
    private Album Album;

    @Transient
    private Genre Genre;

    @Transient
    private MediaType MediaType;

    @Transient
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    @Transient
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer albumId) {
        this.AlbumId = albumId;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int mediaTypeId) {
        this.MediaTypeId = mediaTypeId;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer genreId) {
        this.GenreId = genreId;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String composer) {
        this.Composer = composer;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int milliseconds) {
        this.Milliseconds = milliseconds;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer bytes) {
        this.Bytes = bytes;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album album) {
        this.Album = album;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre genre) {
        this.Genre = genre;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType mediaType) {
        this.MediaType = mediaType;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) {
        this.InvoiceLines = invoiceLines;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) {
        this.PlaylistTracks = playlistTracks;
    }
}
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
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

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.Id = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: AlbumRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.ArtistId = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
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

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.Id = :id";
        return em.createQuery(jpql, Artist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: ArtistRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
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

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.Id = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: CustomerRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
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

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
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

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.Id = :id";
        return em.createQuery(jpql, Genre.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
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

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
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

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.Id = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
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

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.Id = :id";
        return em.createQuery(jpql, MediaType.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT pl FROM Playlist pl";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT pl FROM Playlist pl
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT pl FROM Playlist pl WHERE pl.Id = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT pl FROM Playlist pl WHERE pl.Id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetTrackByPlaylistId {

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack plt, Playlist pl WHERE pl.Id = plt.PlaylistId AND plt.TrackId = t.Id AND pl.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, PlaylistTrack plt, Playlist pl WHERE pl.Id = plt.PlaylistId AND plt.TrackId = t.Id AND pl.Id = :id
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pl FROM Playlist pl, PlaylistTrack plt WHERE pl.Id = plt.PlaylistId AND plt.TrackId = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT pl FROM Playlist pl, PlaylistTrack plt WHERE pl.Id = plt.PlaylistId AND plt.TrackId = :id
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetAll {

    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "SELECT plt FROM PlaylistTrack plt";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByPlaylistId {

    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt WHERE plt.PlaylistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByTrackId {

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT plt FROM PlaylistTrack plt WHERE plt.TrackId = :id
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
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

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack plt WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, PlaylistTrack plt WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, Album a WHERE t.AlbumId = a.Id AND a.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t, Album a WHERE t.AlbumId = a.Id AND a.Id = :id
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.AlbumId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.GenreId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) attached the user's email address as context; it was ignored and is not used in the translation.",
    "The interface's system prompt supplied environment details (working directory, operating system, shell, current date, model name) and general instructions, including a note on time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of EclipseLink and Jakarta Persistence.",
    "All classes, the query classes included, are in the package Chinook.Domain.Entities, the namespace of the input's entity classes.",
    "Several repositories have queries of the same name (GetAll, GetById, ...), so each query class and its .jpql file are named <Repository><Query>, for example AlbumRepositoryGetAll; the static method keeps the exact source name, for example GetAll.",
    "Property names keep the capitalised spelling of the input as Java field names (Id, Title, ...); field access is used, so the JPQL attribute names have the same spelling. Accessors are getId/setId and so on.",
    "The query parameter is named id, as in the C# method signatures and the anonymous objects; the SQL texts spell it @id or @Id, which Dapper and SQL Server treat as the same name here.",
    "Dapper fills none of the navigation properties with these queries. They are kept as @Transient fields with accessors, collections initialised empty, so they stay unloaded as in the source. Mapped relationships would cause extra SQL, because lazy to-one relationships are loaded eagerly without weaving.",
    "Convert and ConvertAsync and the IConvertModel interface are omitted: they are not data access and depend on ApiModels types that the input does not contain.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so it has no translation.",
    "QueryFirstOrDefault is translated with setMaxResults(1). The caller obtains the row with getResultList and treats an empty list as null; getSingleResult would throw on an empty result.",
    "EmployeeRepository.GetReportsTo has no ORDER BY in the source, so which matching row comes first is not defined there; no ordering was added.",
    "TrackRepository.GetByArtistId filters on the album's Id, not on the artist's, in the source; this behaviour is preserved.",
    "Inner joins are written as comma-separated range variables with the join conditions in WHERE, which is equivalent to INNER JOIN ... ON and keeps duplicate rows; no DISTINCT was added.",
    "PlaylistTrack has a composite key, so the additional class PlaylistTrackId (used through @IdClass) was added; it is delivered in its own file under the role JavaEntity although it is not an entity.",
    "The EclipseLink annotation @PrimaryKey(validation = IdValidation.NULL) is set on the entities with a single-column key, because EclipseLink by default treats a key of 0 as missing, while Dapper returns such a row.",
    "DATETIME is mapped to java.time.LocalDateTime, NUMERIC(10,2) to java.math.BigDecimal, nullable INT to Integer and non-nullable INT to int. AlbumRepository.GetById takes Integer because its source parameter is int?; a null value matches no row."
  ]
}
```