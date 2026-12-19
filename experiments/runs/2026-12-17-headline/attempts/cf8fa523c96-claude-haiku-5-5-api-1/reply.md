FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {
    private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAsset {
    private int ImageAssetId;
    private String FileName;
    private int WidthInPixels;
    private int HeightInPixels;
    private String FileExtension;
    private long FileSizeInBytes;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private Integer DefaultAnchorLocation;
    private int UpdaterId;
    private String Title;
    private LocalDateTime FileUpdateDate;
    private String FileNameOnDisk;
    private String VerificationToken;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroup {
    private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int ImageAssetId;
    private int ImageAssetGroupId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    private int Ordering;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int ImageAssetId;
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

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
    private LocalDateTime CreateDate;
    private int CreatorId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime LastPublishDate;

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
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int PageAccessRuleId;
    private int PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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
    private LocalDateTime CreateDate;
    private boolean IsArchived;
    private LocalDateTime UpdateDate;

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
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
    private LocalDateTime CreateDate;
    private int CreatorId;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    private int LocaleId;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private int PageDirectoryId;
    private String FullUrlPath;
    private int Depth;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroup {
    private int PageGroupId;
    private String GroupName;
    private Integer ParentGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int PageId;
    private int PageGroupId;
    private int Ordering;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private int PageId;
    private short PublishStatusQueryId;
    private int PageVersionId;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private int PageId;
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {
    private int PageTemplateId;
    private String FileName;
    private String Description;
    private LocalDateTime CreateDate;
    private String FullPath;
    private String Name;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private int PageTypeId;
    private boolean IsArchived;
    private LocalDateTime UpdateDate;

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {
    private int PageTemplateRegionId;
    private int PageTemplateId;
    private String Name;
    private LocalDateTime CreateDate;
    private boolean IsCustomEntityRegion;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersion {
    private int PageVersionId;
    private int PageId;
    private int PageTemplateId;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private int DisplayVersion;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int PageVersionBlockId;
    private int PageVersionId;
    private int PageTemplateRegionId;
    private int PageBlockTypeId;
    private String SerializedData;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private Integer PageBlockTypeTemplateId;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private int RoleId;
    private int PermissionId;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Tag {
    private int TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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
    private String Email;
    private String Username;
    private String Password;
    private LocalDateTime CreateDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime PreviousSignInDate;
    private LocalDateTime LastSignInDate;
    private boolean RequirePasswordChange;
    private Integer CreatorId;
    private int RoleId;
    private String UserAreaCode;
    private Integer PasswordHashVersion;
    private Boolean IsSystemAccount;
    private Integer EmailDomainId;
    private String UniqueEmail;
    private String UniqueUsername;
    private String SecurityStamp;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private String DisplayName;

    public int getUserId() { return UserId; }
    public void setUserId(int UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public String getUsername() { return Username; }
    public void setUsername(String Username) { this.Username = Username; }
    public String getPassword() { return Password; }
    public void setPassword(String Password) { this.Password = Password; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: GetAllActiveLocalesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesMapper">
  <select id="getAllActiveLocales" resultType="Shop.Locale">
    SELECT [l].*
    FROM [{{schema}}].[Locale] AS [l]
    WHERE [l].[IsActive] = 1
    ORDER BY [l].[LocaleName]
  </select>
</mapper>
```

FILE: GetAllActiveLocalesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesMapper {
    List<Locale> getAllActiveLocales();
}
```

FILE: GetAllPageTemplateMicroSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesMapper">
  <select id="getAllPageTemplateMicroSummaries" resultType="Shop.PageTemplate">
    SELECT [p].*
    FROM [{{schema}}].[PageTemplate] AS [p]
    WHERE [p].[IsArchived] = 0
    ORDER BY [p].[FileName]
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesMapper {
    List<PageTemplate> getAllPageTemplateMicroSummaries();
}
```

FILE: GetAllPageBlockTypeSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesMapper">
  <select id="getAllPageBlockTypeSummaries" resultType="Shop.PageBlockType">
    SELECT [t].*
    FROM [{{schema}}].[PageBlockType] AS [t]
    WHERE [t].[IsArchived] = 0
    ORDER BY [t].[Name]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesMapper {
    List<PageBlockType> getAllPageBlockTypeSummaries();
}
```

FILE: GetAllPageGroupMicroSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesMapper">
  <select id="getAllPageGroupMicroSummaries" resultType="map">
    SELECT [g].[GroupName] AS [Name],
           [g].[PageGroupId] AS [PageGroupId],
           [g].[ParentPageGroupId] AS [ParentGroupId]
    FROM [{{schema}}].[PageGroup] AS [g]
    ORDER BY [g].[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesMapper {
    List<Map<String, Object>> getAllPageGroupMicroSummaries();
}
```

FILE: GetAllPageDirectoryRoutesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesMapper">
  <select id="getAllPageDirectoryRoutes" resultType="Shop.PageDirectory">
    SELECT [d].*
    FROM [{{schema}}].[PageDirectory] AS [d]
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesMapper {
    List<PageDirectory> getAllPageDirectoryRoutes();
}
```

FILE: GetPageVersionByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionByIdMapper">
  <select id="getPageVersionById" resultType="Shop.PageVersion">
    SELECT TOP (1) [v].*
    FROM [{{schema}}].[PageVersion] AS [v]
    INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
    WHERE [t].[IsArchived] = 0
      AND [v].[PageId] = #{id}
    ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
             CASE WHEN [v].[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
             [v].[CreateDate] DESC
  </select>
</mapper>
```

FILE: GetPageVersionByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionByIdMapper {
    List<PageVersion> getPageVersionById(@Param("id") int id);
}
```

FILE: GetPageSummariesByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeMapper">
  <select id="getPageSummariesByIdRange" resultType="Shop.Page">
    SELECT [pg].*
    FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
    INNER JOIN [{{schema}}].[Page] AS [pg] ON [pg].[PageId] = [q].[PageId]
    INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [q].[PageVersionId]
    INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
    WHERE [q].[PublishStatusQueryId] = 1
      AND [t].[IsArchived] = 0
    <choose>
      <when test="pageIds.size() > 0">
        AND [pg].[PageId] IN
        <foreach collection="pageIds" item="pageId" open="(" separator="," close=")">#{pageId}</foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeMapper {
    List<Page> getPageSummariesByIdRange(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetUserMicroSummaryByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailMapper">
  <select id="getUserMicroSummaryByEmail" resultType="Shop.User">
    SELECT [u].*
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserAreaCode] = #{userAreaCode}
      AND [u].[Email] = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailMapper {
    List<User> getUserMicroSummaryByEmail(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameMapper">
  <select id="getUserMicroSummaryByUsername" resultType="Shop.User">
    SELECT [u].*
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserAreaCode] = #{userAreaCode}
      AND [u].[UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameMapper {
    List<User> getUserMicroSummaryByUsername(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserMicroSummaryByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdMapper">
  <select id="getUserMicroSummaryById" resultType="Shop.User">
    SELECT [u].*
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdMapper {
    List<User> getUserMicroSummaryById(@Param("userId") int userId);
}
```

FILE: AuthenticateUserCredentialsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsMapper">
  <select id="getUser" resultType="Shop.User">
    SELECT TOP (1) [u].*
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserAreaCode] = #{userAreaCode}
      AND [u].[IsSystemAccount] = 0
      AND [u].[DeletedDate] IS NULL
      AND [u].[DeactivatedDate] IS NULL
      AND [u].[UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsMapper {
    List<User> getUser(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: ValidateUserAccountVerificationByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailMapper">
  <select id="getUserEmailById" resultType="java.lang.String">
    SELECT [u].[Email]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserId] = #{userId}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailMapper {
    List<String> getUserEmailById(@Param("userId") int userId);
}
```

FILE: GetRoleDetailsByRoleCodeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeMapper">
  <select id="getRoleCodes" resultType="map">
    SELECT [r].[RoleCode] AS [RoleCode],
           [r].[RoleId] AS [RoleId]
    FROM [{{schema}}].[Role] AS [r]
    WHERE [r].[RoleCode] IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCodeMapper {
    List<Map<String, Object>> getRoleCodes();
}
```

FILE: GetUpdatePageDraftVersionCommandByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdMapper">
  <select id="getUpdatePageDraftVersionCommandById" resultType="map">
    SELECT [v].[MetaDescription] AS [MetaDescription],
           [v].[OpenGraphDescription] AS [OpenGraphDescription],
           [v].[OpenGraphImageId] AS [OpenGraphImageId],
           [v].[OpenGraphTitle] AS [OpenGraphTitle],
           [v].[PageId] AS [PageId],
           CAST(CASE WHEN [v].[ExcludeFromSitemap] = 1 THEN 0 ELSE 1 END AS bit) AS [ShowInSiteMap],
           [v].[Title] AS [Title]
    FROM [{{schema}}].[PageVersion] AS [v]
    INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
    WHERE [t].[IsArchived] = 0
      AND [v].[PageId] = #{id}
      AND [v].[WorkFlowStatusId] = 1
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdMapper {
    List<Map<String, Object>> getUpdatePageDraftVersionCommandById(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "This translation is partial. It covers all 29 table-backed entity classes and 14 queries whose database reads are plain enough to state as one SQL text. Everything else is left out, as listed below, and the translation does not claim to cover every input file.",
    "Package: all classes and mapper interfaces use package Shop, as the example in the rules states. The mapper namespaces are Shop.<MapperName>.",
    "Entity classes carry scalar column properties only. Navigation properties and collections (Creator, Page, Role, PageVersions and so on) are left out, because the mapper documents do not map associations. The methods on the entity classes (IsEnabled, CanSignIn, GetUniqueCode, IsCustomEntityTemplate, GetId, GetVersionBlockId and the like) are left out.",
    "Entity interfaces and attributes of the input (IEntityAccessRule, ICreateAuditable, IUpdateAuditable and so on) are left out, because they belong to types outside the excerpt.",
    "Type mapping: int to int, or Integer where the column is nullable; bit NOT NULL to boolean, bit NULL to Boolean; bigint to long; smallint to short; char and nvarchar and varchar to String; binary(32) to byte[]; datetime2(7) to java.time.LocalDateTime, or the nullable form as the column requires.",
    "Boolean and Integer wrappers are used for nullable columns. The C# property IsSystemAccount is bool in the input but its column is nullable, so Boolean is used.",
    "Getter names keep the input names with get and set prefixes, including getIsActive, getIsArchived and similar for boolean properties.",
    "ImageAsset.DefaultAnchorLocation maps to the column ImageCropAnchorLocationId in the input. The Java property keeps the input name. No mapper in this translation selects ImageAsset, so no alias is written; any future mapper must write ImageCropAnchorLocationId AS DefaultAnchorLocation.",
    "PageGroup.ParentGroupId maps to the column ParentPageGroupId, as the input's corrected PageGroupMap states. The mapper GetAllPageGroupMicroSummariesMapper aliases the column as ParentGroupId.",
    "Mapper interface and file names: each mapper is named after its source query with the suffix Mapper; the method name is the source query or method name with its first letter in lower case; the parameters keep the input names (for example userAreaCode, uniqueUsername, userId, pageIds, id, email).",
    "Results of mappers that return a projection use resultType map, and the interface returns List<Map<String, Object>>. Column labels are the keys.",
    "Queries returning one entity or one row (FirstOrDefault or SingleOrDefault) return a List in the interface. FirstOrDefault becomes SELECT TOP (1); SingleOrDefault is not limited, so more than one matching row is returned as a list instead of raising an error.",
    "FirstOrDefault and other queries without an OrderBy carry no ORDER BY, except where the source orders the rows.",
    "Boolean LINQ expressions: !x on a bool column becomes x = 0 (or x = 1 where the source compares to true). The Draft and Published order keys of GetPageVersionById become CASE expressions ordering descending.",
    "WorkFlowStatus values are assumed Draft = 1 and Published = 2, because the enum is not in the excerpt. The draft filter of GetUpdatePageDraftVersionCommandById uses 1.",
    "PublishStatusQuery.Latest is assumed to be 1, the smallint stored in PagePublishStatusQuery.PublishStatusQueryId, because the enum is not in the excerpt.",
    "Left-join Includes of optional relations do not change the rows and are not written. Inner joins are written only where the source filters on a related row (PageVersion to PageTemplate for IsArchived, PagePublishStatusQuery to Page, PageVersion and PageTemplate).",
    "Collection Includes (PageBlockTemplates, AccessRules, PageDirectoryLocales, PageTags and similar) are not translated, because the entity classes have no collections. The rows of the main entity are returned.",
    "The empty-list case of the IN list in GetPageSummariesByIdRangeMapper yields no rows, matching the LINQ Contains over an empty list.",
    "The text of the IN list uses OGNL in the test attribute; the > character is legal inside an XML attribute. The DTD reference uses the MyBatis URL; MyBatis resolves it from its own resources.",
    "The user-area filter, the unique-username filter and the email filter are written with the exact column comparisons of the input. The character column UserAreaCode is compared as char(3), so padding follows SQL Server rules.",
    "ValidateUserAccountVerificationByEmail takes its user id as an int, which the input does not state; the input's Data.UserId is assumed to be int.",
    "Not translated, query handler by query handler: AuthenticateUserCredentialsQueryHandler (password verification, rehash and logging writes are out of the excerpt; the read is translated as AuthenticateUserCredentialsMapper). GetAllPageBlockTypeSummariesQueryHandler, GetAllPageDirectoryRoutesQueryHandler and GetAllPageTemplateMicroSummariesQueryHandler are partly translated (rows only, see above). GetAllPageGroupSummariesQueryHandler (requires the Creator join and a count subquery) is not translated. GetPageAccessRuleSetDetailsByPageIdQueryHandler, GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler and GetUpdatePageAccessRuleSetCommandByIdQueryHandler are not translated; their inherited-rules query is a correlated Any and their Page/PageDirectory reads are single-row reads. GetPageDetailsByIdQueryHandler is partly translated (GetPageVersionById). GetPageRegionDetailsByPageVersionIdQueryHandler, GetPageRenderDetailsByIdQueryHandler and GetPageRenderDetailsByIdRangeQueryHandler are not translated: the input's own text contains commented-out or undefined variables in these paths (dbRegions, queryResult, dbResults), and the publish-status choice is made at run time. GetPageRenderSummaryByIdQueryHandler, GetPageRouteLookupQueryHandler and GetPageVersionSummariesByPageIdQueryHandler are not translated (paging, cache, in-memory grouping and projection classes outside the excerpt). GetPageSummariesByIdRangeQueryHandler is translated as GetPageSummariesByIdRangeMapper. GetPageTemplateDetailsByIdQueryHandler, GetPageVersionBlockRenderDetailsByIdQueryHandler, GetPageVersionEntityMicroSummariesByIdRangeQueryHandler, GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler, GetUpdatePageCommandByIdQueryHandler, GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler, GetUpdatePageDirectoryCommandByIdQueryHandler, GetUpdatePageVersionBlockCommandByIdQueryHandler, GetUpdateUserCommandByIdQueryHandler, GetUserDetailsByIdQueryHandler, GetUserSummaryByIdQueryHandler, GetUserMicroSummaryByIdQueryHandler (translated as GetUserMicroSummaryByIdMapper only), GetAllActiveLocalesQueryHandler (translated), GetAllPageGroupMicroSummariesQueryHandler (translated), GetRoleDetailsByRoleCodeQueryHandler (the role code read is translated as GetRoleDetailsByRoleCodeMapper; the repository and cache calls are not), GetUpdateCurrentUserCommandByIdQueryHandler (not translated), and the mapper-driven and cache-driven parts of the others.",
    "Not translated, input files: CofoundryDbContext.cs (the DbSet list; the tables are reached through the mapper documents), and all *Map.cs files (EntityTypeConfiguration classes). Their content is configuration and is carried by the table names in the SQL and the column names of the entity classes, not by a Java file. Hence no file for them.",
    "Excerpt classes outside the 29 tables, such as the classes of the excerpt's obsolete groups beyond PageGroup and PageGroupItem, and the Permission and Role logic, are handled as their columns only.",
    "The schema placeholder {{schema}} is written as the schema of every table reference in the mapper SQL text, in the form [{{schema}}].[Table].",
    "Mapper methods that perform reads only; no insert, update or delete is translated, and no SQL writes a table.",
    "The Include of ImageAssets and other rows outside the query's own results is not translated; the translated queries return the rows of their own table or of a joined table only as the filter requires.",
    "Dates are read as LocalDateTime without time zone conversion, as the input's IsUtc configuration is not translated."
  ]
}
```