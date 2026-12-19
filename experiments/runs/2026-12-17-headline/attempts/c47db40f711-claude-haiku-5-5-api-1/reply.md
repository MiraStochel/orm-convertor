FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private int LocaleId;
    private Integer ParentLocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {
    private int PageTemplateId;
    private int PageTypeId;
    private String FileName;
    private String FullPath;
    private String Name;
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectory {
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private String Name;
    private String UrlPath;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Page {
    private int PageId;
    private int PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class User {
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username;
    private String UniqueUsername;
    private Integer EmailDomainId;
    private String Password;
    private Integer PasswordHashVersion;
    private String SecurityStamp;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime LastSignInDate;
    private LocalDateTime PreviousSignInDate;
    private boolean RequirePasswordChange;
    private int RoleId;
    private String UserAreaCode;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public int getUserId() { return UserId; }
    public void setUserId(int UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUsername() { return Username; }
    public void setUsername(String Username) { this.Username = Username; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getPassword() { return Password; }
    public void setPassword(String Password) { this.Password = Password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: GetAllActiveLocalesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQuery">
  <select id="getAllActiveLocales" resultType="Shop.Locale">
    SELECT LocaleId, ParentLocaleId, IETFLanguageTag, LocaleName, IsActive
    FROM {{schema}}.Locale
    WHERE IsActive = 1
    ORDER BY LocaleName
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQuery {
    List<Locale> getAllActiveLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQuery">
  <select id="getAllPageBlockTypeSummaries" resultType="Shop.PageBlockType">
    SELECT PageBlockTypeId, Name, Description, FileName, IsArchived, CreateDate, UpdateDate
    FROM {{schema}}.PageBlockType
    WHERE IsArchived = 0
    ORDER BY Name
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQuery {
    List<PageBlockType> getAllPageBlockTypeSummaries();
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQuery">
  <select id="getAllPageTemplateMicroSummaries" resultType="Shop.PageTemplate">
    SELECT PageTemplateId, PageTypeId, FileName, FullPath, Name, Description,
           CustomEntityDefinitionCode, CustomEntityModelType, IsArchived, CreateDate, UpdateDate
    FROM {{schema}}.PageTemplate
    WHERE IsArchived = 0
    ORDER BY FileName
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQuery {
    List<PageTemplate> getAllPageTemplateMicroSummaries();
}
```

FILE: GetAllPageGroupMicroSummariesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQuery">
  <select id="getAllPageGroupMicroSummaries" resultType="map">
    SELECT GroupName AS Name, PageGroupId, ParentPageGroupId AS ParentGroupId
    FROM {{schema}}.PageGroup
    ORDER BY GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQuery {
    List<Map<String, Object>> getAllPageGroupMicroSummaries();
}
```

FILE: GetAllPageDirectoryRoutesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesQuery">
  <select id="getAllPageDirectoryRoutes" resultType="Shop.PageDirectory">
    SELECT PageDirectoryId, ParentPageDirectoryId, Name, UrlPath, AccessRuleViolationActionId,
           UserAreaCodeForSignInRedirect, CreateDate, CreatorId
    FROM {{schema}}.PageDirectory
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesQuery {
    List<PageDirectory> getAllPageDirectoryRoutes();
}
```

FILE: GetPageSummariesByIdRangeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQuery">
  <select id="getPageSummariesByIdRange" resultType="Shop.Page">
    SELECT p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId,
           p.CustomEntityDefinitionCode, p.PublishStatusCode, p.PublishDate,
           p.LastPublishDate, p.AccessRuleViolationActionId,
           p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
    FROM {{schema}}.PagePublishStatusQuery q
    INNER JOIN {{schema}}.Page p ON p.PageId = q.PageId
    INNER JOIN {{schema}}.PageVersion v ON v.PageVersionId = q.PageVersionId
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE q.PublishStatusQueryId = 1
      AND t.IsArchived = 0
    <choose>
      <when test="pageIds.size() == 0">
        AND 1 = 0
      </when>
      <otherwise>
        AND p.PageId IN
        <foreach collection="pageIds" item="pageId" open="(" separator="," close=")">
          #{pageId}
        </foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQuery {
    List<Page> getPageSummariesByIdRange(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageTemplateDetailsByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQuery">
  <select id="getPageTemplateDetailsById" resultType="Shop.PageTemplate">
    SELECT PageTemplateId, PageTypeId, FileName, FullPath, Name, Description,
           CustomEntityDefinitionCode, CustomEntityModelType, IsArchived, CreateDate, UpdateDate
    FROM {{schema}}.PageTemplate
    WHERE PageTemplateId = #{pageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQuery {
    List<PageTemplate> getPageTemplateDetailsById(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetUserSummaryByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQuery">
  <select id="getUserSummaryById" resultType="Shop.User">
    SELECT UserId, FirstName, LastName, DisplayName, Email, UniqueEmail, Username, UniqueUsername,
           EmailDomainId, Password, PasswordHashVersion, SecurityStamp, DeletedDate, DeactivatedDate,
           LastPasswordChangeDate, LastSignInDate, PreviousSignInDate, RequirePasswordChange, RoleId,
           UserAreaCode, IsSystemAccount, AccountVerifiedDate, CreateDate, CreatorId
    FROM {{schema}}.[User]
    WHERE UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQuery {
    List<User> getUserSummaryById(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQuery">
  <select id="getUserMicroSummaryById" resultType="Shop.User">
    SELECT UserId, FirstName, LastName, DisplayName, Email, UniqueEmail, Username, UniqueUsername,
           EmailDomainId, Password, PasswordHashVersion, SecurityStamp, DeletedDate, DeactivatedDate,
           LastPasswordChangeDate, LastSignInDate, PreviousSignInDate, RequirePasswordChange, RoleId,
           UserAreaCode, IsSystemAccount, AccountVerifiedDate, CreateDate, CreatorId
    FROM {{schema}}.[User]
    WHERE UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQuery {
    List<User> getUserMicroSummaryById(@Param("userId") int userId);
}
```

FILE: GetUserDetailsByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQuery">
  <select id="getUserDetailsById" resultType="Shop.User">
    SELECT UserId, FirstName, LastName, DisplayName, Email, UniqueEmail, Username, UniqueUsername,
           EmailDomainId, Password, PasswordHashVersion, SecurityStamp, DeletedDate, DeactivatedDate,
           LastPasswordChangeDate, LastSignInDate, PreviousSignInDate, RequirePasswordChange, RoleId,
           UserAreaCode, IsSystemAccount, AccountVerifiedDate, CreateDate, CreatorId
    FROM {{schema}}.[User]
    WHERE UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQuery {
    List<User> getUserDetailsById(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByEmailQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQuery">
  <select id="getUserMicroSummaryByEmail" resultType="Shop.User">
    SELECT UserId, FirstName, LastName, DisplayName, Email, UniqueEmail, Username, UniqueUsername,
           EmailDomainId, Password, PasswordHashVersion, SecurityStamp, DeletedDate, DeactivatedDate,
           LastPasswordChangeDate, LastSignInDate, PreviousSignInDate, RequirePasswordChange, RoleId,
           UserAreaCode, IsSystemAccount, AccountVerifiedDate, CreateDate, CreatorId
    FROM {{schema}}.[User]
    WHERE UserAreaCode = #{userAreaCode}
      AND Email = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQuery {
    List<User> getUserMicroSummaryByEmail(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByUsernameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQuery">
  <select id="getUserMicroSummaryByUsername" resultType="Shop.User">
    SELECT UserId, FirstName, LastName, DisplayName, Email, UniqueEmail, Username, UniqueUsername,
           EmailDomainId, Password, PasswordHashVersion, SecurityStamp, DeletedDate, DeactivatedDate,
           LastPasswordChangeDate, LastSignInDate, PreviousSignInDate, RequirePasswordChange, RoleId,
           UserAreaCode, IsSystemAccount, AccountVerifiedDate, CreateDate, CreatorId
    FROM {{schema}}.[User]
    WHERE UserAreaCode = #{userAreaCode}
      AND UniqueUsername = #{username}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQuery {
    List<User> getUserMicroSummaryByUsername(@Param("userAreaCode") String userAreaCode, @Param("username") String username);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQuery">
  <select id="getUpdatePageDirectoryCommandById" resultType="Shop.PageDirectory">
    SELECT PageDirectoryId, ParentPageDirectoryId, Name, UrlPath, AccessRuleViolationActionId,
           UserAreaCodeForSignInRedirect, CreateDate, CreatorId
    FROM {{schema}}.PageDirectory
    WHERE PageDirectoryId = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQuery {
    List<PageDirectory> getUpdatePageDirectoryCommandById(@Param("id") int id);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQuery">
  <select id="getPageVersionBlockRenderDetailsById" resultType="map">
    SELECT b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId,
           b.SerializedData, b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId,
           b.UpdateDate, t.FileName AS BlockTypeFileName
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionBlockId = #{pageVersionBlockId}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQuery {
    List<Map<String, Object>> getPageVersionBlockRenderDetailsById(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: AuthenticateUserCredentialsGetUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsGetUserQuery">
  <select id="getUserAsync" resultType="Shop.User">
    SELECT TOP (1) UserId, FirstName, LastName, DisplayName, Email, UniqueEmail, Username, UniqueUsername,
           EmailDomainId, Password, PasswordHashVersion, SecurityStamp, DeletedDate, DeactivatedDate,
           LastPasswordChangeDate, LastSignInDate, PreviousSignInDate, RequirePasswordChange, RoleId,
           UserAreaCode, IsSystemAccount, AccountVerifiedDate, CreateDate, CreatorId
    FROM {{schema}}.[User]
    WHERE UserAreaCode = #{userAreaCode}
      AND IsSystemAccount = 0
      AND DeletedDate IS NULL
      AND DeactivatedDate IS NULL
      AND UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsGetUserQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsGetUserQuery {
    List<User> getUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope is partial: 15 queries and 6 domain classes are translated. Not translated: the other query handlers (paged results such as GetPageVersionSummariesByPageId; branches chosen at run time by PublishStatusQuery or by FilterByStatus, such as GetPageRenderSummaryById, GetPageRenderDetailsById, GetPageRenderDetailsByIdRange; queries whose parameters or constants come from C# services or repositories, such as GetPageDirectoryEntityMicroSummariesByIdRange, GetPageVersionEntityMicroSummariesByIdRange, GetPageRouteLookup, GetPageDirectoryAccessDetails, GetPageAccessRuleSetDetails; queries with collection projections or counts, such as GetPageDetailsById, GetPageDirectoryTree, GetPageTemplateDetails' NumPages, GetAllPageGroupSummaries; queries whose parameter is not a query parameter, such as ValidateUserAccountVerificationByEmail and GetUpdateCurrentUserCommandById; and the update-command handlers). The other domain classes and the EF configuration classes (maps, DbContext) produced no artifact; their table and column names were used for the SQL.",
    "Mapper namespace and interface name equal the source query name plus the suffix Query where the source has a handler (for example GetAllActiveLocalesQuery); the method name is the handler's name without the word Query, in lowerCamel case. AuthenticateUserCredentialsGetUserQuery holds the private GetUserAsync of AuthenticateUserCredentialsQueryHandler.",
    "Projections whose members are not entity properties of the input are returned as resultType map (GetAllPageGroupMicroSummaries, GetPageVersionBlockRenderDetailsById); the others return the entity rows of the table, because the projection classes are not in the input.",
    "The enum value PublishStatusQuery.Latest is not in the input; it is assumed to be 1 and written into GetPageSummariesByIdRange. If it differs, that query returns other rows.",
    "Email normalization and username uniquification (IUserDataFormatter) are computed in C#; the SQL compares the value the caller passes, as the parameters are named in the source queries.",
    "SingleOrDefault and FirstOrDefault are translated as lists; the caller takes the first row. EF's SingleOrDefault would throw on several rows; this is not reproduced.",
    "An empty pageIds list yields AND 1 = 0, which returns no rows as the EF Contains does; a bare IN () would be invalid SQL.",
    "The Include (navigation) parts of the source queries are not translated, because they only add related objects and no rows of the main table; navigation properties and collections are omitted from the domain classes, as they have no column.",
    "The table name User is written as [User] because USER is a reserved word in T-SQL.",
    "The column of PageGroup.ParentGroupId is ParentPageGroupId, as the note in PageGroupMap states.",
    "Booleans are compared with the bit values 1 and 0; datetime2 columns map to java.time.LocalDateTime; nullable columns map to wrapper types. Boolean getters are named getIsX, because MyBatis matches columns to properties case-insensitively.",
    "Domain class field names keep the C# property names (uppercase Java fields); the ObsoleteAttribute annotations are dropped because the domain classes carry no annotations.",
    "The caller's Java 25 compile and MyBatis run were not performed by me; no test was run. The DOCTYPE refers to the MyBatis public identifier, which MyBatis resolves from its own bundled DTD."
  ]
}
```