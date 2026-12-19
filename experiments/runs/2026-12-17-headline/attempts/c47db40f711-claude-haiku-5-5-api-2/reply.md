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
    private String Description;
    private String FileName;
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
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
FILE: AuthenticateUserCredentialsGetUser.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsGetUser {
    List<User> getUser(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```
FILE: AuthenticateUserCredentialsGetUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsGetUser">
  <select id="getUser" resultType="Shop.User">
    SELECT TOP (1) u.* FROM [{{schema}}].[User] AS u
    WHERE u.UserAreaCode = #{userAreaCode}
      AND u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL
      AND u.UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```
FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocales {
    List<Locale> getAllLocales();
}
```
FILE: GetAllActiveLocales.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocales">
  <select id="getAllLocales" resultType="Shop.Locale">
    SELECT l.* FROM [{{schema}}].[Locale] AS l
    WHERE l.IsActive = 1
    ORDER BY l.LocaleName
  </select>
</mapper>
```
FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummaries {
    List<PageBlockType> getAllPageBlockTypes();
}
```
FILE: GetAllPageBlockTypeSummaries.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummaries">
  <select id="getAllPageBlockTypes" resultType="Shop.PageBlockType">
    SELECT p.* FROM [{{schema}}].[PageBlockType] AS p
    WHERE p.IsArchived = 0
    ORDER BY p.Name
  </select>
</mapper>
```
FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutes {
    List<PageDirectory> getAllPageDirectories();
}
```
FILE: GetAllPageDirectoryRoutes.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutes">
  <select id="getAllPageDirectories" resultType="Shop.PageDirectory">
    SELECT d.* FROM [{{schema}}].[PageDirectory] AS d
  </select>
</mapper>
```
FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummaries {
    List<Map<String, Object>> getAllPageGroupMicroSummaries();
}
```
FILE: GetAllPageGroupMicroSummaries.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummaries">
  <select id="getAllPageGroupMicroSummaries" resultType="map">
    SELECT g.GroupName AS Name, g.PageGroupId AS PageGroupId, g.ParentPageGroupId AS ParentGroupId
    FROM [{{schema}}].[PageGroup] AS g
    ORDER BY g.GroupName
  </select>
</mapper>
```
FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummaries {
    List<Map<String, Object>> getAllPageGroupSummaries();
}
```
FILE: GetAllPageGroupSummaries.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummaries">
  <select id="getAllPageGroupSummaries" resultType="map">
    SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId AS ParentGroupId, g.CreateDate, g.CreatorId,
      (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
    FROM [{{schema}}].[PageGroup] AS g
    ORDER BY g.GroupName
  </select>
</mapper>
```
FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummaries {
    List<PageTemplate> getAllPageTemplates();
}
```
FILE: GetAllPageTemplateMicroSummaries.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummaries">
  <select id="getAllPageTemplates" resultType="Shop.PageTemplate">
    SELECT t.* FROM [{{schema}}].[PageTemplate] AS t
    WHERE t.IsArchived = 0
    ORDER BY t.FileName
  </select>
</mapper>
```
FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageId {
    List<Page> getPage(@Param("pageId") int pageId);
}
```
FILE: GetPageAccessRuleSetDetailsByPageId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageId">
  <select id="getPage" resultType="Shop.Page">
    SELECT p.* FROM [{{schema}}].[Page] AS p
    WHERE p.PageId = #{pageId}
  </select>
</mapper>
```
FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdInheritedRules {
    List<PageDirectoryClosure> getInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```
FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdInheritedRules">
  <select id="getInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] AS c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```
FILE: GetPageDetailsById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsById {
    List<PageVersion> getPageVersion(@Param("pageId") int pageId);
}
```
FILE: GetPageDetailsById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsById">
  <select id="getPageVersion" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] AS v
    INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{pageId}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
      CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
      v.CreateDate DESC
  </select>
</mapper>
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryId {
    List<PageDirectory> getPageDirectory(@Param("pageDirectoryId") int pageDirectoryId);
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryId">
  <select id="getPageDirectory" resultType="Shop.PageDirectory">
    SELECT d.* FROM [{{schema}}].[PageDirectory] AS d
    WHERE d.PageDirectoryId = #{pageDirectoryId}
  </select>
</mapper>
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules {
    List<PageDirectoryClosure> getInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules">
  <select id="getInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] AS c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND c.AncestorPageDirectoryId != c.DescendantPageDirectoryId
      AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRange {
    List<Map<String, Object>> getPageDirectorySummaries(@Param("pageDirectoryIds") List<Integer> pageDirectoryIds);
}
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRange.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRange">
  <select id="getPageDirectorySummaries" resultType="map">
    SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
    FROM [{{schema}}].[PageDirectory] AS d
    WHERE d.PageDirectoryId IN (NULL<foreach collection="pageDirectoryIds" item="id" open="," separator="," close="">#{id}</foreach>)
  </select>
</mapper>
```
FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTree {
    List<Map<String, Object>> getPageDirectoryTree();
}
```
FILE: GetPageDirectoryTree.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTree">
  <select id="getPageDirectoryTree" resultType="map">
    SELECT d.*,
      (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
    FROM [{{schema}}].[PageDirectory] AS d
  </select>
</mapper>
```
FILE: GetPageRegionDetailsByPageVersionId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionId {
    List<PageVersionBlock> getPageVersionBlocks(@Param("pageVersionId") int pageVersionId);
}
```
FILE: GetPageRegionDetailsByPageVersionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionId">
  <select id="getPageVersionBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] AS b
    INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```
FILE: GetPageRenderDetailsById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsById {
    List<PageVersion> getSpecificPageVersion(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```
FILE: GetPageRenderDetailsById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsById">
  <select id="getSpecificPageVersion" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] AS v
    INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{pageId} AND v.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```
FILE: GetPageRenderDetailsByIdBlocks.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdBlocks {
    List<PageVersionBlock> getPageVersionBlocks(@Param("pageVersionId") int pageVersionId);
}
```
FILE: GetPageRenderDetailsByIdBlocks.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdBlocks">
  <select id="getPageVersionBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] AS b
    INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```
FILE: GetPageRenderDetailsByIdRangeBlocks.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeBlocks {
    List<PageVersionBlock> getPageVersionBlocks(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```
FILE: GetPageRenderDetailsByIdRangeBlocks.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeBlocks">
  <select id="getPageVersionBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] AS b
    INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionId IN (NULL<foreach collection="pageVersionIds" item="id" open="," separator="," close="">#{id}</foreach>)
  </select>
</mapper>
```
FILE: GetPageRenderSummaryById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryById {
    List<PageVersion> getSpecificPageVersion(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```
FILE: GetPageRenderSummaryById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryById">
  <select id="getSpecificPageVersion" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] AS v
    INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{pageId} AND v.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```
FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupPages {
    List<Page> getPages();
}
```
FILE: GetPageRouteLookupPages.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPages">
  <select id="getPages" resultType="Shop.Page">
    SELECT p.* FROM [{{schema}}].[Page] AS p
  </select>
</mapper>
```
FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupPageVersions {
    List<Map<String, Object>> getPageVersions();
}
```
FILE: GetPageRouteLookupPageVersions.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPageVersions">
  <select id="getPageVersions" resultType="map">
    SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
    FROM [{{schema}}].[PageVersion] AS v
    INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
  </select>
</mapper>
```
FILE: GetPageRouteLookupPageTemplates.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupPageTemplates {
    List<Map<String, Object>> getPageTemplates();
}
```
FILE: GetPageRouteLookupPageTemplates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPageTemplates">
  <select id="getPageTemplates" resultType="map">
    SELECT t.PageTemplateId,
      CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN 1 ELSE 0 END AS HasPageRegions,
      CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN 1 ELSE 0 END AS HasCustomEntityRegions
    FROM [{{schema}}].[PageTemplate] AS t
    WHERE t.IsArchived = 0
  </select>
</mapper>
```
FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupAccessRules {
    List<PageAccessRule> getAccessRules();
}
```
FILE: GetPageRouteLookupAccessRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupAccessRules">
  <select id="getAccessRules" resultType="Shop.PageAccessRule">
    SELECT r.* FROM [{{schema}}].[PageAccessRule] AS r
    ORDER BY r.UserAreaCode, r.RoleId
  </select>
</mapper>
```
FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRange {
    List<Page> getLatestPages(@Param("pageIds") List<Integer> pageIds);
}
```
FILE: GetPageSummariesByIdRange.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRange">
  <select id="getLatestPages" resultType="Shop.Page">
    SELECT pg.* FROM [{{schema}}].[PagePublishStatusQuery] AS q
    INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
    INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
    INNER JOIN [{{schema}}].[Page] AS pg ON pg.PageId = q.PageId
    WHERE q.PublishStatusQueryId = 1 AND t.IsArchived = 0
      AND q.PageId IN (NULL<foreach collection="pageIds" item="id" open="," separator="," close="">#{id}</foreach>)
  </select>
</mapper>
```
FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsById {
    List<PageTemplate> getPageTemplate(@Param("pageTemplateId") int pageTemplateId);
}
```
FILE: GetPageTemplateDetailsById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsById">
  <select id="getPageTemplate" resultType="Shop.PageTemplate">
    SELECT t.* FROM [{{schema}}].[PageTemplate] AS t
    WHERE t.PageTemplateId = #{pageTemplateId}
  </select>
</mapper>
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRange {
    List<Map<String, Object>> getBlockSummaries(@Param("pageVersionBlockIds") List<Integer> pageVersionBlockIds);
}
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRange">
  <select id="getBlockSummaries" resultType="map">
    SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS IsPreviousVersion
    FROM [{{schema}}].[PageVersionBlock] AS b
    INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
    INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionBlockId IN (NULL<foreach collection="pageVersionBlockIds" item="id" open="," separator="," close="">#{id}</foreach>)
  </select>
</mapper>
```
FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsById {
    List<Map<String, Object>> getBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```
FILE: GetPageVersionBlockRenderDetailsById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsById">
  <select id="getBlock" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM [{{schema}}].[PageVersionBlock] AS b
    INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionBlockId = #{pageVersionBlockId}
  </select>
</mapper>
```
FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdOrderedBlockIds {
    List<Integer> getOrderedBlockIds(@Param("pageVersionId") int pageVersionId, @Param("pageTemplateRegionId") int pageTemplateRegionId);
}
```
FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdOrderedBlockIds">
  <select id="getOrderedBlockIds" resultType="int">
    SELECT b.PageVersionBlockId
    FROM [{{schema}}].[PageVersionBlock] AS b
    INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionId = #{pageVersionId} AND b.PageTemplateRegionId = #{pageTemplateRegionId}
    ORDER BY b.Ordering
  </select>
</mapper>
```
FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRange {
    List<Map<String, Object>> getVersionSummaries(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```
FILE: GetPageVersionEntityMicroSummariesByIdRange.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRange">
  <select id="getVersionSummaries" resultType="map">
    SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS IsPreviousVersion
    FROM [{{schema}}].[PageVersion] AS v
    WHERE v.PageVersionId IN (NULL<foreach collection="pageVersionIds" item="id" open="," separator="," close="">#{id}</foreach>)
  </select>
</mapper>
```
FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageId {
    List<PageVersion> getPageVersions(@Param("pageId") int pageId, @Param("pageNumber") int pageNumber, @Param("pageSize") int pageSize);
}
```
FILE: GetPageVersionSummariesByPageId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageId">
  <select id="getPageVersions" resultType="Shop.PageVersion">
    SELECT v.* FROM [{{schema}}].[PageVersion] AS v
    INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{pageId}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
    OFFSET ((#{pageNumber} - 1) * #{pageSize}) ROWS FETCH NEXT #{pageSize} ROWS ONLY
  </select>
</mapper>
```
FILE: GetRoleDetailsByRoleCode.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCode {
    List<Map<String, Object>> getRoleCodes();
}
```
FILE: GetRoleDetailsByRoleCode.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCode">
  <select id="getRoleCodes" resultType="map">
    SELECT r.RoleCode, r.RoleId FROM [{{schema}}].[Role] AS r
    WHERE r.RoleCode IS NOT NULL
  </select>
</mapper>
```
FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandById {
    List<Map<String, Object>> getCurrentUser(@Param("userId") int userId);
}
```
FILE: GetUpdateCurrentUserCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandById">
  <select id="getCurrentUser" resultType="map">
    SELECT u.Email, u.FirstName, u.LastName FROM [{{schema}}].[User] AS u
    WHERE u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = #{userId}
  </select>
</mapper>
```
FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandById {
    List<Page> getPage(@Param("id") int id);
}
```
FILE: GetUpdatePageAccessRuleSetCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandById">
  <select id="getPage" resultType="Shop.Page">
    SELECT p.* FROM [{{schema}}].[Page] AS p
    WHERE p.PageId = #{id}
  </select>
</mapper>
```
FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandById {
    List<Page> getPage(@Param("id") int id);
}
```
FILE: GetUpdatePageCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandById">
  <select id="getPage" resultType="Shop.Page">
    SELECT p.* FROM [{{schema}}].[Page] AS p
    WHERE p.PageId = #{id}
  </select>
</mapper>
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandById {
    List<PageDirectory> getPageDirectory(@Param("id") int id);
}
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandById">
  <select id="getPageDirectory" resultType="Shop.PageDirectory">
    SELECT d.* FROM [{{schema}}].[PageDirectory] AS d
    WHERE d.PageDirectoryId = #{id}
  </select>
</mapper>
```
FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandById {
    List<PageDirectory> getPageDirectory(@Param("id") int id);
}
```
FILE: GetUpdatePageDirectoryCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandById">
  <select id="getPageDirectory" resultType="Shop.PageDirectory">
    SELECT d.* FROM [{{schema}}].[PageDirectory] AS d
    WHERE d.PageDirectoryId = #{id}
  </select>
</mapper>
```
FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandById {
    List<Map<String, Object>> getDraftVersion(@Param("id") int id);
}
```
FILE: GetUpdatePageDraftVersionCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandById">
  <select id="getDraftVersion" resultType="map">
    SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.Title,
      CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS ShowInSiteMap
    FROM [{{schema}}].[PageVersion] AS v
    INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{id} AND v.WorkFlowStatusId = 1
  </select>
</mapper>
```
FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandById {
    List<Map<String, Object>> getBlock(@Param("id") int id);
}
```
FILE: GetUpdatePageVersionBlockCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandById">
  <select id="getBlock" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM [{{schema}}].[PageVersionBlock] AS b
    INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE b.PageVersionBlockId = #{id}
  </select>
</mapper>
```
FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandById {
    List<User> getUser(@Param("id") int id);
}
```
FILE: GetUpdateUserCommandById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandById">
  <select id="getUser" resultType="Shop.User">
    SELECT u.* FROM [{{schema}}].[User] AS u
    WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = #{id}
  </select>
</mapper>
```
FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsById {
    List<User> getUser(@Param("userId") int userId);
}
```
FILE: GetUserDetailsById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsById">
  <select id="getUser" resultType="Shop.User">
    SELECT u.* FROM [{{schema}}].[User] AS u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```
FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmail {
    List<User> getUserByEmail(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```
FILE: GetUserMicroSummaryByEmail.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmail">
  <select id="getUserByEmail" resultType="Shop.User">
    SELECT u.* FROM [{{schema}}].[User] AS u
    WHERE u.UserAreaCode = #{userAreaCode} AND u.Email = #{email}
  </select>
</mapper>
```
FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryById {
    List<User> getUser(@Param("userId") int userId);
}
```
FILE: GetUserMicroSummaryById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryById">
  <select id="getUser" resultType="Shop.User">
    SELECT u.* FROM [{{schema}}].[User] AS u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```
FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsername {
    List<User> getUserByUniqueUsername(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```
FILE: GetUserMicroSummaryByUsername.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsername">
  <select id="getUserByUniqueUsername" resultType="Shop.User">
    SELECT u.* FROM [{{schema}}].[User] AS u
    WHERE u.UserAreaCode = #{userAreaCode} AND u.UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```
FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryById {
    List<User> getUser(@Param("userId") int userId);
}
```
FILE: GetUserSummaryById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryById">
  <select id="getUser" resultType="Shop.User">
    SELECT u.* FROM [{{schema}}].[User] AS u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```
FILE: ValidateUserAccountVerificationByEmail.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmail {
    List<Map<String, Object>> getEmail(@Param("userId") int userId);
}
```
FILE: ValidateUserAccountVerificationByEmail.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmail">
  <select id="getEmail" resultType="map">
    SELECT u.Email FROM [{{schema}}].[User] AS u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```
REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table in SQL is written as [{{schema}}].[Table]; the brackets avoid clashes with reserved words such as User.",
    "Table names are the class names (EF ToTable with nameof, and the literal PageDirectoryLocale). Columns are the property names, except PageGroup.ParentGroupId, which reads column ParentPageGroupId as the PageGroupMap change states, and aliased to ParentGroupId in the queries. ImageAsset.DefaultAnchorLocation is an Integer field whose column is ImageCropAnchorLocationId; no translated query selects ImageAsset, so no alias is needed yet.",
    "CofoundryDbContext.cs and the *Map.cs files only configure (tables, keys, lengths, triggers, relations, schema). They produce no output file. Their table names are used in the SQL; triggers, lengths, keys and relations are not carried over, because the translated code only reads.",
    "Domain classes carry scalar columns only. Navigation properties and collections, NavigationPropertyNotInitializedException getters, C# methods (GetId, IsEnabled, CanSignIn, IsCustomEntityTemplate, IsAnonymousRole, IsSuperAdminRole, GetUniqueCode, GetRequiredUniqueCode, GetVersionBlockId), attributes such as Obsolete and the interfaces are not translated.",
    "Type mapping: DateTime and DateTime? become java.time.LocalDateTime (built-in MyBatis 3.5 handler); int? becomes Integer; bool becomes boolean and is compared with 1 and 0 on bit columns; short stays short; byte[] stays byte[]. Getters for booleans are named getX, as the input names them.",
    "Include and ThenInclude calls are not translated as separate queries. Their rows are not returned; only the root rows of each LINQ query are. Required references that the query filters on become INNER JOIN.",
    "Projections return resultType map; the keys are the aliases of the projected members (for example RootEntityId, NumPages). Java return type is List of Map of String to Object, or List of Integer for a single int column.",
    "Enum values not in the input are assumed: WorkFlowStatus Draft = 1 and Published = 2; PublishStatusQuery Latest = 1. These must be checked against the enum definitions before use.",
    "GetPageVersionSummariesByPageId: ToPagedResultAsync is not in the input. It is assumed to take the one-based pageNumber and the pageSize of the query and to apply OFFSET/FETCH; the total count query of the paged result is not translated.",
    "A list parameter is written as IN (NULL, ...) so that an empty list yields no rows instead of invalid SQL. The list is expanded with foreach under the name the source gives it.",
    "Parameters derived in C# take the names of the value they carry: uniqueUsername (after UniquifyUsername), email (after NormalizeEmail), pageDirectoryId (the page's directory), pageVersionId (the page's version), pageVersionIds and pageIds and pageVersionBlockIds (id lists). The caller passes these already converted.",
    "FirstOrDefaultAsync becomes SELECT TOP (1) with the ordering the handler gives. SingleOrDefaultAsync becomes a plain filter on the key, relying on uniqueness of the key columns named there.",
    "Values from the in-memory entity definition repository (EntityDefinitionName, EntityDefinitionCode) are not SQL and are not selected. RootEntityTitle for page directories is COALESCE(Name, UrlPath), as in the handler.",
    "Creator navigation projections (GetAllPageGroupSummaries, GetPageDirectoryTree) are not translated; the row set is unchanged because CreatorId is a required foreign key. The NumPages count is a correlated subquery.",
    "Queries where the excerpt leaves the code out or only comments it out are not translated: GetRegionsAsync of GetPageRegionDetailsByPageVersionIdQueryHandler (its text is commented out and refers to an undefined dbRegions); GetPagesAsync of GetPageRenderDetailsByIdRangeQueryHandler (only a dynamic status filter, commented out); the non-SpecificVersion branches of GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler (commented out, dynamic).",
    "Also not translated: the NumPages CountAsync of GetPageTemplateDetailsByIdQueryHandler (a scalar), GetCustomTemplate of GetPageVersionBlockRenderDetailsByIdQueryHandler (LINQ over an in-memory collection), and all write operations (LogResultAsync, the password rehash) and the queries of other handlers that are not in the input.",
    "The rewritten parts marked as excerpt notes (for example Any in place of Count, Where in place of the extension methods) are taken as the query to translate, not the original text.",
    "Mapper interface, mapper namespace and method names are chosen here: the handler name without its suffix, followed by a part naming the query. Each interface is in package Shop with the file named after it.",
    "The XML mappers use the MyBatis 3 DTD public identifier. Comparisons use != rather than <> so that no character needs escaping. Only the MyBatis classes named in the form are imported.",
    "SQL Server 2022 T-SQL is assumed: TOP (1), OFFSET/FETCH, COALESCE, CASE and EXISTS are used as in the EF translation."
  ]
}
```