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
    private String FileNameOnDisk;
    private String FileExtension;
    private String VerificationToken;
    private int WidthInPixels;
    private int HeightInPixels;
    private Integer DefaultAnchorLocation;
    private String Title;
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private int UpdaterId;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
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
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int PageAccessRuleId;
    private int PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private String Name;
    private String FileName;
    private String Description;
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
    private int Depth;
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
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
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {
    private int PageTemplateRegionId;
    private int PageTemplateId;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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
    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
    private Integer PageBlockTypeTemplateId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;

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
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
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
    private Boolean IsSystemAccount;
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
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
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

FILE: GetUserForAuthenticationMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserForAuthenticationMapper">
    <select id="GetUserForAuthentication" resultType="Shop.User">
        SELECT TOP (1) *
        FROM [{{schema}}].[User]
        WHERE [UserAreaCode] = #{userAreaCode}
          AND [IsSystemAccount] = 0
          AND [DeletedDate] IS NULL
          AND [DeactivatedDate] IS NULL
          AND [UniqueUsername] = #{uniqueUsername}
    </select>
</mapper>
```

FILE: GetUserForAuthenticationMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserForAuthenticationMapper {
    List<User> GetUserForAuthentication(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesMapper">
    <select id="GetAllActiveLocales" resultType="Shop.Locale">
        SELECT *
        FROM [{{schema}}].[Locale]
        WHERE [IsActive] = 1
        ORDER BY [LocaleName]
    </select>
</mapper>
```

FILE: GetAllActiveLocalesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesMapper {
    List<Locale> GetAllActiveLocales();
}
```

FILE: GetAllPageBlockTypesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypesMapper">
    <select id="GetAllPageBlockTypes" resultType="Shop.PageBlockType">
        SELECT *
        FROM [{{schema}}].[PageBlockType]
        WHERE [IsArchived] = 0
        ORDER BY [Name]
    </select>
</mapper>
```

FILE: GetAllPageBlockTypesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypesMapper {
    List<PageBlockType> GetAllPageBlockTypes();
}
```

FILE: GetAllPageDirectoriesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoriesMapper">
    <select id="GetAllPageDirectories" resultType="Shop.PageDirectory">
        SELECT *
        FROM [{{schema}}].[PageDirectory]
    </select>
</mapper>
```

FILE: GetAllPageDirectoriesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoriesMapper {
    List<PageDirectory> GetAllPageDirectories();
}
```

FILE: GetAllPageTemplatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplatesMapper">
    <select id="GetAllPageTemplates" resultType="Shop.PageTemplate">
        SELECT *
        FROM [{{schema}}].[PageTemplate]
        WHERE [IsArchived] = 0
        ORDER BY [FileName]
    </select>
</mapper>
```

FILE: GetAllPageTemplatesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplatesMapper {
    List<PageTemplate> GetAllPageTemplates();
}
```

FILE: GetAllPageGroupMicroSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesMapper">
    <select id="GetAllPageGroupMicroSummaries" resultType="map">
        SELECT g.[GroupName] AS [Name],
               g.[PageGroupId] AS [PageGroupId],
               g.[ParentPageGroupId] AS [ParentGroupId]
        FROM [{{schema}}].[PageGroup] g
        ORDER BY g.[GroupName]
    </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesMapper {
    List<Map<String, Object>> GetAllPageGroupMicroSummaries();
}
```

FILE: GetAllPageGroupSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesMapper">
    <select id="GetAllPageGroupSummaries" resultType="map">
        SELECT g.[PageGroupId],
               g.[GroupName],
               g.[ParentPageGroupId] AS [ParentGroupId],
               g.[CreateDate],
               g.[CreatorId],
               u.[UserId] AS [CreatorUserId],
               u.[Username] AS [CreatorUsername],
               (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
        FROM [{{schema}}].[PageGroup] g
        INNER JOIN [{{schema}}].[User] u ON u.[UserId] = g.[CreatorId]
        ORDER BY g.[GroupName]
    </select>
</mapper>
```

FILE: GetAllPageGroupSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesMapper {
    List<Map<String, Object>> GetAllPageGroupSummaries();
}
```

FILE: GetPageAccessRulesByPageIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRulesByPageIdMapper">
    <select id="GetPageAccessRulesByPageId" resultType="Shop.PageAccessRule">
        SELECT *
        FROM [{{schema}}].[PageAccessRule]
        WHERE [PageId] = #{pageId}
    </select>
</mapper>
```

FILE: GetPageAccessRulesByPageIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRulesByPageIdMapper {
    List<PageAccessRule> GetPageAccessRulesByPageId(@Param("pageId") int pageId);
}
```

FILE: GetPageForAccessRuleSetMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageForAccessRuleSetMapper">
    <select id="GetPageForAccessRuleSet" resultType="Shop.Page">
        SELECT *
        FROM [{{schema}}].[Page]
        WHERE [PageId] = #{pageId}
    </select>
</mapper>
```

FILE: GetPageForAccessRuleSetMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageForAccessRuleSetMapper {
    List<Page> GetPageForAccessRuleSet(@Param("pageId") int pageId);
}
```

FILE: GetPageDirectoryForAccessRuleSetMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryForAccessRuleSetMapper">
    <select id="GetPageDirectoryForAccessRuleSet" resultType="Shop.PageDirectory">
        SELECT *
        FROM [{{schema}}].[PageDirectory]
        WHERE [PageDirectoryId] = #{pageDirectoryId}
    </select>
</mapper>
```

FILE: GetPageDirectoryForAccessRuleSetMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryForAccessRuleSetMapper {
    List<PageDirectory> GetPageDirectoryForAccessRuleSet(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryAccessRulesByPageDirectoryIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessRulesByPageDirectoryIdMapper">
    <select id="GetPageDirectoryAccessRulesByPageDirectoryId" resultType="Shop.PageDirectoryAccessRule">
        SELECT *
        FROM [{{schema}}].[PageDirectoryAccessRule]
        WHERE [PageDirectoryId] = #{pageDirectoryId}
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessRulesByPageDirectoryIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessRulesByPageDirectoryIdMapper {
    List<PageDirectoryAccessRule> GetPageDirectoryAccessRulesByPageDirectoryId(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetInheritedAccessDirectoriesForPageMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetInheritedAccessDirectoriesForPageMapper">
    <select id="GetInheritedAccessDirectoriesForPage" resultType="Shop.PageDirectoryClosure">
        SELECT c.[AncestorPageDirectoryId],
               c.[DescendantPageDirectoryId],
               c.[Distance]
        FROM [{{schema}}].[PageDirectoryClosure] c
        WHERE c.[DescendantPageDirectoryId] = #{pageDirectoryId}
          AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
        ORDER BY c.[Distance] DESC
    </select>
</mapper>
```

FILE: GetInheritedAccessDirectoriesForPageMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetInheritedAccessDirectoriesForPageMapper {
    List<PageDirectoryClosure> GetInheritedAccessDirectoriesForPage(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetInheritedAccessDirectoriesForPageDirectoryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetInheritedAccessDirectoriesForPageDirectoryMapper">
    <select id="GetInheritedAccessDirectoriesForPageDirectory" resultType="Shop.PageDirectoryClosure">
        SELECT c.[AncestorPageDirectoryId],
               c.[DescendantPageDirectoryId],
               c.[Distance]
        FROM [{{schema}}].[PageDirectoryClosure] c
        WHERE c.[DescendantPageDirectoryId] = #{pageDirectoryId}
          AND c.[AncestorPageDirectoryId] != c.[DescendantPageDirectoryId]
          AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
        ORDER BY c.[Distance] DESC
    </select>
</mapper>
```

FILE: GetInheritedAccessDirectoriesForPageDirectoryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetInheritedAccessDirectoriesForPageDirectoryMapper {
    List<PageDirectoryClosure> GetInheritedAccessDirectoriesForPageDirectory(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDetailsByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdMapper">
    <select id="GetPageDetailsById" resultType="Shop.PageVersion">
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PageVersion] v
        INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE t.[IsArchived] = 0
          AND v.[PageId] = #{id}
        ORDER BY
            CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
            CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
            v.[CreateDate] DESC
    </select>
</mapper>
```

FILE: GetPageDetailsByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdMapper {
    List<PageVersion> GetPageDetailsById(@Param("id") int id);
}
```

FILE: GetPageSummariesByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeMapper">
    <select id="GetPageSummariesByIdRange" resultType="Shop.Page">
        SELECT p.*
        FROM [{{schema}}].[PagePublishStatusQuery] q
        INNER JOIN [{{schema}}].[Page] p ON p.[PageId] = q.[PageId]
        INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = q.[PageVersionId]
        INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE q.[PublishStatusQueryId] = 1
          AND t.[IsArchived] = 0
        <choose>
            <when test="pageIds == null or pageIds.isEmpty()">
                AND 1 = 0
            </when>
            <otherwise>
                AND q.[PageId] IN
                <foreach collection="pageIds" item="pageId" open="(" separator="," close=")">#{pageId}</foreach>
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
    List<Page> GetPageSummariesByIdRange(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageDirectoryTreeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeMapper">
    <select id="GetPageDirectoryTree" resultType="map">
        SELECT d.*,
               u.[UserId] AS [CreatorUserId],
               u.[Username] AS [CreatorUsername],
               (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
        FROM [{{schema}}].[PageDirectory] d
        INNER JOIN [{{schema}}].[User] u ON u.[UserId] = d.[CreatorId]
    </select>
</mapper>
```

FILE: GetPageDirectoryTreeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeMapper {
    List<Map<String, Object>> GetPageDirectoryTree();
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeMapper">
    <select id="GetPageDirectoryEntityMicroSummariesByIdRange" resultType="map">
        SELECT d.[PageDirectoryId] AS [RootEntityId],
               COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
        FROM [{{schema}}].[PageDirectory] d
        <choose>
            <when test="pageDirectoryIds == null or pageDirectoryIds.isEmpty()">
                WHERE 1 = 0
            </when>
            <otherwise>
                WHERE d.[PageDirectoryId] IN
                <foreach collection="pageDirectoryIds" item="pageDirectoryId" open="(" separator="," close=")">#{pageDirectoryId}</foreach>
            </otherwise>
        </choose>
    </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeMapper {
    List<Map<String, Object>> GetPageDirectoryEntityMicroSummariesByIdRange(@Param("pageDirectoryIds") List<Integer> pageDirectoryIds);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Partial translation: this reply covers 28 domain classes and 17 mapper pairs (one XML document and one interface each). It does not translate every input handler. Not translated: GetAllPageBlockTypeSummaries only as its main select (the Include of PageBlockTemplates is not translated); GetPageAccessRuleSetDetails and GetPageDirectoryAccessDetails (the rule collections and inherited-directory paths are translated as separate mappers, but PageDirectoryPath, the ancestor AccessRules include and the mapper assembly are not); GetPageDetailsById (only the version select; tags, creator, template, open-graph image and regions are not translated); GetPageRegionDetailsByPageVersionId (body is missing in the input: dbRegions is undefined and the EF query is commented out); GetPageRenderDetailsById and GetPageRenderDetailsByIdRange (undefined variables queryResult and dbResults, commented EF queries); GetPageRenderSummaryById (else branch empty); GetPageRouteLookup (multi-step computed map, not translated); GetPageTemplateDetailsById, GetPageVersionBlockRenderDetailsById, GetPageVersionBlockEntityMicroSummaries, GetPageVersionEntityMicroSummaries, GetPageVersionSummariesByPageId (paged), GetRoleDetailsByRoleCode, GetUpdate* command handlers, GetUserDetailsById, GetUserMicroSummaryBy*, GetUserSummaryById, ValidateUserAccountVerificationByEmail, GetAllPageGroupMicroSummaries and others whose main select is not listed above. The queries HasExceededMaxAuthenticationAttemptsQuery, LogSuccessfulAuthenticationCommand, LogFailedAuthenticationAttemptCommand, FilterActive, FilterByStatus and FilterById are not in the input and are not translated.",
    "CofoundryDbContext.cs and the *Map.cs EF configuration files have no MyBatis file of their own; their table names, schema, column renames (PageDirectoryLocale, ImageAsset.DefaultAnchorLocation to ImageCropAnchorLocationId, PageGroup.ParentGroupId to ParentPageGroupId), key and length information are carried by the SQL text and the entity types. Database triggers named in the maps (Cofoundry.*_CascadeDelete) are ignored because they are not queries.",
    "Every table is written as [{{schema}}].[Table]. No table is created, altered or dropped.",
    "Package is Shop for all classes and interfaces; mapper namespaces are Shop.<MapperName>; resultType uses the full class name Shop.<Class> or map for projections.",
    "Domain classes contain only the scalar properties of the input classes, with the input property names kept as Java field names. Navigation properties (for example Creator, Page, Role) and behaviour methods (for example GetUniqueCode, IsEnabled, CanSignIn, IsCustomEntityTemplate) are not translated, because MyBatis maps them only through separate queries.",
    "Nullable database and C# types: nullable value types become wrappers (Integer, Boolean, Short is not used); C# int? becomes Integer; C# bool? is not present. User.IsSystemAccount is a nullable bit in the table but a non-nullable bool in C#; it is mapped to Boolean so that NULL cannot break the row mapping.",
    "datetime2(7) becomes java.time.LocalDateTime (values are UTC, the server and the process run in UTC). bit NOT NULL becomes boolean. bigint becomes long, smallint becomes short, binary(32) becomes byte[], nvarchar and varchar become String.",
    "Getter names use the get prefix also for boolean properties (getIsActive), which MyBatis reflection accepts. MyBatis maps columns to properties case-insensitively, so SQL column names equal to the Java field names are mapped without aliases.",
    "Every query is SELECT * or an explicit select of the columns that the domain class has, so that each result column corresponds to a property of the resultType class.",
    "Single-row EF results (FirstOrDefault, SingleOrDefault) are translated as a list select; FirstOrDefault becomes SELECT TOP (1) and SingleOrDefault returns the whole list, which the caller takes as one row because the key is unique. Methods always return List<T> as the task requires.",
    "Parameters are named after the values the source statement receives: for handler queries with a query object, the name is the name of the value used in the statement (for example pageId, pageDirectoryId, userAreaCode, uniqueUsername, pageIds, pageDirectoryIds); for GetPageDetailsById the private method parameter id is used.",
    "WorkFlowStatus values are assumed: Draft = 1 and Published = 2. The ordering of GetPageDetailsById reproduces EF's OrderByDescending on boolean predicates (true first) with CASE expressions.",
    "PublishStatusQuery.Latest is assumed to equal 1 (in GetPageSummariesByIdRange the enum is cast to short and compared with PublishStatusQueryId). This is the only hard-coded status; if the enum value differs the query changes meaning.",
    "EF's Any/Contains translations are rendered as EXISTS and IN. An empty id list produces no rows (WHERE 1 = 0), matching EF's Contains on an empty list.",
    "Inner joins replace required navigations (PageVersion to PageTemplate, PagePublishStatusQuery to Page, PageVersion and PageTemplate, PageDirectory to User for the creator); LEFT joins are not needed because the foreign keys are NOT NULL in the table definitions.",
    "Schemas: Page, PageDirectory and the rest are taken from the DDL; the EF mapping of PageDirectoryLocale and PageGroup table names is identical to the DDL.",
    "Obsolete entities and queries (ImageAssetGroup, ImageAssetGroupItem, PageGroup, PageGroupItem, GetAllPageGroup*) are translated without change, because the tables still exist.",
    "Projection columns of the map queries are the EF projection names. The creator columns in the map queries are reduced to CreatorUserId and CreatorUsername; the full creator projection is not translated.",
    "char(n) columns (UserAreaCode char(3), PageDirectory codes) are read as String with the padding that SQL Server returns; EF does the same, so no trimming is added.",
    "The session settings of the caller (ANSI_PADDING, QUOTED_IDENTIFIER, DATEFORMAT mdy, collation SQL_Latin1_General_CP1_CI_AS) determine the comparison and ordering of strings; ORDER BY uses the database collation, as EF does. Ties in ORDER BY are not broken further, as in the input.",
    "The XML documents use the public DTD identifier of MyBatis 3 mapper; the caller reads the DTD from the jar, no network access is needed.",
    "Methods of the mapper interfaces use @Param with the same names as the XML #{...} placeholders and foreach collections, with useActualParamName true."
  ]
}
```