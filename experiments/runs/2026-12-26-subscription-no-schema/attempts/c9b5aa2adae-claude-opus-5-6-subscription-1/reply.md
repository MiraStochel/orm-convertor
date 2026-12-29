FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public int getArtistId() {
        return this.ArtistId;
    }

    public void setArtistId(int value) {
        this.ArtistId = value;
    }

    public Artist getArtist() {
        return this.Artist;
    }

    public void setArtist(Artist value) {
        this.Artist = value;
    }

    public Set<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public Artist() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Album> getAlbums() {
        return this.Albums;
    }

    public void setAlbums(Set<Album> value) {
        this.Albums = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices = new HashSet<>();

    public Customer() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getCompany() {
        return this.Company;
    }

    public void setCompany(String value) {
        this.Company = value;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Integer getSupportRepId() {
        return this.SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        this.SupportRepId = value;
    }

    public Employee getSupportRep() {
        return this.SupportRep;
    }

    public void setSupportRep(Employee value) {
        this.SupportRep = value;
    }

    public Set<Invoice> getInvoices() {
        return this.Invoices;
    }

    public void setInvoices(Set<Invoice> value) {
        this.Invoices = value;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public Integer getReportsTo() {
        return this.ReportsTo;
    }

    public void setReportsTo(Integer value) {
        this.ReportsTo = value;
    }

    public LocalDateTime getBirthDate() {
        return this.BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return this.HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Employee getReportsToNavigation() {
        return this.ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public Set<Customer> getCustomers() {
        return this.Customers;
    }

    public void setCustomers(Set<Customer> value) {
        this.Customers = value;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return this.InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> value) {
        this.InverseReportsToNavigation = value;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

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

    @Column(name = "Total", nullable = false)
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return this.InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
    }

    public String getBillingAddress() {
        return this.BillingAddress;
    }

    public void setBillingAddress(String value) {
        this.BillingAddress = value;
    }

    public String getBillingCity() {
        return this.BillingCity;
    }

    public void setBillingCity(String value) {
        this.BillingCity = value;
    }

    public String getBillingState() {
        return this.BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
    }

    public String getBillingCountry() {
        return this.BillingCountry;
    }

    public void setBillingCountry(String value) {
        this.BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return this.BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        this.BillingPostalCode = value;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> value) {
        this.InvoiceLines = value;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public InvoiceLine() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getInvoiceId() {
        return this.InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public Invoice getInvoice() {
        return this.Invoice;
    }

    public void setInvoice(Invoice value) {
        this.Invoice = value;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> value) {
        this.PlaylistTracks = value;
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
        return this.PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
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
        return this.PlaylistId == that.PlaylistId && this.TrackId == that.TrackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(this.PlaylistId, this.TrackId);
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return this.PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public Playlist getPlaylist() {
        return this.Playlist;
    }

    public void setPlaylist(Playlist value) {
        this.Playlist = value;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id", nullable = false)
    private int Id;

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

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAlbumId() {
        return this.AlbumId;
    }

    public void setAlbumId(Integer value) {
        this.AlbumId = value;
    }

    public int getMediaTypeId() {
        return this.MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        this.MediaTypeId = value;
    }

    public Integer getGenreId() {
        return this.GenreId;
    }

    public void setGenreId(Integer value) {
        this.GenreId = value;
    }

    public String getComposer() {
        return this.Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
    }

    public int getMilliseconds() {
        return this.Milliseconds;
    }

    public void setMilliseconds(int value) {
        this.Milliseconds = value;
    }

    public Integer getBytes() {
        return this.Bytes;
    }

    public void setBytes(Integer value) {
        this.Bytes = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public Album getAlbum() {
        return this.Album;
    }

    public void setAlbum(Album value) {
        this.Album = value;
    }

    public Genre getGenre() {
        return this.Genre;
    }

    public void setGenre(Genre value) {
        this.Genre = value;
    }

    public MediaType getMediaType() {
        return this.MediaType;
    }

    public void setMediaType(MediaType value) {
        this.MediaType = value;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: AlbumRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "select a from Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumRepository_GetAll.jpql | JpqlQuery
```text
select a from Album a
```

FILE: AlbumRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "select a from Album a where a.Id = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: AlbumRepository_GetById.jpql | JpqlQuery
```text
select a from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "select a from Album a where a.ArtistId = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.jpql | JpqlQuery
```text
select a from Album a where a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "select a from Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistRepository_GetAll.jpql | JpqlQuery
```text
select a from Artist a
```

FILE: ArtistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "select a from Artist a where a.Id = :id";
        return em.createQuery(jpql, Artist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: ArtistRepository_GetById.jpql | JpqlQuery
```text
select a from Artist a where a.Id = :id
```

FILE: CustomerRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "select c from Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerRepository_GetAll.jpql | JpqlQuery
```text
select c from Customer c
```

FILE: CustomerRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "select c from Customer c where c.Id = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: CustomerRepository_GetById.jpql | JpqlQuery
```text
select c from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "select c from Customer c where c.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.jpql | JpqlQuery
```text
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "select e from Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeRepository_GetAll.jpql | JpqlQuery
```text
select e from Employee e
```

FILE: EmployeeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.Id = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeRepository_GetById.jpql | JpqlQuery
```text
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.jpql | JpqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.jpql | JpqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "select g from Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreRepository_GetAll.jpql | JpqlQuery
```text
select g from Genre g
```

FILE: GenreRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "select g from Genre g where g.Id = :id";
        return em.createQuery(jpql, Genre.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GenreRepository_GetById.jpql | JpqlQuery
```text
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "select il from InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepository_GetAll.jpql | JpqlQuery
```text
select il from InvoiceLine il
```

FILE: InvoiceLineRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceLineRepository_GetById.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "select i from Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceRepository_GetAll.jpql | JpqlQuery
```text
select i from Invoice i
```

FILE: InvoiceRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.Id = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceRepository_GetById.jpql | JpqlQuery
```text
select i from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.jpql | JpqlQuery
```text
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "select m from MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeRepository_GetAll.jpql | JpqlQuery
```text
select m from MediaType m
```

FILE: MediaTypeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "select m from MediaType m where m.Id = :id";
        return em.createQuery(jpql, MediaType.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: MediaTypeRepository_GetById.jpql | JpqlQuery
```text
select m from MediaType m where m.Id = :id
```

FILE: PlaylistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "select p from Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistRepository_GetAll.jpql | JpqlQuery
```text
select p from Playlist p
```

FILE: PlaylistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "select p from Playlist p where p.Id = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: PlaylistRepository_GetById.jpql | JpqlQuery
```text
select p from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetTrackByPlaylistId {

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "select t from Playlist p join PlaylistTrack pt on p.Id = pt.PlaylistId join Track t on pt.TrackId = t.Id where p.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.jpql | JpqlQuery
```text
select t from Playlist p join PlaylistTrack pt on p.Id = pt.PlaylistId join Track t on pt.TrackId = t.Id where p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "select p from Playlist p join PlaylistTrack pt on p.Id = pt.PlaylistId where pt.TrackId = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.jpql | JpqlQuery
```text
select p from Playlist p join PlaylistTrack pt on p.Id = pt.PlaylistId where pt.TrackId = :id
```

FILE: PlaylistTrackRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetAll {

    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "select pt from PlaylistTrack pt";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackRepository_GetAll.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetByPlaylistId {

    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "select pt from PlaylistTrack pt where pt.PlaylistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepository_GetByTrackId {

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "select pt from PlaylistTrack pt where pt.TrackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "select t from Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackRepository_GetAll.jpql | JpqlQuery
```text
select t from Track t
```

FILE: TrackRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "select t from Track t where t.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: TrackRepository_GetById.jpql | JpqlQuery
```text
select t from Track t where t.Id = :id
```

FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "select t from Track t join InvoiceLine il on t.Id = il.TrackId where il.InvoiceId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.jpql | JpqlQuery
```text
select t from Track t join InvoiceLine il on t.Id = il.TrackId where il.InvoiceId = :id
```

FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "select t from Track t join PlaylistTrack pt on t.Id = pt.TrackId where pt.PlaylistId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.jpql | JpqlQuery
```text
select t from Track t join PlaylistTrack pt on t.Id = pt.TrackId where pt.PlaylistId = :id
```

FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "select t from Track t join Album a on t.AlbumId = a.Id where a.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByArtistId.jpql | JpqlQuery
```text
select t from Track t join Album a on t.AlbumId = a.Id where a.Id = :id
```

FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.AlbumId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByAlbumId.jpql | JpqlQuery
```text
select t from Track t where t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.GenreId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByGenreId.jpql | JpqlQuery
```text
select t from Track t where t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.jpql | JpqlQuery
```text
select t from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt of the interface (Claude Agent SDK / Claude Code): model name and ID, knowledge cutoff, today's date, a note on writing speed for time estimates, notes on handling downloaded files; only the model name and ID were used, for this report",
    "Environment details supplied by the interface: working directory, operating system, shell, not a git repository; not used for the translation",
    "The user's e-mail address, attached automatically by the interface; not used"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM and Jakarta Persistence only.",
    "All classes, the query classes included, are in the package Chinook.Domain.Entities, the namespace of the input entities.",
    "Several repositories have queries of the same name (GetAll, GetById, ...), so each query file and its class are named <Repository>_<Query>; the static method keeps the original query name.",
    "Mapped fields keep the PascalCase names of the input properties (Id, ArtistId, ...), with field access; the JPQL uses the same spelling. Getters and setters follow the JavaBeans form (getId, setId).",
    "The table names are the entity class names as the SQL texts write them, and the column names are the property names, since Dapper matches columns to properties by name. SQL spellings such as TrackID, InvoiceID and PlayListId denote the same columns under the case-insensitive collation.",
    "Id is the primary key of every table except PlaylistTrack, whose key is assumed to be (PlaylistId, TrackId); the class PlaylistTrackId was added for @IdClass. No identifier generation is declared because the input inserts nothing.",
    "Non-nullable C# value types are mapped to int and assumed to be NOT NULL columns; int? becomes Integer, decimal becomes BigDecimal, DateTime becomes LocalDateTime. Lengths, precision and scale are not stated because the input does not give them.",
    "The navigation properties are mapped as lazy associations over the existing foreign key columns, read-only on the many-to-one side (insertable = false, updatable = false). Dapper leaves them null or empty; in Hibernate they load only when accessed and do not change the query results. The foreign keys are inferred from the property names.",
    "ICollection<T> became Set<T> initialised with HashSet, as in the C# constructors.",
    "Convert and ConvertAsync and the interface IConvertModel were left out: they are not data access and depend on API model types that are not in the input.",
    "QueryFirstOrDefault is translated with setMaxResults(1), which is set in the Java method and is not visible in the .jpql text; the caller gets an empty result where Dapper returns null.",
    "EmployeeRepository.GetReportsTo has no ORDER BY in the source, so which row comes first is not defined when several employees match; no ordering was added.",
    "TrackRepository.GetByArtistId filters by the album id (A.Id = @Id) and not by the artist id in the source; this apparent bug is preserved so that the same rows are returned.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and has no SQL, so no query file was written for it.",
    "The query parameter is named id, as the C# method parameter and the anonymous object member are; the SQL texts write it mostly as @Id, which Dapper and SQL Server treat as the same name here.",
    "AlbumRepository.GetById takes a nullable Integer because the source parameter is int?; a null value returns no row, as in the source.",
    "Joins are written as explicit entity joins with ON conditions and without DISTINCT, so that duplicate rows are kept as in the source, for example a track that occurs on several lines of one invoice.",
    "No query needed native SQL, so there is no file of role SqlQuery."
  ]
}
```