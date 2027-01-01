FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;

public class Album {
    private int id;
    private String title;
    private int artistId;
    private Artist artist;
    private Set<Track> tracks;

    public Album() {
        this.tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }

    public Artist getArtist() { return artist; }
    public void setArtist(Artist artist) { this.artist = artist; }

    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;

public class Artist {
    private int id;
    private String name;
    private Set<Album> albums;

    public Artist() {
        this.albums = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<Album> getAlbums() { return albums; }
    public void setAlbums(Set<Album> albums) { this.albums = albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;

public class Customer {
    private int id;
    private String firstName;
    private String lastName;
    private String company;
    private String address;
    private String city;
    private String state;
    private String country;
    private String postalCode;
    private String phone;
    private String fax;
    private String email;
    private Integer supportRepId;
    private Employee supportRep;
    private Set<Invoice> invoices;

    public Customer() {
        this.invoices = new HashSet<>();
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

    public Employee getSupportRep() { return supportRep; }
    public void setSupportRep(Employee supportRep) { this.supportRep = supportRep; }

    public Set<Invoice> getInvoices() { return invoices; }
    public void setInvoices(Set<Invoice> invoices) { this.invoices = invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

public class Employee {
    private int id;
    private String lastName;
    private String firstName;
    private String title;
    private Integer reportsTo;
    private LocalDateTime birthDate;
    private LocalDateTime hireDate;
    private String address;
    private String city;
    private String state;
    private String country;
    private String postalCode;
    private String phone;
    private String fax;
    private String email;
    private Employee reportsToNavigation;
    private Set<Customer> customers;
    private Set<Employee> inverseReportsToNavigation;

    public Employee() {
        this.customers = new HashSet<>();
        this.inverseReportsToNavigation = new HashSet<>();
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

    public Employee getReportsToNavigation() { return reportsToNavigation; }
    public void setReportsToNavigation(Employee reportsToNavigation) { this.reportsToNavigation = reportsToNavigation; }

    public Set<Customer> getCustomers() { return customers; }
    public void setCustomers(Set<Customer> customers) { this.customers = customers; }

    public Set<Employee> getInverseReportsToNavigation() { return inverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) { this.inverseReportsToNavigation = inverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;

public class Genre {
    private int id;
    private String name;
    private Set<Track> tracks;

    public Genre() {
        this.tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

public class Invoice {
    private int id;
    private int customerId;
    private LocalDateTime invoiceDate;
    private String billingAddress;
    private String billingCity;
    private String billingState;
    private String billingCountry;
    private String billingPostalCode;
    private BigDecimal total;
    private Customer customer;
    private Set<InvoiceLine> invoiceLines;

    public Invoice() {
        this.invoiceLines = new HashSet<>();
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

    public Customer getCustomer() { return customer; }
    public void setCustomer(Customer customer) { this.customer = customer; }

    public Set<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {
    private int id;
    private int invoiceId;
    private int trackId;
    private BigDecimal unitPrice;
    private int quantity;
    private Invoice invoice;
    private Track track;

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

    public Invoice getInvoice() { return invoice; }
    public void setInvoice(Invoice invoice) { this.invoice = invoice; }

    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;

public class MediaType {
    private int id;
    private String name;
    private Set<Track> tracks;

    public MediaType() {
        this.tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.HashSet;
import java.util.Set;

public class Playlist {
    private int id;
    private String name;
    private Set<PlaylistTrack> playlistTracks;

    public Playlist() {
        this.playlistTracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;
    private Playlist playlist;
    private Track track;

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }

    public Playlist getPlaylist() { return playlist; }
    public void setPlaylist(Playlist playlist) { this.playlist = playlist; }

    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;

public class Track {
    private int id;
    private String name;
    private Integer albumId;
    private int mediaTypeId;
    private Integer genreId;
    private String composer;
    private int milliseconds;
    private Integer bytes;
    private BigDecimal unitPrice;
    private Album album;
    private Genre genre;
    private MediaType mediaType;
    private Set<InvoiceLine> invoiceLines;
    private Set<PlaylistTrack> playlistTracks;

    public Track() {
        this.invoiceLines = new HashSet<>();
        this.playlistTracks = new HashSet<>();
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

    public Album getAlbum() { return album; }
    public void setAlbum(Album album) { this.album = album; }

    public Genre getGenre() { return genre; }
    public void setGenre(Genre genre) { this.genre = genre; }

    public MediaType getMediaType() { return mediaType; }
    public void setMediaType(MediaType mediaType) { this.mediaType = mediaType; }

    public Set<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }

    public Set<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: AlbumGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
        Select * From {{schema}}.Album
    </select>
</mapper>
```

FILE: AlbumGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Album">
        Select * From {{schema}}.Album WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: AlbumGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumGetByArtistId">
    <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
        Select * From {{schema}}.Album WHERE ArtistId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: ArtistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
        Select * From {{schema}}.Artist
    </select>
</mapper>
```

FILE: ArtistGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
        Select * From {{schema}}.Artist WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: CustomerGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
        Select * From {{schema}}.Customer
    </select>
</mapper>
```

FILE: CustomerGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
        Select * From {{schema}}.Customer WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: CustomerGetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerGetBySupportRepId">
    <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
        Select * From {{schema}}.Customer WHERE SupportRepId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: EmployeeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
        Select * From {{schema}}.Employee
    </select>
</mapper>
```

FILE: EmployeeGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
        Select * From {{schema}}.Employee WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: EmployeeGetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetReportsTo">
    <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
        Select Top 1 * From {{schema}}.Employee WHERE ReportsTo = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: EmployeeGetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetDirectReports">
    <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
        Select * From {{schema}}.Employee WHERE ReportsTo = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: GenreGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
        Select * From {{schema}}.Genre
    </select>
</mapper>
```

FILE: GenreGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
        Select * From {{schema}}.Genre WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: InvoiceGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
        Select * From {{schema}}.Invoice
    </select>
</mapper>
```

FILE: InvoiceGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
        Select * From {{schema}}.Invoice WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: InvoiceGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceGetByCustomerId">
    <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
        Select * From {{schema}}.Invoice WHERE CustomerId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: InvoiceLineGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
        Select * From {{schema}}.InvoiceLine
    </select>
</mapper>
```

FILE: InvoiceLineGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
        Select * From {{schema}}.InvoiceLine WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
        Select * From {{schema}}.InvoiceLine WHERE InvoiceId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: InvoiceLineGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetByTrackId">
    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
        Select * From {{schema}}.InvoiceLine WHERE TrackId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: MediaTypeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
        Select * From {{schema}}.MediaType
    </select>
</mapper>
```

FILE: MediaTypeGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
        Select * From {{schema}}.MediaType WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: PlaylistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
        Select * From {{schema}}.Playlist
    </select>
</mapper>
```

FILE: PlaylistGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
        Select * From {{schema}}.Playlist WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: PlaylistGetTrackByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetTrackByPlaylistId">
    <select id="GetTrackByPlaylistId" resultType="Chinook.Domain.Entities.Track">
        SELECT Track.* FROM {{schema}}.Playlist INNER JOIN {{schema}}.PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN {{schema}}.Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: PlaylistGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetByTrackId">
    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
        SELECT PL.Id, PL.Name FROM {{schema}}.Playlist AS PL INNER JOIN {{schema}}.PlaylistTrack PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: PlaylistTrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.PlaylistTrack">
        Select * From {{schema}}.PlaylistTrack
    </select>
</mapper>
```

FILE: PlaylistTrackGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackGetByPlaylistId">
    <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.PlaylistTrack">
        Select * From {{schema}}.PlaylistTrack WHERE PlaylistId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackGetByTrackId">
    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.PlaylistTrack">
        Select * From {{schema}}.PlaylistTrack WHERE TrackId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: TrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetAll">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
        Select * From {{schema}}.Track
    </select>
</mapper>
```

FILE: TrackGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetById">
    <select id="GetById" resultType="Chinook.Domain.Entities.Track">
        Select * From {{schema}}.Track WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: TrackGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: TrackGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByPlaylistId">
    <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: TrackGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByArtistId">
    <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id WHERE A.Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: TrackGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByAlbumId">
    <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
        Select * From {{schema}}.Track WHERE AlbumId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: TrackGetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByGenreId">
    <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
        Select * From {{schema}}.Track WHERE GenreId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: TrackGetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByMediaTypeId">
    <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
        Select * From {{schema}}.Track WHERE MediaTypeId = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface AlbumGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface ArtistGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface CustomerGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface EmployeeGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GenreGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceLineGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface MediaTypeGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetTrackByPlaylistId {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistTrackGetAll {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByPlaylistId {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByTrackId {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface TrackGetAll {
    List<Track> GetAll();
}
```

FILE: TrackGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java package is Chinook.Domain.Entities, the namespace of the input entities, used for every Java file; the literal Shop example was not used.",
    "Each query becomes one mapper named <Entity><Method> (e.g. AlbumGetAll), with the XML file and the interface file of that name; the XML namespace and the interface name match, and the statement id is the repository method name.",
    "Dapper's single-row calls are returned as List<T> because the mapper contract fixes the return type. Primary-key lookups return at most one row, so their SQL is unchanged.",
    "EmployeeGetReportsTo used QueryFirstOrDefault on a non-unique column; it is translated with SELECT TOP 1 to return the first row only, as Dapper did. Which row is first is not defined by the input (no ORDER BY), so the choice follows the server's plan as in the original.",
    "Invoice.GetByEmployeeId throws NotImplementedException and runs no query, so it has no mapper.",
    "Invoice.GetAll used a second, unopened connection in the input; the translation is a single query returning the same rows.",
    "TrackRepository.GetByArtistId joins Album and filters on A.Id, as the input does; the method name suggests an artist filter, but the SQL was kept unchanged.",
    "Column types are assumed from the Chinook schema: int and int NULL for ids and foreign keys, nvarchar for text, datetime for DateTime, decimal for decimal. Dates map to java.time.LocalDateTime, decimals to BigDecimal, nullable ints to Integer, and non-nullable ints to primitive int.",
    "Every parameter is written #{name,jdbcType=INTEGER}, so null values (e.g. AlbumGetById with Integer id) bind as INTEGER and not as OTHER; comparisons with NULL yield no rows, as in Dapper.",
    "Schema placeholder {{schema}} is written before every table name in the SQL text; column qualifiers use the unqualified table name or alias, which T-SQL accepts for a table referenced as schema.table.",
    "Navigation properties (for example Album.Artist, Album.Tracks) are kept as fields with Set or single-entity types, initialized to HashSet as in the input constructors; no query maps them, and MyBatis auto-mapping ignores them because no column has their names.",
    "The Convert and ConvertAsync methods, the IConvertModel interface and the ApiModel types are not translated because their sources were not supplied and they are not data access.",
    "Domain classes have no annotations, as required; [Key] in Album is not translated. Classes are public, one per file, with getters and setters and no Lombok or other generation.",
    "The mapper documents declare the standard MyBatis 3.0 mapper DTD public identifier; the system identifier is the standard URL, which MyBatis resolves from its own classpath.",
    "Parameter names in the SQL (@id, @Id, and the anonymous-object property id) match the Java parameter name id in each mapper method via @Param.",
    "No tool, web source, file, memory, custom instruction or project was used."
  ]
}
```