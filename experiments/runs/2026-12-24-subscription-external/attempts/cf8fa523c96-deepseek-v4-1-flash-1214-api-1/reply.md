FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class EmailDomain {
    private Integer EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;
    private List<User> Users;

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> Users) { this.Users = Users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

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
    private User Creator;
    private LocalDateTime UpdateDate;
    private Integer UpdaterId;
    private User Updater;
    private List<ImageAssetGroupItem> ImageAssetGroupItems;
    private List<ImageAssetTag> ImageAssetTags;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public Integer getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(Integer WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public Integer getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(Integer HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public Long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(Long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(Integer UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> ImageAssetTags) { this.ImageAssetTags = ImageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class ImageAssetGroup {
    private Integer ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;
    private List<ImageAssetGroupItem> ImageAssetGroupItems;
    private List<ImageAssetGroup> ChildImageAssetGroups;

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> ChildImageAssetGroups) { this.ChildImageAssetGroups = ChildImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private Integer ImageAssetId;
    private ImageAsset ImageAsset;
    private Integer ImageAssetGroupId;
    private ImageAssetGroup ImageAssetGroup;
    private Integer Ordering;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private Integer ImageAssetId;
    private ImageAsset ImageAsset;
    private Integer TagId;
    private Tag Tag;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Locale {
    private Integer LocaleId;
    private Integer ParentLocaleId;
    private Locale ParentLocale;
    private String IETFLanguageTag;
    private String LocaleName;
    private Boolean IsActive;
    private List<Locale> ChildLocales;

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public Boolean getIsActive() { return IsActive; }
    public void setIsActive(Boolean IsActive) { this.IsActive = IsActive; }
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class Page {
    private Integer PageId;
    private Integer PageDirectoryId;
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    private Locale Locale;
    private String UrlPath;
    private Integer PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;
    private List<PageGroupItem> PageGroupItems;
    private List<PageTag> PageTags;
    private List<PageVersion> PageVersions;
    private List<PagePublishStatusQuery> PagePublishStatusQueries;
    private List<PageAccessRule> AccessRules;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private Integer PageAccessRuleId;
    private Integer PageId;
    private Page Page;
    private String UserAreaCode;
    private UserArea UserArea;
    private Integer RoleId;
    private Role Role;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(Integer PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageBlockType {
    private Integer PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private Boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    private List<PageBlockTypeTemplate> PageBlockTemplates;
    private List<PageVersionBlock> PageVersionBlocks;

    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private Integer PageBlockTypeTemplateId;
    private Integer PageBlockTypeId;
    private PageBlockType PageBlockType;
    private String Name;
    private String Description;
    private String FileName;
    private LocalDateTime CreateDate;

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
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
import java.util.List;

public class PageDirectory {
    private Integer PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;
    private List<Page> Pages;
    private List<PageDirectory> ChildPageDirectories;
    private List<PageDirectoryLocale> PageDirectoryLocales;
    private List<PageDirectoryAccessRule> AccessRules;
    private List<PageDirectoryClosure> AncestorPageDirectories;
    private List<PageDirectoryClosure> DescendantPageDirectories;
    private PageDirectoryPath PageDirectoryPath;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> Pages) { this.Pages = Pages; }
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> ChildPageDirectories) { this.ChildPageDirectories = ChildPageDirectories; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> AncestorPageDirectories) { this.AncestorPageDirectories = AncestorPageDirectories; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> DescendantPageDirectories) { this.DescendantPageDirectories = DescendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private Integer PageDirectoryAccessRuleId;
    private Integer PageDirectoryId;
    private PageDirectory PageDirectory;
    private String UserAreaCode;
    private UserArea UserArea;
    private Integer RoleId;
    private Role Role;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private Integer AncestorPageDirectoryId;
    private PageDirectory AncestorPageDirectory;
    private Integer DescendantPageDirectoryId;
    private PageDirectory DescendantPageDirectory;
    private Integer Distance;

    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public Integer getDistance() { return Distance; }
    public void setDistance(Integer Distance) { this.Distance = Distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private Integer PageDirectoryLocaleId;
    private Integer PageDirectoryId;
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    private Locale Locale;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private Integer PageDirectoryId;
    private PageDirectory PageDirectory;
    private Integer Depth;
    private String FullUrlPath;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getDepth() { return Depth; }
    public void setDepth(Integer Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageGroup {
    private Integer PageGroupId;
    private String GroupName;
    private Integer ParentGroupId;
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;
    private List<PageGroupItem> PageGroupItems;
    private List<PageGroup> ChildPageGroups;

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> ChildPageGroups) { this.ChildPageGroups = ChildPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private Integer PageId;
    private Page Page;
    private Integer PageGroupId;
    private PageGroup PageGroup;
    private Integer Ordering;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer PageGroupId) { this.PageGroupId = PageGroupId; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private Integer PageId;
    private Short PublishStatusQueryId;
    private Integer PageVersionId;
    private Page Page;
    private PageVersion PageVersion;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer PageVersionId) { this.PageVersionId = PageVersionId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private Integer PageId;
    private Page Page;
    private Integer TagId;
    private Tag Tag;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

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
    private List<PageTemplateRegion> PageTemplateRegions;
    private List<PageVersion> PageVersions;

    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer PageTypeId) { this.PageTypeId = PageTypeId; }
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
    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageTemplateRegion {
    private Integer PageTemplateRegionId;
    private Integer PageTemplateId;
    private PageTemplate PageTemplate;
    private String Name;
    private Boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    private List<PageVersionBlock> PageVersionBlocks;

    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(Boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageVersion {
    private Integer PageVersionId;
    private Integer PageId;
    private Page Page;
    private Integer PageTemplateId;
    private PageTemplate PageTemplate;
    private Integer DisplayVersion;
    private String Title;
    private String MetaDescription;
    private Integer WorkFlowStatusId;
    private Boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;
    private List<PagePublishStatusQuery> PagePublishStatusQueries;
    private List<PageVersionBlock> PageVersionBlocks;

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer PageVersionId) { this.PageVersionId = PageVersionId; }
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public Integer getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(Integer DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public Integer getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(Integer WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public Boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(Boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private Integer PageVersionBlockId;
    private Integer PageVersionId;
    private PageVersion PageVersion;
    private Integer PageTemplateRegionId;
    private PageTemplateRegion PageTemplateRegion;
    private Integer PageBlockTypeId;
    private PageBlockType PageBlockType;
    private String SerializedData;
    private Integer Ordering;
    private Integer PageBlockTypeTemplateId;
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;
    private LocalDateTime UpdateDate;

    public Integer getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(Integer PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Permission {
    private Integer PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;
    private List<RolePermission> RolePermissions;

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Role {
    private Integer RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;
    private UserArea UserArea;
    private List<RolePermission> RolePermissions;
    private List<PageAccessRule> PageAccessRules;
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules;

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private Integer RoleId;
    private Role Role;
    private Integer PermissionId;
    private Permission Permission;

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer PermissionId) { this.PermissionId = PermissionId; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }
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

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer TagId) { this.TagId = TagId; }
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
    private Integer UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username;
    private String UniqueUsername;
    private Integer EmailDomainId;
    private EmailDomain EmailDomain;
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
    private Role Role;
    private String UserAreaCode;
    private UserArea UserArea;
    private Boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public Integer getUserId() { return UserId; }
    public void setUserId(Integer UserId) { this.UserId = UserId; }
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
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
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
    public Boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(Boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import java.util.List;

public class UserArea {
    private String UserAreaCode;
    private String Name;
    private List<User> Users;
    private List<PageAccessRule> PageAccessRules;
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> Users) { this.Users = Users; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: AuthenticateUserCredentialsQueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryMapper {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: AuthenticateUserCredentialsQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQueryMapper">
    <select id="GetUserAsync" resultType="Shop.User">
        SELECT TOP (1) *
        FROM [{{schema}}].[User]
        WHERE UserAreaCode = #{userAreaCode}
          AND IsSystemAccount = 0
          AND DeletedDate IS NULL
          AND DeactivatedDate IS NULL
          AND UniqueUsername = #{uniqueUsername}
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

FILE: GetAllActiveLocalesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQueryMapper">
    <select id="GetAllLocales" resultType="Shop.Locale">
        SELECT *
        FROM [{{schema}}].[Locale]
        WHERE IsActive = 1
        ORDER BY LocaleName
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

FILE: GetAllPageBlockTypeSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQueryMapper">
    <select id="Query" resultType="Shop.PageBlockType">
        SELECT *
        FROM [{{schema}}].[PageBlockType]
        WHERE IsArchived = 0
        ORDER BY Name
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

FILE: GetAllPageDirectoryRoutesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT *
        FROM [{{schema}}].[PageDirectory]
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

FILE: GetAllPageGroupMicroSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT GroupName AS Name,
               PageGroupId,
               ParentPageGroupId AS ParentGroupId
        FROM [{{schema}}].[PageGroup]
        ORDER BY GroupName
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

FILE: GetAllPageGroupSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT g.*,
               u.*,
               (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] gi WHERE gi.PageGroupId = g.PageGroupId) AS NumPages
        FROM [{{schema}}].[PageGroup] g
        JOIN [{{schema}}].[User] u ON u.UserId = g.CreatorId
        ORDER BY g.GroupName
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

FILE: GetAllPageTemplateMicroSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.PageTemplate">
        SELECT *
        FROM [{{schema}}].[PageTemplate]
        WHERE IsArchived = 0
        ORDER BY FileName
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

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT *
        FROM [{{schema}}].[Page]
        WHERE PageId = #{PageId}
    </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdInheritedMapper {
    List<PageDirectoryClosure> MapInheritedRules(@Param("PageDirectoryId") Integer PageDirectoryId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdInheritedMapper">
    <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
        SELECT c.*
        FROM [{{schema}}].[PageDirectoryClosure] c
        WHERE c.DescendantPageDirectoryId = #{PageDirectoryId}
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] r
              WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
          )
        ORDER BY c.Distance DESC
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

FILE: GetPageDetailsByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdQueryMapper">
    <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PageVersion] v
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = #{id}
        ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC,
                 CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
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

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT *
        FROM [{{schema}}].[PageDirectory]
        WHERE PageDirectoryId = #{PageDirectoryId}
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedMapper {
    List<PageDirectoryClosure> MapInheritedRules(@Param("PageDirectoryId") Integer PageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedMapper">
    <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
        SELECT c.*
        FROM [{{schema}}].[PageDirectoryClosure] c
        WHERE c.DescendantPageDirectoryId = #{PageDirectoryId}
          AND c.AncestorPageDirectoryId != c.DescendantPageDirectoryId
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] r
              WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
          )
        ORDER BY c.Distance DESC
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

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT d.PageDirectoryId AS RootEntityId,
               COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
        FROM [{{schema}}].[PageDirectory] d
        WHERE d.PageDirectoryId IN
        <foreach collection="PageDirectoryIds" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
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

FILE: GetPageDirectoryTreeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT d.*,
               u.*,
               (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
        FROM [{{schema}}].[PageDirectory] d
        JOIN [{{schema}}].[User] u ON u.UserId = d.CreatorId
    </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryMapper {
    List<Map<String, Object>> GetRegionsAsync(@Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQueryMapper">
    <select id="GetRegionsAsync" resultType="map">
        SELECT r.PageTemplateRegionId,
               r.Name
        FROM [{{schema}}].[PageVersion] v
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        JOIN [{{schema}}].[PageTemplateRegion] r ON r.PageTemplateId = t.PageTemplateId
        WHERE v.PageVersionId = #{PageVersionId}
          AND t.IsArchived = 0
          AND r.IsCustomEntityRegion = 0
        ORDER BY r.UpdateDate
    </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdBlocksMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdBlocksMapper {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRegionDetailsByPageVersionIdBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdBlocksMapper">
    <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] b
        JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
        WHERE bt.IsArchived = 0
          AND b.PageVersionId = #{PageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdSpecificVersionMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdSpecificVersionMapper {
    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId, @Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdSpecificVersionMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdSpecificVersionMapper">
    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PageVersion] v
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = #{PageId}
          AND v.PageVersionId = #{PageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdPublishStatusMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdPublishStatusMapper {
    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId, @Param("PublishStatus") Integer PublishStatus);
}
```

FILE: GetPageRenderDetailsByIdPublishStatusMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdPublishStatusMapper">
    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PagePublishStatusQuery] q
        JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE q.PageId = #{PageId}
          AND q.PublishStatusQueryId = #{PublishStatus}
          AND t.IsArchived = 0
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdBlocksMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdBlocksMapper {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdBlocksMapper">
    <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] b
        JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
        WHERE bt.IsArchived = 0
          AND b.PageVersionId = #{PageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryMapper {
    List<PageVersion> GetPagesAsync(@Param("PublishStatus") Integer PublishStatus, @Param("PageIds") List<Integer> PageIds);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQueryMapper">
    <select id="GetPagesAsync" resultType="Shop.PageVersion">
        SELECT v.*
        FROM [{{schema}}].[PagePublishStatusQuery] q
        JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE q.PublishStatusQueryId = #{PublishStatus}
          AND t.IsArchived = 0
          AND q.PageId IN
        <foreach collection="PageIds" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeBlocksMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeBlocksMapper {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("VersionIds") List<Integer> VersionIds);
}
```

FILE: GetPageRenderDetailsByIdRangeBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeBlocksMapper">
    <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] b
        JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
        WHERE bt.IsArchived = 0
          AND b.PageVersionId IN
        <foreach collection="VersionIds" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
    </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdSpecificVersionMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdSpecificVersionMapper {
    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId, @Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderSummaryByIdSpecificVersionMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdSpecificVersionMapper">
    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PageVersion] v
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = #{PageId}
          AND v.PageVersionId = #{PageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdPublishStatusMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdPublishStatusMapper {
    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId, @Param("PublishStatus") Integer PublishStatus);
}
```

FILE: GetPageRenderSummaryByIdPublishStatusMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdPublishStatusMapper">
    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PagePublishStatusQuery] q
        JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE q.PageId = #{PageId}
          AND q.PublishStatusQueryId = #{PublishStatus}
          AND t.IsArchived = 0
    </select>
</mapper>
```

FILE: GetPageRouteLookupPagesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupPagesMapper {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageRouteLookupPagesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPagesMapper">
    <select id="GetPagesAsync" resultType="Shop.Page">
        SELECT *
        FROM [{{schema}}].[Page]
    </select>
</mapper>
```

FILE: GetPageRouteLookupPageVersionsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupPageVersionsMapper {
    List<Map<String, Object>> GetPageVersionsAsync();
}
```

FILE: GetPageRouteLookupPageVersionsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPageVersionsMapper">
    <select id="GetPageVersionsAsync" resultType="map">
        SELECT v.PageId,
               v.PageVersionId,
               v.Title,
               v.WorkFlowStatusId,
               v.CreateDate,
               v.ExcludeFromSitemap,
               v.PageTemplateId
        FROM [{{schema}}].[PageVersion] v
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
    </select>
</mapper>
```

FILE: GetPageRouteLookupPageTemplatesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupPageTemplatesMapper {
    List<Map<String, Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookupPageTemplatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPageTemplatesMapper">
    <select id="GetPageTemplatesAsync" resultType="map">
        SELECT t.PageTemplateId,
               CASE WHEN EXISTS (
                   SELECT 1
                   FROM [{{schema}}].[PageTemplateRegion] r
                   WHERE r.PageTemplateId = t.PageTemplateId
                     AND r.IsCustomEntityRegion = 0
               ) THEN 1 ELSE 0 END AS HasPageRegions,
               CASE WHEN EXISTS (
                   SELECT 1
                   FROM [{{schema}}].[PageTemplateRegion] r
                   WHERE r.PageTemplateId = t.PageTemplateId
                     AND r.IsCustomEntityRegion = 1
               ) THEN 1 ELSE 0 END AS HasCustomEntityRegions
        FROM [{{schema}}].[PageTemplate] t
        WHERE t.IsArchived = 0
    </select>
</mapper>
```

FILE: GetPageRouteLookupAccessRulesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupAccessRulesMapper {
    List<PageAccessRule> GetAccessRulesAsync();
}
```

FILE: GetPageRouteLookupAccessRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupAccessRulesMapper">
    <select id="GetAccessRulesAsync" resultType="Shop.PageAccessRule">
        SELECT *
        FROM [{{schema}}].[PageAccessRule]
        ORDER BY UserAreaCode, RoleId
    </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryMapper {
    List<Page> QueryPages(@Param("PageIds") List<Integer> PageIds);
}
```

FILE: GetPageSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQueryMapper">
    <select id="QueryPages" resultType="Shop.Page">
        SELECT p.*
        FROM [{{schema}}].[PagePublishStatusQuery] q
        JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        JOIN [{{schema}}].[Page] p ON p.PageId = q.PageId
        WHERE q.PublishStatusQueryId = 0
          AND t.IsArchived = 0
          AND q.PageId IN
        <foreach collection="PageIds" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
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

FILE: GetPageTemplateDetailsByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.PageTemplate">
        SELECT *
        FROM [{{schema}}].[PageTemplate]
        WHERE PageTemplateId = #{PageTemplateId}
    </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdPageCountMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdPageCountMapper {
    List<Map<String, Object>> GetPageCount(@Param("PageTemplateId") Integer PageTemplateId);
}
```

FILE: GetPageTemplateDetailsByIdPageCountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdPageCountMapper">
    <select id="GetPageCount" resultType="map">
        SELECT COUNT(DISTINCT v.PageId) AS Count
        FROM [{{schema}}].[PageVersion] v
        WHERE v.PageTemplateId = #{PageTemplateId}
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

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT b.PageVersionBlockId AS ChildEntityId,
               v.PageId AS RootEntityId,
               v.Title AS RootEntityTitle,
               CASE WHEN NOT EXISTS (
                   SELECT 1
                   FROM [{{schema}}].[PagePublishStatusQuery] q
                   WHERE q.PageVersionId = v.PageVersionId
               ) THEN 1 ELSE 0 END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersionBlock] b
        JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
        JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
        WHERE bt.IsArchived = 0
          AND b.PageVersionBlockId IN
        <foreach collection="PageVersionBlockIds" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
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

FILE: GetPageVersionBlockRenderDetailsByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryMapper">
    <select id="QueryBlock" resultType="map">
        SELECT b.*,
               bt.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] b
        JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
        WHERE bt.IsArchived = 0
          AND b.PageVersionBlockId = #{pageVersionBlockId}
    </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsMapper {
    List<Map<String, Object>> GetOrderedBlockIds(@Param("PageVersionId") Integer PageVersionId, @Param("PageTemplateRegionId") Integer PageTemplateRegionId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsMapper">
    <select id="GetOrderedBlockIds" resultType="map">
        SELECT b.PageVersionBlockId
        FROM [{{schema}}].[PageVersionBlock] b
        JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
        WHERE bt.IsArchived = 0
          AND b.PageVersionId = #{PageVersionId}
          AND b.PageTemplateRegionId = #{PageTemplateRegionId}
        ORDER BY b.Ordering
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

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT v.PageVersionId AS ChildEntityId,
               v.PageId AS RootEntityId,
               v.Title AS RootEntityTitle,
               CASE WHEN NOT EXISTS (
                   SELECT 1
                   FROM [{{schema}}].[PagePublishStatusQuery] q
                   WHERE q.PageVersionId = v.PageVersionId
               ) THEN 1 ELSE 0 END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersion] v
        WHERE v.PageVersionId IN
        <foreach collection="PageVersionIds" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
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

FILE: GetPageVersionSummariesByPageIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageIdQueryMapper">
    <select id="Query" resultType="Shop.PageVersion">
        SELECT v.*
        FROM [{{schema}}].[PageVersion] v
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = #{id}
        ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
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

FILE: GetRoleDetailsByRoleCodeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQueryMapper">
    <select id="GetRoleCodesAsync" resultType="map">
        SELECT RoleCode, RoleId
        FROM [{{schema}}].[Role]
        WHERE RoleCode IS NOT NULL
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
    List<Map<String, Object>> ExecuteAsync(@Param("UserId") Integer UserId);
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT Email, FirstName, LastName
        FROM [{{schema}}].[User]
        WHERE IsSystemAccount = 0
          AND DeletedDate IS NULL
          AND DeactivatedDate IS NULL
          AND UserId = #{UserId}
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

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT *
        FROM [{{schema}}].[Page]
        WHERE PageId = #{Id}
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

FILE: GetUpdatePageCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT *
        FROM [{{schema}}].[Page]
        WHERE PageId = #{Id}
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

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT *
        FROM [{{schema}}].[PageDirectory]
        WHERE PageDirectoryId = #{Id}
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

FILE: GetUpdatePageDirectoryCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT *
        FROM [{{schema}}].[PageDirectory]
        WHERE PageDirectoryId = #{Id}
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

FILE: GetUpdatePageDraftVersionCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT v.MetaDescription,
               v.OpenGraphDescription,
               v.OpenGraphImageId,
               v.OpenGraphTitle,
               v.PageId,
               CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS ShowInSiteMap,
               v.Title
        FROM [{{schema}}].[PageVersion] v
        JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = #{Id}
          AND v.WorkFlowStatusId = 0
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

FILE: GetUpdatePageVersionBlockCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="map">
        SELECT b.*,
               bt.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] b
        JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
        WHERE b.PageVersionBlockId = #{Id}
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

FILE: GetUpdateUserCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT *
        FROM [{{schema}}].[User]
        WHERE DeletedDate IS NULL
          AND IsSystemAccount = 0
          AND UserId = #{Id}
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

FILE: GetUserDetailsByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT *
        FROM [{{schema}}].[User]
        WHERE UserId = #{UserId}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryMapper {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("Email") String Email);
}
```

FILE: GetUserMicroSummaryByEmailQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT *
        FROM [{{schema}}].[User]
        WHERE UserAreaCode = #{UserAreaCode}
          AND Email = #{Email}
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

FILE: GetUserMicroSummaryByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQueryMapper">
    <select id="Query" resultType="Shop.User">
        SELECT *
        FROM [{{schema}}].[User]
        WHERE UserId = #{UserId}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryMapper {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("UniqueUsername") String UniqueUsername);
}
```

FILE: GetUserMicroSummaryByUsernameQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT *
        FROM [{{schema}}].[User]
        WHERE UserAreaCode = #{UserAreaCode}
          AND UniqueUsername = #{UniqueUsername}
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

FILE: GetUserSummaryByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQueryMapper">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT *
        FROM [{{schema}}].[User]
        WHERE UserId = #{UserId}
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
    List<Map<String, Object>> RunAdditionalValidationAsync(@Param("UserId") Integer UserId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailQueryMapper">
    <select id="RunAdditionalValidationAsync" resultType="map">
        SELECT Email
        FROM [{{schema}}].[User]
        WHERE UserId = #{UserId}
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package name Shop was used literally, as required twice by the output rules, even though the C# input has namespaces Cofoundry.Domain.Data and Cofoundry.Domain.Internal.",
    "Only the classes declared in Cofoundry.Domain.Data entity files were translated as JavaEntity classes; EF configuration classes, DbContext, handlers, and DTO/query classes were not emitted as domain classes.",
    "JavaBean property names are exposed through conventional get/set methods while preserving the input property names in the field names and in SQL parameter and column spelling; MyBatis matching is case-insensitive for the column names.",
    "Navigation properties and collection properties are present on the Java entities, but because the required flat resultType form has no nested result map, Include/navigation loading is represented by the principal entity rows and by joins/subqueries only where needed for filtering or projections.",
    "FirstOrDefault calls use TOP (1); SingleOrDefault calls do not use TOP so the underlying matching row set is preserved.",
    "WorkFlowStatus.Draft was assumed to be 0 and WorkFlowStatus.Published to be 1; PublishStatusQuery.Latest was assumed to be 0. These values are used in the translated SQL.",
    "PublishStatusQuery filters use the numeric PublishStatus value directly as PagePublishStatusQuery.PublishStatusQueryId; execution-date filtering was omitted because its implementation is not present in the input.",
    "Queries shown only in comments in the input (notably GetRegionsAsync, inherited-rule variants, page-count, and publish-status branches) were reconstructed from those comments where sufficient information existed.",
    "In-memory repository constants (entity definition name/code) and definition-repository lookups are not available to SQL and were omitted from projection maps.",
    "Normalization/uniquification/formatting steps performed before database access (email, username, and similar values) are expected to be performed by the caller, because MyBatis cannot execute those C# helpers.",
    "The paged PageVersion query has no page-number or page-size parameter in the supplied code, so its mapper returns the complete ordered matching row set.",
    "Map projections are returned as List<Map<String,Object>>, and scalar projections are aliased in the SQL map result."
  ]
}
```