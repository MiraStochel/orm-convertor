FILE: Album.java | JavaEntity

```java
package Shop;

import java.util.List;

public class Album {

    private Integer id;

    private String title;

    private Integer artistId;

    private Artist artist;

    private List<Track> tracks;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getArtistId() {
        return artistId;
    }

    public void setArtistId(Integer artistId) {
        this.artistId = artistId;
    }

    public Artist getArtist() {
        return artist;
    }

    public void setArtist(Artist artist) {
        this.artist = artist;
    }

    public List<Track> getTracks() {
        return tracks;
    }

    public void setTracks(List<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Artist.java | JavaEntity

```java
package Shop;

import java.util.List;

public class Artist {

    private Integer id;

    private String name;

    private List<Album> albums;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Album> getAlbums() {
        return albums;
    }

    public void setAlbums(List<Album> albums) {
        this.albums = albums;
    }
}
```

FILE: Customer.java | JavaEntity

```java
package Shop;

import java.util.List;

public class Customer {

    private Integer id;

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

    private List<Invoice> invoices;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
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

    public List<Invoice> getInvoices() {
        return invoices;
    }

    public void setInvoices(List<Invoice> invoices) {
        this.invoices = invoices;
    }
}
```

FILE: Employee.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class Employee {

    private Integer id;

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

    private List<Customer> customers;

    private List<Employee> inverseReportsToNavigation;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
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

    public List<Customer> getCustomers() {
        return customers;
    }

    public void setCustomers(List<Customer> customers) {
        this.customers = customers;
    }

    public List<Employee> getInverseReportsToNavigation() {
        return inverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(List<Employee> inverseReportsToNavigation) {
        this.inverseReportsToNavigation = inverseReportsToNavigation;
    }
}
```

FILE: Genre.java | JavaEntity

```java
package Shop;

import java.util.List;

public class Genre {

    private Integer id;

    private String name;

    private List<Track> tracks;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Track> getTracks() {
        return tracks;
    }

    public void setTracks(List<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Invoice.java | JavaEntity

```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class Invoice {

    private Integer id;

    private Integer customerId;

    private LocalDateTime invoiceDate;

    private String billingAddress;

    private String billingCity;

    private String billingState;

    private String billingCountry;

    private String billingPostalCode;

    private BigDecimal total;

    private Customer customer;

    private List<InvoiceLine> invoiceLines;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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

    public List<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }
}
```

FILE: InvoiceLine.java | JavaEntity

```java
package Shop;

import java.math.BigDecimal;

public class InvoiceLine {

    private Integer id;

    private Integer invoiceId;

    private Integer trackId;

    private BigDecimal unitPrice;

    private Integer quantity;

    private Invoice invoice;

    private Track track;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public Integer getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(Integer invoiceId) {
        this.invoiceId = invoiceId;
    }

    public Integer getTrackId() {
        return trackId;
    }

    public void setTrackId(Integer trackId) {
        this.trackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer quantity) {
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
package Shop;

import java.util.List;

public class MediaType {

    private Integer id;

    private String name;

    private List<Track> tracks;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Track> getTracks() {
        return tracks;
    }

    public void setTracks(List<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Playlist.java | JavaEntity

```java
package Shop;

import java.util.List;

public class Playlist {

    private Integer id;

    private String name;

    private List<PlaylistTrack> playlistTracks;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity

```java
package Shop;

public class PlaylistTrack {

    private Integer playlistId;

    private Integer trackId;

    private Playlist playlist;

    private Track track;

    public Integer getPlaylistId() {
        return playlistId;
    }

    public void setPlaylistId(Integer playlistId) {
        this.playlistId = playlistId;
    }

    public Integer getTrackId() {
        return trackId;
    }

    public void setTrackId(Integer trackId) {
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
package Shop;

import java.math.BigDecimal;
import java.util.List;

public class Track {

    private Integer id;

    private String name;

    private Integer albumId;

    private Integer mediaTypeId;

    private Integer genreId;

    private String composer;

    private Integer milliseconds;

    private Integer bytes;

    private BigDecimal unitPrice;

    private Album album;

    private Genre genre;

    private MediaType mediaType;

    private List<InvoiceLine> invoiceLines;

    private List<PlaylistTrack> playlistTracks;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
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

    public Integer getMediaTypeId() {
        return mediaTypeId;
    }

    public void setMediaTypeId(Integer mediaTypeId) {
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

    public Integer getMilliseconds() {
        return milliseconds;
    }

    public void setMilliseconds(Integer milliseconds) {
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

    public List<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
    }
}
```

FILE: AlbumGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAll">
    <select id="GetAll" resultType="Shop.Album">
        Select * From {{schema}}.[Album]
    </select>
</mapper>
```

FILE: AlbumGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface AlbumGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetById">
    <select id="GetById" resultType="Shop.Album">
        Select * From {{schema}}.[Album] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: AlbumGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetByArtistId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistId">
    <select id="GetByArtistId" resultType="Shop.Album">
        Select * From {{schema}}.[Album] WHERE ArtistId = #{id}
    </select>
</mapper>
```

FILE: AlbumGetByArtistId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistId {
    List<Album> GetByArtistId(@Param("id") Integer id);
}
```

FILE: ArtistGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAll">
    <select id="GetAll" resultType="Shop.Artist">
        Select * From {{schema}}.[Artist]
    </select>
</mapper>
```

FILE: ArtistGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface ArtistGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetById">
    <select id="GetById" resultType="Shop.Artist">
        Select * From {{schema}}.[Artist] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: ArtistGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetById {
    List<Artist> GetById(@Param("id") Integer id);
}
```

FILE: CustomerGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAll">
    <select id="GetAll" resultType="Shop.Customer">
        Select * From {{schema}}.[Customer]
    </select>
</mapper>
```

FILE: CustomerGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface CustomerGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetById">
    <select id="GetById" resultType="Shop.Customer">
        Select * From {{schema}}.[Customer] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: CustomerGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetById {
    List<Customer> GetById(@Param("id") Integer id);
}
```

FILE: CustomerGetBySupportRepId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepId">
    <select id="GetBySupportRepId" resultType="Shop.Customer">
        Select * From {{schema}}.[Customer] WHERE SupportRepId = #{id}
    </select>
</mapper>
```

FILE: CustomerGetBySupportRepId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") Integer id);
}
```

FILE: EmployeeGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAll">
    <select id="GetAll" resultType="Shop.Employee">
        Select * From {{schema}}.[Employee]
    </select>
</mapper>
```

FILE: EmployeeGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface EmployeeGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetById">
    <select id="GetById" resultType="Shop.Employee">
        Select * From {{schema}}.[Employee] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetById {
    List<Employee> GetById(@Param("id") Integer id);
}
```

FILE: EmployeeGetReportsTo.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsTo">
    <select id="GetReportsTo" resultType="Shop.Employee">
        Select * From {{schema}}.[Employee] WHERE ReportsTo = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetReportsTo.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") Integer id);
}
```

FILE: EmployeeGetDirectReports.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReports">
    <select id="GetDirectReports" resultType="Shop.Employee">
        Select * From {{schema}}.[Employee] WHERE ReportsTo = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetDirectReports.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") Integer id);
}
```

FILE: GenreGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAll">
    <select id="GetAll" resultType="Shop.Genre">
        Select * From {{schema}}.[Genre]
    </select>
</mapper>
```

FILE: GenreGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface GenreGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetById">
    <select id="GetById" resultType="Shop.Genre">
        Select * From {{schema}}.[Genre] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: GenreGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetById {
    List<Genre> GetById(@Param("id") Integer id);
}
```

FILE: InvoiceLineGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAll">
    <select id="GetAll" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.[InvoiceLine]
    </select>
</mapper>
```

FILE: InvoiceLineGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface InvoiceLineGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetById">
    <select id="GetById" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.[InvoiceLine] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetById {
    List<InvoiceLine> GetById(@Param("id") Integer id);
}
```

FILE: InvoiceLineGetByInvoiceId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.[InvoiceLine] WHERE InvoiceId = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") Integer id);
}
```

FILE: InvoiceLineGetByTrackId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.[InvoiceLine] WHERE TrackId = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") Integer id);
}
```

FILE: InvoiceGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAll">
    <select id="GetAll" resultType="Shop.Invoice">
        Select * From {{schema}}.[Invoice]
    </select>
</mapper>
```

FILE: InvoiceGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface InvoiceGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetById">
    <select id="GetById" resultType="Shop.Invoice">
        Select * From {{schema}}.[Invoice] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetById {
    List<Invoice> GetById(@Param("id") Integer id);
}
```

FILE: InvoiceGetByCustomerId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerId">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        Select * From {{schema}}.[Invoice] WHERE CustomerId = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByCustomerId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") Integer id);
}
```

FILE: MediaTypeGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAll">
    <select id="GetAll" resultType="Shop.MediaType">
        Select * From {{schema}}.[MediaType]
    </select>
</mapper>
```

FILE: MediaTypeGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface MediaTypeGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetById">
    <select id="GetById" resultType="Shop.MediaType">
        Select * From {{schema}}.[MediaType] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: MediaTypeGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetById {
    List<MediaType> GetById(@Param("id") Integer id);
}
```

FILE: PlaylistGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAll">
    <select id="GetAll" resultType="Shop.Playlist">
        Select * From {{schema}}.[Playlist]
    </select>
</mapper>
```

FILE: PlaylistGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface PlaylistGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetById">
    <select id="GetById" resultType="Shop.Playlist">
        Select * From {{schema}}.[Playlist] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetById {
    List<Playlist> GetById(@Param("id") Integer id);
}
```

FILE: PlaylistGetTrackByPlaylistId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetTrackByPlaylistId">
    <select id="GetTrackByPlaylistId" resultType="Shop.Track">
        SELECT Track.* FROM {{schema}}.[Playlist] INNER JOIN {{schema}}.[PlaylistTrack] ON {{schema}}.[Playlist].Id = {{schema}}.[PlaylistTrack].PlaylistId INNER JOIN {{schema}}.[Track] ON {{schema}}.[PlaylistTrack].TrackId = {{schema}}.[Track].Id WHERE {{schema}}.[Playlist].Id = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetTrackByPlaylistId {
    List<Track> GetTrackByPlaylistId(@Param("id") Integer id);
}
```

FILE: PlaylistGetByTrackId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT PL.Id, PL.Name FROM {{schema}}.[Playlist] AS PL INNER JOIN {{schema}}.[PlaylistTrack] PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetByTrackId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") Integer id);
}
```

FILE: PlaylistTrackGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetAll">
    <select id="GetAll" resultType="Shop.PlaylistTrack">
        Select * From {{schema}}.[PlaylistTrack]
    </select>
</mapper>
```

FILE: PlaylistTrackGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface PlaylistTrackGetAll {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackGetByPlaylistId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByPlaylistId">
    <select id="GetByPlaylistId" resultType="Shop.PlaylistTrack">
        Select * From {{schema}}.[PlaylistTrack] WHERE PlaylistId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByPlaylistId {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") Integer id);
}
```

FILE: PlaylistTrackGetByTrackId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.PlaylistTrack">
        Select * From {{schema}}.[PlaylistTrack] WHERE TrackId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByTrackId {
    List<PlaylistTrack> GetByTrackId(@Param("id") Integer id);
}
```

FILE: TrackGetAll.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAll">
    <select id="GetAll" resultType="Shop.Track">
        Select * From {{schema}}.[Track]
    </select>
</mapper>
```

FILE: TrackGetAll.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface TrackGetAll {
    List<Track> GetAll();
}
```

FILE: TrackGetById.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetById">
    <select id="GetById" resultType="Shop.Track">
        Select * From {{schema}}.[Track] WHERE Id = #{id}
    </select>
</mapper>
```

FILE: TrackGetById.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetById {
    List<Track> GetById(@Param("id") Integer id);
}
```

FILE: TrackGetByInvoiceId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.[Track] AS T INNER JOIN {{schema}}.[InvoiceLine] AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id}
    </select>
</mapper>
```

FILE: TrackGetByInvoiceId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") Integer id);
}
```

FILE: TrackGetByPlaylistId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistId">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.[Track] AS T INNER JOIN {{schema}}.[PlaylistTrack] AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByPlaylistId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") Integer id);
}
```

FILE: TrackGetByArtistId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistId">
    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.[Track] AS T INNER JOIN {{schema}}.[Album] AS A ON T.AlbumId = A.Id WHERE A.Id = #{id}
    </select>
</mapper>
```

FILE: TrackGetByArtistId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistId {
    List<Track> GetByArtistId(@Param("id") Integer id);
}
```

FILE: TrackGetByAlbumId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumId">
    <select id="GetByAlbumId" resultType="Shop.Track">
        Select * From {{schema}}.[Track] WHERE AlbumId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByAlbumId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") Integer id);
}
```

FILE: TrackGetByGenreId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreId">
    <select id="GetByGenreId" resultType="Shop.Track">
        Select * From {{schema}}.[Track] WHERE GenreId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByGenreId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreId {
    List<Track> GetByGenreId(@Param("id") Integer id);
}
```

FILE: TrackGetByMediaTypeId.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeId">
    <select id="GetByMediaTypeId" resultType="Shop.Track">
        Select * From {{schema}}.[Track] WHERE MediaTypeId = #{id}
    </select>
</mapper>
```

FILE: TrackGetByMediaTypeId.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") Integer id);
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.1 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has no namespace for the mapper layer, so the required package Shop is used for the domain classes, the mapper interfaces and the mapper namespaces.",
    "The instruction 'one mapper document per query' and 'one mapper interface per query' was read literally: every source query became its own mapper document plus its own mapper interface, each holding exactly one method and one <select>. Because a namespace is unique per mapper, each mapper was named <Entity><Method> (e.g. AlbumGetById) and the file, the interface, the namespace and the <select id> were derived from the repository name and the query name of the input.",
    "Query names and parameter names were kept as the input has them: the methods are GetAll, GetById, GetByArtistId, GetBySupportRepId, GetReportsTo, GetDirectReports, GetByInvoiceId, GetByTrackId, GetByCustomerId, GetTrackByPlaylistId, GetByPlaylistId, GetByAlbumId, GetByGenreId, GetByMediaTypeId, and every parameter is named id (the name of the anonymous object property in the C# sources), even where the T-SQL text wrote @Id - the placeholder is #{id}, bound to @Param(\"id\").",
    "Per the required method shape every method returns List<TRow>; the Dapper QueryFirstOrDefault / QueryFirstOrDefaultAsync calls translate to the same SQL and return a list of at most one row, the caller taking the first element.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and issues no SQL, so it has no translation; no mapper was invented for it.",
    "The IConvertModel Convert()/ConvertAsync() members and the *ApiModel types carry no persistence meaning and no query, so they were not translated.",
    "Property names of the entity classes were written in Java camelCase (artistId, firstName, ...); MyBatis auto-mapping matches columns case-insensitively, so ArtistId still binds to artistId with mapUnderscoreToCamelCase = false.",
    "The navigation properties of the entities were kept as plain fields with getter and setter (Artist artist, List<Track> tracks, Employee reportsToNavigation, ...) so the class shape is preserved; no <association>/<collection> or nested result map was added, because no input query selects columns of a related table and Dapper did not populate those navigations either.",
    "Type mapping chosen: int/int? -> Integer (nullable and non-nullable alike, so null reads never fail), decimal -> java.math.BigDecimal for NUMERIC(10,2), DATETIME -> java.time.LocalDateTime (read by the MyBatis LocalDateTime type handler through the SQL Server driver), ICollection<T> -> java.util.List<T>, string -> String.",
    "Every table reference in every SQL text is qualified with {{schema}} and bracket-quoted, e.g. {{schema}}.[Album], {{schema}}.[PlaylistTrack]; the alias-qualified references of the join queries keep their original aliases (Playlist.Id, PL.Id, T.Id, IL.TrackId, PLT.PlayListId, PLT.TrackID) because a schema qualifier does not change the relation alias in T-SQL.",
    "The SQL text was otherwise kept verbatim from the input (Select * / explicit column lists, no ORDER BY added, no TOP added to the single-row queries), so the same rows come back from the same tables.",
    "resultType is the full domain class name (Shop.Album, Shop.Track, ...); no query returns a shape that needs resultType=\"map\" - Playlist.GetTrackByPlaylistId (SELECT Track.*) and the explicit column lists in TrackRepository all reproduce the columns of the Track table and were mapped to Shop.Track, as the input did.",
    "Each mapper document declares the standard MyBatis 3 mapper DOCTYPE with public id '-//mybatis.org//DTD Mapper 3.0//EN', which MyBatis resolves from its own classpath, so validation needs no network access."
  ]
}
```