FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Album {
    private int id;
    private String title;
    private int artistId;
    private Artist artist;
    private Collection<Track> tracks = new HashSet<>();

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

import java.util.Collection;
import java.util.HashSet;

public class Artist {
    private int id;
    private String name;
    private Collection<Album> albums = new HashSet<>();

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

import java.util.Collection;
import java.util.HashSet;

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
    private Collection<Invoice> invoices = new HashSet<>();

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

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<Customer> customers = new HashSet<>();
    private Collection<Employee> inverseReportsToNavigation = new HashSet<>();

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

import java.util.Collection;
import java.util.HashSet;

public class Genre {
    private int id;
    private String name;
    private Collection<Track> tracks = new HashSet<>();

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

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<InvoiceLine> invoiceLines = new HashSet<>();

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

import java.math.BigDecimal;

public class InvoiceLine {
    private int id;
    private int invoiceId;
    private int trackId;
    private BigDecimal unitPrice;
    private int quantity;
    private Invoice invoice;
    private Track track;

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

import java.util.Collection;
import java.util.HashSet;

public class MediaType {
    private int id;
    private String name;
    private Collection<Track> tracks = new HashSet<>();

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

import java.util.Collection;
import java.util.HashSet;

public class Playlist {
    private int id;
    private String name;
    private Collection<PlaylistTrack> playlistTracks = new HashSet<>();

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

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;
    private Playlist playlist;
    private Track track;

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

import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<InvoiceLine> invoiceLines = new HashSet<>();
    private Collection<PlaylistTrack> playlistTracks = new HashSet<>();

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

FILE: AlbumGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
        SELECT * FROM [{{schema}}].[Album]
    </select>
</mapper>
```

FILE: AlbumGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface AlbumGetAllMapper {
    List<Album> GetAll();
}
```

FILE: AlbumGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Album">
        SELECT * FROM [{{schema}}].[Album] WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: AlbumGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByIdMapper {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
        SELECT * FROM [{{schema}}].[Album] WHERE ArtistId = #{id}
    </select>
</mapper>
```

FILE: AlbumGetByArtistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistIdMapper {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
        SELECT * FROM [{{schema}}].[Artist]
    </select>
</mapper>
```

FILE: ArtistGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface ArtistGetAllMapper {
    List<Artist> GetAll();
}
```

FILE: ArtistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
        SELECT * FROM [{{schema}}].[Artist] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: ArtistGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetByIdMapper {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
        SELECT * FROM [{{schema}}].[Customer]
    </select>
</mapper>
```

FILE: CustomerGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface CustomerGetAllMapper {
    List<Customer> GetAll();
}
```

FILE: CustomerGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
        SELECT * FROM [{{schema}}].[Customer] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: CustomerGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetByIdMapper {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerGetBySupportRepIdMapper">
    <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
        SELECT * FROM [{{schema}}].[Customer] WHERE SupportRepId = #{id}
    </select>
</mapper>
```

FILE: CustomerGetBySupportRepIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepIdMapper {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
        SELECT * FROM [{{schema}}].[Employee]
    </select>
</mapper>
```

FILE: EmployeeGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface EmployeeGetAllMapper {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
        SELECT * FROM [{{schema}}].[Employee] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetByIdMapper {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetReportsToMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetReportsToMapper">
    <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
        SELECT TOP (1) * FROM [{{schema}}].[Employee] WHERE ReportsTo = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetReportsToMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsToMapper {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReportsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeGetDirectReportsMapper">
    <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
        SELECT * FROM [{{schema}}].[Employee] WHERE ReportsTo = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetDirectReportsMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReportsMapper {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
        SELECT * FROM [{{schema}}].[Genre]
    </select>
</mapper>
```

FILE: GenreGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GenreGetAllMapper {
    List<Genre> GetAll();
}
```

FILE: GenreGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
        SELECT * FROM [{{schema}}].[Genre] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: GenreGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetByIdMapper {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT * FROM [{{schema}}].[InvoiceLine]
    </select>
</mapper>
```

FILE: InvoiceLineGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceLineGetAllMapper {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT * FROM [{{schema}}].[InvoiceLine] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByIdMapper {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT * FROM [{{schema}}].[InvoiceLine] WHERE InvoiceId = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceIdMapper {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT * FROM [{{schema}}].[InvoiceLine] WHERE TrackId = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByTrackIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackIdMapper {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
        SELECT * FROM [{{schema}}].[Invoice]
    </select>
</mapper>
```

FILE: InvoiceGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceGetAllMapper {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
        SELECT * FROM [{{schema}}].[Invoice] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByIdMapper {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceGetByCustomerIdMapper">
    <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
        SELECT * FROM [{{schema}}].[Invoice] WHERE CustomerId = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByCustomerIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerIdMapper {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
        SELECT * FROM [{{schema}}].[MediaType]
    </select>
</mapper>
```

FILE: MediaTypeGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface MediaTypeGetAllMapper {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
        SELECT * FROM [{{schema}}].[MediaType] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: MediaTypeGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetByIdMapper {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
        SELECT * FROM [{{schema}}].[Playlist]
    </select>
</mapper>
```

FILE: PlaylistGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistGetAllMapper {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
        SELECT * FROM [{{schema}}].[Playlist] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByIdMapper {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetTrackByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetTrackByPlaylistIdMapper">
    <select id="GetTrackByPlaylistId" resultType="Chinook.Domain.Entities.Track">
        SELECT Track.*
        FROM [{{schema}}].[Playlist] AS Playlist
        INNER JOIN [{{schema}}].[PlaylistTrack] AS PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId
        INNER JOIN [{{schema}}].[Track] AS Track ON PlaylistTrack.TrackId = Track.Id
        WHERE Playlist.Id = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetTrackByPlaylistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetTrackByPlaylistIdMapper {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
        SELECT PL.Id, PL.Name
        FROM [{{schema}}].[Playlist] AS PL
        INNER JOIN [{{schema}}].[PlaylistTrack] AS PLT ON PL.Id = PLT.PlaylistId
        WHERE PLT.TrackId = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetByTrackIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackIdMapper {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.PlaylistTrack">
        SELECT * FROM [{{schema}}].[PlaylistTrack]
    </select>
</mapper>
```

FILE: PlaylistTrackGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistTrackGetAllMapper {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackGetByPlaylistIdMapper">
    <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.PlaylistTrack">
        SELECT * FROM [{{schema}}].[PlaylistTrack] WHERE PlaylistId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByPlaylistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByPlaylistIdMapper {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.PlaylistTrack">
        SELECT * FROM [{{schema}}].[PlaylistTrack] WHERE TrackId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByTrackIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByTrackIdMapper {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetAllMapper">
    <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
        SELECT * FROM [{{schema}}].[Track]
    </select>
</mapper>
```

FILE: TrackGetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface TrackGetAllMapper {
    List<Track> GetAll();
}
```

FILE: TrackGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByIdMapper">
    <select id="GetById" resultType="Chinook.Domain.Entities.Track">
        SELECT * FROM [{{schema}}].[Track] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: TrackGetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByIdMapper {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM [{{schema}}].[Track] AS T
        INNER JOIN [{{schema}}].[InvoiceLine] AS IL ON T.Id = IL.TrackId
        WHERE IL.InvoiceId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByInvoiceIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceIdMapper {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByPlaylistIdMapper">
    <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM [{{schema}}].[Track] AS T
        INNER JOIN [{{schema}}].[PlaylistTrack] AS PLT ON T.Id = PLT.TrackId
        WHERE PLT.PlaylistId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByPlaylistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistIdMapper {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM [{{schema}}].[Track] AS T
        INNER JOIN [{{schema}}].[Album] AS A ON T.AlbumId = A.Id
        WHERE A.Id = #{id}
    </select>
</mapper>
```

FILE: TrackGetByArtistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistIdMapper {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByAlbumIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByAlbumIdMapper">
    <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
        SELECT * FROM [{{schema}}].[Track] WHERE AlbumId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByAlbumIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumIdMapper {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByGenreIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByGenreIdMapper">
    <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
        SELECT * FROM [{{schema}}].[Track] WHERE GenreId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByGenreIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreIdMapper {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackGetByMediaTypeIdMapper">
    <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
        SELECT * FROM [{{schema}}].[Track] WHERE MediaTypeId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByMediaTypeIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeIdMapper {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the e-mail address of the user's account; it was ignored and not used in the translation.",
    "The interface supplied a description of the environment (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (agent identity, handling of time estimates and of downloaded files); they had no influence on the translation."
  ],
  "assumptions": [
    "The package of all classes and mapper interfaces is Chinook.Domain.Entities, the namespace of the input's entity classes; the repository namespace Chinook.DataDapper.Repositories is not used, because the interfaces must stand in the package of the domain classes.",
    "Because several repositories have queries of the same name and each query needs a mapper of its own, each mapper is named <repository without 'Repository'><query name>Mapper, for example AlbumRepository.GetAll becomes AlbumGetAllMapper. The method and statement id keep the exact name of the source query, including the upper-case first letter.",
    "Property names follow the JavaBean convention (Id becomes the field id with getId/setId). MyBatis auto-mapping matches column names to properties without regard to case, so no result map is needed.",
    "The source writes the placeholder as @Id but passes a member named id, which Dapper matches without regard to case. MyBatis parameter names are case-sensitive, so the parameter is id everywhere.",
    "AlbumRepository.GetById takes int?, so its parameter is Integer, and jdbcType=INTEGER is given so that a null value is bound as a typed NULL and returns no rows, as in the source.",
    "Queries that use QueryFirstOrDefault return a List with at most one row, and an empty list stands for the source's null. The GetById queries filter on the primary key and need no limit.",
    "EmployeeRepository.GetReportsTo reads only the first row of a filter that can match several rows, so TOP (1) was added. The source has no ORDER BY, so which row is first is not defined there either; no ordering was added.",
    "TrackRepository.GetByArtistId filters on the album id (A.Id) and not on the artist id. This looks like an error in the source, but it was kept so that the same rows are returned.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no SQL, so no mapper was written for it.",
    "Convert, ConvertAsync and the interface IConvertModel were left out: they are not data access, and the ApiModel types they need are not part of the input.",
    "Navigation properties and collections were kept as plain properties. No query of the source fills them, so they stay null or empty. ICollection<T> initialised with HashSet<T> became java.util.Collection initialised with java.util.HashSet.",
    "Types: int became int, int? became Integer, decimal became java.math.BigDecimal, DateTime and DateTime? became java.time.LocalDateTime, string became String.",
    "The repositories' connection handling, constructors, Dispose methods and asynchronous signatures were not translated, because the caller supplies sessions and the mapper methods are synchronous.",
    "Every table is written as [{{schema}}].[Table]. In GetTrackByPlaylistId the tables were given aliases equal to their names so that the column references stay valid; the case of a few column names (TrackID, InvoiceID, PlayListId) was aligned with the table definitions.",
    "The code was neither compiled nor run."
  ]
}
```