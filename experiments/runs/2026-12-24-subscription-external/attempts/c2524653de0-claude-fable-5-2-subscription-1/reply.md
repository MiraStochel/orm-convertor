FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Collection<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int value) {
        this.ArtistId = value;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist value) {
        this.Artist = value;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Collection<Album> Albums = new HashSet<>();

    public Artist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Collection<Album> value) {
        this.Albums = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Customer", schema = "{{schema}}")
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Collection<Invoice> Invoices = new HashSet<>();

    public Customer() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String value) {
        this.Company = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        this.SupportRepId = value;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee value) {
        this.SupportRep = value;
    }

    public Collection<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Collection<Invoice> value) {
        this.Invoices = value;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Employee", schema = "{{schema}}")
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Collection<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Collection<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer value) {
        this.ReportsTo = value;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public Collection<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Collection<Customer> value) {
        this.Customers = value;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> value) {
        this.InverseReportsToNavigation = value;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Collection<Track> Tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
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
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Invoice", schema = "{{schema}}")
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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String value) {
        this.BillingAddress = value;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String value) {
        this.BillingCity = value;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String value) {
        this.BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        this.BillingPostalCode = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> value) {
        this.InvoiceLines = value;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Access(AccessType.FIELD)
@Table(name = "InvoiceLine", schema = "{{schema}}")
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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public InvoiceLine() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice value) {
        this.Invoice = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Collection<Track> Tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.io.Serializable;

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

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return TrackId;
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
        return 31 * PlaylistId + TrackId;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@IdClass(PlaylistTrackId.class)
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist value) {
        this.Playlist = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Track", schema = "{{schema}}")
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer value) {
        this.AlbumId = value;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        this.MediaTypeId = value;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer value) {
        this.GenreId = value;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int value) {
        this.Milliseconds = value;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer value) {
        this.Bytes = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album value) {
        this.Album = value;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre value) {
        this.Genre = value;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType value) {
        this.MediaType = value;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> value) {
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
        String jpql = "SELECT a FROM Album a";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        return query;
    }
}
```

FILE: AlbumRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Album a
```

FILE: AlbumRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.Id = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumRepository_GetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.ArtistId = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumRepository_GetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Artist a";
        TypedQuery<Artist> query = em.createQuery(jpql, Artist.class);
        return query;
    }
}
```

FILE: ArtistRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a
```

FILE: ArtistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.Id = :id";
        TypedQuery<Artist> query = em.createQuery(jpql, Artist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: ArtistRepository_GetById.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        return query;
    }
}
```

FILE: CustomerRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c
```

FILE: CustomerRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.Id = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerRepository_GetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.SupportRepId = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        return query;
    }
}
```

FILE: EmployeeRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e
```

FILE: EmployeeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeRepository_GetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeRepository_GetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeRepository_GetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        TypedQuery<Genre> query = em.createQuery(jpql, Genre.class);
        return query;
    }
}
```

FILE: GenreRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g
```

FILE: GenreRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.Id = :id";
        TypedQuery<Genre> query = em.createQuery(jpql, Genre.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GenreRepository_GetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT l FROM InvoiceLine l";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        return query;
    }
}
```

FILE: InvoiceLineRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT l FROM InvoiceLine l
```

FILE: InvoiceLineRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT l FROM InvoiceLine l WHERE l.Id = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepository_GetById.jpql | JpqlQuery
```jpql
SELECT l FROM InvoiceLine l WHERE l.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT l FROM InvoiceLine l WHERE l.InvoiceId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT l FROM InvoiceLine l WHERE l.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT l FROM InvoiceLine l WHERE l.TrackId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT l FROM InvoiceLine l WHERE l.TrackId = :id
```

FILE: InvoiceRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        return query;
    }
}
```

FILE: InvoiceRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i
```

FILE: InvoiceRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.Id = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceRepository_GetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceRepository_GetByEmployeeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByEmployeeId {

    // The source query ignores its parameter "id" and filters on the constant 5; the translation does the same.
    public static TypedQuery<Invoice> GetByEmployeeId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        return query;
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT m FROM MediaType m";
        TypedQuery<MediaType> query = em.createQuery(jpql, MediaType.class);
        return query;
    }
}
```

FILE: MediaTypeRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m
```

FILE: MediaTypeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.Id = :id";
        TypedQuery<MediaType> query = em.createQuery(jpql, MediaType.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: MediaTypeRepository_GetById.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT p FROM Playlist p";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        return query;
    }
}
```

FILE: PlaylistRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p
```

FILE: PlaylistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE p.Id = :id";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepository_GetById.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Playlist c WHERE EXISTS (SELECT o FROM PlaylistTrack o WHERE o.PlaylistId = c.Id AND o.TrackId = :id)";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepository_GetByTrackId.jpql | JpqlQuery
```jpql
SELECT c FROM Playlist c WHERE EXISTS (SELECT o FROM PlaylistTrack o WHERE o.PlaylistId = c.Id AND o.TrackId = :id)
```

FILE: TrackRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        return query;
    }
}
```

FILE: TrackRepository_GetAll.jpql | JpqlQuery
```jpql
SELECT t FROM Track t
```

FILE: TrackRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.Id = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepository_GetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.AlbumId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepository_GetByAlbumId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.GenreId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepository_GetByGenreId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.MediaTypeId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE EXISTS (SELECT p FROM PlaylistTrack p WHERE p.TrackId = t.Id AND p.PlaylistId = :id)";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepository_GetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT p FROM PlaylistTrack p WHERE p.TrackId = t.Id AND p.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByArtistId {

    // The source query ignores its parameter "id" and filters on the constant 5; the translation does the same.
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        return query;
    }
}
```

FILE: TrackRepository_GetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
```

FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Track c WHERE EXISTS (SELECT o FROM InvoiceLine o WHERE o.TrackId = c.Id AND o.InvoiceId = :id)";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepository_GetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT c FROM Track c WHERE EXISTS (SELECT o FROM InvoiceLine o WHERE o.TrackId = c.Id AND o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's account e-mail address; it was ignored and is not used anywhere in the translation.",
    "An environment description attached by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored, except that the model name is the one stated in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink 5.0.0 and Jakarta Persistence only.",
    "Package: the entity classes of the input are in the namespace Chinook.Domain.Entities, so every file uses 'package Chinook.Domain.Entities;' (read as: 'Shop' is only the fallback for an input without a namespace). The query classes are in the same package.",
    "Query naming: the method names GetAll, GetById, GetByArtistId, GetByTrackId and GetByInvoiceId occur in several repositories, and one Java package cannot hold two classes of the same name. Every query file and class is therefore named <Repository>_<Method> (for example AlbumRepository_GetAll), and its single public static method keeps the source method name unchanged (for example GetAll).",
    "Parameter names and types are kept: 'id' is int everywhere except AlbumRepository.GetById, where the source declares int? and the translation takes Integer.",
    "FindAsync(id) is translated as a JPQL query on the primary key (WHERE x.Id = :id) that returns zero or one row. For a null id (possible only in AlbumRepository.GetById) it returns no row, where EF Core would throw.",
    "EmployeeRepository.GetReportsTo is FindAsync(id) in the source, the same as GetById, and is translated as such.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter 'id' in the source and filter on the constant 5. The translation keeps the constant 5 and the unused parameter, so there is no JPQL parameter to set.",
    "The navigation predicates c.PlaylistTracks.Any(...) and c.InvoiceLines.Any(...) are written as EXISTS subqueries correlated on the foreign key columns (o.PlaylistId = c.Id, o.TrackId = c.Id). This is the SQL EF Core generates and returns the same rows.",
    "No ORDER BY is added, because the source queries have none; row order is undefined on both sides.",
    "AsNoTrackingWithIdentityResolution has no counterpart in the JPQL text and does not change the rows; no query hint is set.",
    "Entities use field access with fields named exactly like the C# properties (Id, Title, ArtistId, ...), so JPQL paths keep the source property names; getters and setters are getX/setX.",
    "Every column name is given explicitly in the casing of the DDL, and every table has schema = \"{{schema}}\". The schema is written unquoted, on the assumption that the real schema name is a regular T-SQL identifier.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal (NUMERIC(10,2)) -> java.math.BigDecimal, DateTime (DATETIME) -> java.time.LocalDateTime, ICollection<T> -> java.util.Collection<T>.",
    "Each foreign key column is mapped twice, as in the EF Core model: as a writable basic attribute (for example ArtistId) and as a read-only @ManyToOne (insertable = false, updatable = false). Collection navigations are @OneToMany(mappedBy = ...).",
    "The @ManyToOne navigations are declared LAZY, but with eclipselink.weaving = false EclipseLink reverts them to eager loading and logs a warning. Running a query therefore issues extra SELECTs by primary key for referenced entities, which EF Core does not do without Include; the rows returned by the query itself are unchanged.",
    "PlaylistTrack has the composite key (PlaylistId, TrackId) mapped with @IdClass(PlaylistTrackId.class). PlaylistTrackId is a plain serializable class without annotations; its file is given the role JavaEntity because no other role fits.",
    "ChinookContext.cs is translated into the mapping annotations of the entity classes and has no file of its own. Index definitions, constraint names, delete behaviours and the collation annotation are not carried over, because no schema is generated.",
    "IConvertModel, Convert and ConvertAsync, and the Dispose methods of the repositories are not translated, because they are not data access and their API model types are not part of the input."
  ]
}
```