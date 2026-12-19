FILE: Album.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;
    private Artist Artist;
    private List<Track> Tracks = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }
    public Artist getArtist() { return Artist; }
    public void setArtist(Artist Artist) { this.Artist = Artist; }
    public List<Track> getTracks() { return Tracks; }
    public void setTracks(List<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Artist {
    private int Id;
    private String Name;
    private List<Album> Albums = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public List<Album> getAlbums() { return Albums; }
    public void setAlbums(List<Album> Albums) { this.Albums = Albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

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
    private List<Invoice> Invoices = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getCompany() { return Company; }
    public void setCompany(String Company) { this.Company = Company; }
    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }
    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }
    public String getState() { return State; }
    public void setState(String State) { this.State = State; }
    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }
    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }
    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer SupportRepId) { this.SupportRepId = SupportRepId; }
    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee SupportRep) { this.SupportRep = SupportRep; }
    public List<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(List<Invoice> Invoices) { this.Invoices = Invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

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
    private List<Customer> Customers = new ArrayList<>();
    private List<Employee> InverseReportsToNavigation = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer ReportsTo) { this.ReportsTo = ReportsTo; }
    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime BirthDate) { this.BirthDate = BirthDate; }
    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime HireDate) { this.HireDate = HireDate; }
    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }
    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }
    public String getState() { return State; }
    public void setState(String State) { this.State = State; }
    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }
    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }
    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee ReportsToNavigation) { this.ReportsToNavigation = ReportsToNavigation; }
    public List<Customer> getCustomers() { return Customers; }
    public void setCustomers(List<Customer> Customers) { this.Customers = Customers; }
    public List<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(List<Employee> InverseReportsToNavigation) { this.InverseReportsToNavigation = InverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Genre {
    private int Id;
    private String Name;
    private List<Track> Tracks = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public List<Track> getTracks() { return Tracks; }
    public void setTracks(List<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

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
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }
    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime InvoiceDate) { this.InvoiceDate = InvoiceDate; }
    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String BillingAddress) { this.BillingAddress = BillingAddress; }
    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String BillingCity) { this.BillingCity = BillingCity; }
    public String getBillingState() { return BillingState; }
    public void setBillingState(String BillingState) { this.BillingState = BillingState; }
    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String BillingCountry) { this.BillingCountry = BillingCountry; }
    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String BillingPostalCode) { this.BillingPostalCode = BillingPostalCode; }
    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal Total) { this.Total = Total; }
    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer Customer) { this.Customer = Customer; }
    public List<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(List<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class InvoiceLine {
    private int Id;
    private int InvoiceId;
    private int TrackId;
    private BigDecimal UnitPrice;
    private int Quantity;
    private Invoice Invoice;
    private Track Track;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int InvoiceId) { this.InvoiceId = InvoiceId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }
    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice Invoice) { this.Invoice = Invoice; }
    public Track getTrack() { return Track; }
    public void setTrack(Track Track) { this.Track = Track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class MediaType {
    private int Id;
    private String Name;
    private List<Track> Tracks = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public List<Track> getTracks() { return Tracks; }
    public void setTracks(List<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Playlist {
    private int Id;
    private String Name;
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public List<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(List<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int PlaylistId;
    private int TrackId;
    private Playlist Playlist;
    private Track Track;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }
    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist Playlist) { this.Playlist = Playlist; }
    public Track getTrack() { return Track; }
    public void setTrack(Track Track) { this.Track = Track; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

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
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer AlbumId) { this.AlbumId = AlbumId; }
    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int MediaTypeId) { this.MediaTypeId = MediaTypeId; }
    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer GenreId) { this.GenreId = GenreId; }
    public String getComposer() { return Composer; }
    public void setComposer(String Composer) { this.Composer = Composer; }
    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int Milliseconds) { this.Milliseconds = Milliseconds; }
    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer Bytes) { this.Bytes = Bytes; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
    public Album getAlbum() { return Album; }
    public void setAlbum(Album Album) { this.Album = Album; }
    public Genre getGenre() { return Genre; }
    public void setGenre(Genre Genre) { this.Genre = Genre; }
    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType MediaType) { this.MediaType = MediaType; }
    public List<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(List<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }
    public List<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(List<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: AlbumGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAll">
  <select id="GetAll" resultType="Shop.Album">
    SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album]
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
    SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [Id] = #{id}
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
    SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [ArtistId] = #{id}
  </select>
</mapper>
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAll">
  <select id="GetAll" resultType="Shop.Artist">
    SELECT [Id], [Name] FROM [{{schema}}].[Artist]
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
    SELECT [Id], [Name] FROM [{{schema}}].[Artist] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAll">
  <select id="GetAll" resultType="Shop.Customer">
    SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
    FROM [{{schema}}].[Customer]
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
    SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
    FROM [{{schema}}].[Customer] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepId">
  <select id="GetBySupportRepId" resultType="Shop.Customer">
    SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
    FROM [{{schema}}].[Customer] WHERE [SupportRepId] = #{id}
  </select>
</mapper>
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAll">
  <select id="GetAll" resultType="Shop.Employee">
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee]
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
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsTo">
  <select id="GetReportsTo" resultType="Shop.Employee">
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReports">
  <select id="GetDirectReports" resultType="Shop.Employee">
    SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
    FROM [{{schema}}].[Employee] WHERE [ReportsTo] = #{id}
  </select>
</mapper>
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAll">
  <select id="GetAll" resultType="Shop.Genre">
    SELECT [Id], [Name] FROM [{{schema}}].[Genre]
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
    SELECT [Id], [Name] FROM [{{schema}}].[Genre] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAll">
  <select id="GetAll" resultType="Shop.InvoiceLine">
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine]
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
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [InvoiceId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.InvoiceLine">
    SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [TrackId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAll">
  <select id="GetAll" resultType="Shop.Invoice">
    SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
    FROM [{{schema}}].[Invoice]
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
    SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
    FROM [{{schema}}].[Invoice] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetByEmployeeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByEmployeeId">
  <select id="GetByEmployeeId" resultType="Shop.Invoice">
    SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total]
    FROM [{{schema}}].[Invoice] i
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Customer] c WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)
  </select>
</mapper>
```

FILE: InvoiceGetByEmployeeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByEmployeeId {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerId">
  <select id="GetByCustomerId" resultType="Shop.Invoice">
    SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
    FROM [{{schema}}].[Invoice] WHERE [CustomerId] = #{id}
  </select>
</mapper>
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAll">
  <select id="GetAll" resultType="Shop.MediaType">
    SELECT [Id], [Name] FROM [{{schema}}].[MediaType]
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
    SELECT [Id], [Name] FROM [{{schema}}].[MediaType] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAll">
  <select id="GetAll" resultType="Shop.Playlist">
    SELECT [Id], [Name] FROM [{{schema}}].[Playlist]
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
    SELECT [Id], [Name] FROM [{{schema}}].[Playlist] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.Playlist">
    SELECT p.[Id], p.[Name]
    FROM [{{schema}}].[Playlist] p
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] pt WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = #{id})
  </select>
</mapper>
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAll">
  <select id="GetAll" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track]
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
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track] WHERE [Id] = #{id}
  </select>
</mapper>
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumId">
  <select id="GetByAlbumId" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track] WHERE [AlbumId] = #{id}
  </select>
</mapper>
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreId">
  <select id="GetByGenreId" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track] WHERE [GenreId] = #{id}
  </select>
</mapper>
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeId">
  <select id="GetByMediaTypeId" resultType="Shop.Track">
    SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
    FROM [{{schema}}].[Track] WHERE [MediaTypeId] = #{id}
  </select>
</mapper>
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Shop.Track">
    SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
    FROM [{{schema}}].[Track] t
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] pt WHERE pt.[TrackId] = t.[Id] AND pt.[PlaylistId] = #{id})
  </select>
</mapper>
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistId">
  <select id="GetByArtistId" resultType="Shop.Track">
    SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
    FROM [{{schema}}].[Track] t
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Album] a WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)
  </select>
</mapper>
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Shop.Track">
    SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
    FROM [{{schema}}].[Track] t
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[InvoiceLine] o WHERE o.[TrackId] = t.[Id] AND o.[InvoiceId] = #{id})
  </select>
</mapper>
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each repository read method became one mapper document and one interface, named <Repository stem><Method>, e.g. AlbumGetAll; the namespace is Shop.<that name>, and the select id is the source method name.",
    "Write methods (Exists, Add, Update, Delete) and the non-query helpers (Dispose, constructors, IConvertModel Convert/ConvertAsync and the ApiModel types) were left out, because the input excerpt declares them out of scope or they have no MyBatis counterpart.",
    "ChinookContext.cs has no query and no MyBatis counterpart without a configuration file, which is excluded; its table names and foreign-key relations are carried by the table names and join or equality conditions of the SQL texts. No file was written for it.",
    "Entity navigation properties (for example Album.Artist, Album.Tracks) are kept as fields with accessors, with collections initialised to empty ArrayList. No query populates them: MyBatis does not lazy-load, and the source queries return scalar columns only.",
    "Entity property names are kept as in the input (PascalCase fields such as Id, getters and setters getId and setId), so the JavaBean property names are id, title and so on, and match the lower-cased column names for MyBatis auto-mapping.",
    "Types: int and int? map to int and Integer, string? and string to String, DateTime? and DateTime to java.time.LocalDateTime (MyBatis built-in JSR-310 handler), decimal and numeric(10,2) to java.math.BigDecimal.",
    "Every SQL text names columns explicitly in brackets and every table as [{{schema}}].[Table]; resultType is the full name Shop.<Entity>, so auto-mapping matches the column labels to the properties.",
    "FindAsync(id) was translated to WHERE primary key = #{id}; it yields at most one row, returned as a List as the interface rule requires.",
    "AlbumGetById and the Integer-typed id: a null id binds as SQL NULL and returns no rows. The source FindAsync with a null key is expected to throw at run time; this difference is accepted, and no configuration is supplied to set jdbcTypeForNull for SQL Server, so MyBatis default null binding (OTHER) is used.",
    "InvoiceGetByEmployeeId keeps the literal 5 of the rewritten source, so the id parameter is accepted but unused, as in the source. The same holds for TrackGetByArtistId, which keeps a.ArtistId = 5.",
    "The rewritten InvoiceGetByEmployeeId and TrackGetByPlaylistId/TrackGetByArtistId/PlaylistGetByTrackId/TrackGetByInvoiceId use EXISTS, which the excerpt notes say is equivalent to the source SelectMany or the Any forms; the EXISTS form yields no duplicate rows.",
    "AsNoTrackingWithIdentityResolution was dropped: it only affects change tracking and identity merging, and none of the source queries join, so no duplicate rows arise and the rows are the same.",
    "None of the source queries has an ORDER BY, so the row order is unspecified as in the source; no order is imposed.",
    "The mapper XML uses the standard MyBatis 3 DOCTYPE with a public identifier; the caller's parser resolves it locally, without network access.",
    "The package is Shop, the input's namespace is Chinook.Domain.Entities, and the 'package Shop;' instruction overrides it for every file."
  ]
}
```