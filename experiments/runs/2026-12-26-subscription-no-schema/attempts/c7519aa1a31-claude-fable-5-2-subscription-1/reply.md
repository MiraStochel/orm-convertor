FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;
    private Artist Artist;
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getTitle() { return this.Title; }
    public void setTitle(String value) { this.Title = value; }

    public int getArtistId() { return this.ArtistId; }
    public void setArtistId(int value) { this.ArtistId = value; }

    public Artist getArtist() { return this.Artist; }
    public void setArtist(Artist value) { this.Artist = value; }

    public Collection<Track> getTracks() { return this.Tracks; }
    public void setTracks(Collection<Track> value) { this.Tracks = value; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Artist {
    private int Id;
    private String Name;
    private Collection<Album> Albums = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<Album> getAlbums() { return this.Albums; }
    public void setAlbums(Collection<Album> value) { this.Albums = value; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Customer {
    private int Id;
    private String FirstName;
    private String LastName;
    private String Company;
    private String Address;
    private String City;
    private String State;
    private String Country;
    private String PostalCode;
    private String Phone;
    private String Fax;
    private String Email;
    private Integer SupportRepId;
    private Employee SupportRep;
    private Collection<Invoice> Invoices = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getFirstName() { return this.FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getLastName() { return this.LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getCompany() { return this.Company; }
    public void setCompany(String value) { this.Company = value; }

    public String getAddress() { return this.Address; }
    public void setAddress(String value) { this.Address = value; }

    public String getCity() { return this.City; }
    public void setCity(String value) { this.City = value; }

    public String getState() { return this.State; }
    public void setState(String value) { this.State = value; }

    public String getCountry() { return this.Country; }
    public void setCountry(String value) { this.Country = value; }

    public String getPostalCode() { return this.PostalCode; }
    public void setPostalCode(String value) { this.PostalCode = value; }

    public String getPhone() { return this.Phone; }
    public void setPhone(String value) { this.Phone = value; }

    public String getFax() { return this.Fax; }
    public void setFax(String value) { this.Fax = value; }

    public String getEmail() { return this.Email; }
    public void setEmail(String value) { this.Email = value; }

    public Integer getSupportRepId() { return this.SupportRepId; }
    public void setSupportRepId(Integer value) { this.SupportRepId = value; }

    public Employee getSupportRep() { return this.SupportRep; }
    public void setSupportRep(Employee value) { this.SupportRep = value; }

    public Collection<Invoice> getInvoices() { return this.Invoices; }
    public void setInvoices(Collection<Invoice> value) { this.Invoices = value; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

public class Employee {
    private int Id;
    private String LastName;
    private String FirstName;
    private String Title;
    private Integer ReportsTo;
    private LocalDateTime BirthDate;
    private LocalDateTime HireDate;
    private String Address;
    private String City;
    private String State;
    private String Country;
    private String PostalCode;
    private String Phone;
    private String Fax;
    private String Email;
    private Employee ReportsToNavigation;
    private Collection<Customer> Customers = new HashSet<>();
    private Collection<Employee> InverseReportsToNavigation = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getLastName() { return this.LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getFirstName() { return this.FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getTitle() { return this.Title; }
    public void setTitle(String value) { this.Title = value; }

    public Integer getReportsTo() { return this.ReportsTo; }
    public void setReportsTo(Integer value) { this.ReportsTo = value; }

    public LocalDateTime getBirthDate() { return this.BirthDate; }
    public void setBirthDate(LocalDateTime value) { this.BirthDate = value; }

    public LocalDateTime getHireDate() { return this.HireDate; }
    public void setHireDate(LocalDateTime value) { this.HireDate = value; }

    public String getAddress() { return this.Address; }
    public void setAddress(String value) { this.Address = value; }

    public String getCity() { return this.City; }
    public void setCity(String value) { this.City = value; }

    public String getState() { return this.State; }
    public void setState(String value) { this.State = value; }

    public String getCountry() { return this.Country; }
    public void setCountry(String value) { this.Country = value; }

    public String getPostalCode() { return this.PostalCode; }
    public void setPostalCode(String value) { this.PostalCode = value; }

    public String getPhone() { return this.Phone; }
    public void setPhone(String value) { this.Phone = value; }

    public String getFax() { return this.Fax; }
    public void setFax(String value) { this.Fax = value; }

    public String getEmail() { return this.Email; }
    public void setEmail(String value) { this.Email = value; }

    public Employee getReportsToNavigation() { return this.ReportsToNavigation; }
    public void setReportsToNavigation(Employee value) { this.ReportsToNavigation = value; }

    public Collection<Customer> getCustomers() { return this.Customers; }
    public void setCustomers(Collection<Customer> value) { this.Customers = value; }

    public Collection<Employee> getInverseReportsToNavigation() { return this.InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Collection<Employee> value) { this.InverseReportsToNavigation = value; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Genre {
    private int Id;
    private String Name;
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<Track> getTracks() { return this.Tracks; }
    public void setTracks(Collection<Track> value) { this.Tracks = value; }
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
    private int Id;
    private int CustomerId;
    private LocalDateTime InvoiceDate;
    private String BillingAddress;
    private String BillingCity;
    private String BillingState;
    private String BillingCountry;
    private String BillingPostalCode;
    private BigDecimal Total;
    private Customer Customer;
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public int getCustomerId() { return this.CustomerId; }
    public void setCustomerId(int value) { this.CustomerId = value; }

    public LocalDateTime getInvoiceDate() { return this.InvoiceDate; }
    public void setInvoiceDate(LocalDateTime value) { this.InvoiceDate = value; }

    public String getBillingAddress() { return this.BillingAddress; }
    public void setBillingAddress(String value) { this.BillingAddress = value; }

    public String getBillingCity() { return this.BillingCity; }
    public void setBillingCity(String value) { this.BillingCity = value; }

    public String getBillingState() { return this.BillingState; }
    public void setBillingState(String value) { this.BillingState = value; }

    public String getBillingCountry() { return this.BillingCountry; }
    public void setBillingCountry(String value) { this.BillingCountry = value; }

    public String getBillingPostalCode() { return this.BillingPostalCode; }
    public void setBillingPostalCode(String value) { this.BillingPostalCode = value; }

    public BigDecimal getTotal() { return this.Total; }
    public void setTotal(BigDecimal value) { this.Total = value; }

    public Customer getCustomer() { return this.Customer; }
    public void setCustomer(Customer value) { this.Customer = value; }

    public Collection<InvoiceLine> getInvoiceLines() { return this.InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> value) { this.InvoiceLines = value; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {
    private int Id;
    private int InvoiceId;
    private int TrackId;
    private BigDecimal UnitPrice;
    private int Quantity;
    private Invoice Invoice;
    private Track Track;

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public int getInvoiceId() { return this.InvoiceId; }
    public void setInvoiceId(int value) { this.InvoiceId = value; }

    public int getTrackId() { return this.TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }

    public BigDecimal getUnitPrice() { return this.UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }

    public int getQuantity() { return this.Quantity; }
    public void setQuantity(int value) { this.Quantity = value; }

    public Invoice getInvoice() { return this.Invoice; }
    public void setInvoice(Invoice value) { this.Invoice = value; }

    public Track getTrack() { return this.Track; }
    public void setTrack(Track value) { this.Track = value; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class MediaType {
    private int Id;
    private String Name;
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<Track> getTracks() { return this.Tracks; }
    public void setTracks(Collection<Track> value) { this.Tracks = value; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Playlist {
    private int Id;
    private String Name;
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return this.PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> value) { this.PlaylistTracks = value; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {
    private int PlaylistId;
    private int TrackId;
    private Playlist Playlist;
    private Track Track;

    public int getPlaylistId() { return this.PlaylistId; }
    public void setPlaylistId(int value) { this.PlaylistId = value; }

    public int getTrackId() { return this.TrackId; }
    public void setTrackId(int value) { this.TrackId = value; }

    public Playlist getPlaylist() { return this.Playlist; }
    public void setPlaylist(Playlist value) { this.Playlist = value; }

    public Track getTrack() { return this.Track; }
    public void setTrack(Track value) { this.Track = value; }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

public class Track {
    private int Id;
    private String Name;
    private Integer AlbumId;
    private int MediaTypeId;
    private Integer GenreId;
    private String Composer;
    private int Milliseconds;
    private Integer Bytes;
    private BigDecimal UnitPrice;
    private Album Album;
    private Genre Genre;
    private MediaType MediaType;
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() { return this.Id; }
    public void setId(int value) { this.Id = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public Integer getAlbumId() { return this.AlbumId; }
    public void setAlbumId(Integer value) { this.AlbumId = value; }

    public int getMediaTypeId() { return this.MediaTypeId; }
    public void setMediaTypeId(int value) { this.MediaTypeId = value; }

    public Integer getGenreId() { return this.GenreId; }
    public void setGenreId(Integer value) { this.GenreId = value; }

    public String getComposer() { return this.Composer; }
    public void setComposer(String value) { this.Composer = value; }

    public int getMilliseconds() { return this.Milliseconds; }
    public void setMilliseconds(int value) { this.Milliseconds = value; }

    public Integer getBytes() { return this.Bytes; }
    public void setBytes(Integer value) { this.Bytes = value; }

    public BigDecimal getUnitPrice() { return this.UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }

    public Album getAlbum() { return this.Album; }
    public void setAlbum(Album value) { this.Album = value; }

    public Genre getGenre() { return this.Genre; }
    public void setGenre(Genre value) { this.Genre = value; }

    public MediaType getMediaType() { return this.MediaType; }
    public void setMediaType(MediaType value) { this.MediaType = value; }

    public Collection<InvoiceLine> getInvoiceLines() { return this.InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> value) { this.InvoiceLines = value; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return this.PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> value) { this.PlaylistTracks = value; }
}
```

FILE: AlbumRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
    Select * From {{schema}}.Album
  </select>
</mapper>
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface AlbumRepositoryGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Album">
    Select TOP (1) * From {{schema}}.Album WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumRepositoryGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
    Select * From {{schema}}.Album WHERE ArtistId = #{id}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
    Select * From {{schema}}.Artist
  </select>
</mapper>
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface ArtistRepositoryGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
    Select TOP (1) * From {{schema}}.Artist WHERE Id = #{id}
  </select>
</mapper>
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistRepositoryGetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
    Select * From {{schema}}.Customer
  </select>
</mapper>
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface CustomerRepositoryGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
    Select TOP (1) * From {{schema}}.Customer WHERE Id = #{id}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetBySupportRepId">
  <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
    Select * From {{schema}}.Customer WHERE SupportRepId = #{id}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
    Select * From {{schema}}.Employee
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface EmployeeRepositoryGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
    Select TOP (1) * From {{schema}}.Employee WHERE Id = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetReportsTo">
  <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
    Select TOP (1) * From {{schema}}.Employee WHERE ReportsTo = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetDirectReports">
  <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
    Select * From {{schema}}.Employee WHERE ReportsTo = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
    Select * From {{schema}}.Genre
  </select>
</mapper>
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GenreRepositoryGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
    Select TOP (1) * From {{schema}}.Genre WHERE Id = #{id}
  </select>
</mapper>
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreRepositoryGetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
    Select * From {{schema}}.InvoiceLine
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceLineRepositoryGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
    Select TOP (1) * From {{schema}}.InvoiceLine WHERE Id = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
    Select * From {{schema}}.InvoiceLine WHERE InvoiceId = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
    Select * From {{schema}}.InvoiceLine WHERE TrackId = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
    Select * From {{schema}}.Invoice
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceRepositoryGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
    Select TOP (1) * From {{schema}}.Invoice WHERE Id = #{id}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetByCustomerId">
  <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
    Select * From {{schema}}.Invoice WHERE CustomerId = #{id}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
    Select * From {{schema}}.MediaType
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface MediaTypeRepositoryGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
    Select TOP (1) * From {{schema}}.MediaType WHERE Id = #{id}
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeRepositoryGetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
    Select * From {{schema}}.Playlist
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistRepositoryGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
    Select TOP (1) * From {{schema}}.Playlist WHERE Id = #{id}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetTrackByPlaylistId">
  <select id="GetTrackByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT Track.* FROM {{schema}}.Playlist AS Playlist INNER JOIN {{schema}}.PlaylistTrack AS PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN {{schema}}.Track AS Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetTrackByPlaylistId {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
    SELECT PL.Id, PL.Name FROM {{schema}}.Playlist AS PL INNER JOIN {{schema}}.PlaylistTrack PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistTrackRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.PlaylistTrack">
    Select * From {{schema}}.PlaylistTrack
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistTrackRepositoryGetAll {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.PlaylistTrack">
    Select * From {{schema}}.PlaylistTrack WHERE PlaylistId = #{id}
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackRepositoryGetByPlaylistId {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.PlaylistTrack">
    Select * From {{schema}}.PlaylistTrack WHERE TrackId = #{id}
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackRepositoryGetByTrackId {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
    Select * From {{schema}}.Track
  </select>
</mapper>
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface TrackRepositoryGetAll {
    List<Track> GetAll();
}
```

FILE: TrackRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Track">
    Select TOP (1) * From {{schema}}.Track WHERE Id = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id WHERE A.Id = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByAlbumId">
  <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
    Select * From {{schema}}.Track WHERE AlbumId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByGenreId">
  <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
    Select * From {{schema}}.Track WHERE GenreId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByMediaTypeId">
  <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
    Select * From {{schema}}.Track WHERE MediaTypeId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context block holding the user's e-mail address; it was ignored and not used.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name); only the model name was used, for this report, and the rest was ignored."
  ],
  "assumptions": [
    "The package of all domain classes and mapper interfaces is Chinook.Domain.Entities, the namespace of the input entities; the namespace of the repositories (Chinook.DataDapper.Repositories) is not used because the mapper interfaces must live in the package of the domain classes.",
    "Each query gets its own mapper named <RepositoryClass><MethodName> (for example AlbumRepositoryGetAll), because method names such as GetAll and GetById repeat across repositories; the method name and the select id keep the spelling of the input (GetAll, GetById, ...).",
    "The parameter is named id, the name the source method and the anonymous object give it; the SQL spelling @Id / @id differs only in case, which Dapper and SQL Server ignore.",
    "Parameter types: int for int, Integer for the int? of AlbumRepository.GetById. That one placeholder is written #{id,jdbcType=INTEGER} so that a null argument is bound as a typed NULL (zero rows, as in Dapper) and does not depend on jdbcTypeForNull=OTHER.",
    "Queries run with QueryFirstOrDefault / QueryFirstOrDefaultAsync (all GetById methods and EmployeeRepository.GetReportsTo) return at most one row in Dapper; they are written with TOP (1) and no ORDER BY, so the mapper returns a list of zero or one row. It is assumed that the server yields the same first row for the unordered query with and without TOP (1); for the GetById queries Id is assumed to be unique.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and runs no query, so no mapper was produced for it.",
    "Every table reference is qualified with {{schema}}. In PlaylistRepository.GetTrackByPlaylistId the tables are additionally aliased with their own names (AS Playlist, AS PlaylistTrack, AS Track), so that the two-part column references of the source stay valid.",
    "The source SQL is otherwise kept unchanged, including TrackRepository.GetByArtistId, which filters on Album.Id as the source does, and the absence of ORDER BY.",
    "Columns are mapped by MyBatis auto-mapping, which matches column names to properties case-insensitively, as Dapper does; the tables are assumed to have the column names the entity properties imply (Id, Title, ArtistId, ...).",
    "The private fields keep the PascalCase names of the input properties (Id, ArtistId, ...); getters and setters follow the JavaBeans pattern (getId / setId).",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal -> java.math.BigDecimal, DateTime and DateTime? -> java.time.LocalDateTime.",
    "Navigation properties are kept as plain fields with getter and setter; reference navigations stay null and collection navigations are initialised to an empty HashSet, as the constructors of the input do. No query fills them, as in Dapper.",
    "The Convert / ConvertAsync methods and the IConvertModel interface are left out, because they depend on ApiModel types that are not part of the input and are not data access.",
    "No web search and no tool were used; the translation was written from the message and prior knowledge only, and was not compiled or run."
  ]
}
```