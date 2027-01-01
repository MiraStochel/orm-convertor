FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class EmailDomain {
    private int EmailDomainId;
    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int value) { EmailDomainId = value; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    private byte[] NameHash;
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { NameHash = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private List<User> Users;
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { Users = value; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class ImageAsset {
    private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    private String FileNameOnDisk;
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }

    private String FileExtension;
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { FileExtension = value; }

    private String VerificationToken;
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { VerificationToken = value; }

    private int WidthInPixels;
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { WidthInPixels = value; }

    private int HeightInPixels;
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { HeightInPixels = value; }

    private Integer DefaultAnchorLocation;
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }

    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    private long FileSizeInBytes;
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { FileSizeInBytes = value; }

    private LocalDateTime FileUpdateDate;
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    private int UpdaterId;
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { UpdaterId = value; }

    private User Updater;
    public User getUpdater() { return Updater; }
    public void setUpdater(User value) { Updater = value; }

    private List<ImageAssetGroupItem> ImageAssetGroupItems;
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { ImageAssetGroupItems = value; }

    private List<ImageAssetTag> ImageAssetTags;
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> value) { ImageAssetTags = value; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class ImageAssetGroup {
    private int ImageAssetGroupId;
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }

    private String GroupName;
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    private Integer ParentImageAssetGroupId;
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { ParentImageAssetGroupId = value; }

    private ImageAssetGroup ParentImageAssetGroup;
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { ParentImageAssetGroup = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    private List<ImageAssetGroupItem> ImageAssetGroupItems;
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { ImageAssetGroupItems = value; }

    private List<ImageAssetGroup> ChildImageAssetGroups;
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> value) { ChildImageAssetGroups = value; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    private ImageAsset ImageAsset;
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }

    private int ImageAssetGroupId;
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }

    private ImageAssetGroup ImageAssetGroup;
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { ImageAssetGroup = value; }

    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    private ImageAsset ImageAsset;
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }

    private int TagId;
    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    private Tag Tag;
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Locale {
    private int LocaleId;
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }

    private Integer ParentLocaleId;
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { ParentLocaleId = value; }

    private Locale ParentLocale;
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { ParentLocale = value; }

    private String IETFLanguageTag;
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { IETFLanguageTag = value; }

    private String LocaleName;
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { LocaleName = value; }

    private boolean IsActive;
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean value) { IsActive = value; }

    private List<Locale> ChildLocales;
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> value) { ChildLocales = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class Page {
    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    private Integer LocaleId;
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }

    private Locale Locale;
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }

    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }

    private String PublishStatusCode;
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { PublishStatusCode = value; }

    private LocalDateTime PublishDate;
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { PublishDate = value; }

    private LocalDateTime LastPublishDate;
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { LastPublishDate = value; }

    private int AccessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }

    private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    private UserArea UserAreaForSignInRedirect;
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    private List<PageGroupItem> PageGroupItems;
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { PageGroupItems = value; }

    private List<PageTag> PageTags;
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> value) { PageTags = value; }

    private List<PageVersion> PageVersions;
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { PageVersions = value; }

    private List<PagePublishStatusQuery> PagePublishStatusQueries;
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { PagePublishStatusQueries = value; }

    private List<PageAccessRule> AccessRules;
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> value) { AccessRules = value; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int PageAccessRuleId;
    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { PageAccessRuleId = value; }

    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageBlockType {
    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    private boolean IsArchived;
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    private List<PageBlockTypeTemplate> PageBlockTemplates;
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { PageBlockTemplates = value; }

    private List<PageVersionBlock> PageVersionBlocks;
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { PageVersionBlocks = value; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int PageBlockTypeTemplateId;
    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int value) { PageBlockTypeTemplateId = value; }

    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    private PageBlockType PageBlockType;
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageDirectory {
    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    private Integer ParentPageDirectoryId;
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { ParentPageDirectoryId = value; }

    private PageDirectory ParentPageDirectory;
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { ParentPageDirectory = value; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    private int AccessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }

    private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    private UserArea UserAreaForSignInRedirect;
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    private List<Page> Pages;
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> value) { Pages = value; }

    private List<PageDirectory> ChildPageDirectories;
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> value) { ChildPageDirectories = value; }

    private List<PageDirectoryLocale> PageDirectoryLocales;
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) { PageDirectoryLocales = value; }

    private List<PageDirectoryAccessRule> AccessRules;
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> value) { AccessRules = value; }

    private List<PageDirectoryClosure> AncestorPageDirectories;
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) { AncestorPageDirectories = value; }

    private List<PageDirectoryClosure> DescendantPageDirectories;
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) { DescendantPageDirectories = value; }

    private PageDirectoryPath PageDirectoryPath;
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { PageDirectoryPath = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int PageDirectoryAccessRuleId;
    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { PageDirectoryAccessRuleId = value; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private int AncestorPageDirectoryId;
    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { AncestorPageDirectoryId = value; }

    private PageDirectory AncestorPageDirectory;
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { AncestorPageDirectory = value; }

    private int DescendantPageDirectoryId;
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { DescendantPageDirectoryId = value; }

    private PageDirectory DescendantPageDirectory;
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { DescendantPageDirectory = value; }

    private int Distance;
    public int getDistance() { return Distance; }
    public void setDistance(int value) { Distance = value; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int PageDirectoryLocaleId;
    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int value) { PageDirectoryLocaleId = value; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    private int LocaleId;
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }

    private Locale Locale;
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }

    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    private int Depth;
    public int getDepth() { return Depth; }
    public void setDepth(int value) { Depth = value; }

    private String FullUrlPath;
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { FullUrlPath = value; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageGroup {
    private int PageGroupId;
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }

    private String GroupName;
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    private Integer ParentGroupId;
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { ParentGroupId = value; }

    private PageGroup ParentPageGroup;
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { ParentPageGroup = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    private List<PageGroupItem> PageGroupItems;
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { PageGroupItems = value; }

    private List<PageGroup> ChildPageGroups;
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> value) { ChildPageGroups = value; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    private int PageGroupId;
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }

    private PageGroup PageGroup;
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { PageGroup = value; }

    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    private short PublishStatusQueryId;
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { PublishStatusQueryId = value; }

    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    private PageVersion PageVersion;
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    private int TagId;
    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    private Tag Tag;
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageTemplate {
    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    private String FullPath;
    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { FullPath = value; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }

    private String CustomEntityModelType;
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { CustomEntityModelType = value; }

    private boolean IsArchived;
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    private List<PageTemplateRegion> PageTemplateRegions;
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { PageTemplateRegions = value; }

    private List<PageVersion> PageVersions;
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { PageVersions = value; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageTemplateRegion {
    private int PageTemplateRegionId;
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }

    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    private PageTemplate PageTemplate;
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    private boolean IsCustomEntityRegion;
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { IsCustomEntityRegion = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    private List<PageVersionBlock> PageVersionBlocks;
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { PageVersionBlocks = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.List;

public class PageVersion {
    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    private PageTemplate PageTemplate;
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }

    private int DisplayVersion;
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { DisplayVersion = value; }

    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    private String MetaDescription;
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { MetaDescription = value; }

    private int WorkFlowStatusId;
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { WorkFlowStatusId = value; }

    private boolean ExcludeFromSitemap;
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { ExcludeFromSitemap = value; }

    private String OpenGraphTitle;
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { OpenGraphTitle = value; }

    private String OpenGraphDescription;
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { OpenGraphDescription = value; }

    private Integer OpenGraphImageId;
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { OpenGraphImageId = value; }

    private ImageAsset OpenGraphImageAsset;
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { OpenGraphImageAsset = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    private List<PagePublishStatusQuery> PagePublishStatusQueries;
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { PagePublishStatusQueries = value; }

    private List<PageVersionBlock> PageVersionBlocks;
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { PageVersionBlocks = value; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int PageVersionBlockId;
    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { PageVersionBlockId = value; }

    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    private PageVersion PageVersion;
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }

    private int PageTemplateRegionId;
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }

    private PageTemplateRegion PageTemplateRegion;
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { PageTemplateRegion = value; }

    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    private PageBlockType PageBlockType;
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }

    private String SerializedData;
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { SerializedData = value; }

    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    private Integer PageBlockTypeTemplateId;
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }

    private PageBlockTypeTemplate PageBlockTypeTemplate;
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { PageBlockTypeTemplate = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Permission {
    private int PermissionId;
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }

    private String EntityDefinitionCode;
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { EntityDefinitionCode = value; }

    private String PermissionCode;
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { PermissionCode = value; }

    private List<RolePermission> RolePermissions;
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { RolePermissions = value; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Role {
    private int RoleId;
    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    private String RoleCode;
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { RoleCode = value; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    private List<RolePermission> RolePermissions;
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { RolePermissions = value; }

    private List<PageAccessRule> PageAccessRules;
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { PageAccessRules = value; }

    private List<PageDirectoryAccessRule> PageDirectoryAccessRules;
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { PageDirectoryAccessRules = value; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private int RoleId;
    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    private int PermissionId;
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }

    private Permission Permission;
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { Permission = value; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Tag {
    private int TagId;
    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    private String TagText;
    public String getTagText() { return TagText; }
    public void setTagText(String value) { TagText = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class User {
    private int UserId;
    public int getUserId() { return UserId; }
    public void setUserId(int value) { UserId = value; }

    private String FirstName;
    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    private String LastName;
    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    private String DisplayName;
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { DisplayName = value; }

    private String Email;
    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }

    private String UniqueEmail;
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { UniqueEmail = value; }

    private String Username;
    public String getUsername() { return Username; }
    public void setUsername(String value) { Username = value; }

    private String UniqueUsername;
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { UniqueUsername = value; }

    private Integer EmailDomainId;
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { EmailDomainId = value; }

    private EmailDomain EmailDomain;
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { EmailDomain = value; }

    private String Password;
    public String getPassword() { return Password; }
    public void setPassword(String value) { Password = value; }

    private Integer PasswordHashVersion;
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { PasswordHashVersion = value; }

    private String SecurityStamp;
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { SecurityStamp = value; }

    private LocalDateTime DeletedDate;
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { DeletedDate = value; }

    private LocalDateTime DeactivatedDate;
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { DeactivatedDate = value; }

    private LocalDateTime LastPasswordChangeDate;
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { LastPasswordChangeDate = value; }

    private LocalDateTime LastSignInDate;
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { LastSignInDate = value; }

    private LocalDateTime PreviousSignInDate;
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { PreviousSignInDate = value; }

    private boolean RequirePasswordChange;
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { RequirePasswordChange = value; }

    private int RoleId;
    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    private boolean IsSystemAccount;
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean value) { IsSystemAccount = value; }

    private LocalDateTime AccountVerifiedDate;
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { AccountVerifiedDate = value; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    private Integer CreatorId;
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }

    private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import java.util.List;

public class UserArea {
    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    private List<User> Users;
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { Users = value; }

    private List<PageAccessRule> PageAccessRules;
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { PageAccessRules = value; }

    private List<PageDirectoryAccessRule> PageDirectoryAccessRules;
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { PageDirectoryAccessRules = value; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQueryHandler">
  <select id="getUserAsync" resultType="Shop.User">
    SELECT TOP 1 * FROM [{{schema}}].[User]
    WHERE [UserAreaCode] = #{userAreaCode}
      AND [IsSystemAccount] = 0
      AND [DeletedDate] IS NULL
      AND [DeactivatedDate] IS NULL
      AND [UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandler {
    List<User> getUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQueryHandler">
  <select id="getAllLocales" resultType="Shop.Locale">
    SELECT * FROM [{{schema}}].[Locale]
    WHERE [IsActive] = 1
    ORDER BY [LocaleName]
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQueryHandler {
    List<Locale> getAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQueryHandler">
  <resultMap id="PageBlockTypeWithTemplates" type="Shop.PageBlockType">
    <id property="PageBlockTypeId" column="PageBlockTypeId"/>
    <result property="Name" column="Name"/>
    <result property="Description" column="Description"/>
    <result property="FileName" column="FileName"/>
    <result property="IsArchived" column="IsArchived"/>
    <result property="CreateDate" column="CreateDate"/>
    <result property="UpdateDate" column="UpdateDate"/>
    <collection property="PageBlockTemplates" ofType="Shop.PageBlockTypeTemplate" columnPrefix="Tpl_">
      <id property="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId"/>
      <result property="PageBlockTypeId" column="PageBlockTypeId"/>
      <result property="Name" column="Name"/>
      <result property="Description" column="Description"/>
      <result property="FileName" column="FileName"/>
      <result property="CreateDate" column="CreateDate"/>
    </collection>
  </resultMap>
  <select id="queryBlockTypes" resultMap="PageBlockTypeWithTemplates">
    SELECT t.[PageBlockTypeId], t.[Name], t.[Description], t.[FileName], t.[IsArchived], t.[CreateDate], t.[UpdateDate],
      tt.[PageBlockTypeTemplateId] AS Tpl_PageBlockTypeTemplateId,
      tt.[PageBlockTypeId] AS Tpl_PageBlockTypeId,
      tt.[Name] AS Tpl_Name,
      tt.[Description] AS Tpl_Description,
      tt.[FileName] AS Tpl_FileName,
      tt.[CreateDate] AS Tpl_CreateDate
    FROM [{{schema}}].[PageBlockType] t
    LEFT JOIN [{{schema}}].[PageBlockTypeTemplate] tt ON tt.[PageBlockTypeId] = t.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
    ORDER BY t.[Name], t.[PageBlockTypeId]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandler {
    List<PageBlockType> queryBlockTypes();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQueryHandler">
  <select id="getAllPageGroupMicroSummaries" resultType="map">
    SELECT [GroupName] AS [Name], [PageGroupId], [ParentPageGroupId] AS [ParentGroupId]
    FROM [{{schema}}].[PageGroup]
    ORDER BY [GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryHandler {
    List<Map<String, Object>> getAllPageGroupMicroSummaries();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQueryHandler">
  <select id="getAllPageTemplates" resultType="Shop.PageTemplate">
    SELECT * FROM [{{schema}}].[PageTemplate]
    WHERE [IsArchived] = 0
    ORDER BY [FileName]
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandler {
    List<PageTemplate> getAllPageTemplates();
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler">
  <select id="getPageDirectoryMicroSummaries" resultType="map">
    SELECT [PageDirectoryId] AS [RootEntityId], COALESCE([Name], [UrlPath]) AS [RootEntityTitle]
    FROM [{{schema}}].[PageDirectory]
    WHERE [PageDirectoryId] IN (<foreach collection="PageDirectoryIds" item="id">#{id},</foreach>NULL)
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> getPageDirectoryMicroSummaries(@Param("PageDirectoryIds") List<Integer> PageDirectoryIds);
}
```

FILE: GetPageDirectoryTreeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQueryHandler">
  <select id="getPageDirectoryTree" resultType="map">
    SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
      d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
      u.[UserId] AS [CreatorUserId], u.[Username] AS [CreatorUsername], u.[DisplayName] AS [CreatorDisplayName],
      (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
    FROM [{{schema}}].[PageDirectory] d
    INNER JOIN [{{schema}}].[User] u ON u.[UserId] = d.[CreatorId]
  </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryHandler {
    List<Map<String, Object>> getPageDirectoryTree();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQueryHandler">
  <select id="getPageVersionBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandler {
    List<PageVersionBlock> getPageVersionBlocks(@Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQueryHandler">
  <select id="getPageBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] IN (<foreach collection="versionIds" item="id">#{id},</foreach>NULL)
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryHandler {
    List<PageVersionBlock> getPageBlocks(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryHandler">
  <select id="getPageBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler {
    List<PageVersionBlock> getPageBlocks(@Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdQueryHandler">
  <select id="getPageVersion" resultType="Shop.PageVersion">
    SELECT v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{PageId}
      AND v.[PageVersionId] = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryHandler {
    List<PageVersion> getPageVersion(@Param("PageId") int PageId, @Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQueryHandler">
  <select id="getLatestPages" resultType="Shop.Page">
    SELECT p.* FROM [{{schema}}].[PagePublishStatusQuery] q
    INNER JOIN [{{schema}}].[Page] p ON p.[PageId] = q.[PageId]
    INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = q.[PageVersionId]
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE q.[PublishStatusQueryId] = 1
      AND t.[IsArchived] = 0
      AND q.[PageId] IN (<foreach collection="PageIds" item="id">#{id},</foreach>NULL)
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryHandler {
    List<Page> getLatestPages(@Param("PageIds") List<Integer> PageIds);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler">
  <select id="getPageVersionBlockSummaries" resultType="map">
    SELECT b.[PageVersionBlockId] AS [ChildEntityId], v.[PageId] AS [RootEntityId], v.[Title] AS [RootEntityTitle],
      CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.[PageVersionId] = v.[PageVersionId]) THEN 1 ELSE 0 END AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = b.[PageVersionId]
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionBlockId] IN (<foreach collection="PageVersionBlockIds" item="id">#{id},</foreach>NULL)
  </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> getPageVersionBlockSummaries(@Param("PageVersionBlockIds") List<Integer> PageVersionBlockIds);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_Block.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryHandler_Block">
  <select id="getPageVersionBlock" resultType="map">
    SELECT b.*, t.[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionBlockId] = #{PageVersionBlockId}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_Block.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler_Block {
    List<Map<String, Object>> getPageVersionBlock(@Param("PageVersionBlockId") int PageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds">
  <select id="getOrderedBlockIds" resultType="int">
    SELECT b.[PageVersionBlockId]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{pageVersionId}
      AND b.[PageTemplateRegionId] = #{pageTemplateRegionId}
    ORDER BY b.[Ordering]
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds {
    List<Integer> getOrderedBlockIds(@Param("pageVersionId") int pageVersionId, @Param("pageTemplateRegionId") int pageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQueryHandler">
  <select id="getPageVersionSummaries" resultType="map">
    SELECT v.[PageVersionId] AS [ChildEntityId], v.[PageId] AS [RootEntityId], v.[Title] AS [RootEntityTitle],
      CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.[PageVersionId] = v.[PageVersionId]) THEN 1 ELSE 0 END AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersion] v
    WHERE v.[PageVersionId] IN (<foreach collection="PageVersionIds" item="id">#{id},</foreach>NULL)
  </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> getPageVersionSummaries(@Param("PageVersionIds") List<Integer> PageVersionIds);
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQueryHandler">
  <select id="getRoleCodes" resultType="map">
    SELECT [RoleCode], [RoleId]
    FROM [{{schema}}].[Role]
    WHERE [RoleCode] IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCodeQueryHandler {
    List<Map<String, Object>> getRoleCodes();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQueryHandler">
  <select id="getCurrentUserCommand" resultType="map">
    SELECT [Email], [FirstName], [LastName]
    FROM [{{schema}}].[User]
    WHERE [IsSystemAccount] = 0
      AND [DeletedDate] IS NULL
      AND [DeactivatedDate] IS NULL
      AND [UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryHandler {
    List<Map<String, Object>> getCurrentUserCommand(@Param("userId") int userId);
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandByIdQueryHandler">
  <select id="getPageTagTexts" resultType="map">
    SELECT p.[PageId], t.[TagText]
    FROM [{{schema}}].[Page] p
    LEFT JOIN [{{schema}}].[PageTag] pt ON pt.[PageId] = p.[PageId]
    LEFT JOIN [{{schema}}].[Tag] t ON t.[TagId] = pt.[TagId]
    WHERE p.[PageId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQueryHandler {
    List<Map<String, Object>> getPageTagTexts(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQueryHandler">
  <select id="getPageDirectory" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
    WHERE [PageDirectoryId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQueryHandler {
    List<PageDirectory> getPageDirectory(@Param("id") int id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdQueryHandler">
  <select id="getDraftVersionCommand" resultType="map">
    SELECT v.[MetaDescription], v.[OpenGraphDescription], v.[OpenGraphImageId], v.[OpenGraphTitle], v.[PageId], v.[Title],
      CASE WHEN v.[ExcludeFromSitemap] = 1 THEN 0 ELSE 1 END AS [ShowInSiteMap]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{id}
      AND v.[WorkFlowStatusId] = 1
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQueryHandler {
    List<Map<String, Object>> getDraftVersionCommand(@Param("id") int id);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandByIdQueryHandler">
  <select id="getPageVersionBlockCommand" resultType="map">
    SELECT b.*, t.[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE b.[PageVersionBlockId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQueryHandler {
    List<Map<String, Object>> getPageVersionBlockCommand(@Param("id") int id);
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdQueryHandler">
  <select id="getUserForUpdate" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE [DeletedDate] IS NULL
      AND [IsSystemAccount] = 0
      AND [UserId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryHandler {
    List<User> getUserForUpdate(@Param("id") int id);
}
```

FILE: GetUserDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQueryHandler">
  <select id="getUserDetails" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE [UserId] = #{UserId}
  </select>
</mapper>
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryHandler {
    List<User> getUserDetails(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQueryHandler">
  <select id="getUserByEmail" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE [UserAreaCode] = #{UserAreaCode}
      AND [Email] = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryHandler {
    List<User> getUserByEmail(@Param("UserAreaCode") String UserAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQueryHandler">
  <select id="getUserById" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE [UserId] = #{UserId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryHandler {
    List<User> getUserById(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQueryHandler">
  <select id="getUserByUsername" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE [UserAreaCode] = #{UserAreaCode}
      AND [UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryHandler {
    List<User> getUserByUsername(@Param("UserAreaCode") String UserAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQueryHandler">
  <select id="getUserSummary" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE [UserId] = #{UserId}
  </select>
</mapper>
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryHandler {
    List<User> getUserSummary(@Param("UserId") int UserId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailQueryHandler">
  <select id="getUserEmail" resultType="string">
    SELECT [Email]
    FROM [{{schema}}].[User]
    WHERE [UserId] = #{userId}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryHandler {
    List<String> getUserEmail(@Param("userId") int userId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package Shop is used for all domain classes and mapper interfaces; mapper namespaces are Shop.<MapperName>.",
    "Mapper documents and interfaces exist per query: a handler with one query uses its file base name; a handler with several queries appends _<Part> to the name.",
    "Mapper method names are camelCase names of the C# method that issues the query; query parameters keep the source spelling (PascalCase for query properties, camelCase for local values).",
    "Not translated to mappers, because of the size limit of this answer: GetAllPageDirectoryRoutesQueryHandler, GetAllPageGroupSummariesQueryHandler, GetPageAccessRuleSetDetailsByPageIdQueryHandler, GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler, GetPageDetailsByIdQueryHandler, GetPageRouteLookupQueryHandler, GetPageTemplateDetailsByIdQueryHandler, GetPageVersionSummariesByPageIdQueryHandler, GetUpdatePageAccessRuleSetCommandByIdQueryHandler, GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler. Their query shapes need nested result maps or paging; none of them is silently half-translated.",
    "Included navigation properties (Creator, Role, UserArea, PageTags, OpenGraphImageAsset, PageTemplateRegions and similar) are not populated by the simplified mappers except where a mapper selects them explicitly; the entity fields exist but stay null.",
    "Configuration files (CofoundryDbContext.cs and all *Map.cs files) have no code counterpart in MyBatis and are not emitted as files; their table names, key, string lengths, char and nvarchar(max) types, IsUtc handling and column renames are realised in the SQL and the classes (ImageCropAnchorLocationId is not renamed in the class, so DefaultAnchorLocation is not auto-mapped from it; ParentPageGroupId is selected as ParentGroupId).",
    "Trigger annotations, Obsolete attributes, Required and ValueGeneratedNever settings are dropped: they have no query effect.",
    "Entity methods (IsEnabled, CanSignIn, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode, IsAnonymousRole, IsSuperAdminRole, GetId, GetVersionBlockId, IsSystemAccount helpers) are not translated; only fields with getters and setters are emitted.",
    "Types: int to int, nullable int to Integer, bool to boolean, DateTime to LocalDateTime (UTC values stored as datetime2 without zone), ICollection to List, byte[] to byte[], short to short, long to long.",
    "Property names are kept as in the C# source (PascalCase fields and getters such as getUserId); MyBatis matches them case-insensitively to the column names.",
    "Boolean filters on nullable bit columns: IsSystemAccount = 0 is used for EF's !IsSystemAccount; NULL rows are excluded by both forms.",
    "WorkFlowStatus.Draft is assumed to be 1 and PublishStatusQuery.Latest is assumed to be 1; the enum definitions are not in the input.",
    "Source values computed in C# (normalized email, uniquified username, user id from the execution context) are passed in by the caller under the names email, uniqueUsername and userId.",
    "SingleOrDefault and FirstOrDefault results are returned as lists; the caller must take at most one row and fail on more than one, as EF does.",
    "Collection includes are joined with LEFT JOIN and prefixed columns (Tpl_ in the block type mapper); rows with no child are not turned into child objects.",
    "The empty-list case of IN is handled by appending NULL to the value list; this gives the same rows as EF's Contains on an empty collection.",
    "The EntityDefinition data (EntityDefinitionCode and EntityDefinitionName) of the micro summary mappers comes from a repository, not from the database, so it is not selected.",
    "Broken or incomplete input is not translated: GetPageRegionDetails GetRegionsAsync returns an undefined dbRegions and has only commented SQL; GetPageRenderDetailsById else branch uses an undefined queryResult; GetPageRenderDetailsByIdRange GetPagesAsync uses an undefined dbResults; GetPageRenderSummaryById else branch is empty; GetPageVersionBlockRenderDetails GetCustomTemplate always returns null; ImageAsset.Updater getter names Creator in its exception.",
    "Command handlers that write data (LogSuccessfulAuthenticationCommand and LogFailedAuthenticationAttemptCommand, via the domain repository) and queries executed through other handlers (HasExceededMaxAuthenticationAttemptsQuery, GetByIdAsync of the role repository) are not part of this input and are not translated.",
    "The T-SQL keyword USER is bracketed everywhere as [User], and every table carries the {{schema}} placeholder.",
    "The mapper XML documents use the MyBatis 3.0 mapper DTD; the SQL text contains no less-than or ampersand characters, so no escaping is needed.",
    "The Java files are written for Java 25 with only the imports they use; interfaces use org.apache.ibatis.annotations.Param where parameters exist."
  ]
}
```