FILE: EmailDomain.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {

    private Integer EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer EmailDomainId) {
        this.EmailDomainId = EmailDomainId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public byte[] getNameHash() {
        return NameHash;
    }

    public void setNameHash(byte[] NameHash) {
        this.NameHash = NameHash;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }
}
```

FILE: ImageAsset.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class ImageAsset {

    private Integer ImageAssetId;
    private String FileName;
    private String FileNameOnDisk;
    private String FileExtension;
    private String VerificationToken;
    private Integer WidthInPixels;
    private Integer HeightInPixels;
    private Integer DefaultAnchorLocation;
    private String Title;
    private Long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private LocalDateTime UpdateDate;
    private Integer UpdaterId;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer ImageAssetId) {
        this.ImageAssetId = ImageAssetId;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String FileName) {
        this.FileName = FileName;
    }

    public String getFileNameOnDisk() {
        return FileNameOnDisk;
    }

    public void setFileNameOnDisk(String FileNameOnDisk) {
        this.FileNameOnDisk = FileNameOnDisk;
    }

    public String getFileExtension() {
        return FileExtension;
    }

    public void setFileExtension(String FileExtension) {
        this.FileExtension = FileExtension;
    }

    public String getVerificationToken() {
        return VerificationToken;
    }

    public void setVerificationToken(String VerificationToken) {
        this.VerificationToken = VerificationToken;
    }

    public Integer getWidthInPixels() {
        return WidthInPixels;
    }

    public void setWidthInPixels(Integer WidthInPixels) {
        this.WidthInPixels = WidthInPixels;
    }

    public Integer getHeightInPixels() {
        return HeightInPixels;
    }

    public void setHeightInPixels(Integer HeightInPixels) {
        this.HeightInPixels = HeightInPixels;
    }

    public Integer getDefaultAnchorLocation() {
        return DefaultAnchorLocation;
    }

    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) {
        this.DefaultAnchorLocation = DefaultAnchorLocation;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public Long getFileSizeInBytes() {
        return FileSizeInBytes;
    }

    public void setFileSizeInBytes(Long FileSizeInBytes) {
        this.FileSizeInBytes = FileSizeInBytes;
    }

    public LocalDateTime getFileUpdateDate() {
        return FileUpdateDate;
    }

    public void setFileUpdateDate(LocalDateTime FileUpdateDate) {
        this.FileUpdateDate = FileUpdateDate;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime UpdateDate) {
        this.UpdateDate = UpdateDate;
    }

    public Integer getUpdaterId() {
        return UpdaterId;
    }

    public void setUpdaterId(Integer UpdaterId) {
        this.UpdaterId = UpdaterId;
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroup {

    private Integer ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer ImageAssetGroupId) {
        this.ImageAssetGroupId = ImageAssetGroupId;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String GroupName) {
        this.GroupName = GroupName;
    }

    public Integer getParentImageAssetGroupId() {
        return ParentImageAssetGroupId;
    }

    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) {
        this.ParentImageAssetGroupId = ParentImageAssetGroupId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {

    private Integer ImageAssetId;
    private Integer ImageAssetGroupId;
    private Integer Ordering;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer ImageAssetId) {
        this.ImageAssetId = ImageAssetId;
    }

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer ImageAssetGroupId) {
        this.ImageAssetGroupId = ImageAssetGroupId;
    }

    public Integer getOrdering() {
        return Ordering;
    }

    public void setOrdering(Integer Ordering) {
        this.Ordering = Ordering;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: ImageAssetTag.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {

    private Integer ImageAssetId;
    private Integer TagId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer ImageAssetId) {
        this.ImageAssetId = ImageAssetId;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer TagId) {
        this.TagId = TagId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: Locale.java | JavaEntity

```java
package Shop;

public class Locale {

    private Integer LocaleId;
    private Integer ParentLocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private Boolean IsActive;

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer LocaleId) {
        this.LocaleId = LocaleId;
    }

    public Integer getParentLocaleId() {
        return ParentLocaleId;
    }

    public void setParentLocaleId(Integer ParentLocaleId) {
        this.ParentLocaleId = ParentLocaleId;
    }

    public String getIETFLanguageTag() {
        return IETFLanguageTag;
    }

    public void setIETFLanguageTag(String IETFLanguageTag) {
        this.IETFLanguageTag = IETFLanguageTag;
    }

    public String getLocaleName() {
        return LocaleName;
    }

    public void setLocaleName(String LocaleName) {
        this.LocaleName = LocaleName;
    }

    public Boolean getIsActive() {
        return IsActive;
    }

    public void setIsActive(Boolean IsActive) {
        this.IsActive = IsActive;
    }
}
```

FILE: Page.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class Page {

    private Integer PageId;
    private Integer PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private Integer PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer PageId) {
        this.PageId = PageId;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer PageDirectoryId) {
        this.PageDirectoryId = PageDirectoryId;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer LocaleId) {
        this.LocaleId = LocaleId;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String UrlPath) {
        this.UrlPath = UrlPath;
    }

    public Integer getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(Integer PageTypeId) {
        this.PageTypeId = PageTypeId;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) {
        this.CustomEntityDefinitionCode = CustomEntityDefinitionCode;
    }

    public String getPublishStatusCode() {
        return PublishStatusCode;
    }

    public void setPublishStatusCode(String PublishStatusCode) {
        this.PublishStatusCode = PublishStatusCode;
    }

    public LocalDateTime getPublishDate() {
        return PublishDate;
    }

    public void setPublishDate(LocalDateTime PublishDate) {
        this.PublishDate = PublishDate;
    }

    public LocalDateTime getLastPublishDate() {
        return LastPublishDate;
    }

    public void setLastPublishDate(LocalDateTime LastPublishDate) {
        this.LastPublishDate = LastPublishDate;
    }

    public Integer getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) {
        this.AccessRuleViolationActionId = AccessRuleViolationActionId;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) {
        this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageAccessRule.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {

    private Integer PageAccessRuleId;
    private Integer PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageAccessRuleId() {
        return PageAccessRuleId;
    }

    public void setPageAccessRuleId(Integer PageAccessRuleId) {
        this.PageAccessRuleId = PageAccessRuleId;
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer PageId) {
        this.PageId = PageId;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String UserAreaCode) {
        this.UserAreaCode = UserAreaCode;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer RoleId) {
        this.RoleId = RoleId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageBlockType.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {

    private Integer PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private Boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer PageBlockTypeId) {
        this.PageBlockTypeId = PageBlockTypeId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String FileName) {
        this.FileName = FileName;
    }

    public Boolean getIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(Boolean IsArchived) {
        this.IsArchived = IsArchived;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime UpdateDate) {
        this.UpdateDate = UpdateDate;
    }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {

    private Integer PageBlockTypeTemplateId;
    private Integer PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private LocalDateTime CreateDate;

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) {
        this.PageBlockTypeTemplateId = PageBlockTypeTemplateId;
    }

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer PageBlockTypeId) {
        this.PageBlockTypeId = PageBlockTypeId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String FileName) {
        this.FileName = FileName;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }
}
```

FILE: PageDirectory.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectory {

    private Integer PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private String Name;
    private String UrlPath;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer PageDirectoryId) {
        this.PageDirectoryId = PageDirectoryId;
    }

    public Integer getParentPageDirectoryId() {
        return ParentPageDirectoryId;
    }

    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) {
        this.ParentPageDirectoryId = ParentPageDirectoryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String UrlPath) {
        this.UrlPath = UrlPath;
    }

    public Integer getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) {
        this.AccessRuleViolationActionId = AccessRuleViolationActionId;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) {
        this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {

    private Integer PageDirectoryAccessRuleId;
    private Integer PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageDirectoryAccessRuleId() {
        return PageDirectoryAccessRuleId;
    }

    public void setPageDirectoryAccessRuleId(Integer PageDirectoryAccessRuleId) {
        this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer PageDirectoryId) {
        this.PageDirectoryId = PageDirectoryId;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String UserAreaCode) {
        this.UserAreaCode = UserAreaCode;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer RoleId) {
        this.RoleId = RoleId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageDirectoryClosure.java | JavaEntity

```java
package Shop;

public class PageDirectoryClosure {

    private Integer AncestorPageDirectoryId;
    private Integer DescendantPageDirectoryId;
    private Integer Distance;

    public Integer getAncestorPageDirectoryId() {
        return AncestorPageDirectoryId;
    }

    public void setAncestorPageDirectoryId(Integer AncestorPageDirectoryId) {
        this.AncestorPageDirectoryId = AncestorPageDirectoryId;
    }

    public Integer getDescendantPageDirectoryId() {
        return DescendantPageDirectoryId;
    }

    public void setDescendantPageDirectoryId(Integer DescendantPageDirectoryId) {
        this.DescendantPageDirectoryId = DescendantPageDirectoryId;
    }

    public Integer getDistance() {
        return Distance;
    }

    public void setDistance(Integer Distance) {
        this.Distance = Distance;
    }
}
```

FILE: PageDirectoryLocale.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {

    private Integer PageDirectoryLocaleId;
    private Integer PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageDirectoryLocaleId() {
        return PageDirectoryLocaleId;
    }

    public void setPageDirectoryLocaleId(Integer PageDirectoryLocaleId) {
        this.PageDirectoryLocaleId = PageDirectoryLocaleId;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer PageDirectoryId) {
        this.PageDirectoryId = PageDirectoryId;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer LocaleId) {
        this.LocaleId = LocaleId;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String UrlPath) {
        this.UrlPath = UrlPath;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity

```java
package Shop;

public class PageDirectoryPath {

    private Integer PageDirectoryId;
    private Integer Depth;
    private String FullUrlPath;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer PageDirectoryId) {
        this.PageDirectoryId = PageDirectoryId;
    }

    public Integer getDepth() {
        return Depth;
    }

    public void setDepth(Integer Depth) {
        this.Depth = Depth;
    }

    public String getFullUrlPath() {
        return FullUrlPath;
    }

    public void setFullUrlPath(String FullUrlPath) {
        this.FullUrlPath = FullUrlPath;
    }
}
```

FILE: PageGroup.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageGroup {

    private Integer PageGroupId;
    private String GroupName;
    private Integer ParentGroupId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer PageGroupId) {
        this.PageGroupId = PageGroupId;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String GroupName) {
        this.GroupName = GroupName;
    }

    public Integer getParentGroupId() {
        return ParentGroupId;
    }

    public void setParentGroupId(Integer ParentGroupId) {
        this.ParentGroupId = ParentGroupId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageGroupItem.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {

    private Integer PageId;
    private Integer PageGroupId;
    private Integer Ordering;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer PageId) {
        this.PageId = PageId;
    }

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer PageGroupId) {
        this.PageGroupId = PageGroupId;
    }

    public Integer getOrdering() {
        return Ordering;
    }

    public void setOrdering(Integer Ordering) {
        this.Ordering = Ordering;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity

```java
package Shop;

public class PagePublishStatusQuery {

    private Integer PageId;
    private Short PublishStatusQueryId;
    private Integer PageVersionId;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer PageId) {
        this.PageId = PageId;
    }

    public Short getPublishStatusQueryId() {
        return PublishStatusQueryId;
    }

    public void setPublishStatusQueryId(Short PublishStatusQueryId) {
        this.PublishStatusQueryId = PublishStatusQueryId;
    }

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer PageVersionId) {
        this.PageVersionId = PageVersionId;
    }
}
```

FILE: PageTag.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {

    private Integer PageId;
    private Integer TagId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer PageId) {
        this.PageId = PageId;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer TagId) {
        this.TagId = TagId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageTemplate.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {

    private Integer PageTemplateId;
    private Integer PageTypeId;
    private String FileName;
    private String FullPath;
    private String Name;
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private Boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer PageTemplateId) {
        this.PageTemplateId = PageTemplateId;
    }

    public Integer getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(Integer PageTypeId) {
        this.PageTypeId = PageTypeId;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String FileName) {
        this.FileName = FileName;
    }

    public String getFullPath() {
        return FullPath;
    }

    public void setFullPath(String FullPath) {
        this.FullPath = FullPath;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) {
        this.CustomEntityDefinitionCode = CustomEntityDefinitionCode;
    }

    public String getCustomEntityModelType() {
        return CustomEntityModelType;
    }

    public void setCustomEntityModelType(String CustomEntityModelType) {
        this.CustomEntityModelType = CustomEntityModelType;
    }

    public Boolean getIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(Boolean IsArchived) {
        this.IsArchived = IsArchived;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime UpdateDate) {
        this.UpdateDate = UpdateDate;
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {

    private Integer PageTemplateRegionId;
    private Integer PageTemplateId;
    private String Name;
    private Boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer PageTemplateRegionId) {
        this.PageTemplateRegionId = PageTemplateRegionId;
    }

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer PageTemplateId) {
        this.PageTemplateId = PageTemplateId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Boolean getIsCustomEntityRegion() {
        return IsCustomEntityRegion;
    }

    public void setIsCustomEntityRegion(Boolean IsCustomEntityRegion) {
        this.IsCustomEntityRegion = IsCustomEntityRegion;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime UpdateDate) {
        this.UpdateDate = UpdateDate;
    }
}
```

FILE: PageVersion.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageVersion {

    private Integer PageVersionId;
    private Integer PageId;
    private Integer PageTemplateId;
    private Integer DisplayVersion;
    private String Title;
    private String MetaDescription;
    private Integer WorkFlowStatusId;
    private Boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer PageVersionId) {
        this.PageVersionId = PageVersionId;
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer PageId) {
        this.PageId = PageId;
    }

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer PageTemplateId) {
        this.PageTemplateId = PageTemplateId;
    }

    public Integer getDisplayVersion() {
        return DisplayVersion;
    }

    public void setDisplayVersion(Integer DisplayVersion) {
        this.DisplayVersion = DisplayVersion;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public String getMetaDescription() {
        return MetaDescription;
    }

    public void setMetaDescription(String MetaDescription) {
        this.MetaDescription = MetaDescription;
    }

    public Integer getWorkFlowStatusId() {
        return WorkFlowStatusId;
    }

    public void setWorkFlowStatusId(Integer WorkFlowStatusId) {
        this.WorkFlowStatusId = WorkFlowStatusId;
    }

    public Boolean getExcludeFromSitemap() {
        return ExcludeFromSitemap;
    }

    public void setExcludeFromSitemap(Boolean ExcludeFromSitemap) {
        this.ExcludeFromSitemap = ExcludeFromSitemap;
    }

    public String getOpenGraphTitle() {
        return OpenGraphTitle;
    }

    public void setOpenGraphTitle(String OpenGraphTitle) {
        this.OpenGraphTitle = OpenGraphTitle;
    }

    public String getOpenGraphDescription() {
        return OpenGraphDescription;
    }

    public void setOpenGraphDescription(String OpenGraphDescription) {
        this.OpenGraphDescription = OpenGraphDescription;
    }

    public Integer getOpenGraphImageId() {
        return OpenGraphImageId;
    }

    public void setOpenGraphImageId(Integer OpenGraphImageId) {
        this.OpenGraphImageId = OpenGraphImageId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: PageVersionBlock.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {

    private Integer PageVersionBlockId;
    private Integer PageVersionId;
    private Integer PageTemplateRegionId;
    private Integer PageBlockTypeId;
    private String SerializedData;
    private Integer Ordering;
    private Integer PageBlockTypeTemplateId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private LocalDateTime UpdateDate;

    public Integer getPageVersionBlockId() {
        return PageVersionBlockId;
    }

    public void setPageVersionBlockId(Integer PageVersionBlockId) {
        this.PageVersionBlockId = PageVersionBlockId;
    }

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer PageVersionId) {
        this.PageVersionId = PageVersionId;
    }

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer PageTemplateRegionId) {
        this.PageTemplateRegionId = PageTemplateRegionId;
    }

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer PageBlockTypeId) {
        this.PageBlockTypeId = PageBlockTypeId;
    }

    public String getSerializedData() {
        return SerializedData;
    }

    public void setSerializedData(String SerializedData) {
        this.SerializedData = SerializedData;
    }

    public Integer getOrdering() {
        return Ordering;
    }

    public void setOrdering(Integer Ordering) {
        this.Ordering = Ordering;
    }

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) {
        this.PageBlockTypeTemplateId = PageBlockTypeTemplateId;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime UpdateDate) {
        this.UpdateDate = UpdateDate;
    }
}
```

FILE: Permission.java | JavaEntity

```java
package Shop;

public class Permission {

    private Integer PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer PermissionId) {
        this.PermissionId = PermissionId;
    }

    public String getEntityDefinitionCode() {
        return EntityDefinitionCode;
    }

    public void setEntityDefinitionCode(String EntityDefinitionCode) {
        this.EntityDefinitionCode = EntityDefinitionCode;
    }

    public String getPermissionCode() {
        return PermissionCode;
    }

    public void setPermissionCode(String PermissionCode) {
        this.PermissionCode = PermissionCode;
    }
}
```

FILE: Role.java | JavaEntity

```java
package Shop;

public class Role {

    private Integer RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer RoleId) {
        this.RoleId = RoleId;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public String getRoleCode() {
        return RoleCode;
    }

    public void setRoleCode(String RoleCode) {
        this.RoleCode = RoleCode;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String UserAreaCode) {
        this.UserAreaCode = UserAreaCode;
    }
}
```

FILE: RolePermission.java | JavaEntity

```java
package Shop;

public class RolePermission {

    private Integer RoleId;
    private Integer PermissionId;

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer RoleId) {
        this.RoleId = RoleId;
    }

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer PermissionId) {
        this.PermissionId = PermissionId;
    }
}
```

FILE: Tag.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class Tag {

    private Integer TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer TagId) {
        this.TagId = TagId;
    }

    public String getTagText() {
        return TagText;
    }

    public void setTagText(String TagText) {
        this.TagText = TagText;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }
}
```

FILE: User.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

public class User {

    private Integer UserId;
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
    private Boolean RequirePasswordChange;
    private Integer RoleId;
    private String UserAreaCode;
    private Boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer UserId) {
        this.UserId = UserId;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String DisplayName) {
        this.DisplayName = DisplayName;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public String getUniqueEmail() {
        return UniqueEmail;
    }

    public void setUniqueEmail(String UniqueEmail) {
        this.UniqueEmail = UniqueEmail;
    }

    public String getUsername() {
        return Username;
    }

    public void setUsername(String Username) {
        this.Username = Username;
    }

    public String getUniqueUsername() {
        return UniqueUsername;
    }

    public void setUniqueUsername(String UniqueUsername) {
        this.UniqueUsername = UniqueUsername;
    }

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer EmailDomainId) {
        this.EmailDomainId = EmailDomainId;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String Password) {
        this.Password = Password;
    }

    public Integer getPasswordHashVersion() {
        return PasswordHashVersion;
    }

    public void setPasswordHashVersion(Integer PasswordHashVersion) {
        this.PasswordHashVersion = PasswordHashVersion;
    }

    public String getSecurityStamp() {
        return SecurityStamp;
    }

    public void setSecurityStamp(String SecurityStamp) {
        this.SecurityStamp = SecurityStamp;
    }

    public LocalDateTime getDeletedDate() {
        return DeletedDate;
    }

    public void setDeletedDate(LocalDateTime DeletedDate) {
        this.DeletedDate = DeletedDate;
    }

    public LocalDateTime getDeactivatedDate() {
        return DeactivatedDate;
    }

    public void setDeactivatedDate(LocalDateTime DeactivatedDate) {
        this.DeactivatedDate = DeactivatedDate;
    }

    public LocalDateTime getLastPasswordChangeDate() {
        return LastPasswordChangeDate;
    }

    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) {
        this.LastPasswordChangeDate = LastPasswordChangeDate;
    }

    public LocalDateTime getLastSignInDate() {
        return LastSignInDate;
    }

    public void setLastSignInDate(LocalDateTime LastSignInDate) {
        this.LastSignInDate = LastSignInDate;
    }

    public LocalDateTime getPreviousSignInDate() {
        return PreviousSignInDate;
    }

    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) {
        this.PreviousSignInDate = PreviousSignInDate;
    }

    public Boolean getRequirePasswordChange() {
        return RequirePasswordChange;
    }

    public void setRequirePasswordChange(Boolean RequirePasswordChange) {
        this.RequirePasswordChange = RequirePasswordChange;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer RoleId) {
        this.RoleId = RoleId;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String UserAreaCode) {
        this.UserAreaCode = UserAreaCode;
    }

    public Boolean getIsSystemAccount() {
        return IsSystemAccount;
    }

    public void setIsSystemAccount(Boolean IsSystemAccount) {
        this.IsSystemAccount = IsSystemAccount;
    }

    public LocalDateTime getAccountVerifiedDate() {
        return AccountVerifiedDate;
    }

    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) {
        this.AccountVerifiedDate = AccountVerifiedDate;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime CreateDate) {
        this.CreateDate = CreateDate;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer CreatorId) {
        this.CreatorId = CreatorId;
    }
}
```

FILE: UserArea.java | JavaEntity

```java
package Shop;

public class UserArea {

    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String UserAreaCode) {
        this.UserAreaCode = UserAreaCode;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: AuthenticateUserCredentialsQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQueryMapper">

    <select id="GetUserAsync" resultType="Shop.User">
        SELECT
            u.[UserId],
            u.[FirstName],
            u.[LastName],
            u.[DisplayName],
            u.[Email],
            u.[UniqueEmail],
            u.[Username],
            u.[UniqueUsername],
            u.[EmailDomainId],
            u.[Password],
            u.[PasswordHashVersion],
            u.[SecurityStamp],
            u.[DeletedDate],
            u.[DeactivatedDate],
            u.[LastPasswordChangeDate],
            u.[LastSignInDate],
            u.[PreviousSignInDate],
            u.[RequirePasswordChange],
            u.[RoleId],
            u.[UserAreaCode],
            u.[IsSystemAccount],
            u.[AccountVerifiedDate],
            u.[CreateDate],
            u.[CreatorId]
        FROM {{schema}}.[User] u
        WHERE u.[UserAreaCode] = #{userAreaCode}
            AND NOT (u.[IsSystemAccount] = 1)
            AND u.[DeletedDate] IS NULL
            AND u.[DeactivatedDate] IS NULL
            AND u.[UniqueUsername] = #{uniqueUsername}
    </select>

</mapper>
```

FILE: AuthenticateUserCredentialsQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryMapper {

    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode,
                            @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQueryMapper">

    <select id="GetAllLocales" resultType="Shop.Locale">
        SELECT
            l.[LocaleId],
            l.[ParentLocaleId],
            l.[IETFLanguageTag],
            l.[LocaleName],
            l.[IsActive]
        FROM {{schema}}.[Locale] l
        WHERE l.[IsActive] = 1
        ORDER BY l.[LocaleName]
    </select>

</mapper>
```

FILE: GetAllActiveLocalesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQueryMapper {

    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQueryMapper">

    <select id="Query" resultType="Shop.PageBlockType">
        SELECT
            p.[PageBlockTypeId],
            p.[Name],
            p.[Description],
            p.[FileName],
            p.[IsArchived],
            p.[CreateDate],
            p.[UpdateDate]
        FROM {{schema}}.[PageBlockType] p
        WHERE NOT (p.[IsArchived] = 1)
        ORDER BY p.[Name]
    </select>

</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryMapper {

    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT
            d.[PageDirectoryId],
            d.[ParentPageDirectoryId],
            d.[Name],
            d.[UrlPath],
            d.[CreateDate],
            d.[CreatorId],
            d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect]
        FROM {{schema}}.[PageDirectory] d
    </select>

</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryMapper {

    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummariesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            g.[GroupName] AS [Name],
            g.[PageGroupId],
            g.[ParentPageGroupId] AS [ParentGroupId]
        FROM {{schema}}.[PageGroup] g
        ORDER BY g.[GroupName]
    </select>

</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryMapper {

    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummariesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            g.[PageGroupId],
            g.[GroupName],
            g.[ParentPageGroupId] AS [ParentGroupId],
            g.[CreateDate],
            g.[CreatorId],
            (SELECT COUNT(*)
             FROM {{schema}}.[PageGroupItem] pgi
             WHERE pgi.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
        FROM {{schema}}.[PageGroup] g
        ORDER BY g.[GroupName]
    </select>

</mapper>
```

FILE: GetAllPageGroupSummariesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryMapper {

    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.PageTemplate">
        SELECT
            t.[PageTemplateId],
            t.[PageTypeId],
            t.[FileName],
            t.[FullPath],
            t.[Name],
            t.[Description],
            t.[CustomEntityDefinitionCode],
            t.[CustomEntityModelType],
            t.[IsArchived],
            t.[CreateDate],
            t.[UpdateDate]
        FROM {{schema}}.[PageTemplate] t
        WHERE NOT (t.[IsArchived] = 1)
        ORDER BY t.[FileName]
    </select>

</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryMapper {

    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT
            p.[PageId],
            p.[PageDirectoryId],
            p.[LocaleId],
            p.[UrlPath],
            p.[PageTypeId],
            p.[CreateDate],
            p.[CreatorId],
            p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode],
            p.[PublishDate],
            p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect],
            p.[LastPublishDate]
        FROM {{schema}}.[Page] p
        WHERE p.[PageId] = #{PageId}
    </select>

</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryMapper {

    List<Page> ExecuteAsync(@Param("PageId") Integer PageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdInheritedRulesQueryMapper">

    <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
        SELECT
            c.[AncestorPageDirectoryId],
            c.[DescendantPageDirectoryId],
            c.[Distance]
        FROM {{schema}}.[PageDirectoryClosure] c
        WHERE c.[DescendantPageDirectoryId] = #{pageDirectoryId}
            AND EXISTS (SELECT 1
                        FROM {{schema}}.[PageDirectoryAccessRule] r
                        WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
        ORDER BY c.[Distance] DESC
    </select>

</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdInheritedRulesQueryMapper {

    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") Integer pageDirectoryId);
}
```

FILE: GetPageDetailsByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdQueryMapper">

    <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
        SELECT
            v.[PageVersionId],
            v.[PageId],
            v.[PageTemplateId],
            v.[Title],
            v.[MetaDescription],
            v.[WorkFlowStatusId],
            v.[CreateDate],
            v.[CreatorId],
            v.[ExcludeFromSitemap],
            v.[OpenGraphTitle],
            v.[OpenGraphDescription],
            v.[OpenGraphImageId],
            v.[DisplayVersion]
        FROM {{schema}}.[PageVersion] v
        JOIN {{schema}}.[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE NOT (t.[IsArchived] = 1)
            AND v.[PageId] = #{id}
        ORDER BY CASE WHEN (v.[WorkFlowStatusId] = 0) THEN 1 ELSE 0 END DESC,
                 CASE WHEN (v.[WorkFlowStatusId] = 1) THEN 1 ELSE 0 END DESC,
                 v.[CreateDate] DESC
    </select>

</mapper>
```

FILE: GetPageDetailsByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryMapper {

    List<PageVersion> GetPageVersionByIdAsync(@Param("id") Integer id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT
            d.[PageDirectoryId],
            d.[ParentPageDirectoryId],
            d.[Name],
            d.[UrlPath],
            d.[CreateDate],
            d.[CreatorId],
            d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect]
        FROM {{schema}}.[PageDirectory] d
        WHERE d.[PageDirectoryId] = #{PageDirectoryId}
    </select>

</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper {

    List<PageDirectory> ExecuteAsync(@Param("PageDirectoryId") Integer PageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQueryMapper">

    <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
        SELECT
            c.[AncestorPageDirectoryId],
            c.[DescendantPageDirectoryId],
            c.[Distance]
        FROM {{schema}}.[PageDirectoryClosure] c
        WHERE c.[DescendantPageDirectoryId] = #{pageDirectoryId}
            AND c.[AncestorPageDirectoryId] &lt;&gt; c.[DescendantPageDirectoryId]
            AND EXISTS (SELECT 1
                        FROM {{schema}}.[PageDirectoryAccessRule] r
                        WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
        ORDER BY c.[Distance] DESC
    </select>

</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQueryMapper {

    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") Integer pageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            d.[PageDirectoryId] AS [RootEntityId],
            ISNULL(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
        FROM {{schema}}.[PageDirectory] d
        WHERE d.[PageDirectoryId] IN
        <foreach item="item" collection="PageDirectoryIds" open="(" separator="," close=")">
            #{item}
        </foreach>
    </select>

</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper {

    List<Map<String, Object>> ExecuteAsync(@Param("PageDirectoryIds") List<Integer> PageDirectoryIds);
}
```

FILE: GetPageDirectoryTreeQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            d.[PageDirectoryId],
            d.[ParentPageDirectoryId],
            d.[Name],
            d.[UrlPath],
            d.[CreateDate],
            d.[CreatorId],
            d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect],
            (SELECT COUNT(*)
             FROM {{schema}}.[Page] p
             WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages],
            c.[UserId] AS [Creator_UserId],
            c.[FirstName] AS [Creator_FirstName],
            c.[LastName] AS [Creator_LastName],
            c.[DisplayName] AS [Creator_DisplayName],
            c.[Email] AS [Creator_Email],
            c.[UniqueEmail] AS [Creator_UniqueEmail],
            c.[Username] AS [Creator_Username],
            c.[UniqueUsername] AS [Creator_UniqueUsername],
            c.[EmailDomainId] AS [Creator_EmailDomainId],
            c.[Password] AS [Creator_Password],
            c.[PasswordHashVersion] AS [Creator_PasswordHashVersion],
            c.[SecurityStamp] AS [Creator_SecurityStamp],
            c.[DeletedDate] AS [Creator_DeletedDate],
            c.[DeactivatedDate] AS [Creator_DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator_LastSignInDate],
            c.[PreviousSignInDate] AS [Creator_PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator_RequirePasswordChange],
            c.[RoleId] AS [Creator_RoleId],
            c.[UserAreaCode] AS [Creator_UserAreaCode],
            c.[IsSystemAccount] AS [Creator_IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
            c.[CreateDate] AS [Creator_CreateDate],
            c.[CreatorId] AS [Creator_CreatorId]
        FROM {{schema}}.[PageDirectory] d
        LEFT JOIN {{schema}}.[User] c ON c.[UserId] = d.[CreatorId]
    </select>

</mapper>
```

FILE: GetPageDirectoryTreeQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryMapper {

    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryBlocksMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQueryBlocksMapper">

    <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT
            m.[PageVersionBlockId],
            m.[PageVersionId],
            m.[PageTemplateRegionId],
            m.[PageBlockTypeId],
            m.[SerializedData],
            m.[Ordering],
            m.[CreateDate],
            m.[CreatorId],
            m.[UpdateDate],
            m.[PageBlockTypeTemplateId]
        FROM {{schema}}.[PageVersionBlock] m
        JOIN {{schema}}.[PageBlockType] bt ON bt.[PageBlockTypeId] = m.[PageBlockTypeId]
        WHERE NOT (bt.[IsArchived] = 1)
            AND m.[PageVersionId] = #{PageVersionId}
    </select>

</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryBlocksMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryBlocksMapper {

    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryMapper">

    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT
            v.[PageVersionId],
            v.[PageId],
            v.[PageTemplateId],
            v.[Title],
            v.[MetaDescription],
            v.[WorkFlowStatusId],
            v.[CreateDate],
            v.[CreatorId],
            v.[ExcludeFromSitemap],
            v.[OpenGraphTitle],
            v.[OpenGraphDescription],
            v.[OpenGraphImageId],
            v.[DisplayVersion]
        FROM {{schema}}.[PageVersion] v
        JOIN {{schema}}.[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE NOT (t.[IsArchived] = 1)
            AND v.[PageId] = #{PageId}
            AND v.[PageVersionId] = #{pageVersionId}
    </select>

</mapper>
```

FILE: GetPageRenderDetailsByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryMapper {

    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId,
                                     @Param("pageVersionId") Integer pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryBlocksMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryBlocksMapper">

    <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT
            m.[PageVersionBlockId],
            m.[PageVersionId],
            m.[PageTemplateRegionId],
            m.[PageBlockTypeId],
            m.[SerializedData],
            m.[Ordering],
            m.[CreateDate],
            m.[CreatorId],
            m.[UpdateDate],
            m.[PageBlockTypeTemplateId]
        FROM {{schema}}.[PageVersionBlock] m
        JOIN {{schema}}.[PageBlockType] bt ON bt.[PageBlockTypeId] = m.[PageBlockTypeId]
        WHERE NOT (bt.[IsArchived] = 1)
            AND m.[PageVersionId] = #{PageVersionId}
    </select>

</mapper>
```

FILE: GetPageRenderDetailsByIdQueryBlocksMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryBlocksMapper {

    List<PageVersionBlock> GetPageBlocksAsync(@Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryBlocksMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQueryBlocksMapper">

    <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT
            m.[PageVersionBlockId],
            m.[PageVersionId],
            m.[PageTemplateRegionId],
            m.[PageBlockTypeId],
            m.[SerializedData],
            m.[Ordering],
            m.[CreateDate],
            m.[CreatorId],
            m.[UpdateDate],
            m.[PageBlockTypeTemplateId]
        FROM {{schema}}.[PageVersionBlock] m
        JOIN {{schema}}.[PageBlockType] bt ON bt.[PageBlockTypeId] = m.[PageBlockTypeId]
        WHERE NOT (bt.[IsArchived] = 1)
            AND m.[PageVersionId] IN
        <foreach item="item" collection="versionIds" open="(" separator="," close=")">
            #{item}
        </foreach>
    </select>

</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryBlocksMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryBlocksMapper {

    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderSummaryByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdQueryMapper">

    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT
            v.[PageVersionId],
            v.[PageId],
            v.[PageTemplateId],
            v.[Title],
            v.[MetaDescription],
            v.[WorkFlowStatusId],
            v.[CreateDate],
            v.[CreatorId],
            v.[ExcludeFromSitemap],
            v.[OpenGraphTitle],
            v.[OpenGraphDescription],
            v.[OpenGraphImageId],
            v.[DisplayVersion]
        FROM {{schema}}.[PageVersion] v
        JOIN {{schema}}.[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE NOT (t.[IsArchived] = 1)
            AND v.[PageId] = #{PageId}
            AND v.[PageVersionId] = #{pageVersionId}
    </select>

</mapper>
```

FILE: GetPageRenderSummaryByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryMapper {

    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId,
                                     @Param("pageVersionId") Integer pageVersionId);
}
```

FILE: GetPageRouteLookupQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryMapper">

    <select id="GetPagesAsync" resultType="Shop.Page">
        SELECT
            p.[PageId],
            p.[PageDirectoryId],
            p.[LocaleId],
            p.[UrlPath],
            p.[PageTypeId],
            p.[CreateDate],
            p.[CreatorId],
            p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode],
            p.[PublishDate],
            p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect],
            p.[LastPublishDate]
        FROM {{schema}}.[Page] p
    </select>

</mapper>
```

FILE: GetPageRouteLookupQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryMapper {

    List<Page> GetPagesAsync();
}
```

FILE: GetPageRouteLookupQueryPageVersionsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryPageVersionsMapper">

    <select id="GetPageVersionsAsync" resultType="map">
        SELECT
            v.[PageId],
            v.[PageVersionId],
            v.[Title],
            v.[WorkFlowStatusId],
            v.[CreateDate],
            v.[ExcludeFromSitemap],
            v.[PageTemplateId]
        FROM {{schema}}.[PageVersion] v
        JOIN {{schema}}.[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE NOT (t.[IsArchived] = 1)
    </select>

</mapper>
```

FILE: GetPageRouteLookupQueryPageVersionsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryPageVersionsMapper {

    List<Map<String, Object>> GetPageVersionsAsync();
}
```

FILE: GetPageRouteLookupQueryPageTemplatesMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryPageTemplatesMapper">

    <select id="GetPageTemplatesAsync" resultType="map">
        SELECT
            t.[PageTemplateId],
            CASE WHEN EXISTS (SELECT 1
                              FROM {{schema}}.[PageTemplateRegion] r
                              WHERE r.[PageTemplateId] = t.[PageTemplateId]
                                  AND NOT (r.[IsCustomEntityRegion] = 1))
                 THEN 1 ELSE 0 END AS [HasPageRegions],
            CASE WHEN EXISTS (SELECT 1
                              FROM {{schema}}.[PageTemplateRegion] r
                              WHERE r.[PageTemplateId] = t.[PageTemplateId]
                                  AND (r.[IsCustomEntityRegion] = 1))
                 THEN 1 ELSE 0 END AS [HasCustomEntityRegions]
        FROM {{schema}}.[PageTemplate] t
        WHERE NOT (t.[IsArchived] = 1)
    </select>

</mapper>
```

FILE: GetPageRouteLookupQueryPageTemplatesMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryPageTemplatesMapper {

    List<Map<String, Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookupQueryAccessRulesMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryAccessRulesMapper">

    <select id="GetAccessRulesAsync" resultType="Shop.PageAccessRule">
        SELECT
            r.[PageAccessRuleId],
            r.[PageId],
            r.[UserAreaCode],
            r.[RoleId],
            r.[CreatorId],
            r.[CreateDate]
        FROM {{schema}}.[PageAccessRule] r
        ORDER BY r.[UserAreaCode], r.[RoleId]
    </select>

</mapper>
```

FILE: GetPageRouteLookupQueryAccessRulesMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryAccessRulesMapper {

    List<PageAccessRule> GetAccessRulesAsync();
}
```

FILE: GetPageSummariesByIdRangeQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQueryMapper">

    <select id="QueryPages" resultType="Shop.Page">
        SELECT
            p.[PageId],
            p.[PageDirectoryId],
            p.[LocaleId],
            p.[UrlPath],
            p.[PageTypeId],
            p.[CreateDate],
            p.[CreatorId],
            p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode],
            p.[PublishDate],
            p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect],
            p.[LastPublishDate]
        FROM {{schema}}.[PagePublishStatusQuery] psq
        JOIN {{schema}}.[Page] p ON p.[PageId] = psq.[PageId]
        JOIN {{schema}}.[PageVersion] pv ON pv.[PageVersionId] = psq.[PageVersionId]
        JOIN {{schema}}.[PageTemplate] pt ON pt.[PageTemplateId] = pv.[PageTemplateId]
        WHERE psq.[PublishStatusQueryId] = #{publishStatusQueryId}
            AND NOT (pt.[IsArchived] = 1)
            AND p.[PageId] IN
        <foreach item="item" collection="PageIds" open="(" separator="," close=")">
            #{item}
        </foreach>
    </select>

</mapper>
```

FILE: GetPageSummariesByIdRangeQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryMapper {

    List<Page> QueryPages(@Param("PageIds") List<Integer> PageIds,
                          @Param("publishStatusQueryId") Short publishStatusQueryId);
}
```

FILE: GetPageTemplateDetailsByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.PageTemplate">
        SELECT
            t.[PageTemplateId],
            t.[PageTypeId],
            t.[FileName],
            t.[FullPath],
            t.[Name],
            t.[Description],
            t.[CustomEntityDefinitionCode],
            t.[CustomEntityModelType],
            t.[IsArchived],
            t.[CreateDate],
            t.[UpdateDate]
        FROM {{schema}}.[PageTemplate] t
        WHERE t.[PageTemplateId] = #{PageTemplateId}
    </select>

</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryMapper {

    List<PageTemplate> ExecuteAsync(@Param("PageTemplateId") Integer PageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            m.[PageVersionBlockId] AS [ChildEntityId],
            v.[PageId] AS [RootEntityId],
            v.[Title] AS [RootEntityTitle],
            CASE WHEN NOT EXISTS (SELECT 1
                                  FROM {{schema}}.[PagePublishStatusQuery] psq
                                  WHERE psq.[PageVersionId] = v.[PageVersionId])
                 THEN 1 ELSE 0 END AS [IsPreviousVersion]
        FROM {{schema}}.[PageVersionBlock] m
        JOIN {{schema}}.[PageVersion] v ON v.[PageVersionId] = m.[PageVersionId]
        JOIN {{schema}}.[PageBlockType] bt ON bt.[PageBlockTypeId] = m.[PageBlockTypeId]
        WHERE NOT (bt.[IsArchived] = 1)
            AND m.[PageVersionBlockId] IN
        <foreach item="item" collection="PageVersionBlockIds" open="(" separator="," close=")">
            #{item}
        </foreach>
    </select>

</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper {

    List<Map<String, Object>> ExecuteAsync(@Param("PageVersionBlockIds") List<Integer> PageVersionBlockIds);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryMapper">

    <select id="QueryBlock" resultType="map">
        SELECT
            m.[PageVersionBlockId],
            m.[PageVersionId],
            m.[PageTemplateRegionId],
            m.[PageBlockTypeId],
            m.[SerializedData],
            m.[Ordering],
            m.[CreateDate],
            m.[CreatorId],
            m.[UpdateDate],
            m.[PageBlockTypeTemplateId],
            bt.[FileName] AS [BlockTypeFileName]
        FROM {{schema}}.[PageVersionBlock] m
        JOIN {{schema}}.[PageBlockType] bt ON bt.[PageBlockTypeId] = m.[PageBlockTypeId]
        WHERE NOT (bt.[IsArchived] = 1)
            AND m.[PageVersionBlockId] = #{pageVersionBlockId}
    </select>

</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryMapper {

    List<Map<String, Object>> QueryBlock(@Param("pageVersionBlockId") Integer pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryOrderedBlockIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryOrderedBlockIdsMapper">

    <select id="GetOrderedBlockIds" resultType="map">
        SELECT
            m.[PageVersionBlockId]
        FROM {{schema}}.[PageVersionBlock] m
        JOIN {{schema}}.[PageBlockType] bt ON bt.[PageBlockTypeId] = m.[PageBlockTypeId]
        WHERE NOT (bt.[IsArchived] = 1)
            AND m.[PageVersionId] = #{PageVersionId}
            AND m.[PageTemplateRegionId] = #{PageTemplateRegionId}
        ORDER BY m.[Ordering]
    </select>

</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryOrderedBlockIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryOrderedBlockIdsMapper {

    List<Map<String, Object>> GetOrderedBlockIds(@Param("PageVersionId") Integer PageVersionId,
                                                 @Param("PageTemplateRegionId") Integer PageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            v.[PageVersionId] AS [ChildEntityId],
            v.[PageId] AS [RootEntityId],
            v.[Title] AS [RootEntityTitle],
            CASE WHEN NOT EXISTS (SELECT 1
                                  FROM {{schema}}.[PagePublishStatusQuery] psq
                                  WHERE psq.[PageVersionId] = v.[PageVersionId])
                 THEN 1 ELSE 0 END AS [IsPreviousVersion]
        FROM {{schema}}.[PageVersion] v
        WHERE v.[PageVersionId] IN
        <foreach item="item" collection="PageVersionIds" open="(" separator="," close=")">
            #{item}
        </foreach>
    </select>

</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryMapper {

    List<Map<String, Object>> ExecuteAsync(@Param("PageVersionIds") List<Integer> PageVersionIds);
}
```

FILE: GetPageVersionSummariesByPageIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageIdQueryMapper">

    <select id="Query" resultType="Shop.PageVersion">
        SELECT
            v.[PageVersionId],
            v.[PageId],
            v.[PageTemplateId],
            v.[Title],
            v.[MetaDescription],
            v.[WorkFlowStatusId],
            v.[CreateDate],
            v.[CreatorId],
            v.[ExcludeFromSitemap],
            v.[OpenGraphTitle],
            v.[OpenGraphDescription],
            v.[OpenGraphImageId],
            v.[DisplayVersion]
        FROM {{schema}}.[PageVersion] v
        JOIN {{schema}}.[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE NOT (t.[IsArchived] = 1)
            AND v.[PageId] = #{id}
        ORDER BY CASE WHEN (v.[WorkFlowStatusId] = 0) THEN 1 ELSE 0 END DESC,
                 v.[CreateDate] DESC
    </select>

</mapper>
```

FILE: GetPageVersionSummariesByPageIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQueryMapper {

    List<PageVersion> Query(@Param("id") Integer id);
}
```

FILE: GetRoleDetailsByRoleCodeQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQueryMapper">

    <select id="GetRoleCodesAsync" resultType="map">
        SELECT
            r.[RoleCode],
            r.[RoleId]
        FROM {{schema}}.[Role] r
        WHERE r.[RoleCode] IS NOT NULL
    </select>

</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCodeQueryMapper {

    List<Map<String, Object>> GetRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            u.[Email],
            u.[FirstName],
            u.[LastName]
        FROM {{schema}}.[User] u
        WHERE NOT (u.[IsSystemAccount] = 1)
            AND u.[DeletedDate] IS NULL
            AND u.[DeactivatedDate] IS NULL
            AND u.[UserId] = #{userId}
    </select>

</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryMapper {

    List<Map<String, Object>> ExecuteAsync(@Param("userId") Integer userId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT
            p.[PageId],
            p.[PageDirectoryId],
            p.[LocaleId],
            p.[UrlPath],
            p.[PageTypeId],
            p.[CreateDate],
            p.[CreatorId],
            p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode],
            p.[PublishDate],
            p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect],
            p.[LastPublishDate]
        FROM {{schema}}.[Page] p
        WHERE p.[PageId] = #{Id}
    </select>

</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdQueryMapper {

    List<Page> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT
            p.[PageId],
            p.[PageDirectoryId],
            p.[LocaleId],
            p.[UrlPath],
            p.[PageTypeId],
            p.[CreateDate],
            p.[CreatorId],
            p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode],
            p.[PublishDate],
            p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect],
            p.[LastPublishDate]
        FROM {{schema}}.[Page] p
        WHERE p.[PageId] = #{Id}
    </select>

</mapper>
```

FILE: GetUpdatePageCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQueryMapper {

    List<Page> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT
            d.[PageDirectoryId],
            d.[ParentPageDirectoryId],
            d.[Name],
            d.[UrlPath],
            d.[CreateDate],
            d.[CreatorId],
            d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect]
        FROM {{schema}}.[PageDirectory] d
        WHERE d.[PageDirectoryId] = #{Id}
    </select>

</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper {

    List<PageDirectory> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT
            d.[PageDirectoryId],
            d.[ParentPageDirectoryId],
            d.[Name],
            d.[UrlPath],
            d.[CreateDate],
            d.[CreatorId],
            d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect]
        FROM {{schema}}.[PageDirectory] d
        WHERE d.[PageDirectoryId] = #{Id}
    </select>

</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQueryMapper {

    List<PageDirectory> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            v.[MetaDescription],
            v.[OpenGraphDescription],
            v.[OpenGraphImageId],
            v.[OpenGraphTitle],
            v.[PageId],
            CASE WHEN (v.[ExcludeFromSitemap] = 1) THEN 0 ELSE 1 END AS [ShowInSiteMap],
            v.[Title]
        FROM {{schema}}.[PageVersion] v
        JOIN {{schema}}.[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE NOT (t.[IsArchived] = 1)
            AND v.[PageId] = #{Id}
            AND (v.[WorkFlowStatusId] = 0)
    </select>

</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQueryMapper {

    List<Map<String, Object>> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="map">
        SELECT
            m.[PageVersionBlockId],
            m.[PageVersionId],
            m.[PageTemplateRegionId],
            m.[PageBlockTypeId],
            m.[SerializedData],
            m.[Ordering],
            m.[CreateDate],
            m.[CreatorId],
            m.[UpdateDate],
            m.[PageBlockTypeTemplateId],
            bt.[FileName] AS [BlockTypeFileName]
        FROM {{schema}}.[PageVersionBlock] m
        JOIN {{schema}}.[PageBlockType] bt ON bt.[PageBlockTypeId] = m.[PageBlockTypeId]
        WHERE m.[PageVersionBlockId] = #{Id}
    </select>

</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQueryMapper {

    List<Map<String, Object>> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdateUserCommandByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT
            u.[UserId],
            u.[FirstName],
            u.[LastName],
            u.[DisplayName],
            u.[Email],
            u.[UniqueEmail],
            u.[Username],
            u.[UniqueUsername],
            u.[EmailDomainId],
            u.[Password],
            u.[PasswordHashVersion],
            u.[SecurityStamp],
            u.[DeletedDate],
            u.[DeactivatedDate],
            u.[LastPasswordChangeDate],
            u.[LastSignInDate],
            u.[PreviousSignInDate],
            u.[RequirePasswordChange],
            u.[RoleId],
            u.[UserAreaCode],
            u.[IsSystemAccount],
            u.[AccountVerifiedDate],
            u.[CreateDate],
            u.[CreatorId]
        FROM {{schema}}.[User] u
        WHERE u.[DeletedDate] IS NULL
            AND NOT (u.[IsSystemAccount] = 1)
            AND u.[UserId] = #{Id}
    </select>

</mapper>
```

FILE: GetUpdateUserCommandByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryMapper {

    List<User> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUserDetailsByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT
            u.[UserId],
            u.[FirstName],
            u.[LastName],
            u.[DisplayName],
            u.[Email],
            u.[UniqueEmail],
            u.[Username],
            u.[UniqueUsername],
            u.[EmailDomainId],
            u.[Password],
            u.[PasswordHashVersion],
            u.[SecurityStamp],
            u.[DeletedDate],
            u.[DeactivatedDate],
            u.[LastPasswordChangeDate],
            u.[LastSignInDate],
            u.[PreviousSignInDate],
            u.[RequirePasswordChange],
            u.[RoleId],
            u.[UserAreaCode],
            u.[IsSystemAccount],
            u.[AccountVerifiedDate],
            u.[CreateDate],
            u.[CreatorId]
        FROM {{schema}}.[User] u
        WHERE u.[UserId] = #{UserId}
    </select>

</mapper>
```

FILE: GetUserDetailsByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryMapper {

    List<User> ExecuteAsync(@Param("UserId") Integer UserId);
}
```

FILE: GetUserMicroSummaryByEmailQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT
            u.[UserId],
            u.[FirstName],
            u.[LastName],
            u.[DisplayName],
            u.[Email],
            u.[UniqueEmail],
            u.[Username],
            u.[UniqueUsername],
            u.[EmailDomainId],
            u.[Password],
            u.[PasswordHashVersion],
            u.[SecurityStamp],
            u.[DeletedDate],
            u.[DeactivatedDate],
            u.[LastPasswordChangeDate],
            u.[LastSignInDate],
            u.[PreviousSignInDate],
            u.[RequirePasswordChange],
            u.[RoleId],
            u.[UserAreaCode],
            u.[IsSystemAccount],
            u.[AccountVerifiedDate],
            u.[CreateDate],
            u.[CreatorId]
        FROM {{schema}}.[User] u
        WHERE u.[UserAreaCode] = #{UserAreaCode}
            AND u.[Email] = #{email}
    </select>

</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryMapper {

    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode,
                            @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQueryMapper">

    <select id="Query" resultType="Shop.User">
        SELECT
            u.[UserId],
            u.[FirstName],
            u.[LastName],
            u.[DisplayName],
            u.[Email],
            u.[UniqueEmail],
            u.[Username],
            u.[UniqueUsername],
            u.[EmailDomainId],
            u.[Password],
            u.[PasswordHashVersion],
            u.[SecurityStamp],
            u.[DeletedDate],
            u.[DeactivatedDate],
            u.[LastPasswordChangeDate],
            u.[LastSignInDate],
            u.[PreviousSignInDate],
            u.[RequirePasswordChange],
            u.[RoleId],
            u.[UserAreaCode],
            u.[IsSystemAccount],
            u.[AccountVerifiedDate],
            u.[CreateDate],
            u.[CreatorId]
        FROM {{schema}}.[User] u
        WHERE u.[UserId] = #{UserId}
    </select>

</mapper>
```

FILE: GetUserMicroSummaryByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryMapper {

    List<User> Query(@Param("UserId") Integer UserId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT
            u.[UserId],
            u.[FirstName],
            u.[LastName],
            u.[DisplayName],
            u.[Email],
            u.[UniqueEmail],
            u.[Username],
            u.[UniqueUsername],
            u.[EmailDomainId],
            u.[Password],
            u.[PasswordHashVersion],
            u.[SecurityStamp],
            u.[DeletedDate],
            u.[DeactivatedDate],
            u.[LastPasswordChangeDate],
            u.[LastSignInDate],
            u.[PreviousSignInDate],
            u.[RequirePasswordChange],
            u.[RoleId],
            u.[UserAreaCode],
            u.[IsSystemAccount],
            u.[AccountVerifiedDate],
            u.[CreateDate],
            u.[CreatorId]
        FROM {{schema}}.[User] u
        WHERE u.[UserAreaCode] = #{UserAreaCode}
            AND u.[UniqueUsername] = #{uniqueUsername}
    </select>

</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryMapper {

    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode,
                            @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryByIdQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQueryMapper">

    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT
            u.[UserId],
            u.[FirstName],
            u.[LastName],
            u.[DisplayName],
            u.[Email],
            u.[UniqueEmail],
            u.[Username],
            u.[UniqueUsername],
            u.[EmailDomainId],
            u.[Password],
            u.[PasswordHashVersion],
            u.[SecurityStamp],
            u.[DeletedDate],
            u.[DeactivatedDate],
            u.[LastPasswordChangeDate],
            u.[LastSignInDate],
            u.[PreviousSignInDate],
            u.[RequirePasswordChange],
            u.[RoleId],
            u.[UserAreaCode],
            u.[IsSystemAccount],
            u.[AccountVerifiedDate],
            u.[CreateDate],
            u.[CreatorId]
        FROM {{schema}}.[User] u
        WHERE u.[UserId] = #{UserId}
    </select>

</mapper>
```

FILE: GetUserSummaryByIdQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryMapper {

    List<User> ExecuteAsync(@Param("UserId") Integer UserId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailQueryMapper">

    <select id="RunAdditionalValidationAsync" resultType="map">
        SELECT
            u.[Email]
        FROM {{schema}}.[User] u
        WHERE u.[UserId] = #{userId}
    </select>

</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryMapper {

    List<Map<String, Object>> RunAdditionalValidationAsync(@Param("userId") Integer userId);
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, web search, repository, file or external context was used; only the message content and prior knowledge of MyBatis/EF Core semantics.",
    "Every class is placed in package Shop as instructed, replacing the input namespaces Cofoundry.Domain.Data and Cofoundry.Domain.Internal; every mapper document namespace is Shop.<MapperName>.",
    "The CofoundryDbContext.cs and all *Map.cs files carry no query; their content (default schema, table names, column names, key/relationship configuration) is folded into the entity classes and the SQL text of the mapper documents, so they produce no output file of their own. DbConstants.CofoundrySchema is written as {{schema}} everywhere.",
    "Mapper interfaces are named after the handler class that contains the query, with 'Handler' replaced by 'Mapper' (e.g. GetUserSummaryByIdQueryHandler -> GetUserSummaryByIdQueryMapper). Where one handler issues more than one distinct database query, each query gets its own mapper interface and document, named with the query method appended (e.g. GetPageRouteLookupQueryPageVersionsMapper).",
    "Method names are taken from the method in the source that builds the query (GetUserAsync, GetAllLocales, Query, QueryBlock, GetOrderedBlockIds, QueryPages, MapInheritedRules, RunAdditionalValidationAsync, QueryPageAsync, GetPageVersionBlocksAsync, GetPageBlocksAsync, GetPagesAsync, GetPageVersionsAsync, GetPageTemplatesAsync, GetAccessRulesAsync); where the query is written inline in ExecuteAsync the method is named ExecuteAsync. The C# 'Async' suffix is kept verbatim.",
    "Parameters keep the names the source gives them: query property names such as PageId, Id, UserId, UserAreaCode, PageDirectoryId, PageTemplateId, PageIds, PageVersionIds, PageVersionBlockIds, and local variable names such as userAreaCode, uniqueUsername, email, pageVersionId, userId, versionIds, pageDirectoryId, publishStatusQueryId.",
    "Entity classes contain only the properties that map to table columns. Reference navigations (Creator, Role, PageTemplate, PageDirectory, ...) and collection navigations (PageTags, PageVersions, AccessRules, Users, ChildPageDirectories, ...) have no columns; EF Core's Include/ThenInclude eager loading is a separate statement per navigation and cannot be expressed in a single <select>, so those collections are not populated. The row sets and filter predicates of the root queries are unaffected.",
    "Column/property renames in the input are handled by column aliasing: PageGroup.ParentGroupId is read from ParentPageGroupId; ImageAsset.DefaultAnchorLocation maps to ImageCropAnchorLocationId (no query selects it, so no alias is needed in the SQL).",
    "Boolean predicates follow the EF Core SQL Server translation: 'x == true'/'x' becomes column = 1, '!x' becomes NOT (column = 1) (rows whose bit column is NULL are excluded, as in the EF query), 'x == false' becomes column = 0, and negated boolean projections become CASE WHEN (col = 1) THEN 0 ELSE 1 END.",
    "Ordering by a boolean expression (OrderByDescending(v => v.WorkFlowStatusId == (int)WorkFlowStatus.Draft)) becomes ORDER BY CASE WHEN (...) THEN 1 ELSE 0 END DESC. WorkFlowStatus.Draft is assumed to be 0 and Published 1, and PublishStatusQuery.Latest 0 (the value is passed in as the parameter publishStatusQueryId rather than hard-coded).",
    " LINQ operators are translated as: Count() -> correlated (SELECT COUNT(*)); Any() -> EXISTS; x.Count() == 0 -> NOT EXISTS; a ?? b -> ISNULL(a, b); Contains(list) -> IN with <foreach>; ToDictionary/GroupBy/OrderBy in memory after materialisation are not translated (only the row set is returned).",
    "Queries whose source ends in a projection (new { ... }, new SomeQueryModel { ... }, Select(u => u.Email), Select(m => m.PageVersionBlockId)) use resultType=\"map\" and the interface returns List<Map<String, Object>>, because the required resultType values are a domain class or map; this includes the two scalar projections. Column aliases preserve the projection member names (NumPages, RootEntityId, RootEntityTitle, ChildEntityId, IsPreviousVersion, ShowInSiteMap, BlockTypeFileName, HasPageRegions, HasCustomEntityRegions, Name, ParentGroupId).",
    "In the GetPageDirectoryTreeQuery and GetAllPageGroupSummaries projections, referenced entities that EF would expand inline are flattened: the PageDirectory columns are returned as-is, the creator's User columns with a Creator_ prefix and the page group item count as NumPages.",
    "Commented-out LINQ in the input (GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, the else-branches of the QueryPageAsync methods, the PageVersion count in GetPageTemplateDetailsByIdQueryHandler) is not translated because it is not executable code; only the active statements are.",
    "C# DateTime is mapped to java.time.LocalDateTime; int? to Integer, bool to Boolean, bigint to Long, smallint to Short, binary(32) to byte[], nvarchar/char to String. JavaBean accessors are used (field EmailDomainId with getEmailDomainId/setEmailDomainId); MyBatis auto-mapping matches column labels to properties case-insensitively, so no alias is needed for the ordinary columns.",
    "ORDER BY clauses that the source leaves without a tiebreaker (e.g. OrderBy(UserAreaCode).ThenBy(RoleId)) are reproduced literally; SQL Server places NULLs first in those orderings.",
    "The mapper documents declare the standard MyBatis 3 mapper DOCTYPE, which MyBatis resolves from its own classpath when validating."
  ]
}
```