FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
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

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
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

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(RolePermissionKey.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id
    private int RoleId;
    @Id
    private int PermissionId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @ManyToOne @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class RolePermissionKey implements java.io.Serializable {
    public int RoleId;
    public int PermissionId;

    public RolePermissionKey() { }
    public RolePermissionKey(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }

    @Override
    public boolean equals(Object o) { return o instanceof RolePermissionKey k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(RoleId, PermissionId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;
    private Integer ParentLocaleId;
    @ManyToOne @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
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

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName;
    private int WidthInPixels;
    private int HeightInPixels;
    private String FileExtension;
    private long FileSizeInBytes;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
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
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemKey.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int ImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class ImageAssetGroupItemKey implements java.io.Serializable {
    public int ImageAssetId;
    public int ImageAssetGroupId;

    public ImageAssetGroupItemKey() { }
    public ImageAssetGroupItemKey(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override
    public boolean equals(Object o) { return o instanceof ImageAssetGroupItemKey k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetTagKey.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int TagId;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class ImageAssetTagKey implements java.io.Serializable {
    public int ImageAssetId;
    public int TagId;

    public ImageAssetTagKey() { }
    public ImageAssetTagKey(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }

    @Override
    public boolean equals(Object o) { return o instanceof ImageAssetTagKey k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(ImageAssetId, TagId); }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageId;
    private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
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
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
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
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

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
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    @ManyToOne @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> Pages) { this.Pages = Pages; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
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
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(PageDirectoryClosureKey.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;
    @Id
    private int DescendantPageDirectoryId;
    @ManyToOne @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageDirectoryClosureKey implements java.io.Serializable {
    public int AncestorPageDirectoryId;
    public int DescendantPageDirectoryId;

    public PageDirectoryClosureKey() { }
    public PageDirectoryClosureKey(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) { return o instanceof PageDirectoryClosureKey k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int PageDirectoryId;
    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int Depth;
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;
    private String GroupName;
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    @ManyToOne @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemKey.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int PageGroupId;
    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageGroupItemKey implements java.io.Serializable {
    public int PageId;
    public int PageGroupId;

    public PageGroupItemKey() { }
    public PageGroupItemKey(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }

    @Override
    public boolean equals(Object o) { return o instanceof PageGroupItemKey k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(PageId, PageGroupId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageTagKey.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int TagId;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageTagKey implements java.io.Serializable {
    public int PageId;
    public int TagId;

    public PageTagKey() { }
    public PageTagKey(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }

    @Override
    public boolean equals(Object o) { return o instanceof PageTagKey k && k.PageId == PageId && k.TagId == TagId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(PageId, TagId); }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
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
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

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
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    @ManyToOne @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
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
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionBlockId;
    private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    private int PageTemplateRegionId;
    @ManyToOne @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;
    private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String SerializedData;
    private int Ordering;
    private Integer PageBlockTypeTemplateId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(PagePublishStatusQueryKey.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PagePublishStatusQueryKey implements java.io.Serializable {
    public int PageId;
    public short PublishStatusQueryId;

    public PagePublishStatusQueryKey() { }
    public PagePublishStatusQueryKey(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override
    public boolean equals(Object o) { return o instanceof PagePublishStatusQueryKey k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(PageId, PublishStatusQueryId); }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username;
    private String UniqueUsername;
    private Integer EmailDomainId;
    @ManyToOne @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;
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
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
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

FILE: FindActiveUserByUniqueUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindActiveUserByUniqueUsername {
    public static TypedQuery<User> findActiveUserByUniqueUsername(EntityManager em, String UserAreaCode, String UniqueUsername) {
        return em.createQuery("""
                SELECT u FROM User u
                WHERE u.UserAreaCode = :UserAreaCode
                AND u.IsSystemAccount = FALSE
                AND u.DeletedDate IS NULL
                AND u.DeactivatedDate IS NULL
                AND u.UniqueUsername = :UniqueUsername
                """, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("UniqueUsername", UniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: FindActiveUserByUniqueUsername.jpql | JpqlQuery
```text
SELECT u FROM User u
WHERE u.UserAreaCode = :UserAreaCode
AND u.IsSystemAccount = FALSE
AND u.DeletedDate IS NULL
AND u.DeactivatedDate IS NULL
AND u.UniqueUsername = :UniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("""
                SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
                """, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT b FROM PageBlockType b
                LEFT JOIN FETCH b.PageBlockTemplates
                WHERE b.IsArchived = FALSE
                ORDER BY b.Name
                """, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
SELECT DISTINCT b FROM PageBlockType b
LEFT JOIN FETCH b.PageBlockTemplates
WHERE b.IsArchived = FALSE
ORDER BY b.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d
                LEFT JOIN FETCH d.AccessRules
                LEFT JOIN FETCH d.PageDirectoryLocales
                """, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```text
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
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT g.GroupName, g.PageGroupId, g.ParentGroupId
                FROM PageGroup g
                ORDER BY g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId
FROM PageGroup g
ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT g, g.Creator, COUNT(i)
                FROM PageGroup g
                LEFT JOIN g.PageGroupItems i
                GROUP BY g, g.Creator
                ORDER BY g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
SELECT g, g.Creator, COUNT(i)
FROM PageGroup g
LEFT JOIN g.PageGroupItems i
GROUP BY g, g.Creator
ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT t FROM PageTemplate t
                WHERE t.IsArchived = FALSE
                ORDER BY t.FileName
                """, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
SELECT t FROM PageTemplate t
WHERE t.IsArchived = FALSE
ORDER BY t.FileName
```

FILE: GetPageWithAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithAccessRules {
    public static TypedQuery<Page> getPageWithAccessRules(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p
                LEFT JOIN FETCH p.AccessRules
                WHERE p.PageId = :PageId
                """, Page.class)
            .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageWithAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :PageId
```

FILE: GetPageInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> getPageInheritedAccessRules(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT c FROM PageDirectoryClosure c
                LEFT JOIN FETCH c.AncestorPageDirectory
                WHERE c.DescendantPageDirectoryId = (SELECT p.PageDirectoryId FROM Page p WHERE p.PageId = :PageId)
                AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
                ORDER BY c.Distance DESC
                """, PageDirectoryClosure.class)
            .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```text
SELECT c FROM PageDirectoryClosure c
LEFT JOIN FETCH c.AncestorPageDirectory
WHERE c.DescendantPageDirectoryId = (SELECT p.PageDirectoryId FROM Page p WHERE p.PageId = :PageId)
AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC
```

FILE: GetLatestPageVersionByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLatestPageVersionByPageId {
    public static TypedQuery<PageVersion> getLatestPageVersionByPageId(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.Creator
                LEFT JOIN FETCH v.PageTemplate
                LEFT JOIN FETCH v.Page
                LEFT JOIN FETCH v.OpenGraphImageAsset
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                         v.CreateDate DESC
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setMaxResults(1);
    }
}
```

FILE: GetLatestPageVersionByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.Creator
LEFT JOIN FETCH v.PageTemplate
LEFT JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetPageDirectoryWithAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryWithAccessRules {
    public static TypedQuery<PageDirectory> getPageDirectoryWithAccessRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d
                LEFT JOIN FETCH d.AccessRules
                WHERE d.PageDirectoryId = :PageDirectoryId
                """, PageDirectory.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryWithAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryInheritedAccessRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("""
                SELECT c FROM PageDirectoryClosure c
                LEFT JOIN FETCH c.AncestorPageDirectory
                WHERE c.DescendantPageDirectoryId = :PageDirectoryId
                AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
                AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
                ORDER BY c.Distance DESC
                """, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```text
SELECT c FROM PageDirectoryClosure c
LEFT JOIN FETCH c.AncestorPageDirectory
WHERE c.DescendantPageDirectoryId = :PageDirectoryId
AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryNameRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryNameRange {
    public static Query getPageDirectoryNameRange(EntityManager em, Collection<Integer> PageDirectoryIds) {
        return em.createQuery("""
                SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath)
                FROM PageDirectory d
                WHERE d.PageDirectoryId IN :PageDirectoryIds
                """)
            .setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryNameRange.jpql | JpqlQuery
```text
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
    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery("""
                SELECT d, d.Creator, COUNT(p)
                FROM PageDirectory d
                LEFT JOIN d.Pages p
                GROUP BY d, d.Creator
                """);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```text
SELECT d, d.Creator, COUNT(p)
FROM PageDirectory d
LEFT JOIN d.Pages p
GROUP BY d, d.Creator
```

FILE: GetPageRegionDetailsByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionId {
    public static TypedQuery<PageTemplateRegion> getPageRegionDetailsByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery("""
                SELECT r FROM PageVersion v
                JOIN v.PageTemplate t
                JOIN t.PageTemplateRegions r
                WHERE v.PageVersionId = :PageVersionId
                AND t.IsArchived = FALSE
                AND r.IsCustomEntityRegion = FALSE
                ORDER BY r.UpdateDate
                """, PageTemplateRegion.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```text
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
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery("""
                SELECT b FROM PageVersionBlock b
                WHERE b.PageBlockType.IsArchived = FALSE
                AND b.PageVersionId = :PageVersionId
                """, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE
AND b.PageVersionId = :PageVersionId
```

FILE: GetPageVersionSpecificPageRender.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSpecificPageRender {
    public static TypedQuery<PageVersion> getPageVersionSpecificPageRender(EntityManager em, int PageId, Integer PageVersionId) {
        if (PageVersionId == null) {
            throw new IllegalArgumentException("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.Page
                LEFT JOIN FETCH v.OpenGraphImageAsset
                LEFT JOIN FETCH v.PageTemplate
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                AND v.PageVersionId = :PageVersionId
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PageVersionId", PageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageVersionSpecificPageRender.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
LEFT JOIN FETCH v.PageTemplate
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdPublishStatus.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdPublishStatus {
    public static TypedQuery<PageVersion> getPageRenderDetailsByIdPublishStatus(EntityManager em, int PageId, short PublishStatus) {
        return em.createQuery("""
                SELECT v FROM PagePublishStatusQuery q
                JOIN q.PageVersion v
                LEFT JOIN FETCH v.Page
                LEFT JOIN FETCH v.OpenGraphImageAsset
                LEFT JOIN FETCH v.PageTemplate
                WHERE q.PageId = :PageId
                AND q.PublishStatusQueryId = :PublishStatus
                AND v.PageTemplate.IsArchived = FALSE
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PublishStatus", PublishStatus)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdPublishStatus.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q
JOIN q.PageVersion v
LEFT JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
LEFT JOIN FETCH v.PageTemplate
WHERE q.PageId = :PageId
AND q.PublishStatusQueryId = :PublishStatus
AND v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageRenderDetailsByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRange {
    public static TypedQuery<PageVersion> getPageRenderDetailsByIdRange(EntityManager em, short PublishStatus, Collection<Integer> PageIds) {
        return em.createQuery("""
                SELECT v FROM PagePublishStatusQuery q
                JOIN q.PageVersion v
                LEFT JOIN FETCH v.Page
                LEFT JOIN FETCH v.OpenGraphImageAsset
                LEFT JOIN FETCH v.PageTemplate
                WHERE q.PublishStatusQueryId = :PublishStatus
                AND q.PageId IN :PageIds
                AND v.PageTemplate.IsArchived = FALSE
                """, PageVersion.class)
            .setParameter("PublishStatus", PublishStatus)
            .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetPageRenderDetailsByIdRange.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q
JOIN q.PageVersion v
LEFT JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
LEFT JOIN FETCH v.PageTemplate
WHERE q.PublishStatusQueryId = :PublishStatus
AND q.PageId IN :PageIds
AND v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageVersionBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery("""
                SELECT b FROM PageVersionBlock b
                WHERE b.PageBlockType.IsArchived = FALSE
                AND b.PageVersionId IN :PageVersionIds
                """, PageVersionBlock.class)
            .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE
AND b.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionSpecificSummary.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSpecificSummary {
    public static TypedQuery<PageVersion> getPageVersionSpecificSummary(EntityManager em, int PageId, Integer PageVersionId) {
        if (PageVersionId == null) {
            throw new IllegalArgumentException("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.OpenGraphImageAsset
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                AND v.PageVersionId = :PageVersionId
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PageVersionId", PageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageVersionSpecificSummary.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderSummaryByIdPublishStatus.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdPublishStatus {
    public static TypedQuery<PageVersion> getPageRenderSummaryByIdPublishStatus(EntityManager em, int PageId, short PublishStatus) {
        return em.createQuery("""
                SELECT v FROM PagePublishStatusQuery q
                JOIN q.PageVersion v
                LEFT JOIN FETCH v.OpenGraphImageAsset
                WHERE q.PageId = :PageId
                AND q.PublishStatusQueryId = :PublishStatus
                AND v.PageTemplate.IsArchived = FALSE
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PublishStatus", PublishStatus)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdPublishStatus.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q
JOIN q.PageVersion v
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE q.PageId = :PageId
AND q.PublishStatusQueryId = :PublishStatus
AND v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p
                LEFT JOIN FETCH p.AccessRules
                """, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupVersions {
    public static Query getPageRouteLookupVersions(EntityManager em) {
        return em.createQuery("""
                SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
                FROM PageVersion v
                WHERE v.PageTemplate.IsArchived = FALSE
                """);
    }
}
```

FILE: GetPageRouteLookupVersions.jpql | JpqlQuery
```text
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
FROM PageVersion v
WHERE v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageRouteLookupTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupTemplates {
    public static Query getPageRouteLookupTemplates(EntityManager em) {
        return em.createQuery("""
                SELECT t.PageTemplateId,
                CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END,
                CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END
                FROM PageTemplate t
                WHERE t.IsArchived = FALSE
                """);
    }
}
```

FILE: GetPageRouteLookupTemplates.jpql | JpqlQuery
```text
SELECT t.PageTemplateId,
CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END,
CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END
FROM PageTemplate t
WHERE t.IsArchived = FALSE
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery("""
                SELECT r FROM PageAccessRule r
                ORDER BY r.UserAreaCode, r.RoleId
                """, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```text
SELECT r FROM PageAccessRule r
ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetLatestPagesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetLatestPagesByIdRange {
    public static TypedQuery<Page> getLatestPagesByIdRange(EntityManager em, Collection<Integer> PageIds) {
        return em.createQuery("""
                SELECT p FROM PagePublishStatusQuery q
                JOIN q.Page p
                LEFT JOIN FETCH p.Creator
                WHERE q.PublishStatusQueryId = 1
                AND q.PageVersion.PageTemplate.IsArchived = FALSE
                AND q.PageId IN :PageIds
                """, Page.class)
            .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetLatestPagesByIdRange.jpql | JpqlQuery
```text
SELECT p FROM PagePublishStatusQuery q
JOIN q.Page p
LEFT JOIN FETCH p.Creator
WHERE q.PublishStatusQueryId = 1
AND q.PageVersion.PageTemplate.IsArchived = FALSE
AND q.PageId IN :PageIds
```

FILE: GetPageTemplateWithRegions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateWithRegions {
    public static TypedQuery<PageTemplate> getPageTemplateWithRegions(EntityManager em, int PageTemplateId) {
        return em.createQuery("""
                SELECT DISTINCT t FROM PageTemplate t
                LEFT JOIN FETCH t.PageTemplateRegions
                WHERE t.PageTemplateId = :PageTemplateId
                """, PageTemplate.class)
            .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateWithRegions.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockMicroSummariesByIdRange {
    public static Query getPageVersionBlockMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        return em.createQuery("""
                SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title,
                CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = m.PageVersion) THEN TRUE ELSE FALSE END
                FROM PageVersionBlock m
                WHERE m.PageBlockType.IsArchived = FALSE
                AND m.PageVersionBlockId IN :PageVersionBlockIds
                """)
            .setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title,
CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = m.PageVersion) THEN TRUE ELSE FALSE END
FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = FALSE
AND m.PageVersionBlockId IN :PageVersionBlockIds
```

FILE: GetPageVersionBlockWithFileName.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockWithFileName {
    public static Query getPageVersionBlockWithFileName(EntityManager em, int PageVersionBlockId) {
        return em.createQuery("""
                SELECT b, b.PageBlockType.FileName
                FROM PageVersionBlock b
                WHERE b.PageBlockType.IsArchived = FALSE
                AND b.PageVersionBlockId = :PageVersionBlockId
                """)
            .setParameter("PageVersionBlockId", PageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockWithFileName.jpql | JpqlQuery
```text
SELECT b, b.PageBlockType.FileName
FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE
AND b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIds {
    public static TypedQuery<Integer> getOrderedPageVersionBlockIds(EntityManager em, int PageVersionBlockId) {
        return em.createQuery("""
                SELECT m.PageVersionBlockId FROM PageVersionBlock m
                WHERE m.PageBlockType.IsArchived = FALSE
                AND m.PageVersionId = (SELECT b.PageVersionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
                AND m.PageTemplateRegionId = (SELECT b.PageTemplateRegionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
                ORDER BY m.Ordering
                """, Integer.class)
            .setParameter("PageVersionBlockId", PageVersionBlockId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
SELECT m.PageVersionBlockId FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = FALSE
AND m.PageVersionId = (SELECT b.PageVersionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
AND m.PageTemplateRegionId = (SELECT b.PageTemplateRegionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
ORDER BY m.Ordering
```

FILE: GetPageVersionMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionMicroSummariesByIdRange {
    public static Query getPageVersionMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery("""
                SELECT v.PageVersionId, v.PageId, v.Title,
                CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = v) THEN TRUE ELSE FALSE END
                FROM PageVersion v
                WHERE v.PageVersionId IN :PageVersionIds
                """)
            .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT v.PageVersionId, v.PageId, v.Title,
CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = v) THEN TRUE ELSE FALSE END
FROM PageVersion v
WHERE v.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int PageId, int PageNumber, int PageSize) {
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.Creator
                LEFT JOIN FETCH v.PageTemplate
                LEFT JOIN FETCH v.OpenGraphImageAsset
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setFirstResult((PageNumber - 1) * PageSize)
            .setMaxResults(PageSize);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.Creator
LEFT JOIN FETCH v.PageTemplate
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodeLookup.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodeLookup {
    public static Query getRoleCodeLookup(EntityManager em) {
        return em.createQuery("""
                SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
                """);
    }
}
```

FILE: GetRoleCodeLookup.jpql | JpqlQuery
```text
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetCurrentUserCommandData.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetCurrentUserCommandData {
    public static Query getCurrentUserCommandData(EntityManager em, int UserId) {
        return em.createQuery("""
                SELECT u.Email, u.FirstName, u.LastName FROM User u
                WHERE u.IsSystemAccount = FALSE
                AND u.DeletedDate IS NULL
                AND u.DeactivatedDate IS NULL
                AND u.UserId = :UserId
                """)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetCurrentUserCommandData.jpql | JpqlQuery
```text
SELECT u.Email, u.FirstName, u.LastName FROM User u
WHERE u.IsSystemAccount = FALSE
AND u.DeletedDate IS NULL
AND u.DeactivatedDate IS NULL
AND u.UserId = :UserId
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p
                LEFT JOIN FETCH p.PageTags
                WHERE p.PageId = :Id
                """, Page.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.PageTags
WHERE p.PageId = :Id
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p
                LEFT JOIN FETCH p.AccessRules
                WHERE p.PageId = :Id
                """, Page.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d
                LEFT JOIN FETCH d.AccessRules
                WHERE d.PageDirectoryId = :Id
                """, PageDirectory.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```text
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
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                SELECT d FROM PageDirectory d
                WHERE d.PageDirectoryId = :Id
                """, PageDirectory.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d
WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDraftVersionCommandById {
    public static TypedQuery<PageVersion> getUpdatePageDraftVersionCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                SELECT v FROM PageVersion v
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :Id
                AND v.WorkFlowStatusId = 1
                """, PageVersion.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :Id
AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageVersionBlockCommandById {
    public static TypedQuery<PageVersionBlock> getUpdatePageVersionBlockCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                SELECT b FROM PageVersionBlock b
                WHERE b.PageVersionBlockId = :Id
                """, PageVersionBlock.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b
WHERE b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                SELECT u FROM User u
                WHERE u.DeletedDate IS NULL
                AND u.IsSystemAccount = FALSE
                AND u.UserId = :Id
                """, User.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```text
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
    public static TypedQuery<User> getUserDetailsById(EntityManager em, int UserId) {
        return em.createQuery("""
                SELECT u FROM User u
                LEFT JOIN FETCH u.Creator
                LEFT JOIN FETCH u.Role
                WHERE u.UserId = :UserId
                """, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```text
SELECT u FROM User u
LEFT JOIN FETCH u.Creator
LEFT JOIN FETCH u.Role
WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String UserAreaCode, String Email) {
        return em.createQuery("""
                SELECT u FROM User u
                WHERE u.UserAreaCode = :UserAreaCode
                AND u.Email = :Email
                """, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("Email", Email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```text
SELECT u FROM User u
WHERE u.UserAreaCode = :UserAreaCode
AND u.Email = :Email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int UserId) {
        return em.createQuery("""
                SELECT u FROM User u
                WHERE u.UserId = :UserId
                """, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u
WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String UserAreaCode, String UniqueUsername) {
        return em.createQuery("""
                SELECT u FROM User u
                WHERE u.UserAreaCode = :UserAreaCode
                AND u.UniqueUsername = :UniqueUsername
                """, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("UniqueUsername", UniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```text
SELECT u FROM User u
WHERE u.UserAreaCode = :UserAreaCode
AND u.UniqueUsername = :UniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    public static TypedQuery<User> getUserSummaryById(EntityManager em, int UserId) {
        return em.createQuery("""
                SELECT u FROM User u
                LEFT JOIN FETCH u.Role
                LEFT JOIN FETCH u.Creator
                WHERE u.UserId = :UserId
                """, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u
LEFT JOIN FETCH u.Role
LEFT JOIN FETCH u.Creator
WHERE u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ValidateUserAccountVerificationByEmail {
    public static TypedQuery<String> validateUserAccountVerificationByEmail(EntityManager em, int UserId) {
        return em.createQuery("""
                SELECT u.Email FROM User u
                WHERE u.UserId = :UserId
                """, String.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.jpql | JpqlQuery
```text
SELECT u.Email FROM User u
WHERE u.UserId = :UserId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Cofoundry.Domain.Data, the namespace of the input's data classes.",
    "Every table is written as {{schema}}; the User table is quoted as \"User\" because USER is a reserved word in T-SQL.",
    "CofoundryDbContext.cs has no counterpart in the translation: the persistence unit is built from the @Entity classes, and each DbSet becomes its entity class. The Map files are represented by the annotations of the entity classes.",
    "Non-query C# (mapping, caching, validation, commands, permission checks, external repositories such as GetPageRouteByIdQuery, GetPageBlockTypeSummaryByIdQuery and GetCustomEntityDefinitionMicroSummaryByCodeQuery) is not translated; only the database access of each handler is.",
    "Where a handler body is commented out, its commented query is translated (GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, the non-specific branches of GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler). The commented count of pages per template and the commented custom template lookup are not translated.",
    "WorkFlowStatus values are assumed to be Draft = 1 and Published = 2; PublishStatusQuery.Latest is assumed to be 1. The status-based queries take the numeric PublishStatusQuery value as a short.",
    "FilterActive is assumed to exclude page templates that are archived. FilterByStatus is translated as the numeric PublishStatusQueryId match only; its date-dependent part is not translated.",
    "Fetch joins carry no aliases, and nested fetch paths are not used; fetches change only what is loaded, not the rows returned.",
    "Scalar subqueries in the SELECT clause were rewritten as LEFT JOIN with GROUP BY, which JPA allows; PageDirectory.Pages and PageGroup.PageGroupItems were added as mapped collections for this.",
    "GetPageVersionSummariesByPageId takes PageNumber (one-based) and PageSize as parameters, because the input pages the results through ToPagedResultAsync.",
    "The query GetUpdatePageCommandById replaces the earlier file GetPageTagsForUpdate, which was truncated and did not compile; it uses the input's handler name.",
    "Parameters bear the names the input gives them; the GetPatchableCommandByIdQuery id is named Id.",
    "The caller supplies the entity manager, and the query methods return TypedQuery or Query without running them."
  ]
}
```