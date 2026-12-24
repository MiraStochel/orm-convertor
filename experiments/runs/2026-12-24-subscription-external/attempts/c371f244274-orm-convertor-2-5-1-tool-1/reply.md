FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Title", length = 160, nullable = false)
    @Nationalized
    private String Title;

    @Column(name = "ArtistId", nullable = false, insertable = false, updatable = false)
    private int ArtistId;

    @ManyToOne
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id")
    private Artist Artist;

    @OneToMany(mappedBy = "Album")
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true)
    @Nationalized
    private String Name;

    @OneToMany(mappedBy = "Artist")
    private List<Album> Albums = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(List<Album> value) {
        this.Albums = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "FirstName", length = 40, nullable = false)
    @Nationalized
    private String FirstName;

    @Column(name = "LastName", length = 20, nullable = false)
    @Nationalized
    private String LastName;

    @Column(name = "Company", length = 80, nullable = true)
    @Nationalized
    private String Company;

    @Column(name = "Address", length = 70, nullable = true)
    @Nationalized
    private String Address;

    @Column(name = "City", length = 40, nullable = true)
    @Nationalized
    private String City;

    @Column(name = "State", length = 40, nullable = true)
    @Nationalized
    private String State;

    @Column(name = "Country", length = 40, nullable = true)
    @Nationalized
    private String Country;

    @Column(name = "PostalCode", length = 10, nullable = true)
    @Nationalized
    private String PostalCode;

    @Column(name = "Phone", length = 24, nullable = true)
    @Nationalized
    private String Phone;

    @Column(name = "Fax", length = 24, nullable = true)
    @Nationalized
    private String Fax;

    @Column(name = "Email", length = 60, nullable = false)
    @Nationalized
    private String Email;

    @Column(name = "SupportRepId", nullable = true, insertable = false, updatable = false)
    private Integer SupportRepId;

    @ManyToOne
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id")
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer")
    private List<Invoice> Invoices = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

    public List<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(List<Invoice> value) {
        this.Invoices = value;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "LastName", length = 20, nullable = false)
    @Nationalized
    private String LastName;

    @Column(name = "FirstName", length = 20, nullable = false)
    @Nationalized
    private String FirstName;

    @Column(name = "Title", length = 30, nullable = true)
    @Nationalized
    private String Title;

    @Column(name = "ReportsTo", nullable = true, insertable = false, updatable = false)
    private Integer ReportsTo;

    @Column(name = "BirthDate", secondPrecision = 3, nullable = true, columnDefinition = "datetime")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate", secondPrecision = 3, nullable = true, columnDefinition = "datetime")
    private LocalDateTime HireDate;

    @Column(name = "Address", length = 70, nullable = true)
    @Nationalized
    private String Address;

    @Column(name = "City", length = 40, nullable = true)
    @Nationalized
    private String City;

    @Column(name = "State", length = 40, nullable = true)
    @Nationalized
    private String State;

    @Column(name = "Country", length = 40, nullable = true)
    @Nationalized
    private String Country;

    @Column(name = "PostalCode", length = 10, nullable = true)
    @Nationalized
    private String PostalCode;

    @Column(name = "Phone", length = 24, nullable = true)
    @Nationalized
    private String Phone;

    @Column(name = "Fax", length = 24, nullable = true)
    @Nationalized
    private String Fax;

    @Column(name = "Email", length = 60, nullable = true)
    @Nationalized
    private String Email;

    @Transient
    private List<Employee> InverseReportsToNavigation = new ArrayList<>();

    @ManyToOne
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id")
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep")
    private List<Customer> Customers = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

    public List<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(List<Employee> value) {
        this.InverseReportsToNavigation = value;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public List<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(List<Customer> value) {
        this.Customers = value;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true)
    @Nationalized
    private String Name;

    @OneToMany(mappedBy = "Genre")
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "CustomerId", nullable = false, insertable = false, updatable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", secondPrecision = 3, nullable = false, columnDefinition = "datetime")
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress", length = 70, nullable = true)
    @Nationalized
    private String BillingAddress;

    @Column(name = "BillingCity", length = 40, nullable = true)
    @Nationalized
    private String BillingCity;

    @Column(name = "BillingState", length = 40, nullable = true)
    @Nationalized
    private String BillingState;

    @Column(name = "BillingCountry", length = 40, nullable = true)
    @Nationalized
    private String BillingCountry;

    @Column(name = "BillingPostalCode", length = 10, nullable = true)
    @Nationalized
    private String BillingPostalCode;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
    private BigDecimal Total;

    @ManyToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id")
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice")
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> value) {
        this.InvoiceLines = value;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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
    private Integer Id;

    @Column(name = "InvoiceId", nullable = false, insertable = false, updatable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false, insertable = false, updatable = false)
    private int TrackId;

    @Column(name = "UnitPrice", precision = 10, scale = 2, nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @ManyToOne
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id")
    private Invoice Invoice;

    @ManyToOne
    @JoinColumn(name = "TrackId", referencedColumnName = "Id")
    private Track Track;

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true)
    @Nationalized
    private String Name;

    @OneToMany(mappedBy = "MediaType")
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true)
    @Nationalized
    private String Name;

    @OneToMany(mappedBy = "Playlist")
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> value) {
        this.PlaylistTracks = value;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PlaylistTrackId.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private Integer PlaylistId;

    @Id
    @Column(name = "TrackId")
    private Integer TrackId;

    @ManyToOne
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public static class PlaylistTrackId implements Serializable {
        private Integer PlaylistId;
        private Integer TrackId;

        public PlaylistTrackId() {
        }

        public PlaylistTrackId(Integer PlaylistId, Integer TrackId) {
            this.PlaylistId = PlaylistId;
            this.TrackId = TrackId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PlaylistTrackId other
                && Objects.equals(PlaylistId, other.PlaylistId)
                && Objects.equals(TrackId, other.TrackId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PlaylistId, TrackId);
        }
    }

    public Integer getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(Integer value) {
        this.PlaylistId = value;
    }

    public Integer getTrackId() {
        return TrackId;
    }

    public void setTrackId(Integer value) {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 200, nullable = false)
    @Nationalized
    private String Name;

    @Column(name = "AlbumId", nullable = true, insertable = false, updatable = false)
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false, insertable = false, updatable = false)
    private int MediaTypeId;

    @Column(name = "GenreId", nullable = true, insertable = false, updatable = false)
    private Integer GenreId;

    @Column(name = "Composer", length = 220, nullable = true)
    @Nationalized
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes", nullable = true)
    private Integer Bytes;

    @Column(name = "UnitPrice", precision = 10, scale = 2, nullable = false)
    private BigDecimal UnitPrice;

    @ManyToOne
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id")
    private Album Album;

    @ManyToOne
    @JoinColumn(name = "GenreId", referencedColumnName = "Id")
    private Genre Genre;

    @ManyToOne
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id")
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track")
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    @OneToMany(mappedBy = "Track")
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: GetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllQuery {
public static TypedQuery<Album> getAll(EntityManager em) {
    return em.createQuery("""
        select Album
        from Album Album
        """, Album.class);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select Album
from Album Album
```

FILE: GetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByIdQuery {
public static TypedQuery<Album> getById(EntityManager em, int id) {
    return em.createQuery("""
        select Album
        from Album Album
        where Album.Id = :id
        """, Album.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select Album
from Album Album
where Album.Id = :id
```

FILE: GetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByArtistIdQuery {
public static TypedQuery<Album> getByArtistId(EntityManager em, int Id) {
    return em.createQuery("""
        select Album
        from Album Album
        where Album.ArtistId = :Id
        """, Album.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select Album
from Album Album
where Album.ArtistId = :Id
```

FILE: GetAll02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll02Query {
public static TypedQuery<Artist> getAll02(EntityManager em) {
    return em.createQuery("""
        select Artist
        from Artist Artist
        """, Artist.class);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select Artist
from Artist Artist
```

FILE: GetById02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById02Query {
public static TypedQuery<Artist> getById02(EntityManager em, int Id) {
    return em.createQuery("""
        select Artist
        from Artist Artist
        where Artist.Id = :Id
        """, Artist.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select Artist
from Artist Artist
where Artist.Id = :Id
```

FILE: GetAll03Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll03Query {
public static TypedQuery<Customer> getAll03(EntityManager em) {
    return em.createQuery("""
        select Customer
        from Customer Customer
        """, Customer.class);
}
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select Customer
from Customer Customer
```

FILE: GetById03Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById03Query {
public static TypedQuery<Customer> getById03(EntityManager em, int Id) {
    return em.createQuery("""
        select Customer
        from Customer Customer
        where Customer.Id = :Id
        """, Customer.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery7.jpql | JpqlQuery
```jpql
select Customer
from Customer Customer
where Customer.Id = :Id
```

FILE: GetBySupportRepIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetBySupportRepIdQuery {
public static TypedQuery<Customer> getBySupportRepId(EntityManager em, int Id) {
    return em.createQuery("""
        select Customer
        from Customer Customer
        where Customer.SupportRepId = :Id
        """, Customer.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery8.jpql | JpqlQuery
```jpql
select Customer
from Customer Customer
where Customer.SupportRepId = :Id
```

FILE: GetAll04Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll04Query {
public static TypedQuery<Employee> getAll04(EntityManager em) {
    return em.createQuery("""
        select Employee
        from Employee Employee
        """, Employee.class);
}
}
```

FILE: JpqlQuery9.jpql | JpqlQuery
```jpql
select Employee
from Employee Employee
```

FILE: GetById04Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById04Query {
public static TypedQuery<Employee> getById04(EntityManager em, int Id) {
    return em.createQuery("""
        select Employee
        from Employee Employee
        where Employee.Id = :Id
        """, Employee.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery10.jpql | JpqlQuery
```jpql
select Employee
from Employee Employee
where Employee.Id = :Id
```

FILE: GetReportsToQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetReportsToQuery {
public static TypedQuery<Employee> getReportsTo(EntityManager em, int Id) {
    return em.createQuery("""
        select Employee
        from Employee Employee
        where Employee.ReportsTo = :Id
        """, Employee.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery11.jpql | JpqlQuery
```jpql
select Employee
from Employee Employee
where Employee.ReportsTo = :Id
```

FILE: GetDirectReportsQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetDirectReportsQuery {
public static TypedQuery<Employee> getDirectReports(EntityManager em, int Id) {
    return em.createQuery("""
        select Employee
        from Employee Employee
        where Employee.ReportsTo = :Id
        """, Employee.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery12.jpql | JpqlQuery
```jpql
select Employee
from Employee Employee
where Employee.ReportsTo = :Id
```

FILE: GetAll05Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll05Query {
public static TypedQuery<Genre> getAll05(EntityManager em) {
    return em.createQuery("""
        select Genre
        from Genre Genre
        """, Genre.class);
}
}
```

FILE: JpqlQuery13.jpql | JpqlQuery
```jpql
select Genre
from Genre Genre
```

FILE: GetById05Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById05Query {
public static TypedQuery<Genre> getById05(EntityManager em, int Id) {
    return em.createQuery("""
        select Genre
        from Genre Genre
        where Genre.Id = :Id
        """, Genre.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery14.jpql | JpqlQuery
```jpql
select Genre
from Genre Genre
where Genre.Id = :Id
```

FILE: GetAll06Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll06Query {
public static TypedQuery<InvoiceLine> getAll06(EntityManager em) {
    return em.createQuery("""
        select InvoiceLine
        from InvoiceLine InvoiceLine
        """, InvoiceLine.class);
}
}
```

FILE: JpqlQuery15.jpql | JpqlQuery
```jpql
select InvoiceLine
from InvoiceLine InvoiceLine
```

FILE: GetById06Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById06Query {
public static TypedQuery<InvoiceLine> getById06(EntityManager em, int Id) {
    return em.createQuery("""
        select InvoiceLine
        from InvoiceLine InvoiceLine
        where InvoiceLine.Id = :Id
        """, InvoiceLine.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery16.jpql | JpqlQuery
```jpql
select InvoiceLine
from InvoiceLine InvoiceLine
where InvoiceLine.Id = :Id
```

FILE: GetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByInvoiceIdQuery {
public static TypedQuery<InvoiceLine> getByInvoiceId(EntityManager em, int Id) {
    return em.createQuery("""
        select InvoiceLine
        from InvoiceLine InvoiceLine
        where InvoiceLine.InvoiceId = :Id
        """, InvoiceLine.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery17.jpql | JpqlQuery
```jpql
select InvoiceLine
from InvoiceLine InvoiceLine
where InvoiceLine.InvoiceId = :Id
```

FILE: GetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByTrackIdQuery {
public static TypedQuery<InvoiceLine> getByTrackId(EntityManager em, int Id) {
    return em.createQuery("""
        select InvoiceLine
        from InvoiceLine InvoiceLine
        where InvoiceLine.TrackId = :Id
        """, InvoiceLine.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery18.jpql | JpqlQuery
```jpql
select InvoiceLine
from InvoiceLine InvoiceLine
where InvoiceLine.TrackId = :Id
```

FILE: GetAll07Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll07Query {
public static TypedQuery<Invoice> getAll07(EntityManager em) {
    return em.createQuery("""
        select Invoice
        from Invoice Invoice
        """, Invoice.class);
}
}
```

FILE: JpqlQuery19.jpql | JpqlQuery
```jpql
select Invoice
from Invoice Invoice
```

FILE: GetById07Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById07Query {
public static TypedQuery<Invoice> getById07(EntityManager em, int Id) {
    return em.createQuery("""
        select Invoice
        from Invoice Invoice
        where Invoice.Id = :Id
        """, Invoice.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery20.jpql | JpqlQuery
```jpql
select Invoice
from Invoice Invoice
where Invoice.Id = :Id
```

FILE: GetByCustomerIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByCustomerIdQuery {
public static TypedQuery<Invoice> getByCustomerId(EntityManager em, int Id) {
    return em.createQuery("""
        select Invoice
        from Invoice Invoice
        where Invoice.CustomerId = :Id
        """, Invoice.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery21.jpql | JpqlQuery
```jpql
select Invoice
from Invoice Invoice
where Invoice.CustomerId = :Id
```

FILE: GetAll08Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll08Query {
public static TypedQuery<MediaType> getAll08(EntityManager em) {
    return em.createQuery("""
        select MediaType
        from MediaType MediaType
        """, MediaType.class);
}
}
```

FILE: JpqlQuery22.jpql | JpqlQuery
```jpql
select MediaType
from MediaType MediaType
```

FILE: GetById08Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById08Query {
public static TypedQuery<MediaType> getById08(EntityManager em, int Id) {
    return em.createQuery("""
        select MediaType
        from MediaType MediaType
        where MediaType.Id = :Id
        """, MediaType.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery23.jpql | JpqlQuery
```jpql
select MediaType
from MediaType MediaType
where MediaType.Id = :Id
```

FILE: GetAll09Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll09Query {
public static TypedQuery<Playlist> getAll09(EntityManager em) {
    return em.createQuery("""
        select Playlist
        from Playlist Playlist
        """, Playlist.class);
}
}
```

FILE: JpqlQuery24.jpql | JpqlQuery
```jpql
select Playlist
from Playlist Playlist
```

FILE: GetById09Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById09Query {
public static TypedQuery<Playlist> getById09(EntityManager em, int Id) {
    return em.createQuery("""
        select Playlist
        from Playlist Playlist
        where Playlist.Id = :Id
        """, Playlist.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery25.jpql | JpqlQuery
```jpql
select Playlist
from Playlist Playlist
where Playlist.Id = :Id
```

FILE: GetTrackByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetTrackByPlaylistIdQuery {
public static Query getTrackByPlaylistId(EntityManager em, int Id) {
    return em.createNativeQuery("""
        SELECT Track.*
        FROM Playlist AS Playlist
        INNER JOIN PlaylistTrack PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId
        INNER JOIN Track Track ON PlaylistTrack.TrackId = Track.Id
        WHERE Playlist.Id = ?1
        """, Track.class)
        .setParameter(1, Id);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT Track.*
FROM Playlist AS Playlist
INNER JOIN PlaylistTrack PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId
INNER JOIN Track Track ON PlaylistTrack.TrackId = Track.Id
WHERE Playlist.Id = @Id
```

FILE: GetByTrackId02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetByTrackId02Query {
public static Query getByTrackId02(EntityManager em, int Id) {
    return em.createQuery("""
        select PL.Id, PL.Name
        from Playlist PL
            join PlaylistTrack PLT on PL.Id = PLT.PlaylistId
        where PLT.TrackId = :Id
        """)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery26.jpql | JpqlQuery
```jpql
select PL.Id, PL.Name
from Playlist PL
    join PlaylistTrack PLT on PL.Id = PLT.PlaylistId
where PLT.TrackId = :Id
```

FILE: GetAll10Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll10Query {
public static TypedQuery<PlaylistTrack> getAll10(EntityManager em) {
    return em.createQuery("""
        select PlaylistTrack
        from PlaylistTrack PlaylistTrack
        """, PlaylistTrack.class);
}
}
```

FILE: JpqlQuery27.jpql | JpqlQuery
```jpql
select PlaylistTrack
from PlaylistTrack PlaylistTrack
```

FILE: GetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByPlaylistIdQuery {
public static TypedQuery<PlaylistTrack> getByPlaylistId(EntityManager em, int Id) {
    return em.createQuery("""
        select PlaylistTrack
        from PlaylistTrack PlaylistTrack
        where PlaylistTrack.PlaylistId = :Id
        """, PlaylistTrack.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery28.jpql | JpqlQuery
```jpql
select PlaylistTrack
from PlaylistTrack PlaylistTrack
where PlaylistTrack.PlaylistId = :Id
```

FILE: GetByTrackId03Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByTrackId03Query {
public static TypedQuery<PlaylistTrack> getByTrackId03(EntityManager em, int Id) {
    return em.createQuery("""
        select PlaylistTrack
        from PlaylistTrack PlaylistTrack
        where PlaylistTrack.TrackId = :Id
        """, PlaylistTrack.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery29.jpql | JpqlQuery
```jpql
select PlaylistTrack
from PlaylistTrack PlaylistTrack
where PlaylistTrack.TrackId = :Id
```

FILE: GetAll11Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll11Query {
public static TypedQuery<Track> getAll11(EntityManager em) {
    return em.createQuery("""
        select Track
        from Track Track
        """, Track.class);
}
}
```

FILE: JpqlQuery30.jpql | JpqlQuery
```jpql
select Track
from Track Track
```

FILE: GetById10Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById10Query {
public static TypedQuery<Track> getById10(EntityManager em, int Id) {
    return em.createQuery("""
        select Track
        from Track Track
        where Track.Id = :Id
        """, Track.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery31.jpql | JpqlQuery
```jpql
select Track
from Track Track
where Track.Id = :Id
```

FILE: GetByInvoiceId02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetByInvoiceId02Query {
public static Query getByInvoiceId02(EntityManager em, int Id) {
    return em.createQuery("""
        select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        from Track T
            join InvoiceLine IL on T.Id = IL.TrackId
        where IL.InvoiceId = :Id
        """)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery32.jpql | JpqlQuery
```jpql
select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
from Track T
    join InvoiceLine IL on T.Id = IL.TrackId
where IL.InvoiceId = :Id
```

FILE: GetByPlaylistId02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetByPlaylistId02Query {
public static Query getByPlaylistId02(EntityManager em, int Id) {
    return em.createQuery("""
        select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        from Track T
            join PlaylistTrack PLT on T.Id = PLT.TrackId
        where PLT.PlaylistId = :Id
        """)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery33.jpql | JpqlQuery
```jpql
select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
from Track T
    join PlaylistTrack PLT on T.Id = PLT.TrackId
where PLT.PlaylistId = :Id
```

FILE: GetByArtistId02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetByArtistId02Query {
public static Query getByArtistId02(EntityManager em, int Id) {
    return em.createQuery("""
        select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        from Track T
            join Chinook.Domain.Entities.Album A on T.AlbumId = A.Id
        where A.Id = :Id
        """)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery34.jpql | JpqlQuery
```jpql
select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
from Track T
    join Chinook.Domain.Entities.Album A on T.AlbumId = A.Id
where A.Id = :Id
```

FILE: GetByAlbumIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByAlbumIdQuery {
public static TypedQuery<Track> getByAlbumId(EntityManager em, int Id) {
    return em.createQuery("""
        select Track
        from Track Track
        where Track.AlbumId = :Id
        """, Track.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery35.jpql | JpqlQuery
```jpql
select Track
from Track Track
where Track.AlbumId = :Id
```

FILE: GetByGenreIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByGenreIdQuery {
public static TypedQuery<Track> getByGenreId(EntityManager em, int Id) {
    return em.createQuery("""
        select Track
        from Track Track
        where Track.GenreId = :Id
        """, Track.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery36.jpql | JpqlQuery
```jpql
select Track
from Track Track
where Track.GenreId = :Id
```

FILE: GetByMediaTypeIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByMediaTypeIdQuery {
public static TypedQuery<Track> getByMediaTypeId(EntityManager em, int Id) {
    return em.createQuery("""
        select Track
        from Track Track
        where Track.MediaTypeId = :Id
        """, Track.class)
        .setParameter("Id", Id);
}
}
```

FILE: JpqlQuery37.jpql | JpqlQuery
```jpql
select Track
from Track Track
where Track.MediaTypeId = :Id
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (Album.Id, unit Album.cs, artifact CSharp): The annotation [Key] on the property 'Id' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistTrackRepository.cs, artifact CSharp): The class 'PlaylistTrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Supplied (Album): Table name 'Album' supplied by the database catalog.",
    "Supplied (Album): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Album.Id): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Length 160 supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album): Primary key (Id) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Artist): Table name 'Artist' supplied by the database catalog.",
    "Supplied (Artist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Artist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Length 120 supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist): Primary key (Id) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Customer): Table name 'Customer' supplied by the database catalog.",
    "Supplied (Customer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Customer.Id): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Length 20 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Length 80 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Length 70 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Length 10 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Length 24 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Length 24 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Length 60 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer): Primary key (Id) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Employee): Table name 'Employee' supplied by the database catalog.",
    "Supplied (Employee): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Employee.Id): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Length 20 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Length 20 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Length 30 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Length 70 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Length 10 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Length 24 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Length 24 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Length 60 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee): Primary key (Id) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Genre): Table name 'Genre' supplied by the database catalog.",
    "Supplied (Genre): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Genre.Id): Database type Integer supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Length 120 supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre): Primary key (Id) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Invoice): Table name 'Invoice' supplied by the database catalog.",
    "Supplied (Invoice): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Invoice.Id): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Length 70 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Length 10 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Database type Decimal supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice): Primary key (Id) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (InvoiceLine): Table name 'InvoiceLine' supplied by the database catalog.",
    "Supplied (InvoiceLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (InvoiceLine.Id): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine): Primary key (Id) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (MediaType): Table name 'MediaType' supplied by the database catalog.",
    "Supplied (MediaType): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (MediaType.Id): Database type Integer supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Length 120 supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType): Primary key (Id) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (Playlist): Table name 'Playlist' supplied by the database catalog.",
    "Supplied (Playlist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Playlist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Length 120 supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist): Primary key (Id) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (PlaylistTrack): Table name 'PlaylistTrack' supplied by the database catalog.",
    "Supplied (PlaylistTrack): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PlaylistTrack.PlaylistId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.PlaylistId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack): Primary key (PlaylistId, TrackId) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (Track): Table name 'Track' supplied by the database catalog.",
    "Supplied (Track): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Track.Id): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Length 200 supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Length 220 supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track): Primary key (Id) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Album.Artist): Foreign key (ArtistId) towards 'Artist' supplied by the database catalog (FK_AlbumArtistId).",
    "Supplied (Customer.SupportRep): Foreign key (SupportRepId) towards 'Employee' supplied by the database catalog (FK_CustomerSupportRepId).",
    "Supplied (Employee.ReportsToNavigation): Foreign key (ReportsTo) towards 'Employee' supplied by the database catalog (FK_EmployeeReportsTo).",
    "Supplied (Invoice.Customer): Foreign key (CustomerId) towards 'Customer' supplied by the database catalog (FK_InvoiceCustomerId).",
    "Supplied (InvoiceLine.Invoice): Foreign key (InvoiceId) towards 'Invoice' supplied by the database catalog (FK_InvoiceLineInvoiceId).",
    "Supplied (InvoiceLine.Track): Foreign key (TrackId) towards 'Track' supplied by the database catalog (FK_InvoiceLineTrackId).",
    "Supplied (PlaylistTrack.Playlist): Foreign key (PlaylistId) towards 'Playlist' supplied by the database catalog (FK_PlaylistTrackPlaylistId).",
    "Supplied (PlaylistTrack.Track): Foreign key (TrackId) towards 'Track' supplied by the database catalog (FK_PlaylistTrackTrackId).",
    "Supplied (Track.Album): Foreign key (AlbumId) towards 'Album' supplied by the database catalog (FK_TrackAlbumId).",
    "Supplied (Track.Genre): Foreign key (GenreId) towards 'Genre' supplied by the database catalog (FK_TrackGenreId).",
    "Supplied (Track.MediaType): Foreign key (MediaTypeId) towards 'MediaType' supplied by the database catalog (FK_TrackMediaTypeId).",
    "Supplied (PlaylistTrack): The whole primary key of '{{schema}}.PlaylistTrack' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Artist.Albums): Inverse one-to-many towards 'Album' over its foreign key (ArtistId) supplied by the database catalog (FK_AlbumArtistId); the source declares the collection, the schema the relation.",
    "Supplied (Employee.Customers): Inverse one-to-many towards 'Customer' over its foreign key (SupportRepId) supplied by the database catalog (FK_CustomerSupportRepId); the source declares the collection, the schema the relation.",
    "Supplied (Customer.Invoices): Inverse one-to-many towards 'Invoice' over its foreign key (CustomerId) supplied by the database catalog (FK_InvoiceCustomerId); the source declares the collection, the schema the relation.",
    "Supplied (Invoice.InvoiceLines): Inverse one-to-many towards 'InvoiceLine' over its foreign key (InvoiceId) supplied by the database catalog (FK_InvoiceLineInvoiceId); the source declares the collection, the schema the relation.",
    "Supplied (Track.InvoiceLines): Inverse one-to-many towards 'InvoiceLine' over its foreign key (TrackId) supplied by the database catalog (FK_InvoiceLineTrackId); the source declares the collection, the schema the relation.",
    "Supplied (Playlist.PlaylistTracks): Inverse one-to-many towards 'PlaylistTrack' over its foreign key (PlaylistId) supplied by the database catalog (FK_PlaylistTrackPlaylistId); the source declares the collection, the schema the relation.",
    "Supplied (Track.PlaylistTracks): Inverse one-to-many towards 'PlaylistTrack' over its foreign key (TrackId) supplied by the database catalog (FK_PlaylistTrackTrackId); the source declares the collection, the schema the relation.",
    "Supplied (Album.Tracks): Inverse one-to-many towards 'Track' over its foreign key (AlbumId) supplied by the database catalog (FK_TrackAlbumId); the source declares the collection, the schema the relation.",
    "Supplied (Genre.Tracks): Inverse one-to-many towards 'Track' over its foreign key (GenreId) supplied by the database catalog (FK_TrackGenreId); the source declares the collection, the schema the relation.",
    "Supplied (MediaType.Tracks): Inverse one-to-many towards 'Track' over its foreign key (MediaTypeId) supplied by the database catalog (FK_TrackMediaTypeId); the source declares the collection, the schema the relation.",
    "Loss (Album): The class Album lists IConvertModel<Album, AlbumApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Album inherits from it - properties, possibly the key - the conversion does not see, and Album is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Artist): The class Artist lists IConvertModel<Artist, ArtistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Artist inherits from it - properties, possibly the key - the conversion does not see, and Artist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Customer): The class Customer lists IConvertModel<Customer, CustomerApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Customer inherits from it - properties, possibly the key - the conversion does not see, and Customer is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Employee): The class Employee lists IConvertModel<Employee, EmployeeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Employee inherits from it - properties, possibly the key - the conversion does not see, and Employee is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Genre): The class Genre lists IConvertModel<Genre, GenreApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Genre inherits from it - properties, possibly the key - the conversion does not see, and Genre is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Invoice): The class Invoice lists IConvertModel<Invoice, InvoiceApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Invoice inherits from it - properties, possibly the key - the conversion does not see, and Invoice is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (InvoiceLine): The class InvoiceLine lists IConvertModel<InvoiceLine, InvoiceLineApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what InvoiceLine inherits from it - properties, possibly the key - the conversion does not see, and InvoiceLine is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (MediaType): The class MediaType lists IConvertModel<MediaType, MediaTypeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what MediaType inherits from it - properties, possibly the key - the conversion does not see, and MediaType is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Playlist): The class Playlist lists IConvertModel<Playlist, PlaylistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Playlist inherits from it - properties, possibly the key - the conversion does not see, and Playlist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PlaylistTrack): The class PlaylistTrack lists IConvertModel<PlaylistTrack, PlaylistTrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PlaylistTrack inherits from it - properties, possibly the key - the conversion does not see, and PlaylistTrack is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Track): The class Track lists IConvertModel<Track, TrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Track inherits from it - properties, possibly the key - the conversion does not see, and Track is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Incompleteness (Employee.InverseReportsToNavigation, artifact JavaEntity): The collection has no relation behind it, so there is nothing to build its mapping from; a bare collection field would be read as a basic column holding the whole collection, so the member is written @Transient and the mapping leaves it unmapped.",
    "Convention (PlaylistTrack, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'PlaylistTrackId' by convention (decision 077).",
    "Fallback (query GetTrackByPlaylistId, unit PlaylistRepository.cs, artifact JavaQuery): Hibernate hands each entity of a result of one entity over once, and the query selects the entity 'Track' alone over the rows of 'Playlist', which it is joined onto, which may repeat its row, so its JPQL would return fewer rows, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
