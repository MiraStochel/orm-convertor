FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int EmailDomainId;
    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int v) { EmailDomainId = v; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }

    private byte[] NameHash;
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] v) { NameHash = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    @OneToMany(mappedBy = "EmailDomain") private List<User> Users = new ArrayList<>();
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> v) { Users = v; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }

    private String FileNameOnDisk;
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String v) { FileNameOnDisk = v; }

    private String FileExtension;
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String v) { FileExtension = v; }

    private String VerificationToken;
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String v) { VerificationToken = v; }

    private int WidthInPixels;
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int v) { WidthInPixels = v; }

    private int HeightInPixels;
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int v) { HeightInPixels = v; }

    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer v) { DefaultAnchorLocation = v; }

    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }

    private long FileSizeInBytes;
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long v) { FileSizeInBytes = v; }

    private LocalDateTime FileUpdateDate;
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime v) { FileUpdateDate = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }

    private int UpdaterId;
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int v) { UpdaterId = v; }

    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false) private User Updater;
    public User getUpdater() { return Updater; }
    public void setUpdater(User v) { Updater = v; }

    @OneToMany(mappedBy = "ImageAsset") private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }

    @OneToMany(mappedBy = "ImageAsset") private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> v) { ImageAssetTags = v; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetGroupId;
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }

    private String GroupName;
    public String getGroupName() { return GroupName; }
    public void setGroupName(String v) { GroupName = v; }

    private Integer ParentImageAssetGroupId;
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }

    @ManyToOne @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ParentImageAssetGroup;
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup v) { ParentImageAssetGroup = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }

    @OneToMany(mappedBy = "ImageAssetGroup") private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }

    @OneToMany(mappedBy = "ParentImageAssetGroup") private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> v) { ChildImageAssetGroups = v; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {
    @Id private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }

    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset v) { ImageAsset = v; }

    @Id private int ImageAssetGroupId;
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }

    @ManyToOne @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ImageAssetGroup;
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup v) { ImageAssetGroup = v; }

    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {
    private int ImageAssetId;
    private int ImageAssetGroupId;
    public ImageAssetGroupItemId() { }
    public ImageAssetGroupItemId(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    @Override public boolean equals(Object o) { return o instanceof ImageAssetGroupItemId k && ImageAssetId == k.ImageAssetId && ImageAssetGroupId == k.ImageAssetGroupId; }
    @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {
    @Id private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }

    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset v) { ImageAsset = v; }

    @Id private int TagId;
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }

    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    public Tag getTag() { return Tag; }
    public void setTag(Tag v) { Tag = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {
    private int ImageAssetId;
    private int TagId;
    public ImageAssetTagId() { }
    public ImageAssetTagId(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    @Override public boolean equals(Object o) { return o instanceof ImageAssetTagId k && ImageAssetId == k.ImageAssetId && TagId == k.TagId; }
    @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int LocaleId;
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int v) { LocaleId = v; }

    private Integer ParentLocaleId;
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer v) { ParentLocaleId = v; }

    @ManyToOne @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false) private Locale ParentLocale;
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale v) { ParentLocale = v; }

    private String IETFLanguageTag;
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }

    private String LocaleName;
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String v) { LocaleName = v; }

    private boolean IsActive;
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean v) { IsActive = v; }

    @OneToMany(mappedBy = "ParentLocale") private List<Locale> ChildLocales = new ArrayList<>();
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> v) { ChildLocales = v; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }

    private Integer LocaleId;
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer v) { LocaleId = v; }

    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale v) { Locale = v; }

    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }

    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int v) { PageTypeId = v; }

    private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }

    private String PublishStatusCode;
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String v) { PublishStatusCode = v; }

    private LocalDateTime PublishDate;
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime v) { PublishDate = v; }

    private LocalDateTime LastPublishDate;
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime v) { LastPublishDate = v; }

    private int AccessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }

    private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }

    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }

    @OneToMany(mappedBy = "Page") private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> v) { PageGroupItems = v; }

    @OneToMany(mappedBy = "Page") private List<PageTag> PageTags = new ArrayList<>();
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> v) { PageTags = v; }

    @OneToMany(mappedBy = "Page") private List<PageVersion> PageVersions = new ArrayList<>();
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> v) { PageVersions = v; }

    @OneToMany(mappedBy = "Page") private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }

    @OneToMany(mappedBy = "Page") private List<PageAccessRule> AccessRules = new ArrayList<>();
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> v) { AccessRules = v; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageAccessRuleId;
    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }

    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }

    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }

    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }

    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer v) { RoleId = v; }

    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }

    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }

    private boolean IsArchived;
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean v) { IsArchived = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }

    @OneToMany(mappedBy = "PageBlockType") private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> v) { PageBlockTemplates = v; }

    @OneToMany(mappedBy = "PageBlockType") private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeTemplateId;
    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }

    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }

    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType v) { PageBlockType = v; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }

    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    private Integer ParentPageDirectoryId;
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }

    @ManyToOne @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false) private PageDirectory ParentPageDirectory;
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory v) { ParentPageDirectory = v; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }

    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }

    private int AccessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }

    private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }

    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }

    @OneToMany(mappedBy = "PageDirectory") private List<Page> Pages = new ArrayList<>();
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> v) { Pages = v; }

    @OneToMany(mappedBy = "ParentPageDirectory") private List<PageDirectory> ChildPageDirectories = new ArrayList<>();
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> v) { ChildPageDirectories = v; }

    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> v) { PageDirectoryLocales = v; }

    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> v) { AccessRules = v; }

    @OneToMany(mappedBy = "DescendantPageDirectory") private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> v) { AncestorPageDirectories = v; }

    @OneToMany(mappedBy = "AncestorPageDirectory") private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> v) { DescendantPageDirectories = v; }

    @OneToOne(mappedBy = "PageDirectory") private PageDirectoryPath PageDirectoryPath;
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath v) { PageDirectoryPath = v; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryAccessRuleId;
    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }

    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }

    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer v) { RoleId = v; }

    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {
    @Id private int AncestorPageDirectoryId;
    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }

    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false) private PageDirectory AncestorPageDirectory;
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory v) { AncestorPageDirectory = v; }

    @Id private int DescendantPageDirectoryId;
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }

    @ManyToOne @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false) private PageDirectory DescendantPageDirectory;
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory v) { DescendantPageDirectory = v; }

    private int Distance;
    public int getDistance() { return Distance; }
    public void setDistance(int v) { Distance = v; }
}
```

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {
    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;
    public PageDirectoryClosureId() { }
    public PageDirectoryClosureId(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
    @Override public boolean equals(Object o) { return o instanceof PageDirectoryClosureId k && AncestorPageDirectoryId == k.AncestorPageDirectoryId && DescendantPageDirectoryId == k.DescendantPageDirectoryId; }
    @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryLocaleId;
    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }

    private int LocaleId;
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int v) { LocaleId = v; }

    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale v) { Locale = v; }

    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }

    private int Depth;
    public int getDepth() { return Depth; }
    public void setDepth(int v) { Depth = v; }

    private String FullUrlPath;
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String v) { FullUrlPath = v; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageGroupId;
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int v) { PageGroupId = v; }

    private String GroupName;
    public String getGroupName() { return GroupName; }
    public void setGroupName(String v) { GroupName = v; }

    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer v) { ParentGroupId = v; }

    @ManyToOne @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false) private PageGroup ParentPageGroup;
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup v) { ParentPageGroup = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }

    @OneToMany(mappedBy = "PageGroup") private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> v) { PageGroupItems = v; }

    @OneToMany(mappedBy = "ParentPageGroup") private List<PageGroup> ChildPageGroups = new ArrayList<>();
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> v) { ChildPageGroups = v; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {
    @Id private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }

    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }

    @Id private int PageGroupId;
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int v) { PageGroupId = v; }

    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false) private PageGroup PageGroup;
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup v) { PageGroup = v; }

    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {
    private int PageId;
    private int PageGroupId;
    public PageGroupItemId() { }
    public PageGroupItemId(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int v) { PageGroupId = v; }
    @Override public boolean equals(Object o) { return o instanceof PageGroupItemId k && PageId == k.PageId && PageGroupId == k.PageGroupId; }
    @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
    @Id private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }

    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }

    @Id private short PublishStatusQueryId;
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }

    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }

    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion v) { PageVersion = v; }
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {
    private int PageId;
    private short PublishStatusQueryId;
    public PagePublishStatusQueryId() { }
    public PagePublishStatusQueryId(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
    @Override public boolean equals(Object o) { return o instanceof PagePublishStatusQueryId k && PageId == k.PageId && PublishStatusQueryId == k.PublishStatusQueryId; }
    @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {
    @Id private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }

    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }

    @Id private int TagId;
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }

    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    public Tag getTag() { return Tag; }
    public void setTag(Tag v) { Tag = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {
    private int PageId;
    private int TagId;
    public PageTagId() { }
    public PageTagId(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    @Override public boolean equals(Object o) { return o instanceof PageTagId k && PageId == k.PageId && TagId == k.TagId; }
    @Override public int hashCode() { return Objects.hash(PageId, TagId); }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }

    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int v) { PageTypeId = v; }

    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }

    private String FullPath;
    public String getFullPath() { return FullPath; }
    public void setFullPath(String v) { FullPath = v; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }

    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }

    private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }

    private String CustomEntityModelType;
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }

    private boolean IsArchived;
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean v) { IsArchived = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }

    @OneToMany(mappedBy = "PageTemplate") private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> v) { PageTemplateRegions = v; }

    @OneToMany(mappedBy = "PageTemplate") private List<PageVersion> PageVersions = new ArrayList<>();
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> v) { PageVersions = v; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageTemplateRegionId;
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }

    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }

    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate v) { PageTemplate = v; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }

    private boolean IsCustomEntityRegion;
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }

    @OneToMany(mappedBy = "PageTemplateRegion") private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }

    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }

    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }

    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }

    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate v) { PageTemplate = v; }

    private int DisplayVersion;
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int v) { DisplayVersion = v; }

    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }

    private String MetaDescription;
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String v) { MetaDescription = v; }

    private int WorkFlowStatusId;
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }

    private boolean ExcludeFromSitemap;
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }

    private String OpenGraphTitle;
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }

    private String OpenGraphDescription;
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }

    private Integer OpenGraphImageId;
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }

    @ManyToOne @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false) private ImageAsset OpenGraphImageAsset;
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset v) { OpenGraphImageAsset = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }

    @OneToMany(mappedBy = "PageVersion") private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }

    @OneToMany(mappedBy = "PageVersion") private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageVersionBlockId;
    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int v) { PageVersionBlockId = v; }

    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }

    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion v) { PageVersion = v; }

    private int PageTemplateRegionId;
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }

    @ManyToOne @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false) private PageTemplateRegion PageTemplateRegion;
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion v) { PageTemplateRegion = v; }

    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }

    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType v) { PageBlockType = v; }

    private String SerializedData;
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String v) { SerializedData = v; }

    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }

    private Integer PageBlockTypeTemplateId;
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer v) { PageBlockTypeTemplateId = v; }

    @ManyToOne @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false) private PageBlockTypeTemplate PageBlockTypeTemplate;
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate v) { PageBlockTypeTemplate = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PermissionId;
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }

    private String EntityDefinitionCode;
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }

    private String PermissionCode;
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String v) { PermissionCode = v; }

    @OneToMany(mappedBy = "Permission") private List<RolePermission> RolePermissions = new ArrayList<>();
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> v) { RolePermissions = v; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int RoleId;
    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }

    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }

    private String RoleCode;
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String v) { RoleCode = v; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }

    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }

    @OneToMany(mappedBy = "Role") private List<RolePermission> RolePermissions = new ArrayList<>();
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> v) { RolePermissions = v; }

    @OneToMany(mappedBy = "Role") private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> v) { PageAccessRules = v; }

    @OneToMany(mappedBy = "Role") private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {
    @Id private int RoleId;
    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }

    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }

    @Id private int PermissionId;
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }

    @ManyToOne @JoinColumn(name = "PermissionId", insertable = false, updatable = false) private Permission Permission;
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission v) { Permission = v; }
}
```

FILE: RolePermissionId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {
    private int RoleId;
    private int PermissionId;
    public RolePermissionId() { }
    public RolePermissionId(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }
    @Override public boolean equals(Object o) { return o instanceof RolePermissionId k && RoleId == k.RoleId && PermissionId == k.PermissionId; }
    @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int TagId;
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }

    private String TagText;
    public String getTagText() { return TagText; }
    public void setTagText(String v) { TagText = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int UserId;
    public int getUserId() { return UserId; }
    public void setUserId(int v) { UserId = v; }

    private String FirstName;
    public String getFirstName() { return FirstName; }
    public void setFirstName(String v) { FirstName = v; }

    private String LastName;
    public String getLastName() { return LastName; }
    public void setLastName(String v) { LastName = v; }

    private String DisplayName;
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String v) { DisplayName = v; }

    private String Email;
    public String getEmail() { return Email; }
    public void setEmail(String v) { Email = v; }

    private String UniqueEmail;
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String v) { UniqueEmail = v; }

    private String Username;
    public String getUsername() { return Username; }
    public void setUsername(String v) { Username = v; }

    private String UniqueUsername;
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String v) { UniqueUsername = v; }

    private Integer EmailDomainId;
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer v) { EmailDomainId = v; }

    @ManyToOne @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false) private EmailDomain EmailDomain;
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain v) { EmailDomain = v; }

    private String Password;
    public String getPassword() { return Password; }
    public void setPassword(String v) { Password = v; }

    private Integer PasswordHashVersion;
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer v) { PasswordHashVersion = v; }

    private String SecurityStamp;
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String v) { SecurityStamp = v; }

    private LocalDateTime DeletedDate;
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime v) { DeletedDate = v; }

    private LocalDateTime DeactivatedDate;
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime v) { DeactivatedDate = v; }

    private LocalDateTime LastPasswordChangeDate;
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime v) { LastPasswordChangeDate = v; }

    private LocalDateTime LastSignInDate;
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime v) { LastSignInDate = v; }

    private LocalDateTime PreviousSignInDate;
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime v) { PreviousSignInDate = v; }

    private boolean RequirePasswordChange;
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }

    private int RoleId;
    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }

    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }

    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }

    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }

    private Boolean IsSystemAccount;
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean v) { IsSystemAccount = v; }

    private LocalDateTime AccountVerifiedDate;
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime v) { AccountVerifiedDate = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private Integer CreatorId;
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer v) { CreatorId = v; }

    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }

    private String Name;
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }

    @OneToMany(mappedBy = "UserArea") private List<User> Users = new ArrayList<>();
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> v) { Users = v; }

    @OneToMany(mappedBy = "UserArea") private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> v) { PageAccessRules = v; }

    @OneToMany(mappedBy = "UserArea") private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
}
```

FILE: GetUser.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUser {
    static final String jpql = """
        SELECT u FROM User u
        WHERE u.UserAreaCode = :userAreaCode
          AND u.IsSystemAccount = FALSE
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UniqueUsername = :uniqueUsername
        """;

    public static TypedQuery<User> GetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUser.jpql | JpqlQuery
```
SELECT u FROM User u
WHERE u.UserAreaCode = :userAreaCode
  AND u.IsSystemAccount = FALSE
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL
  AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    static final String jpql = """
        SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
        """;

    public static TypedQuery<Locale> GetAllActiveLocales(EntityManager em) {
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypes {
    static final String jpql = """
        SELECT DISTINCT p FROM PageBlockType p
        LEFT JOIN FETCH p.PageBlockTemplates
        WHERE p.IsArchived = FALSE
        ORDER BY p.Name
        """;

    public static TypedQuery<PageBlockType> GetAllPageBlockTypes(EntityManager em) {
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypes.jpql | JpqlQuery
```
SELECT DISTINCT p FROM PageBlockType p
LEFT JOIN FETCH p.PageBlockTemplates
WHERE p.IsArchived = FALSE
ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    static final String jpql = """
        SELECT DISTINCT d FROM PageDirectory d
        LEFT JOIN FETCH d.AccessRules
        LEFT JOIN FETCH d.PageDirectoryLocales
        """;

    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    static final String jpql = """
        SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
        """;

    public static Query GetAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    static final String jpql = """
        SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g)
        FROM PageGroup g
        ORDER BY g.GroupName
        """;

    public static Query GetAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g)
FROM PageGroup g
ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    static final String jpql = """
        SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName
        """;

    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    static final String jpql = """
        SELECT DISTINCT p FROM Page p
        LEFT JOIN FETCH p.AccessRules
        WHERE p.PageId = :PageId
        """;

    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageId(EntityManager em, int PageId) {
        return em.createQuery(jpql, Page.class)
                .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :PageId
```

FILE: GetInheritedPageAccessRulesForPage.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRulesForPage {
    static final String jpql = """
        SELECT DISTINCT c FROM PageDirectoryClosure c
        JOIN FETCH c.AncestorPageDirectory a
        LEFT JOIN FETCH a.AccessRules
        WHERE c.DescendantPageDirectoryId = :PageDirectoryId
          AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
        ORDER BY c.Distance DESC
        """;

    public static TypedQuery<PageDirectoryClosure> GetInheritedPageAccessRulesForPage(EntityManager em, int PageDirectoryId) {
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetInheritedPageAccessRulesForPage.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c
JOIN FETCH c.AncestorPageDirectory a
LEFT JOIN FETCH a.AccessRules
WHERE c.DescendantPageDirectoryId = :PageDirectoryId
  AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC
```

FILE: GetPageDetailsByIdVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdVersion {
    static final String jpql = """
        SELECT v FROM PageVersion v
        JOIN FETCH v.Page p
        LEFT JOIN FETCH p.PageTags pt
        JOIN v.PageTemplate t
        WHERE t.IsArchived = FALSE
          AND v.PageId = :PageId
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
        """;

    public static TypedQuery<PageVersion> GetPageDetailsByIdVersion(EntityManager em, int PageId) {
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageDetailsByIdVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v
JOIN FETCH v.Page p
LEFT JOIN FETCH p.PageTags pt
JOIN v.PageTemplate t
WHERE t.IsArchived = FALSE
  AND v.PageId = :PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    static final String jpql = """
        SELECT DISTINCT d FROM PageDirectory d
        LEFT JOIN FETCH d.AccessRules
        WHERE d.PageDirectoryId = :PageDirectoryId
        """;

    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int PageDirectoryId) {
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRules {
    static final String jpql = """
        SELECT DISTINCT c FROM PageDirectoryClosure c
        JOIN FETCH c.AncestorPageDirectory a
        LEFT JOIN FETCH a.AccessRules
        WHERE c.DescendantPageDirectoryId = :PageDirectoryId
          AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
          AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
        ORDER BY c.Distance DESC
        """;

    public static TypedQuery<PageDirectoryClosure> GetInheritedPageDirectoryAccessRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c
JOIN FETCH c.AncestorPageDirectory a
LEFT JOIN FETCH a.AccessRules
WHERE c.DescendantPageDirectoryId = :PageDirectoryId
  AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    static final String jpql = """
        SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath)
        FROM PageDirectory d
        WHERE d.PageDirectoryId IN :PageDirectoryIds
        """;

    public static Query GetPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageDirectoryIds) {
        return em.createQuery(jpql)
                .setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath)
FROM PageDirectory d
WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    static final String jpql = """
        SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d)
        FROM PageDirectory d
        """;

    public static Query GetPageDirectoryTree(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d)
FROM PageDirectory d
```

FILE: GetPageTemplateRegionsByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateRegionsByPageVersionId {
    static final String jpql = """
        SELECT r FROM PageVersion v
        JOIN v.PageTemplate t
        JOIN t.PageTemplateRegions r
        WHERE v.PageVersionId = :PageVersionId
          AND t.IsArchived = FALSE
          AND r.IsCustomEntityRegion = FALSE
        ORDER BY r.UpdateDate
        """;

    public static TypedQuery<PageTemplateRegion> GetPageTemplateRegionsByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery(jpql, PageTemplateRegion.class)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageTemplateRegionsByPageVersionId.jpql | JpqlQuery
```
SELECT r FROM PageVersion v
JOIN v.PageTemplate t
JOIN t.PageTemplateRegions r
WHERE v.PageVersionId = :PageVersionId
  AND t.IsArchived = FALSE
  AND r.IsCustomEntityRegion = FALSE
ORDER BY r.UpdateDate
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    static final String jpql = """
        SELECT b FROM PageVersionBlock b
        JOIN b.PageBlockType bt
        WHERE bt.IsArchived = FALSE
          AND b.PageVersionId = :PageVersionId
        """;

    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b
JOIN b.PageBlockType bt
WHERE bt.IsArchived = FALSE
  AND b.PageVersionId = :PageVersionId
```

FILE: GetPageVersionForSpecificVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSpecificVersion {
    static final String jpql = """
        SELECT v FROM PageVersion v
        JOIN v.PageTemplate t
        LEFT JOIN FETCH t.PageTemplateRegions
        WHERE t.IsArchived = FALSE
          AND v.PageId = :PageId
          AND v.PageVersionId = :PageVersionId
        """;

    public static TypedQuery<PageVersion> GetPageVersionForSpecificVersion(EntityManager em, int PageId, int PageVersionId) {
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageVersionForSpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v
JOIN v.PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.IsArchived = FALSE
  AND v.PageId = :PageId
  AND v.PageVersionId = :PageVersionId
```

FILE: GetPagePublishStatusVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPagePublishStatusVersion {
    static final String jpql = """
        SELECT v FROM PagePublishStatusQuery q
        JOIN q.PageVersion v
        JOIN v.PageTemplate t
        WHERE t.IsArchived = FALSE
          AND q.PageId = :PageId
          AND q.PublishStatusQueryId = :PublishStatus
        """;

    public static TypedQuery<PageVersion> GetPagePublishStatusVersion(EntityManager em, int PageId, short PublishStatus) {
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PublishStatus", PublishStatus);
    }
}
```

FILE: GetPagePublishStatusVersion.jpql | JpqlQuery
```
SELECT v FROM PagePublishStatusQuery q
JOIN q.PageVersion v
JOIN v.PageTemplate t
WHERE t.IsArchived = FALSE
  AND q.PageId = :PageId
  AND q.PublishStatusQueryId = :PublishStatus
```

FILE: GetPagePublishStatusVersionsByPageIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPagePublishStatusVersionsByPageIds {
    static final String jpql = """
        SELECT DISTINCT v FROM PagePublishStatusQuery q
        JOIN q.PageVersion v
        JOIN v.PageTemplate t
        LEFT JOIN FETCH t.PageTemplateRegions
        WHERE t.IsArchived = FALSE
          AND q.PageId IN :PageIds
          AND q.PublishStatusQueryId = :PublishStatus
        """;

    public static TypedQuery<PageVersion> GetPagePublishStatusVersionsByPageIds(EntityManager em, Collection<Integer> PageIds, short PublishStatus) {
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageIds", PageIds)
                .setParameter("PublishStatus", PublishStatus);
    }
}
```

FILE: GetPagePublishStatusVersionsByPageIds.jpql | JpqlQuery
```
SELECT DISTINCT v FROM PagePublishStatusQuery q
JOIN q.PageVersion v
JOIN v.PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.IsArchived = FALSE
  AND q.PageId IN :PageIds
  AND q.PublishStatusQueryId = :PublishStatus
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageVersionBlocksByPageVersionIds {
    static final String jpql = """
        SELECT b FROM PageVersionBlock b
        JOIN b.PageBlockType bt
        WHERE bt.IsArchived = FALSE
          AND b.PageVersionId IN :PageVersionIds
        """;

    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b
JOIN b.PageBlockType bt
WHERE bt.IsArchived = FALSE
  AND b.PageVersionId IN :PageVersionIds
```

FILE: GetAllPagesWithAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPagesWithAccessRules {
    static final String jpql = """
        SELECT DISTINCT p FROM Page p
        LEFT JOIN FETCH p.AccessRules
        """;

    public static TypedQuery<Page> GetAllPagesWithAccessRules(EntityManager em) {
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetAllPagesWithAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
```

FILE: GetAllPageVersionRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageVersionRoutes {
    static final String jpql = """
        SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
        FROM PageVersion v
        JOIN v.PageTemplate t
        WHERE t.IsArchived = FALSE
        """;

    public static Query GetAllPageVersionRoutes(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageVersionRoutes.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
FROM PageVersion v
JOIN v.PageTemplate t
WHERE t.IsArchived = FALSE
```

FILE: GetAllPageTemplateRegionFlags.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageTemplateRegionFlags {
    static final String jpql = """
        SELECT t.PageTemplateId, r.IsCustomEntityRegion
        FROM PageTemplate t
        LEFT JOIN t.PageTemplateRegions r
        WHERE t.IsArchived = FALSE
        """;

    public static Query GetAllPageTemplateRegionFlags(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageTemplateRegionFlags.jpql | JpqlQuery
```
SELECT t.PageTemplateId, r.IsCustomEntityRegion
FROM PageTemplate t
LEFT JOIN t.PageTemplateRegions r
WHERE t.IsArchived = FALSE
```

FILE: GetAllPageAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageAccessRules {
    static final String jpql = """
        SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
        """;

    public static TypedQuery<PageAccessRule> GetAllPageAccessRules(EntityManager em) {
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetAllPageAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetLatestPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetLatestPageSummariesByIdRange {
    static final String jpql = """
        SELECT p FROM PagePublishStatusQuery q
        JOIN q.Page p
        JOIN q.PageVersion v
        JOIN v.PageTemplate t
        WHERE q.PublishStatusQueryId = 1
          AND t.IsArchived = FALSE
          AND q.PageId IN :PageIds
        """;

    public static TypedQuery<Page> GetLatestPageSummariesByIdRange(EntityManager em, Collection<Integer> PageIds) {
        return em.createQuery(jpql, Page.class)
                .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetLatestPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p FROM PagePublishStatusQuery q
JOIN q.Page p
JOIN q.PageVersion v
JOIN v.PageTemplate t
WHERE q.PublishStatusQueryId = 1
  AND t.IsArchived = FALSE
  AND q.PageId IN :PageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    static final String jpql = """
        SELECT DISTINCT t FROM PageTemplate t
        LEFT JOIN FETCH t.PageTemplateRegions
        WHERE t.PageTemplateId = :PageTemplateId
        """;

    public static TypedQuery<PageTemplate> GetPageTemplateDetailsById(EntityManager em, int PageTemplateId) {
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntitySummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntitySummaries {
    static final String jpql = """
        SELECT b.PageVersionBlockId, v.PageId, v.Title,
               CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN 1 ELSE 0 END
        FROM PageVersionBlock b
        JOIN b.PageVersion v
        JOIN b.PageBlockType bt
        WHERE bt.IsArchived = FALSE
          AND b.PageVersionBlockId IN :PageVersionBlockIds
        """;

    public static Query GetPageVersionBlockEntitySummaries(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        return em.createQuery(jpql)
                .setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntitySummaries.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId, v.PageId, v.Title,
       CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN 1 ELSE 0 END
FROM PageVersionBlock b
JOIN b.PageVersion v
JOIN b.PageBlockType bt
WHERE bt.IsArchived = FALSE
  AND b.PageVersionBlockId IN :PageVersionBlockIds
```

FILE: GetPageVersionEntitySummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntitySummaries {
    static final String jpql = """
        SELECT v.PageVersionId, v.PageId, v.Title,
               CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN 1 ELSE 0 END
        FROM PageVersion v
        WHERE v.PageVersionId IN :PageVersionIds
        """;

    public static Query GetPageVersionEntitySummaries(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery(jpql)
                .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionEntitySummaries.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title,
       CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN 1 ELSE 0 END
FROM PageVersion v
WHERE v.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {
    static final String jpql = """
        SELECT b, bt.FileName FROM PageVersionBlock b
        JOIN b.PageBlockType bt
        WHERE bt.IsArchived = FALSE
          AND b.PageVersionBlockId = :PageVersionBlockId
        """;

    public static Query GetPageVersionBlockRenderDetailsById(EntityManager em, int PageVersionBlockId) {
        return em.createQuery(jpql)
                .setParameter("PageVersionBlockId", PageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
SELECT b, bt.FileName FROM PageVersionBlock b
JOIN b.PageBlockType bt
WHERE bt.IsArchived = FALSE
  AND b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIds {
    static final String jpql = """
        SELECT b.PageVersionBlockId FROM PageVersionBlock b
        JOIN b.PageBlockType bt
        WHERE bt.IsArchived = FALSE
          AND b.PageVersionId = :PageVersionId
          AND b.PageTemplateRegionId = :PageTemplateRegionId
        ORDER BY b.Ordering
        """;

    public static Query GetOrderedPageVersionBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        return em.createQuery(jpql)
                .setParameter("PageVersionId", PageVersionId)
                .setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b
JOIN b.PageBlockType bt
WHERE bt.IsArchived = FALSE
  AND b.PageVersionId = :PageVersionId
  AND b.PageTemplateRegionId = :PageTemplateRegionId
ORDER BY b.Ordering
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    static final String jpql = """
        SELECT v FROM PageVersion v
        JOIN v.PageTemplate t
        WHERE t.IsArchived = FALSE
          AND v.PageId = :PageId
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
        """;

    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageId(EntityManager em, int PageId) {
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v
JOIN v.PageTemplate t
WHERE t.IsArchived = FALSE
  AND v.PageId = :PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetRoleCodeLookup.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodeLookup {
    static final String jpql = """
        SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
        """;

    public static Query GetRoleCodeLookup(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleCodeLookup.jpql | JpqlQuery
```
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {
    static final String jpql = """
        SELECT u.Email, u.FirstName, u.LastName FROM User u
        WHERE u.IsSystemAccount = FALSE
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UserId = :UserId
        """;

    public static Query GetUpdateCurrentUserCommandById(EntityManager em, int UserId) {
        return em.createQuery(jpql)
                .setParameter("UserId", UserId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u
WHERE u.IsSystemAccount = FALSE
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL
  AND u.UserId = :UserId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {
    static final String jpql = """
        SELECT DISTINCT p FROM Page p
        LEFT JOIN FETCH p.AccessRules
        WHERE p.PageId = :Id
        """;

    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery(jpql, Page.class)
                .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :Id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    static final String jpql = """
        SELECT DISTINCT p FROM Page p
        LEFT JOIN FETCH p.PageTags pt
        WHERE p.PageId = :Id
        """;

    public static TypedQuery<Page> GetUpdatePageCommandById(EntityManager em, int Id) {
        return em.createQuery(jpql, Page.class)
                .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.PageTags pt
WHERE p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {
    static final String jpql = """
        SELECT DISTINCT d FROM PageDirectory d
        LEFT JOIN FETCH d.AccessRules
        WHERE d.PageDirectoryId = :Id
        """;

    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {
    static final String jpql = """
        SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
        """;

    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandById(EntityManager em, int Id) {
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDraftVersionCommandById {
    static final String jpql = """
        SELECT v FROM PageVersion v
        JOIN v.PageTemplate t
        WHERE t.IsArchived = FALSE
          AND v.PageId = :Id
          AND v.WorkFlowStatusId = 1
        """;

    public static TypedQuery<PageVersion> GetUpdatePageDraftVersionCommandById(EntityManager em, int Id) {
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v
JOIN v.PageTemplate t
WHERE t.IsArchived = FALSE
  AND v.PageId = :Id
  AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {
    static final String jpql = """
        SELECT b, bt.FileName FROM PageVersionBlock b
        JOIN b.PageBlockType bt
        WHERE b.PageVersionBlockId = :Id
        """;

    public static Query GetUpdatePageVersionBlockCommandById(EntityManager em, int Id) {
        return em.createQuery(jpql)
                .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b, bt.FileName FROM PageVersionBlock b
JOIN b.PageBlockType bt
WHERE b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    static final String jpql = """
        SELECT u FROM User u
        WHERE u.DeletedDate IS NULL
          AND u.IsSystemAccount = FALSE
          AND u.UserId = :Id
        """;

    public static TypedQuery<User> GetUpdateUserCommandById(EntityManager em, int Id) {
        return em.createQuery(jpql, User.class)
                .setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u
WHERE u.DeletedDate IS NULL
  AND u.IsSystemAccount = FALSE
  AND u.UserId = :Id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    static final String