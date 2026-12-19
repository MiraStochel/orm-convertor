FILE: Album.java | JavaEntity
```java
package Shop;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

public class Artist {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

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
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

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
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

public class Genre {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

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
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

public class MediaType {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

public class Playlist {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int PlaylistId;
    private int TrackId;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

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
}
```

FILE: AlbumGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAll">
    <select id="GetAll" resultType="Shop.Album">
        SELECT * FROM {{schema}}.Album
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
        SELECT * FROM {{schema}}.Album WHERE Id = #{id}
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
        SELECT * FROM {{schema}}.Album WHERE ArtistId = #{id}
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
        SELECT * FROM {{schema}}.Artist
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
        SELECT * FROM {{schema}}.Artist WHERE Id = #{id}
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
        SELECT * FROM {{schema}}.Customer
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
        SELECT * FROM {{schema}}.Customer WHERE Id = #{id}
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
        SELECT * FROM {{schema}}.Customer WHERE SupportRepId = #{id}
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
        SELECT * FROM {{schema}}.Employee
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
        SELECT * FROM {{schema}}.Employee WHERE Id = #{id}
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
        SELECT * FROM {{schema}}.Employee WHERE ReportsTo = #{id}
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
        SELECT * FROM {{schema}}.Employee WHERE ReportsTo = #{id}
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
        SELECT * FROM {{schema}}.Genre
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
        SELECT * FROM {{schema}}.Genre WHERE Id = #{id}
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
        SELECT * FROM {{schema}}.InvoiceLine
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
        SELECT * FROM {{schema}}.InvoiceLine WHERE Id = #{id}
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
        SELECT * FROM {{schema}}.InvoiceLine WHERE InvoiceId = #{id}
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
        SELECT * FROM {{schema}}.InvoiceLine WHERE TrackId = #{id}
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
        SELECT * FROM {{schema}}.Invoice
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
        SELECT * FROM {{schema}}.Invoice WHERE Id = #{id}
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

FILE: InvoiceGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerId">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        SELECT * FROM {{schema}}.Invoice WHERE CustomerId = #{id}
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
        SELECT * FROM {{schema}}.MediaType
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
        SELECT * FROM {{schema}}.MediaType WHERE Id = #{id}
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
        SELECT * FROM {{schema}}.Playlist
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
        SELECT * FROM {{schema}}.Playlist WHERE Id = #{id}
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

FILE: PlaylistGetTrackByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetTrackByPlaylistId">
    <select id="GetTrackByPlaylistId" resultType="Shop.Track">
        SELECT Track.* FROM {{schema}}.Playlist INNER JOIN {{schema}}.PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN {{schema}}.Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetTrackByPlaylistId {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT PL.Id, PL.Name FROM {{schema}}.Playlist AS PL INNER JOIN {{schema}}.PlaylistTrack PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id}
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

FILE: PlaylistTrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetAll">
    <select id="GetAll" resultType="Shop.PlaylistTrack">
        SELECT * FROM {{schema}}.PlaylistTrack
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
        SELECT * FROM {{schema}}.PlaylistTrack WHERE PlaylistId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByPlaylistId {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.PlaylistTrack">
        SELECT * FROM {{schema}}.PlaylistTrack WHERE TrackId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByTrackId {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAll">
    <select id="GetAll" resultType="Shop.Track">
        SELECT * FROM {{schema}}.Track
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
        SELECT * FROM {{schema}}.Track WHERE Id = #{id}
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

FILE: TrackGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id}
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

FILE: TrackGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistId">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id}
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
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id WHERE A.Id = #{id}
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

FILE: TrackGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumId">
    <select id="GetByAlbumId" resultType="Shop.Track">
        SELECT * FROM {{schema}}.Track WHERE AlbumId = #{id}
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
        SELECT * FROM {{schema}}.Track WHERE GenreId = #{id}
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
        SELECT * FROM {{schema}}.Track WHERE MediaTypeId = #{id}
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

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in package Shop; every mapper namespace is Shop.<MapperName>, and each mapper name is the entity name followed by the source method name (for example AlbumGetById).",
    "Each source query became one mapper document and one mapper interface. Mapper interface methods keep the source method names and return List<TRow> for every query, including the ones the source reads with QueryFirstOrDefault; the caller takes the first element where the source returned one row.",
    "EmployeeGetReportsTo uses the source SQL (WHERE ReportsTo = @Id). QueryFirstOrDefault returned the first matching row only, while the List-returning mapper returns all matching rows; the caller must take the first element to match the source.",
    "Entities hold only the scalar columns of their tables. Navigation properties (Album.Artist, Album.Tracks, Track.Album, and so on), the collection initialisers in the constructors, the Convert/ConvertAsync methods and the ApiModel types are not translated, because they are not columns and the ApiModel types are outside the input's data-access layer. The [Key] attribute and all other annotations are dropped, as the rules require.",
    "Type mapping: C# int becomes Java int; C# int? becomes Integer; C# string becomes String; C# decimal becomes java.math.BigDecimal; C# DateTime and DateTime? become java.time.LocalDateTime, which MyBatis 3.5.19 maps with its built-in JSR-310 type handler. Fields keep the C# property names (for example Id), and getters and setters follow the JavaBean form (getId, setId).",
    "Non-nullable C# value types are mapped to primitive int in the parameters and fields; nullable ones (int?) to Integer. The parameter of AlbumGetById is Integer because the source parameter is int?; the other parameters are int.",
    "Every table is written as {{schema}}.<Table>. SQL text is the source text with Dapper's @name parameters replaced by MyBatis #{name} placeholders; the name is the source parameter name id, because the source uses both @id and @Id for the same parameter.",
    "The corrected queries from the excerpt notes are used: CustomerGetBySupportRepId filters SupportRepId, and PlaylistGetTrackByPlaylistId and PlaylistGetByTrackId use Playlist.Id. The commented-out SQL in PlaylistRepository.GetByTrackId was not translated as a separate query.",
    "TrackGetByArtistId keeps the source SQL, which filters Album.Id = @Id (the album of the track) and not an artist column; the translation keeps this behaviour. The name suggests an artist filter, so the caller should check which rows are wanted.",
    "TrackGetByPlaylistId keeps the source column reference PLT.PlayListId; SQL Server column names are case-insensitive under the default collation, so it resolves to PlaylistId.",
    "The Track queries that name their columns return the same columns as the Track entity, so they map to Shop.Track. PlaylistGetByTrackId names the Id and Name columns of Playlist, so it maps to Shop.Playlist. PlaylistGetTrackByPlaylistId selects Track.* and maps to Shop.Track.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and contains no SQL, so no mapper was produced for it. The Connection/SqlConnection handling, Dispose and the write methods (Exists, Add, Update, Delete) are not translated; the caller's MyBatis session replaces the connection handling.",
    "No ORDER BY clause was added, because the source has none; the returned rows are the same, but their order is not guaranteed in either version. SELECT * is kept where the source used it.",
    "A null value for the id of AlbumGetById is passed as an untyped null, because the placeholder carries no jdbcType; the source passes a typed null int. Non-null values behave the same.",
    "The mapper XML uses the MyBatis 3.0 DTD public identifier, which MyBatis resolves from its own classpath, so no network access is needed when the mappers are loaded.",
    "The Java files reference only java.util.List, org.apache.ibatis.annotations.Param, java.math.BigDecimal and java.time.LocalDateTime, and each file imports what it uses."
  ]
}
```