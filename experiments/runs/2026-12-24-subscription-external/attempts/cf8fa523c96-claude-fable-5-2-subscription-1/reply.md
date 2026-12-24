FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class EmailDomain {
    private int EmailDomainId;
    private String Name = "";
    private byte[] NameHash = new byte[0];
    private LocalDateTime CreateDate;
    private List<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return this.EmailDomainId; }
    public void setEmailDomainId(int value) { this.EmailDomainId = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public byte[] getNameHash() { return this.NameHash; }
    public void setNameHash(byte[] value) { this.NameHash = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public List<User> getUsers() { return this.Users; }
    public void setUsers(List<User> value) { this.Users = value; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class ImageAsset {
    private int ImageAssetId;
    private String FileName = "";
    private String FileNameOnDisk = "";
    private String FileExtension = "";
    private String VerificationToken = "";
    private int WidthInPixels;
    private int HeightInPixels;
    private Integer DefaultAnchorLocation;
    private String Title = "";
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    private User Updater;
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return this.ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public String getFileName() { return this.FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFileNameOnDisk() { return this.FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { this.FileNameOnDisk = value; }

    public String getFileExtension() { return this.FileExtension; }
    public void setFileExtension(String value) { this.FileExtension = value; }

    public String getVerificationToken() { return this.VerificationToken; }
    public void setVerificationToken(String value) { this.VerificationToken = value; }

    public int getWidthInPixels() { return this.WidthInPixels; }
    public void setWidthInPixels(int value) { this.WidthInPixels = value; }

    public int getHeightInPixels() { return this.HeightInPixels; }
    public void setHeightInPixels(int value) { this.HeightInPixels = value; }

    public Integer getDefaultAnchorLocation() { return this.DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { this.DefaultAnchorLocation = value; }

    public String getTitle() { return this.Title; }
    public void setTitle(String value) { this.Title = value; }

    public long getFileSizeInBytes() { return this.FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { this.FileSizeInBytes = value; }

    public LocalDateTime getFileUpdateDate() { return this.FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { this.FileUpdateDate = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return this.UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public int getUpdaterId() { return this.UpdaterId; }
    public void setUpdaterId(int value) { this.UpdaterId = value; }

    public User getUpdater() { return this.Updater; }
    public void setUpdater(User value) { this.Updater = value; }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return this.ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public List<ImageAssetTag> getImageAssetTags() { return this.ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> value) { this.ImageAssetTags = value; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class ImageAssetGroup {
    private int ImageAssetGroupId;
    private String GroupName = "";
    private Integer ParentImageAssetGroupId;
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return this.ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    public String getGroupName() { return this.GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentImageAssetGroupId() { return this.ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { this.ParentImageAssetGroupId = value; }

    public ImageAssetGroup getParentImageAssetGroup() { return this.ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { this.ParentImageAssetGroup = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return this.ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public List<ImageAssetGroup> getChildImageAssetGroups() { return this.ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> value) { this.ChildImageAssetGroups = value; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int ImageAssetId;
    private ImageAsset ImageAsset;
    private int ImageAssetGroupId;
    private ImageAssetGroup ImageAssetGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;

    public int getImageAssetId() { return this.ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return this.ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public int getImageAssetGroupId() { return this.ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    public ImageAssetGroup getImageAssetGroup() { return this.ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { this.ImageAssetGroup = value; }

    public int getOrdering() { return this.Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int ImageAssetId;
    private ImageAsset ImageAsset;
    private int TagId;
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;

    public int getImageAssetId() { return this.ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return this.ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public int getTagId() { return this.TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public Tag getTag() { return this.Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class Locale {
    private int LocaleId;
    private Integer ParentLocaleId;
    private Locale ParentLocale;
    private String IETFLanguageTag = "";
    private String LocaleName = "";
    private boolean IsActive;
    private List<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return this.LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }

    public Integer getParentLocaleId() { return this.ParentLocaleId; }
    public void setParentLocaleId(Integer value) { this.ParentLocaleId = value; }

    public Locale getParentLocale() { return this.ParentLocale; }
    public void setParentLocale(Locale value) { this.ParentLocale = value; }

    public String getIETFLanguageTag() { return this.IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { this.IETFLanguageTag = value; }

    public String getLocaleName() { return this.LocaleName; }
    public void setLocaleName(String value) { this.LocaleName = value; }

    public boolean getIsActive() { return this.IsActive; }
    public void setIsActive(boolean value) { this.IsActive = value; }

    public List<Locale> getChildLocales() { return this.ChildLocales; }
    public void setChildLocales(List<Locale> value) { this.ChildLocales = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class Page {
    private int PageId;
    private int PageDirectoryId;
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    private Locale Locale;
    private String UrlPath = "";
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode = "";
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    private List<PageTag> PageTags = new ArrayList<>();
    private List<PageVersion> PageVersions = new ArrayList<>();
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public int getPageId() { return this.PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public int getPageDirectoryId() { return this.PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return this.PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public Integer getLocaleId() { return this.LocaleId; }
    public void setLocaleId(Integer value) { this.LocaleId = value; }

    public Locale getLocale() { return this.Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return this.UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public int getPageTypeId() { return this.PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }

    public String getCustomEntityDefinitionCode() { return this.CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getPublishStatusCode() { return this.PublishStatusCode; }
    public void setPublishStatusCode(String value) { this.PublishStatusCode = value; }

    public LocalDateTime getPublishDate() { return this.PublishDate; }
    public void setPublishDate(LocalDateTime value) { this.PublishDate = value; }

    public LocalDateTime getLastPublishDate() { return this.LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { this.LastPublishDate = value; }

    public int getAccessRuleViolationActionId() { return this.AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { this.AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return this.UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return this.UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<PageGroupItem> getPageGroupItems() { return this.PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { this.PageGroupItems = value; }

    public List<PageTag> getPageTags() { return this.PageTags; }
    public void setPageTags(List<PageTag> value) { this.PageTags = value; }

    public List<PageVersion> getPageVersions() { return this.PageVersions; }
    public void setPageVersions(List<PageVersion> value) { this.PageVersions = value; }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return this.PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public List<PageAccessRule> getAccessRules() { return this.AccessRules; }
    public void setAccessRules(List<PageAccessRule> value) { this.AccessRules = value; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int PageAccessRuleId;
    private int PageId;
    private Page Page;
    private String UserAreaCode = "";
    private UserArea UserArea;
    private Integer RoleId;
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;

    public int getPageAccessRuleId() { return this.PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { this.PageAccessRuleId = value; }

    public int getPageId() { return this.PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return this.Page; }
    public void setPage(Page value) { this.Page = value; }

    public String getUserAreaCode() { return this.UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return this.UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Integer getRoleId() { return this.RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Role getRole() { return this.Role; }
    public void setRole(Role value) { this.Role = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageBlockType {
    private int PageBlockTypeId;
    private String Name = "";
    private String Description;
    private String FileName = "";
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return this.PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return this.Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getFileName() { return this.FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public boolean getIsArchived() { return this.IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return this.UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return this.PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { this.PageBlockTemplates = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return this.PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private PageBlockType PageBlockType;
    private String Name = "";
    private String Description;
    private String FileName = "";
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return this.PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int value) { this.PageBlockTypeTemplateId = value; }

    public int getPageBlockTypeId() { return this.PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return this.PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return this.Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getFileName() { return this.FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageDirectory {
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath = "";
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;
    private List<Page> Pages = new ArrayList<>();
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return this.PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public Integer getParentPageDirectoryId() { return this.ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { this.ParentPageDirectoryId = value; }

    public PageDirectory getParentPageDirectory() { return this.ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { this.ParentPageDirectory = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public String getUrlPath() { return this.UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public int getAccessRuleViolationActionId() { return this.AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { this.AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return this.UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return this.UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<Page> getPages() { return this.Pages; }
    public void setPages(List<Page> value) { this.Pages = value; }

    public List<PageDirectory> getChildPageDirectories() { return this.ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> value) { this.ChildPageDirectories = value; }

    public List<PageDirectoryLocale> getPageDirectoryLocales() { return this.PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) { this.PageDirectoryLocales = value; }

    public List<PageDirectoryAccessRule> getAccessRules() { return this.AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> value) { this.AccessRules = value; }

    public List<PageDirectoryClosure> getAncestorPageDirectories() { return this.AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) { this.AncestorPageDirectories = value; }

    public List<PageDirectoryClosure> getDescendantPageDirectories() { return this.DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) { this.DescendantPageDirectories = value; }

    public PageDirectoryPath getPageDirectoryPath() { return this.PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { this.PageDirectoryPath = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    private PageDirectory PageDirectory;
    private String UserAreaCode = "";
    private UserArea UserArea;
    private Integer RoleId;
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return this.PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { this.PageDirectoryAccessRuleId = value; }

    public int getPageDirectoryId() { return this.PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return this.PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public String getUserAreaCode() { return this.UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return this.UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Integer getRoleId() { return this.RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Role getRole() { return this.Role; }
    public void setRole(Role value) { this.Role = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageDirectoryClosure {
    private int AncestorPageDirectoryId;
    private PageDirectory AncestorPageDirectory;
    private int DescendantPageDirectoryId;
    private PageDirectory DescendantPageDirectory;
    private int Distance;

    public int getAncestorPageDirectoryId() { return this.AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }

    public PageDirectory getAncestorPageDirectory() { return this.AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { this.AncestorPageDirectory = value; }

    public int getDescendantPageDirectoryId() { return this.DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

    public PageDirectory getDescendantPageDirectory() { return this.DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { this.DescendantPageDirectory = value; }

    public int getDistance() { return this.Distance; }
    public void setDistance(int value) { this.Distance = value; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    private PageDirectory PageDirectory;
    private int LocaleId;
    private Locale Locale;
    private String UrlPath = "";
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;

    public int getPageDirectoryLocaleId() { return this.PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int value) { this.PageDirectoryLocaleId = value; }

    public int getPageDirectoryId() { return this.PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return this.PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public int getLocaleId() { return this.LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }

    public Locale getLocale() { return this.Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return this.UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageDirectoryPath {
    private int PageDirectoryId;
    private PageDirectory PageDirectory;
    private int Depth;
    private String FullUrlPath = "";

    public int getPageDirectoryId() { return this.PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return this.PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public int getDepth() { return this.Depth; }
    public void setDepth(int value) { this.Depth = value; }

    public String getFullUrlPath() { return this.FullUrlPath; }
    public void setFullUrlPath(String value) { this.FullUrlPath = value; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageGroup {
    private int PageGroupId;
    private String GroupName = "";
    private Integer ParentGroupId;
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return this.PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    public String getGroupName() { return this.GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentGroupId() { return this.ParentGroupId; }
    public void setParentGroupId(Integer value) { this.ParentGroupId = value; }

    public PageGroup getParentPageGroup() { return this.ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { this.ParentPageGroup = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<PageGroupItem> getPageGroupItems() { return this.PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { this.PageGroupItems = value; }

    public List<PageGroup> getChildPageGroups() { return this.ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> value) { this.ChildPageGroups = value; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int PageId;
    private Page Page;
    private int PageGroupId;
    private PageGroup PageGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;

    public int getPageId() { return this.PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return this.Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getPageGroupId() { return this.PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    public PageGroup getPageGroup() { return this.PageGroup; }
    public void setPageGroup(PageGroup value) { this.PageGroup = value; }

    public int getOrdering() { return this.Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PagePublishStatusQuery {
    private int PageId;
    private short PublishStatusQueryId;
    private int PageVersionId;
    private Page Page;
    private PageVersion PageVersion;

    public int getPageId() { return this.PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public short getPublishStatusQueryId() { return this.PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }

    public int getPageVersionId() { return this.PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public Page getPage() { return this.Page; }
    public void setPage(Page value) { this.Page = value; }

    public PageVersion getPageVersion() { return this.PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageTag {
    private int PageId;
    private Page Page;
    private int TagId;
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;

    public int getPageId() { return this.PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return this.Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getTagId() { return this.TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public Tag getTag() { return this.Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageTemplate {
    private int PageTemplateId;
    private int PageTypeId;
    private String FileName = "";
    private String FullPath = "";
    private String Name = "";
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();
    private List<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return this.PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public int getPageTypeId() { return this.PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }

    public String getFileName() { return this.FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFullPath() { return this.FullPath; }
    public void setFullPath(String value) { this.FullPath = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return this.Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getCustomEntityDefinitionCode() { return this.CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getCustomEntityModelType() { return this.CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { this.CustomEntityModelType = value; }

    public boolean getIsArchived() { return this.IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return this.UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageTemplateRegion> getPageTemplateRegions() { return this.PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { this.PageTemplateRegions = value; }

    public List<PageVersion> getPageVersions() { return this.PageVersions; }
    public void setPageVersions(List<PageVersion> value) { this.PageVersions = value; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageTemplateRegion {
    private int PageTemplateRegionId;
    private int PageTemplateId;
    private PageTemplate PageTemplate;
    private String Name = "";
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return this.PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }

    public int getPageTemplateId() { return this.PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return this.PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public boolean getIsCustomEntityRegion() { return this.IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { this.IsCustomEntityRegion = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return this.UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return this.PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageVersion {
    private int PageVersionId;
    private int PageId;
    private Page Page;
    private int PageTemplateId;
    private PageTemplate PageTemplate;
    private int DisplayVersion;
    private String Title = "";
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return this.PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public int getPageId() { return this.PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return this.Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getPageTemplateId() { return this.PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return this.PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public int getDisplayVersion() { return this.DisplayVersion; }
    public void setDisplayVersion(int value) { this.DisplayVersion = value; }

    public String getTitle() { return this.Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getMetaDescription() { return this.MetaDescription; }
    public void setMetaDescription(String value) { this.MetaDescription = value; }

    public int getWorkFlowStatusId() { return this.WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { this.WorkFlowStatusId = value; }

    public boolean getExcludeFromSitemap() { return this.ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { this.ExcludeFromSitemap = value; }

    public String getOpenGraphTitle() { return this.OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { this.OpenGraphTitle = value; }

    public String getOpenGraphDescription() { return this.OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { this.OpenGraphDescription = value; }

    public Integer getOpenGraphImageId() { return this.OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { this.OpenGraphImageId = value; }

    public ImageAsset getOpenGraphImageAsset() { return this.OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { this.OpenGraphImageAsset = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return this.PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return this.PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int PageVersionBlockId;
    private int PageVersionId;
    private PageVersion PageVersion;
    private int PageTemplateRegionId;
    private PageTemplateRegion PageTemplateRegion;
    private int PageBlockTypeId;
    private PageBlockType PageBlockType;
    private String SerializedData = "";
    private int Ordering;
    private Integer PageBlockTypeTemplateId;
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private User Creator;
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return this.PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { this.PageVersionBlockId = value; }

    public int getPageVersionId() { return this.PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public PageVersion getPageVersion() { return this.PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }

    public int getPageTemplateRegionId() { return this.PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }

    public PageTemplateRegion getPageTemplateRegion() { return this.PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { this.PageTemplateRegion = value; }

    public int getPageBlockTypeId() { return this.PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return this.PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }

    public String getSerializedData() { return this.SerializedData; }
    public void setSerializedData(String value) { this.SerializedData = value; }

    public int getOrdering() { return this.Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public Integer getPageBlockTypeTemplateId() { return this.PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { this.PageBlockTypeTemplateId = value; }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return this.PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { this.PageBlockTypeTemplate = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return this.CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return this.UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class Permission {
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode = "";
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return this.PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public String getEntityDefinitionCode() { return this.EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { this.EntityDefinitionCode = value; }

    public String getPermissionCode() { return this.PermissionCode; }
    public void setPermissionCode(String value) { this.PermissionCode = value; }

    public List<RolePermission> getRolePermissions() { return this.RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class Role {
    private int RoleId;
    private String Title = "";
    private String RoleCode;
    private String UserAreaCode = "";
    private UserArea UserArea;
    private List<RolePermission> RolePermissions = new ArrayList<>();
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return this.RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public String getTitle() { return this.Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getRoleCode() { return this.RoleCode; }
    public void setRoleCode(String value) { this.RoleCode = value; }

    public String getUserAreaCode() { return this.UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return this.UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public List<RolePermission> getRolePermissions() { return this.RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }

    public List<PageAccessRule> getPageAccessRules() { return this.PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return this.PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class RolePermission {
    private int RoleId;
    private Role Role;
    private int PermissionId;
    private Permission Permission;

    public int getRoleId() { return this.RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return this.Role; }
    public void setRole(Role value) { this.Role = value; }

    public int getPermissionId() { return this.PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public Permission getPermission() { return this.Permission; }
    public void setPermission(Permission value) { this.Permission = value; }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class Tag {
    private int TagId;
    private String TagText = "";
    private LocalDateTime CreateDate;

    public int getTagId() { return this.TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public String getTagText() { return this.TagText; }
    public void setTagText(String value) { this.TagText = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class User {
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username = "";
    private String UniqueUsername = "";
    private Integer EmailDomainId;
    private EmailDomain EmailDomain;
    private String Password;
    private Integer PasswordHashVersion;
    private String SecurityStamp = "";
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime LastSignInDate;
    private LocalDateTime PreviousSignInDate;
    private boolean RequirePasswordChange;
    private int RoleId;
    private Role Role;
    private String UserAreaCode = "";
    private UserArea UserArea;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private User Creator;

    public int getUserId() { return this.UserId; }
    public void setUserId(int value) { this.UserId = value; }

    public String getFirstName() { return this.FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getLastName() { return this.LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getDisplayName() { return this.DisplayName; }
    public void setDisplayName(String value) { this.DisplayName = value; }

    public String getEmail() { return this.Email; }
    public void setEmail(String value) { this.Email = value; }

    public String getUniqueEmail() { return this.UniqueEmail; }
    public void setUniqueEmail(String value) { this.UniqueEmail = value; }

    public String getUsername() { return this.Username; }
    public void setUsername(String value) { this.Username = value; }

    public String getUniqueUsername() { return this.UniqueUsername; }
    public void setUniqueUsername(String value) { this.UniqueUsername = value; }

    public Integer getEmailDomainId() { return this.EmailDomainId; }
    public void setEmailDomainId(Integer value) { this.EmailDomainId = value; }

    public EmailDomain getEmailDomain() { return this.EmailDomain; }
    public void setEmailDomain(EmailDomain value) { this.EmailDomain = value; }

    public String getPassword() { return this.Password; }
    public void setPassword(String value) { this.Password = value; }

    public Integer getPasswordHashVersion() { return this.PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { this.PasswordHashVersion = value; }

    public String getSecurityStamp() { return this.SecurityStamp; }
    public void setSecurityStamp(String value) { this.SecurityStamp = value; }

    public LocalDateTime getDeletedDate() { return this.DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { this.DeletedDate = value; }

    public LocalDateTime getDeactivatedDate() { return this.DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { this.DeactivatedDate = value; }

    public LocalDateTime getLastPasswordChangeDate() { return this.LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { this.LastPasswordChangeDate = value; }

    public LocalDateTime getLastSignInDate() { return this.LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { this.LastSignInDate = value; }

    public LocalDateTime getPreviousSignInDate() { return this.PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { this.PreviousSignInDate = value; }

    public boolean getRequirePasswordChange() { return this.RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { this.RequirePasswordChange = value; }

    public int getRoleId() { return this.RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return this.Role; }
    public void setRole(Role value) { this.Role = value; }

    public String getUserAreaCode() { return this.UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return this.UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public boolean getIsSystemAccount() { return this.IsSystemAccount; }
    public void setIsSystemAccount(boolean value) { this.IsSystemAccount = value; }

    public LocalDateTime getAccountVerifiedDate() { return this.AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { this.AccountVerifiedDate = value; }

    public LocalDateTime getCreateDate() { return this.CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return this.CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return this.Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class UserArea {
    private String UserAreaCode = "";
    private String Name = "";
    private List<User> Users = new ArrayList<>();
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return this.UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public String getName() { return this.Name; }
    public void setName(String value) { this.Name = value; }

    public List<User> getUsers() { return this.Users; }
    public void setUsers(List<User> value) { this.Users = value; }

    public List<PageAccessRule> getPageAccessRules() { return this.PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return this.PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.AuthenticateUserCredentialsQueryHandler">
  <select id="GetUserAsync" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(1)
      [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
      [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
      [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
      [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
      [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserAreaCode] = #{userAreaCode,jdbcType=CHAR}
      AND [u].[IsSystemAccount] = CAST(0 AS bit)
      AND [u].[DeletedDate] IS NULL
      AND [u].[DeactivatedDate] IS NULL
      AND [u].[UniqueUsername] = #{uniqueUsername,jdbcType=NVARCHAR}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandler {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllActiveLocalesQueryHandler">
  <select id="GetAllLocales" resultType="Cofoundry.Domain.Data.Locale">
    SELECT [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
    FROM [{{schema}}].[Locale] AS [l]
    WHERE [l].[IsActive] = CAST(1 AS bit)
    ORDER BY [l].[LocaleName]
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllActiveLocalesQueryHandler {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageBlockTypeSummariesQueryHandler">
  <select id="Query" resultType="Cofoundry.Domain.Data.PageBlockType">
    SELECT [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName], [p].[IsArchived],
      [p].[CreateDate], [p].[UpdateDate]
    FROM [{{schema}}].[PageBlockType] AS [p]
    WHERE [p].[IsArchived] = CAST(0 AS bit)
    ORDER BY [p].[Name], [p].[PageBlockTypeId]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandler {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageDirectoryRoutesQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
    SELECT [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageDirectory] AS [p]
    ORDER BY [p].[PageDirectoryId]
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryHandler {
    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupMicroSummariesQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT [p].[GroupName] AS [Name], [p].[PageGroupId] AS [PageGroupId], [p].[ParentPageGroupId] AS [ParentGroupId]
    FROM [{{schema}}].[PageGroup] AS [p]
    ORDER BY [p].[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryHandler {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupSummariesQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT
      [p].[PageGroupId] AS [PageGroup.PageGroupId],
      [p].[GroupName] AS [PageGroup.GroupName],
      [p].[ParentPageGroupId] AS [PageGroup.ParentGroupId],
      [p].[CreateDate] AS [PageGroup.CreateDate],
      [p].[CreatorId] AS [PageGroup.CreatorId],
      [u].[UserId] AS [Creator.UserId],
      [u].[FirstName] AS [Creator.FirstName],
      [u].[LastName] AS [Creator.LastName],
      [u].[DisplayName] AS [Creator.DisplayName],
      [u].[Email] AS [Creator.Email],
      [u].[UniqueEmail] AS [Creator.UniqueEmail],
      [u].[Username] AS [Creator.Username],
      [u].[UniqueUsername] AS [Creator.UniqueUsername],
      [u].[EmailDomainId] AS [Creator.EmailDomainId],
      [u].[Password] AS [Creator.Password],
      [u].[PasswordHashVersion] AS [Creator.PasswordHashVersion],
      [u].[SecurityStamp] AS [Creator.SecurityStamp],
      [u].[DeletedDate] AS [Creator.DeletedDate],
      [u].[DeactivatedDate] AS [Creator.DeactivatedDate],
      [u].[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
      [u].[LastSignInDate] AS [Creator.LastSignInDate],
      [u].[PreviousSignInDate] AS [Creator.PreviousSignInDate],
      [u].[RequirePasswordChange] AS [Creator.RequirePasswordChange],
      [u].[RoleId] AS [Creator.RoleId],
      [u].[UserAreaCode] AS [Creator.UserAreaCode],
      [u].[IsSystemAccount] AS [Creator.IsSystemAccount],
      [u].[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
      [u].[CreateDate] AS [Creator.CreateDate],
      [u].[CreatorId] AS [Creator.CreatorId],
      (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS [p0] WHERE [p].[PageGroupId] = [p0].[PageGroupId]) AS [NumPages]
    FROM [{{schema}}].[PageGroup] AS [p]
    INNER JOIN [{{schema}}].[User] AS [u] ON [p].[CreatorId] = [u].[UserId]
    ORDER BY [p].[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryHandler {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageTemplateMicroSummariesQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageTemplate">
    SELECT [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name], [p].[Description],
      [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType], [p].[IsArchived], [p].[CreateDate], [p].[UpdateDate]
    FROM [{{schema}}].[PageTemplate] AS [p]
    WHERE [p].[IsArchived] = CAST(0 AS bit)
    ORDER BY [p].[FileName]
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandler {
    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.Page">
    SELECT TOP(2)
      [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
      [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[Page] AS [p]
    WHERE [p].[PageId] = #{PageId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync {
    List<Page> ExecuteAsync(@Param("PageId") int PageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules">
  <select id="MapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure">
    SELECT [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId], [p].[Distance]
    FROM [{{schema}}].[PageDirectoryClosure] AS [p]
    WHERE [p].[DescendantPageDirectoryId] = #{PageDirectoryId,jdbcType=INTEGER}
      AND EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageDirectoryAccessRule] AS [p0]
        WHERE [p0].[PageDirectoryId] = [p].[AncestorPageDirectoryId])
    ORDER BY [p].[Distance] DESC, [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId]
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("PageDirectoryId") int PageDirectoryId);
}
```

FILE: GetPageDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDetailsByIdQueryHandler">
  <select id="GetPageVersionByIdAsync" resultType="Cofoundry.Domain.Data.PageVersion">
    SELECT TOP(1)
      [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
      [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
      [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageVersion] AS [p]
    INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageId] = #{id,jdbcType=INTEGER}
    ORDER BY
      CASE WHEN [p].[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
      CASE WHEN [p].[WorkFlowStatusId] = 4 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
      [p].[CreateDate] DESC
  </select>
</mapper>
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryHandler {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
    SELECT TOP(2)
      [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageDirectory] AS [p]
    WHERE [p].[PageDirectoryId] = #{PageDirectoryId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync {
    List<PageDirectory> ExecuteAsync(@Param("PageDirectoryId") int PageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules">
  <select id="MapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure">
    SELECT [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId], [p].[Distance]
    FROM [{{schema}}].[PageDirectoryClosure] AS [p]
    WHERE [p].[DescendantPageDirectoryId] = #{PageDirectoryId,jdbcType=INTEGER}
      AND [p].[AncestorPageDirectoryId] &lt;&gt; [p].[DescendantPageDirectoryId]
      AND EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageDirectoryAccessRule] AS [p0]
        WHERE [p0].[PageDirectoryId] = [p].[AncestorPageDirectoryId])
    ORDER BY [p].[Distance] DESC, [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId]
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("PageDirectoryId") int PageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT
      [p].[PageDirectoryId] AS [RootEntityId],
      COALESCE([p].[Name], [p].[UrlPath]) AS [RootEntityTitle],
      #{Name,jdbcType=NVARCHAR} AS [EntityDefinitionName],
      #{EntityDefinitionCode,jdbcType=NVARCHAR} AS [EntityDefinitionCode]
    FROM [{{schema}}].[PageDirectory] AS [p]
    WHERE
    <choose>
      <when test="PageDirectoryIds != null and PageDirectoryIds.size() != 0">
        [p].[PageDirectoryId] IN
        <foreach collection="PageDirectoryIds" item="item" open="(" separator=", " close=")">#{item,jdbcType=INTEGER}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> ExecuteAsync(
        @Param("PageDirectoryIds") Collection<Integer> PageDirectoryIds,
        @Param("Name") String Name,
        @Param("EntityDefinitionCode") String EntityDefinitionCode);
}
```

FILE: GetPageDirectoryTreeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryTreeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT
      [u].[UserId] AS [Creator.UserId],
      [u].[FirstName] AS [Creator.FirstName],
      [u].[LastName] AS [Creator.LastName],
      [u].[DisplayName] AS [Creator.DisplayName],
      [u].[Email] AS [Creator.Email],
      [u].[UniqueEmail] AS [Creator.UniqueEmail],
      [u].[Username] AS [Creator.Username],
      [u].[UniqueUsername] AS [Creator.UniqueUsername],
      [u].[EmailDomainId] AS [Creator.EmailDomainId],
      [u].[Password] AS [Creator.Password],
      [u].[PasswordHashVersion] AS [Creator.PasswordHashVersion],
      [u].[SecurityStamp] AS [Creator.SecurityStamp],
      [u].[DeletedDate] AS [Creator.DeletedDate],
      [u].[DeactivatedDate] AS [Creator.DeactivatedDate],
      [u].[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
      [u].[LastSignInDate] AS [Creator.LastSignInDate],
      [u].[PreviousSignInDate] AS [Creator.PreviousSignInDate],
      [u].[RequirePasswordChange] AS [Creator.RequirePasswordChange],
      [u].[RoleId] AS [Creator.RoleId],
      [u].[UserAreaCode] AS [Creator.UserAreaCode],
      [u].[IsSystemAccount] AS [Creator.IsSystemAccount],
      [u].[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
      [u].[CreateDate] AS [Creator.CreateDate],
      [u].[CreatorId] AS [Creator.CreatorId],
      [p].[PageDirectoryId] AS [PageDirectory.PageDirectoryId],
      [p].[ParentPageDirectoryId] AS [PageDirectory.ParentPageDirectoryId],
      [p].[Name] AS [PageDirectory.Name],
      [p].[UrlPath] AS [PageDirectory.UrlPath],
      [p].[AccessRuleViolationActionId] AS [PageDirectory.AccessRuleViolationActionId],
      [p].[UserAreaCodeForSignInRedirect] AS [PageDirectory.UserAreaCodeForSignInRedirect],
      [p].[CreateDate] AS [PageDirectory.CreateDate],
      [p].[CreatorId] AS [PageDirectory.CreatorId],
      (SELECT COUNT(*) FROM [{{schema}}].[Page] AS [p0] WHERE [p].[PageDirectoryId] = [p0].[PageDirectoryId]) AS [NumPages]
    FROM [{{schema}}].[PageDirectory] AS [p]
    INNER JOIN [{{schema}}].[User] AS [u] ON [p].[CreatorId] = [u].[UserId]
  </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryHandler {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRegionDetailsByPageVersionIdQueryHandler">
  <select id="GetPageVersionBlocksAsync" resultType="Cofoundry.Domain.Data.PageVersionBlock">
    SELECT [p].[PageVersionBlockId], [p].[PageVersionId], [p].[PageTemplateRegionId], [p].[PageBlockTypeId],
      [p].[SerializedData], [p].[Ordering], [p].[PageBlockTypeTemplateId], [p].[CreateDate], [p].[CreatorId], [p].[UpdateDate]
    FROM [{{schema}}].[PageVersionBlock] AS [p]
    INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageVersionId] = #{PageVersionId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandler {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdQueryHandler_QueryPageAsync">
  <select id="QueryPageAsync" resultType="Cofoundry.Domain.Data.PageVersion">
    SELECT TOP(1)
      [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
      [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
      [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageVersion] AS [p]
    INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageId] = #{PageId,jdbcType=INTEGER}
      AND [p].[PageVersionId] = #{pageVersionId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler_QueryPageAsync {
    List<PageVersion> QueryPageAsync(@Param("PageId") int PageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync">
  <select id="GetPageBlocksAsync" resultType="Cofoundry.Domain.Data.PageVersionBlock">
    SELECT [p].[PageVersionBlockId], [p].[PageVersionId], [p].[PageTemplateRegionId], [p].[PageBlockTypeId],
      [p].[SerializedData], [p].[Ordering], [p].[PageBlockTypeTemplateId], [p].[CreateDate], [p].[CreatorId], [p].[UpdateDate]
    FROM [{{schema}}].[PageVersionBlock] AS [p]
    INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageVersionId] = #{PageVersionId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdRangeQueryHandler">
  <select id="GetPageBlocksAsync" resultType="Cofoundry.Domain.Data.PageVersionBlock">
    SELECT [p].[PageVersionBlockId], [p].[PageVersionId], [p].[PageTemplateRegionId], [p].[PageBlockTypeId],
      [p].[SerializedData], [p].[Ordering], [p].[PageBlockTypeTemplateId], [p].[CreateDate], [p].[CreatorId], [p].[UpdateDate]
    FROM [{{schema}}].[PageVersionBlock] AS [p]
    INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit) AND
    <choose>
      <when test="versionIds != null and versionIds.size() != 0">
        [p].[PageVersionId] IN
        <foreach collection="versionIds" item="item" open="(" separator=", " close=")">#{item,jdbcType=INTEGER}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryHandler {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") Collection<Integer> versionIds);
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderSummaryByIdQueryHandler">
  <select id="QueryPageAsync" resultType="Cofoundry.Domain.Data.PageVersion">
    SELECT TOP(1)
      [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
      [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
      [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageVersion] AS [p]
    INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageId] = #{PageId,jdbcType=INTEGER}
      AND [p].[PageVersionId] = #{pageVersionId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryHandler {
    List<PageVersion> QueryPageAsync(@Param("PageId") int PageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandler_GetPagesAsync">
  <select id="GetPagesAsync" resultType="Cofoundry.Domain.Data.Page">
    SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
      [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[Page] AS [p]
    ORDER BY [p].[PageId]
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageRouteLookupQueryHandler_GetPagesAsync {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandler_GetPageVersionsAsync">
  <select id="GetPageVersionsAsync" resultType="map">
    SELECT
      [p].[PageId] AS [PageId],
      [p].[PageVersionId] AS [PageVersionId],
      [p].[Title] AS [Title],
      [p].[WorkFlowStatusId] AS [WorkFlowStatusId],
      [p].[CreateDate] AS [CreateDate],
      [p].[ExcludeFromSitemap] AS [ExcludeFromSitemap],
      [p].[PageTemplateId] AS [PageTemplateId]
    FROM [{{schema}}].[PageVersion] AS [p]
    INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandler_GetPageVersionsAsync {
    List<Map<String, Object>> GetPageVersionsAsync();
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandler_GetPageTemplatesAsync">
  <select id="GetPageTemplatesAsync" resultType="map">
    SELECT
      [p].[PageTemplateId] AS [PageTemplateId],
      CASE WHEN EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageTemplateRegion] AS [p0]
        WHERE [p].[PageTemplateId] = [p0].[PageTemplateId] AND [p0].[IsCustomEntityRegion] = CAST(0 AS bit))
        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
      CASE WHEN EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageTemplateRegion] AS [p1]
        WHERE [p].[PageTemplateId] = [p1].[PageTemplateId] AND [p1].[IsCustomEntityRegion] = CAST(1 AS bit))
        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
    FROM [{{schema}}].[PageTemplate] AS [p]
    WHERE [p].[IsArchived] = CAST(0 AS bit)
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandler_GetPageTemplatesAsync {
    List<Map<String, Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandler_GetAccessRulesAsync">
  <select id="GetAccessRulesAsync" resultType="Cofoundry.Domain.Data.PageAccessRule">
    SELECT [p].[PageAccessRuleId], [p].[PageId], [p].[UserAreaCode], [p].[RoleId], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageAccessRule] AS [p]
    ORDER BY [p].[UserAreaCode], [p].[RoleId]
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageRouteLookupQueryHandler_GetAccessRulesAsync {
    List<PageAccessRule> GetAccessRulesAsync();
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageSummariesByIdRangeQueryHandler">
  <select id="QueryPages" resultType="Cofoundry.Domain.Data.Page">
    SELECT [p2].[PageId], [p2].[PageDirectoryId], [p2].[LocaleId], [p2].[UrlPath], [p2].[PageTypeId],
      [p2].[CustomEntityDefinitionCode], [p2].[PublishStatusCode], [p2].[PublishDate], [p2].[LastPublishDate],
      [p2].[AccessRuleViolationActionId], [p2].[UserAreaCodeForSignInRedirect], [p2].[CreateDate], [p2].[CreatorId]
    FROM [{{schema}}].[PagePublishStatusQuery] AS [p]
    INNER JOIN [{{schema}}].[PageVersion] AS [p0] ON [p].[PageVersionId] = [p0].[PageVersionId]
    INNER JOIN [{{schema}}].[PageTemplate] AS [p1] ON [p0].[PageTemplateId] = [p1].[PageTemplateId]
    INNER JOIN [{{schema}}].[Page] AS [p2] ON [p].[PageId] = [p2].[PageId]
    WHERE [p].[PublishStatusQueryId] = #{publishStatusQueryId,jdbcType=SMALLINT}
      AND [p1].[IsArchived] = CAST(0 AS bit) AND
    <choose>
      <when test="PageIds != null and PageIds.size() != 0">
        [p].[PageId] IN
        <foreach collection="PageIds" item="item" open="(" separator=", " close=")">#{item,jdbcType=INTEGER}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryHandler {
    List<Page> QueryPages(
        @Param("publishStatusQueryId") short publishStatusQueryId,
        @Param("PageIds") Collection<Integer> PageIds);
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageTemplateDetailsByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageTemplate">
    SELECT TOP(2)
      [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name], [p].[Description],
      [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType], [p].[IsArchived], [p].[CreateDate], [p].[UpdateDate]
    FROM [{{schema}}].[PageTemplate] AS [p]
    WHERE [p].[PageTemplateId] = #{PageTemplateId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryHandler {
    List<PageTemplate> ExecuteAsync(@Param("PageTemplateId") int PageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT
      [p].[PageVersionBlockId] AS [ChildEntityId],
      [p1].[PageId] AS [RootEntityId],
      [p1].[Title] AS [RootEntityTitle],
      #{EntityDefinitionCode,jdbcType=NVARCHAR} AS [EntityDefinitionCode],
      #{Name,jdbcType=NVARCHAR} AS [EntityDefinitionName],
      CASE WHEN (
        SELECT COUNT(*)
        FROM [{{schema}}].[PagePublishStatusQuery] AS [p2]
        WHERE [p1].[PageVersionId] = [p2].[PageVersionId]) = 0
        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersionBlock] AS [p]
    INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
    INNER JOIN [{{schema}}].[PageVersion] AS [p1] ON [p].[PageVersionId] = [p1].[PageVersionId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit) AND
    <choose>
      <when test="PageVersionBlockIds != null and PageVersionBlockIds.size() != 0">
        [p].[PageVersionBlockId] IN
        <foreach collection="PageVersionBlockIds" item="item" open="(" separator=", " close=")">#{item,jdbcType=INTEGER}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> ExecuteAsync(
        @Param("PageVersionBlockIds") Collection<Integer> PageVersionBlockIds,
        @Param("EntityDefinitionCode") String EntityDefinitionCode,
        @Param("Name") String Name);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT TOP(2)
      [p].[PageVersionBlockId] AS [PageBlock.PageVersionBlockId],
      [p].[PageVersionId] AS [PageBlock.PageVersionId],
      [p].[PageTemplateRegionId] AS [PageBlock.PageTemplateRegionId],
      [p].[PageBlockTypeId] AS [PageBlock.PageBlockTypeId],
      [p].[SerializedData] AS [PageBlock.SerializedData],
      [p].[Ordering] AS [PageBlock.Ordering],
      [p].[PageBlockTypeTemplateId] AS [PageBlock.PageBlockTypeTemplateId],
      [p].[CreateDate] AS [PageBlock.CreateDate],
      [p].[CreatorId] AS [PageBlock.CreatorId],
      [p].[UpdateDate] AS [PageBlock.UpdateDate],
      [p0].[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] AS [p]
    INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageVersionBlockId] = #{pageVersionBlockId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds">
  <select id="GetOrderedBlockIds" resultType="map">
    SELECT [p].[PageVersionBlockId] AS [PageVersionBlockId]
    FROM [{{schema}}].[PageVersionBlock] AS [p]
    INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageVersionId] = #{PageVersionId,jdbcType=INTEGER}
      AND [p].[PageTemplateRegionId] = #{PageTemplateRegionId,jdbcType=INTEGER}
    ORDER BY [p].[Ordering]
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds {
    List<Map<String, Object>> GetOrderedBlockIds(
        @Param("PageVersionId") int PageVersionId,
        @Param("PageTemplateRegionId") int PageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionEntityMicroSummariesByIdRangeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT
      [p].[PageVersionId] AS [ChildEntityId],
      [p].[PageId] AS [RootEntityId],
      [p].[Title] AS [RootEntityTitle],
      #{EntityDefinitionCode,jdbcType=NVARCHAR} AS [EntityDefinitionCode],
      #{Name,jdbcType=NVARCHAR} AS [EntityDefinitionName],
      CASE WHEN (
        SELECT COUNT(*)
        FROM [{{schema}}].[PagePublishStatusQuery] AS [p0]
        WHERE [p].[PageVersionId] = [p0].[PageVersionId]) = 0
        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersion] AS [p]
    WHERE
    <choose>
      <when test="PageVersionIds != null and PageVersionIds.size() != 0">
        [p].[PageVersionId] IN
        <foreach collection="PageVersionIds" item="item" open="(" separator=", " close=")">#{item,jdbcType=INTEGER}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> ExecuteAsync(
        @Param("PageVersionIds") Collection<Integer> PageVersionIds,
        @Param("EntityDefinitionCode") String EntityDefinitionCode,
        @Param("Name") String Name);
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionSummariesByPageIdQueryHandler">
  <select id="Query" resultType="Cofoundry.Domain.Data.PageVersion">
    SELECT [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
      [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
      [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageVersion] AS [p]
    INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageId] = #{id,jdbcType=INTEGER}
    ORDER BY
      CASE WHEN [p].[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
      [p].[CreateDate] DESC
  </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQueryHandler {
    List<PageVersion> Query(@Param("id") int id);
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetRoleDetailsByRoleCodeQueryHandler">
  <select id="GetRoleCodesAsync" resultType="Cofoundry.Domain.Data.Role">
    SELECT [r].[RoleId], [r].[Title], [r].[RoleCode], [r].[UserAreaCode]
    FROM [{{schema}}].[Role] AS [r]
    WHERE [r].[RoleCode] IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetRoleDetailsByRoleCodeQueryHandler {
    List<Role> GetRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdateCurrentUserCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT TOP(2)
      [u].[Email] AS [Email],
      [u].[FirstName] AS [FirstName],
      [u].[LastName] AS [LastName]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[IsSystemAccount] = CAST(0 AS bit)
      AND [u].[DeletedDate] IS NULL
      AND [u].[DeactivatedDate] IS NULL
      AND [u].[UserId] = #{userId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("userId") int userId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageAccessRuleSetCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.Page">
    SELECT TOP(2)
      [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
      [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[Page] AS [p]
    WHERE [p].[PageId] = #{Id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdQueryHandler {
    List<Page> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.Page">
    SELECT TOP(2)
      [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
      [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[Page] AS [p]
    WHERE [p].[PageId] = #{Id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQueryHandler {
    List<Page> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
    SELECT TOP(2)
      [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageDirectory] AS [p]
    WHERE [p].[PageDirectoryId] = #{Id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {
    List<PageDirectory> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDirectoryCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
    SELECT TOP(2)
      [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
      [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[PageDirectory] AS [p]
    WHERE [p].[PageDirectoryId] = #{Id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQueryHandler {
    List<PageDirectory> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDraftVersionCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT TOP(2)
      [p].[MetaDescription] AS [MetaDescription],
      [p].[OpenGraphDescription] AS [OpenGraphDescription],
      [p].[OpenGraphImageId] AS [OpenGraphImageId],
      [p].[OpenGraphTitle] AS [OpenGraphTitle],
      [p].[PageId] AS [PageId],
      CASE WHEN [p].[ExcludeFromSitemap] = CAST(0 AS bit) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
      [p].[Title] AS [Title]
    FROM [{{schema}}].[PageVersion] AS [p]
    INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
    WHERE [p0].[IsArchived] = CAST(0 AS bit)
      AND [p].[PageId] = #{Id,jdbcType=INTEGER}
      AND [p].[WorkFlowStatusId] = #{draft,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("Id") int Id, @Param("draft") int draft);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageVersionBlockCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT TOP(2)
      [p].[PageVersionBlockId] AS [PageBlock.PageVersionBlockId],
      [p].[PageVersionId] AS [PageBlock.PageVersionId],
      [p].[PageTemplateRegionId] AS [PageBlock.PageTemplateRegionId],
      [p].[PageBlockTypeId] AS [PageBlock.PageBlockTypeId],
      [p].[SerializedData] AS [PageBlock.SerializedData],
      [p].[Ordering] AS [PageBlock.Ordering],
      [p].[PageBlockTypeTemplateId] AS [PageBlock.PageBlockTypeTemplateId],
      [p].[CreateDate] AS [PageBlock.CreateDate],
      [p].[CreatorId] AS [PageBlock.CreatorId],
      [p].[UpdateDate] AS [PageBlock.UpdateDate],
      [p0].[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] AS [p]
    INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
    WHERE [p].[PageVersionBlockId] = #{Id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdateUserCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(2)
      [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
      [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
      [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
      [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
      [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[DeletedDate] IS NULL
      AND [u].[IsSystemAccount] = CAST(0 AS bit)
      AND [u].[UserId] = #{Id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryHandler {
    List<User> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUserDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserDetailsByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(2)
      [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
      [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
      [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
      [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
      [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserId] = #{UserId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryHandler {
    List<User> ExecuteAsync(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByEmailQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(2)
      [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
      [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
      [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
      [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
      [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserAreaCode] = #{UserAreaCode,jdbcType=CHAR} AND
    <choose>
      <when test="email == null">[u].[Email] IS NULL</when>
      <otherwise>[u].[Email] = #{email,jdbcType=NVARCHAR}</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryHandler {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByIdQueryHandler">
  <select id="Query" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(2)
      [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
      [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
      [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
      [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
      [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserId] = #{UserId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryHandler {
    List<User> Query(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByUsernameQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(2)
      [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
      [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
      [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
      [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
      [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserAreaCode] = #{UserAreaCode,jdbcType=CHAR}
      AND [u].[UniqueUsername] = #{uniqueUsername,jdbcType=NVARCHAR}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryHandler {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserSummaryByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(2)
      [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
      [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
      [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
      [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
      [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserId] = #{UserId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryHandler {
    List<User> ExecuteAsync(@Param("UserId") int UserId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ValidateUserAccountVerificationByEmailQueryHandler">
  <select id="RunAdditionalValidationAsync" resultType="map">
    SELECT TOP(2) [u].[Email] AS [Email]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserId] = #{userId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryHandler {
    List<Map<String, Object>> RunAdditionalValidationAsync(@Param("userId") int userId);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system-reminder block holding the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored apart from the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of EF Core, MyBatis and T-SQL only.",
    "All domain classes and all mapper interfaces are in the Java package Cofoundry.Domain.Data (the namespace of the input entities); query handlers from Cofoundry.Domain.Internal and Cofoundry.Domain are placed in that package as the task prescribes.",
    "CofoundryDbContext.cs and the *Map.cs configuration files have no file of their own in MyBatis; their content (table names, schema, the column renames ImageAsset.DefaultAnchorLocation -> ImageCropAnchorLocationId and PageGroup.ParentGroupId -> ParentPageGroupId, composite keys) is folded into the entity classes and the SQL texts.",
    "Entity fields keep the C# property names in PascalCase with getters and setters get<Name>/set<Name>; MyBatis auto-mapping matches column labels to them case-insensitively. bool getters are written getIsX().",
    "Type mapping: int -> int, int? -> Integer, short -> short, long -> long, bool -> boolean, string -> String, DateTime/DateTime? (datetime2(7)) -> java.time.LocalDateTime, byte[] -> byte[]. Properties that are non-nullable in C# but nullable in the database (User.IsSystemAccount, PageDirectory.AccessRuleViolationActionId, UserArea.Name) keep the non-nullable Java type and their default value when the column is NULL.",
    "Navigation properties are kept as plain fields (references and java.util.List initialised to ArrayList) but are not populated by the queries: Include/ThenInclude is not reproduced, each entity query returns the root entity rows with their scalar columns only. Required reference Includes do not filter rows because the foreign keys exist and are NOT NULL.",
    "Interfaces (ICreateAuditable, IEntityAccessRule, ...) and non-mapped helper methods of the entities (GetId, IsEnabled, CanSignIn, GetUniqueCode, IsAnonymousRole, ...) are omitted because they are not part of the data mapping and partly depend on types outside the input.",
    "A 'query' is every live LINQ query against the DbContext in a handler. Mapper naming: a handler with one query gets a mapper named exactly like the handler class, with the method named like the C# method that holds the query; a handler with several queries gets one mapper per query named <HandlerClass>_<CSharpMethod> with the method named <CSharpMethod> (GetPageAccessRuleSetDetailsByPageIdQueryHandler, GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler, GetPageRenderDetailsByIdQueryHandler, GetPageRouteLookupQueryHandler, GetPageVersionBlockRenderDetailsByIdQueryHandler).",
    "Queries that exist only as comments in the input were not translated: GetRegionsAsync (GetPageRegionDetailsByPageVersionIdQueryHandler), the non-SpecificVersion branches of QueryPageAsync (GetPageRenderDetailsByIdQueryHandler, GetPageRenderSummaryByIdQueryHandler), GetPagesAsync (GetPageRenderDetailsByIdRangeQueryHandler), the page count in GetPageTemplateDetailsByIdQueryHandler and the block type template lookup in GetPageVersionBlockRenderDetailsByIdQueryHandler.",
    "Parameter naming: a captured local variable or method parameter keeps its name (userAreaCode, uniqueUsername, id, pageVersionId, publishStatusQueryId, draft, userId, email, versionIds, pageVersionBlockId); a captured member access x.Member becomes a parameter named Member as written (query.PageId -> PageId, query.Id -> Id, query.UserId -> UserId, query.UserAreaCode -> UserAreaCode, dbPage.PageDirectoryId -> PageDirectoryId, page.PageVersionId -> PageVersionId, pageVersionBlock.PageTemplateRegionId -> PageTemplateRegionId, definition.Name -> Name, definition.EntityDefinitionCode -> EntityDefinitionCode). Parameters are declared in the order of their first use in the LINQ query.",
    "The locals 'draft' ((int)WorkFlowStatus.Draft) and 'publishStatusQueryId' ((short)PublishStatusQuery.Latest) are treated as query parameters, as EF Core parameterises captured locals; the caller passes their values.",
    "definition.Name and definition.EntityDefinitionCode are passed as parameters and returned as the columns EntityDefinitionName and EntityDefinitionCode, as EF Core projects captured values as SQL parameters in the SELECT list.",
    "The enum values that appear inline are not in the input and were taken from knowledge of Cofoundry: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 (used in the ORDER BY of GetPageDetailsByIdQueryHandler and GetPageVersionSummariesByPageIdQueryHandler).",
    "Collection parameters (Contains) are declared as java.util.Collection<Integer> and expanded with <foreach> into an IN list; a null or empty collection yields no rows (1 = 0).",
    "FirstOrDefaultAsync is translated as SELECT TOP(1) and SingleOrDefaultAsync as SELECT TOP(2), mirroring the SQL of EF Core; the mapper returns the rows as a list and does not throw when two rows are found.",
    "GetPageVersionSummariesByPageIdQueryHandler.Query returns the whole ordered query; the paging of ToPagedResultAsync is not part of the input and is not applied.",
    "Where EF Core adds an ORDER BY on the primary key because of a collection Include, the same ordering of the root rows is reproduced (ORDER BY key, or the user ordering followed by the key); queries without ordering in the source have no ORDER BY.",
    "Projections use resultType=\"map\" with the member names of the projection as keys. A projected whole entity (PageGroup, Creator, PageDirectory, PageBlock) is returned through dotted column aliases such as [PageBlock.PageVersionBlockId], which MyBatis auto-mapping turns into a nested map under the member name, keyed by the entity property names. Scalar projections (GetOrderedBlockIds, the Email of ValidateUserAccountVerificationByEmailQueryHandler) are maps with the single key PageVersionBlockId or Email.",
    "With callSettersOnNulls=false a NULL column is absent from a result map, and with returnInstanceForEmptyRow=false a row whose columns are all NULL is returned as a null list element (possible for the Email projection and for GetUpdateCurrentUserCommandByIdQueryHandler).",
    "!u.IsSystemAccount is translated as [IsSystemAccount] = CAST(0 AS bit) as EF Core does for a non-nullable bool property, so rows with NULL in that column are excluded.",
    "String comparison with a null parameter follows C# semantics only for the nullable column Email (IS NULL); for the NOT NULL columns UserAreaCode and UniqueUsername a null parameter yields no rows, as in EF Core.",
    "Every #{...} carries an explicit jdbcType so that a null parameter does not depend on jdbcTypeForNull=OTHER; string parameters are sent as Unicode by the driver default and compared with char/nvarchar columns under the database collation.",
    "The ShowInSiteMap projection (!ExcludeFromSitemap) and the HasPageRegions/HasCustomEntityRegions/IsPreviousVersion projections return SQL bit values (java.lang.Boolean in the map); COUNT(*) projections (NumPages) return int."
  ]
}
```