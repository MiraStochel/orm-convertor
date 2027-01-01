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

FILE: AlbumRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Album">
        SELECT Id, Title, ArtistId FROM {{schema}}.Album
    </select>
</mapper>
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumRepositoryGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetById">
    <select id="GetById" resultType="Shop.Album">
        SELECT Id, Title, ArtistId FROM {{schema}}.Album WHERE Id = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.AlbumRepositoryGetByArtistId">
    <select id="GetByArtistId" resultType="Shop.Album">
        SELECT Id, Title, ArtistId FROM {{schema}}.Album WHERE ArtistId = #{id}
    </select>
</mapper>
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.ArtistRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Artist">
        SELECT Id, Name FROM {{schema}}.Artist
    </select>
</mapper>
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistRepositoryGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistRepositoryGetById">
    <select id="GetById" resultType="Shop.Artist">
        SELECT Id, Name FROM {{schema}}.Artist WHERE Id = #{id}
    </select>
</mapper>
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.CustomerRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Customer">
        SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId FROM {{schema}}.Customer
    </select>
</mapper>
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerRepositoryGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerRepositoryGetById">
    <select id="GetById" resultType="Shop.Customer">
        SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId FROM {{schema}}.Customer WHERE Id = #{id}
    </select>
</mapper>
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.CustomerRepositoryGetBySupportRepId">
    <select id="GetBySupportRepId" resultType="Shop.Customer">
        SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId FROM {{schema}}.Customer WHERE SupportRepId = #{id}
    </select>
</mapper>
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.EmployeeRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email FROM {{schema}}.Employee
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeRepositoryGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetById">
    <select id="GetById" resultType="Shop.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email FROM {{schema}}.Employee WHERE Id = #{id}
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.EmployeeRepositoryGetReportsTo">
    <select id="GetReportsTo" resultType="Shop.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email FROM {{schema}}.Employee WHERE Id = #{id}
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.EmployeeRepositoryGetDirectReports">
    <select id="GetDirectReports" resultType="Shop.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email FROM {{schema}}.Employee WHERE ReportsTo = #{id}
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GenreRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Genre">
        SELECT Id, Name FROM {{schema}}.Genre
    </select>
</mapper>
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreRepositoryGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreRepositoryGetById">
    <select id="GetById" resultType="Shop.Genre">
        SELECT Id, Name FROM {{schema}}.Genre WHERE Id = #{id}
    </select>
</mapper>
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.InvoiceLineRepositoryGetAll">
    <select id="GetAll" resultType="Shop.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineRepositoryGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetById">
    <select id="GetById" resultType="Shop.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine WHERE Id = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.InvoiceLineRepositoryGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine WHERE InvoiceId = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.InvoiceLineRepositoryGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine WHERE TrackId = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.InvoiceRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Invoice">
        SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total FROM {{schema}}.Invoice
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceRepositoryGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetById">
    <select id="GetById" resultType="Shop.Invoice">
        SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total FROM {{schema}}.Invoice WHERE Id = #{id}
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByEmployeeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetByEmployeeId">
    <select id="GetByEmployeeId" resultType="Shop.Invoice">
        SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total
        FROM {{schema}}.Invoice i
        WHERE EXISTS (SELECT 1 FROM {{schema}}.Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetByEmployeeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByEmployeeId {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetByCustomerId">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total FROM {{schema}}.Invoice WHERE CustomerId = #{id}
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.MediaTypeRepositoryGetAll">
    <select id="GetAll" resultType="Shop.MediaType">
        SELECT Id, Name FROM {{schema}}.MediaType
    </select>
</mapper>
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeRepositoryGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeRepositoryGetById">
    <select id="GetById" resultType="Shop.MediaType">
        SELECT Id, Name FROM {{schema}}.MediaType WHERE Id = #{id}
    </select>
</mapper>
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.PlaylistRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Playlist">
        SELECT Id, Name FROM {{schema}}.Playlist
    </select>
</mapper>
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistRepositoryGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetById">
    <select id="GetById" resultType="Shop.Playlist">
        SELECT Id, Name FROM {{schema}}.Playlist WHERE Id = #{id}
    </select>
</mapper>
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT Id, Name
        FROM {{schema}}.Playlist p
        WHERE EXISTS (SELECT 1 FROM {{schema}}.PlaylistTrack pt WHERE pt.PlaylistId = p.Id AND pt.TrackId = #{id})
    </select>
</mapper>
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetAll">
    <select id="GetAll" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice FROM {{schema}}.Track
    </select>
</mapper>
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackRepositoryGetAll {
    List<Track> GetAll();
}
```

FILE: TrackRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetById">
    <select id="GetById" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice FROM {{schema}}.Track WHERE Id = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByAlbumId">
    <select id="GetByAlbumId" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice FROM {{schema}}.Track WHERE AlbumId = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.TrackRepositoryGetByGenreId">
    <select id="GetByGenreId" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice FROM {{schema}}.Track WHERE GenreId = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.TrackRepositoryGetByMediaTypeId">
    <select id="GetByMediaTypeId" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice FROM {{schema}}.Track WHERE MediaTypeId = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByPlaylistId">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track t
        WHERE EXISTS (SELECT 1 FROM {{schema}}.PlaylistTrack pt WHERE pt.TrackId = t.Id AND pt.PlaylistId = #{id})
    </select>
</mapper>
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.TrackRepositoryGetByArtistId">
    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track t
        WHERE EXISTS (SELECT 1 FROM {{schema}}.Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
    </select>
</mapper>
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track t
        WHERE EXISTS (SELECT 1 FROM {{schema}}.InvoiceLine il WHERE il.TrackId = t.Id AND il.InvoiceId = #{id})
    </select>
</mapper>
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not verified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Domain classes keep only the scalar column properties. Navigation properties (single and collection) are omitted because they are not columns and no query uses Include or a join-based result map.",
    "The Convert and ConvertAsync methods, the IConvertModel interface and the ApiModel types are not translated, because they are not in the input and are outside the data-access scope.",
    "Column names equal the EF property names (no HasColumnName in the input). Table names are the ToTable names in schema {{schema}}.",
    "Types: int to int, int? to Integer, string to String, DateTime to java.time.LocalDateTime, decimal (numeric(10, 2)) to java.math.BigDecimal. Entity fields keep the C# property names.",
    "Each query is one mapper document and one mapper interface. The interface and namespace are named <Repository without the suffix>+<method>, e.g. AlbumRepositoryGetAll, and the statement id is the method name (GetAll, GetById, ...).",
    "All methods return List<TRow>, as the rule requires. GetById (FindAsync) therefore returns a list of zero or one row.",
    "FindAsync(id) is translated as WHERE Id = #{id}. The nullable AlbumRepository.GetById(int? id) uses jdbcType=INTEGER so that a null argument is sent typed; the SQL then matches no row. It is assumed that EF's FindAsync with a null key returns no entity without an error.",
    "EmployeeRepository.GetReportsTo calls FindAsync(id) in the source, so it is translated as WHERE Id = #{id}, not as a lookup of the manager, to keep the same rows.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId use the literal 5 in the source instead of the id argument; the literal is kept. The id parameter is kept in the mapper method but is not referenced in the SQL.",
    "Any() predicates are translated as EXISTS subqueries, which avoids duplicate rows. Navigation-based Any() is translated on the foreign key of the navigation (for example InvoiceLines on TrackId).",
    "No ORDER BY is added, matching EF's unspecified order. The AsNoTrackingWithIdentityResolution calls have no effect on the rows returned, because no query joins entities.",
    "Nullable comparisons keep SQL three-valued logic, as EF's translation does.",
    "Mapper documents use the standard MyBatis 3 DOCTYPE with its public identifier and system identifier, so the bundled DTD is used for validation.",
    "ChinookContext.cs (DbSet and model configuration), the repository interfaces and the Dispose and constructor members of the repositories have no file in the answer: the form allows only entities, mapper documents and mapper interfaces, and the configuration is forbidden. Their information is carried by the entity types, column names and statement texts.",
    "PlaylistTrack has no query returning it directly; its class is still translated, and it is used in the EXISTS subqueries of PlaylistRepository.GetByTrackId and TrackRepository.GetByPlaylistId.",
    "Package is Shop for all classes and the namespace prefix for all mapper documents, as the rules state, not the Chinook namespace of the input."
  ]
}
```