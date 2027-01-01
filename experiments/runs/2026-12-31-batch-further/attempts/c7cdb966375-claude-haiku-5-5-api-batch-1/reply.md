FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "EmailDomainId") private int EmailDomainId;
    @Column(name = "Name") private String Name;
    @Column(name = "NameHash") private byte[] NameHash;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id @Column(name = "UserAreaCode") private String UserAreaCode;
    @Column(name = "Name") private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "RoleId") private int RoleId;
    @Column(name = "Title") private String Title;
    @Column(name = "RoleCode") private String RoleCode;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PermissionId") private int PermissionId;
    @Column(name = "EntityDefinitionCode") private String EntityDefinitionCode;
    @Column(name = "PermissionCode") private String PermissionCode;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Key.class)
public class RolePermission {
    @Id @Column(name = "RoleId") private int RoleId;
    @Id @Column(name = "PermissionId") private int PermissionId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @ManyToOne @JoinColumn(name = "PermissionId", insertable = false, updatable = false) private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }

    public static class Key implements java.io.Serializable {
        public int RoleId;
        public int PermissionId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return java.util.Objects.hash(RoleId, PermissionId); }
    }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "LocaleId") private int LocaleId;
    @Column(name = "ParentLocaleId") private Integer ParentLocaleId;
    @ManyToOne @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false) private Locale ParentLocale;
    @Column(name = "IETFLanguageTag") private String IETFLanguageTag;
    @Column(name = "LocaleName") private String LocaleName;
    @Column(name = "IsActive") private boolean IsActive;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "TagId") private int TagId;
    @Column(name = "TagText") private String TagText;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetId") private int ImageAssetId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "WidthInPixels") private int WidthInPixels;
    @Column(name = "HeightInPixels") private int HeightInPixels;
    @Column(name = "FileExtension") private String FileExtension;
    @Column(name = "FileSizeInBytes") private long FileSizeInBytes;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    @Column(name = "UpdaterId") private int UpdaterId;
    @Column(name = "Title") private String Title;
    @Column(name = "FileUpdateDate") private LocalDateTime FileUpdateDate;
    @Column(name = "FileNameOnDisk") private String FileNameOnDisk;
    @Column(name = "VerificationToken") private String VerificationToken;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false) private User Updater;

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
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {
    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @Id @Column(name = "TagId") private int TagId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }

    public static class Key implements java.io.Serializable {
        public int ImageAssetId;
        public int TagId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return java.util.Objects.hash(ImageAssetId, TagId); }
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentImageAssetGroupId") private Integer ParentImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ParentImageAssetGroup;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {
    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @Id @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "Ordering") private int Ordering;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @ManyToOne @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ImageAssetGroup;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }

    public static class Key implements java.io.Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return java.util.Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "ParentPageDirectoryId") private Integer ParentPageDirectoryId;
    @ManyToOne @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false) private PageDirectory ParentPageDirectory;
    @Column(name = "Name") private String Name;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "AccessRuleViolationActionId") private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory") private PageDirectoryPath PageDirectoryPath;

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
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "Depth") private int Depth;
    @Column(name = "FullUrlPath") private String FullUrlPath;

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

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {
    @Id @Column(name = "AncestorPageDirectoryId") private int AncestorPageDirectoryId;
    @Id @Column(name = "DescendantPageDirectoryId") private int DescendantPageDirectoryId;
    @Column(name = "Distance") private int Distance;
    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false) private PageDirectory AncestorPageDirectory;
    @ManyToOne @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false) private PageDirectory DescendantPageDirectory;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }

    public static class Key implements java.io.Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return java.util.Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryAccessRuleId") private int PageDirectoryAccessRuleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "RoleId") private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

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
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryLocaleId") private int PageDirectoryLocaleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "LocaleId") private int LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageTemplateId") private int PageTemplateId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "Description") private String Description;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "FullPath") private String FullPath;
    @Column(name = "Name") private String Name;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "CustomEntityModelType") private String CustomEntityModelType;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate") private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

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
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageTemplateRegionId") private int PageTemplateRegionId;
    @Column(name = "PageTemplateId") private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    @Column(name = "Name") private String Name;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "IsCustomEntityRegion") private boolean IsCustomEntityRegion;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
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

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @Column(name = "Name") private String Name;
    @Column(name = "Description") private String Description;
    @Column(name = "FileName") private String FileName;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType") private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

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
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeTemplateId") private int PageBlockTypeTemplateId;
    @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    @Column(name = "Name") private String Name;
    @Column(name = "FileName") private String FileName;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "Description") private String Description;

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

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageId") private int PageId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "LocaleId") private Integer LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "PublishStatusCode") private String PublishStatusCode;
    @Column(name = "PublishDate") private LocalDateTime PublishDate;
    @Column(name = "AccessRuleViolationActionId") private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @Column(name = "LastPublishDate") private LocalDateTime LastPublishDate;
    @OneToMany(mappedBy = "Page") private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Page") private List<PageTag> PageTags = new ArrayList<>();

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
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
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
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageAccessRuleId") private int PageAccessRuleId;
    @Column(name = "PageId") private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "RoleId") private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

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
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.Key.class)
public class PageTag {
    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "TagId") private int TagId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }

    public static class Key implements java.io.Serializable {
        public int PageId;
        public int TagId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return java.util.Objects.hash(PageId, TagId); }
    }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageGroupId") private int PageGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    @ManyToOne @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false) private PageGroup ParentPageGroup;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {
    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "PageGroupId") private int PageGroupId;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false) private PageGroup PageGroup;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }

    public static class Key implements java.io.Serializable {
        public int PageId;
        public int PageGroupId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return java.util.Objects.hash(PageId, PageGroupId); }
    }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageVersionId") private int PageVersionId;
    @Column(name = "PageId") private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @Column(name = "PageTemplateId") private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    @Column(name = "Title") private String Title;
    @Column(name = "MetaDescription") private String MetaDescription;
    @Column(name = "WorkFlowStatusId") private int WorkFlowStatusId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "ExcludeFromSitemap") private boolean ExcludeFromSitemap;
    @Column(name = "OpenGraphTitle") private String OpenGraphTitle;
    @Column(name = "OpenGraphDescription") private String OpenGraphDescription;
    @Column(name = "OpenGraphImageId") private Integer OpenGraphImageId;
    @ManyToOne @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false) private ImageAsset OpenGraphImageAsset;
    @Column(name = "DisplayVersion") private int DisplayVersion;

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
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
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
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageVersionBlockId") private int PageVersionBlockId;
    @Column(name = "PageVersionId") private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;
    @Column(name = "PageTemplateRegionId") private int PageTemplateRegionId;
    @ManyToOne @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false) private PageTemplateRegion PageTemplateRegion;
    @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    @Column(name = "SerializedData") private String SerializedData;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @Column(name = "PageBlockTypeTemplateId") private Integer PageBlockTypeTemplateId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false) private PageBlockTypeTemplate PageBlockTypeTemplate;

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
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {
    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "PublishStatusQueryId") private short PublishStatusQueryId;
    @Column(name = "PageVersionId") private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }

    public static class Key implements java.io.Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return java.util.Objects.hash(PageId, PublishStatusQueryId); }
    }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "UserId") private int UserId;
    @Column(name = "FirstName") private String FirstName;
    @Column(name = "LastName") private String LastName;
    @Column(name = "DisplayName") private String DisplayName;
    @Column(name = "Email") private String Email;
    @Column(name = "UniqueEmail") private String UniqueEmail;
    @Column(name = "Username") private String Username;
    @Column(name = "UniqueUsername") private String UniqueUsername;
    @Column(name = "EmailDomainId") private Integer EmailDomainId;
    @ManyToOne @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false) private EmailDomain EmailDomain;
    @Column(name = "Password") private String Password;
    @Column(name = "PasswordHashVersion") private Integer PasswordHashVersion;
    @Column(name = "SecurityStamp") private String SecurityStamp;
    @Column(name = "DeletedDate") private LocalDateTime DeletedDate;
    @Column(name = "DeactivatedDate") private LocalDateTime DeactivatedDate;
    @Column(name = "LastPasswordChangeDate") private LocalDateTime LastPasswordChangeDate;
    @Column(name = "LastSignInDate") private LocalDateTime LastSignInDate;
    @Column(name = "PreviousSignInDate") private LocalDateTime PreviousSignInDate;
    @Column(name = "RequirePasswordChange") private boolean RequirePasswordChange;
    @Column(name = "RoleId") private int RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "IsSystemAccount") private Boolean IsSystemAccount;
    @Column(name = "AccountVerifiedDate") private LocalDateTime AccountVerifiedDate;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private Integer CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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

FILE: GetUser.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUser {
    public static TypedQuery<User> GetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```

FILE: GetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> GetAllActiveLocales(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName ASC";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName ASC
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = FALSE ORDER BY p.Name ASC";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = FALSE ORDER BY p.Name ASC
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutes(EntityManager em) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query GetAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName ASC";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName ASC
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query GetAllPageGroupSummaries(EntityManager em) {
        String jpql = "SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) FROM PageGroup g ORDER BY g.GroupName ASC";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) FROM PageGroup g ORDER BY g.GroupName ASC
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = "SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName ASC";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName ASC
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";
        return em.createQuery(jpql, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> GetPageInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDetailsPageVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsPageVersion {
    public static TypedQuery<PageVersion> GetPageDetailsPageVersion(EntityManager em, int pageId, int draftWorkFlowStatusId, int publishedWorkFlowStatusId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset og LEFT JOIN FETCH og.Creator WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId)
                .setParameter("publishedWorkFlowStatusId", publishedWorkFlowStatusId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsPageVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset og LEFT JOIN FETCH og.Creator WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageTagTexts.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTagTexts {
    public static TypedQuery<String> GetPageTagTexts(EntityManager em, int pageId) {
        String jpql = "SELECT t.TagText FROM PageTag pt JOIN pt.Tag t WHERE pt.PageId = :pageId ORDER BY t.TagText ASC";
        return em.createQuery(jpql, String.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageTagTexts.jpql | JpqlQuery
```
SELECT t.TagText FROM PageTag pt JOIN pt.Tag t WHERE pt.PageId = :pageId ORDER BY t.TagText ASC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        String jpql = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";
        return em.createQuery(jpql)
                .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query GetPageDirectoryTree(EntityManager em) {
        String jpql = "SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d) FROM PageDirectory d";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d) FROM PageDirectory d
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsSpecificVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsSpecificVersion {
    public static TypedQuery<PageVersion> GetPageRenderDetailsSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsSpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageVersionBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionIds(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :pageVersionIds";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :pageVersionIds
```

FILE: GetPageRenderSummarySpecificVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummarySpecificVersion {
    public static TypedQuery<PageVersion> GetPageRenderSummarySpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummarySpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetAllPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPages {
    public static TypedQuery<Page> GetAllPages(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetAllPages.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetAllPageVersionRouteRows.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageVersionRouteRows {
    public static Query GetAllPageVersionRouteRows(EntityManager em) {
        String jpql = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageVersionRouteRows.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
```

FILE: GetAllPageTemplateRouteRows.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageTemplateRouteRows {
    public static Query GetAllPageTemplateRouteRows(EntityManager em) {
        String jpql = "SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) FROM PageTemplate t WHERE t.IsArchived = FALSE";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageTemplateRouteRows.jpql | JpqlQuery
```
SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) FROM PageTemplate t WHERE t.IsArchived = FALSE
```

FILE: GetAllPageAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageAccessRules {
    public static TypedQuery<PageAccessRule> GetAllPageAccessRules(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode ASC, r.RoleId ASC";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetAllPageAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode ASC, r.RoleId ASC
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> GetPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, List<Integer> pageIds) {
        String jpql = "SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds";
        return em.createQuery(jpql, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId";
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockMicroSummaries {
    public static Query GetPageVersionBlockMicroSummaries(EntityManager em, List<Integer> pageVersionBlockIds) {
        String jpql = "SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = b.PageVersion) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :pageVersionBlockIds";
        return em.createQuery(jpql)
                .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockMicroSummaries.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = b.PageVersion) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {
    public static Query GetPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId";
        return em.createQuery(jpql)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockOrderedIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockOrderedIds {
    public static Query GetPageVersionBlockOrderedIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering ASC";
        return em.createQuery(jpql)
                .setParameter("pageVersionId", pageVersionId)
                .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockOrderedIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering ASC
```

FILE: GetPageVersionMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionMicroSummaries {
    public static Query GetPageVersionMicroSummaries(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = "SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds";
        return em.createQuery(jpql)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionMicroSummaries.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageId(EntityManager em, int pageId, int draftWorkFlowStatusId) {
        String jpql = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleIdsByRoleCode.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsByRoleCode {
    public static Query GetRoleIdsByRoleCode(EntityManager em) {
        String jpql = "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleIdsByRoleCode.jpql | JpqlQuery
```
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetCurrentUserCommandData.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetCurrentUserCommandData {
    public static Query GetCurrentUserCommandData(EntityManager em, int userId) {
        String jpql = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: GetCurrentUserCommandData.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetPageAccessRuleSetForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetForUpdate {
    public static TypedQuery<Page> GetPageAccessRuleSetForUpdate(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id";
        return em.createQuery(jpql, Page.class)
                .setParameter("id", id);
    }
}
```

FILE: GetPageAccessRuleSetForUpdate.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id
```

FILE: GetPageWithTagsForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithTagsForUpdate {
    public static TypedQuery<Page> GetPageWithTagsForUpdate(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id";
        return em.createQuery(jpql, Page.class)
                .setParameter("id", id);
    }
}
```

FILE: GetPageWithTagsForUpdate.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
```

FILE: GetPageDirectoryAccessRuleSetForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessRuleSetForUpdate {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessRuleSetForUpdate(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("id", id);
    }
}
```

FILE: GetPageDirectoryAccessRuleSetForUpdate.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id
```

FILE: GetPageDirectoryForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryForUpdate {
    public static TypedQuery<PageDirectory> GetPageDirectoryForUpdate(EntityManager em, int id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("id", id);
    }
}
```

FILE: GetPageDirectoryForUpdate.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetDraftPageVersionForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetDraftPageVersionForUpdate {
    public static TypedQuery<PageVersion> GetDraftPageVersionForUpdate(EntityManager em, int id, int draftWorkFlowStatusId) {
        String jpql = "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id AND v.WorkFlowStatusId = :draftWorkFlowStatusId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("id", id)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: GetDraftPageVersionForUpdate.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id AND v.WorkFlowStatusId = :draftWorkFlowStatusId
```

FILE: GetPageVersionBlockForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockForUpdate {
    public static Query GetPageVersionBlockForUpdate(EntityManager em, int id) {
        String jpql = "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id";
        return em.createQuery(jpql)
                .setParameter("id", id);
    }
}
```

FILE: GetPageVersionBlockForUpdate.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id
```

FILE: GetUserForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForUpdate {
    public static TypedQuery<User> GetUserForUpdate(EntityManager em, int id) {
        String jpql = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :id";
        return em.createQuery(jpql, User.class)
                .setParameter("id", id);
    }
}
```

FILE: GetUserForUpdate.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    public static TypedQuery<User> GetUserDetailsById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId";
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByEmail {
    public static TypedQuery<User> GetUserByEmail(EntityManager em, String userAreaCode, String email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("email", email);
    }
}
```

FILE: GetUserByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    public static TypedQuery<User> GetUserMicroSummaryById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u JOIN FETCH u.UserArea WHERE u.UserId = :userId";
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u JOIN FETCH u.UserArea WHERE u.UserId = :userId
```

FILE: GetUserByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByUsername {
    public static TypedQuery<User> GetUserByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    public static TypedQuery<User> GetUserSummaryById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId";
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserEmailById {
    public static TypedQuery<String> GetUserEmailById(EntityManager em, int userId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :userId";
        return em.createQuery(jpql, String.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Cofoundry.Domain.Data, the namespace of the input's entity classes, used for all entity and query files instead of the example name Shop.",
    "The persistence unit is built from the listed @Entity classes; CofoundryDbContext has no translated file because DbSets are replaced by the entity list, and the Map files (IEntityTypeConfiguration) are folded into the annotations of their entities.",
    "Every entity of the 29 DbSets is translated, with its scalar columns and its owning many-to-one navigations; a navigation maps the foreign-key column with insertable=false and updatable=false, and the foreign-key scalar keeps writing the column.",
    "Inverse collections are mapped only where a translated query fetches them (PageDirectory.AccessRules, PageDirectory.PageDirectoryLocales, PageBlockType.PageBlockTemplates, PageTemplate.PageTemplateRegions, Page.AccessRules, Page.PageTags, plus the one-to-one PageDirectory.PageDirectoryPath); the other inverse collections of the input are not mapped, and the queries that counted them use correlated subqueries instead.",
    "Composite keys use @IdClass with a nested public static Key class in the entity file, so no extra top-level class is created.",
    "Table User is written as the delimited identifier \"User\" because USER is a reserved word of T-SQL; delimited names are assumed to be rendered with the SQL Server delimiters by EclipseLink.",
    "The schema is written as {{schema}} in every @Table annotation, and no SQL text was written, so there is no SqlQuery file.",
    "datetime2 columns are mapped to java.time.LocalDateTime; the IsUtc configuration has no mapping effect because the process runs in UTC.",
    "Nullable columns map to wrapper types (Integer, Boolean); the bit column IsSystemAccount, which is nullable in the table, maps to Boolean.",
    "Property names are kept as in the input (PascalCase fields with get/set accessors named after them); boolean properties use getIsX/setIsX names.",
    "Column ImageCropAnchorLocationId is mapped to the field DefaultAnchorLocation, and column ParentPageGroupId to the field ParentGroupId, as the input's HasColumnName configuration says.",
    "Triggers named in HasTrigger, the obsolete attributes, and the rest of the EF configuration (IsNVarCharMaxType, IsCharType, ValueGeneratedNever) are not translated; ValueGeneratedNever corresponds to plain @Id without generation.",
    "AsNoTracking has no translation (no read-only hint is added), so the translated queries return the same rows but may be tracked.",
    "The EF Include of PageVersion.PageTemplate.PageTemplateRegions, of Page.PageTags with ThenInclude Tag and of PageDirectory access rules is replaced by LEFT JOIN FETCH where the join does not multiply rows, and by a separate query where it does (GetPageTagTexts); the translated query GetPageDetailsPageVersion therefore does not fetch the tags.",
    "The values of PublishStatusQuery.Latest, WorkFlowStatus.Draft and WorkFlowStatus.Published are not in the input, so they are passed as parameters (publishStatusQueryId as short, draftWorkFlowStatusId and publishedWorkFlowStatusId as int); the caller must supply the numeric values of the enums.",
    "Parameters that come from the executing context rather than from the source query (userId, id, pageId, pageVersionId, pageDirectoryId, pageVersionIds, pageVersionBlockIds, pageTemplateRegionId) are named after the property they fill.",
    "Method names equal the class names of the query files; each JpqlQuery file holds the same text as the string constant in its Java file.",
    "Paging (ToPagedResultAsync in GetPageVersionSummariesByPageIdQueryHandler) is not translated; the caller applies the paging to the returned query.",
    "Ordering that EF applied in memory (for example OrderBy of tags, OrderByLatest, GroupBy and ToDictionary of the page route lookup) is left to the caller in Java.",
    "The handler GetPageRegionDetailsByPageVersionIdQueryHandler: its GetRegionsAsync is entirely commented out and returns an undefined dbRegions, so only the page version block query of that handler is translated.",
    "The handler GetPageRenderDetailsByIdQueryHandler: the non-specific branch (PagePublishStatusQueries with FilterByStatus) is commented out and refers to an undefined queryResult; it is not translated.",
    "The handler GetPageRenderDetailsByIdRangeQueryHandler: its GetPagesAsync is commented out and refers to an undefined dbResults; it is not translated.",
    "The handler GetPageRenderSummaryByIdQueryHandler: the non-specific branch is commented out and returns nothing; it is not translated.",
    "The handler GetPageVersionBlockRenderDetailsByIdQueryHandler: GetCustomTemplate performs no database query, so there is no query for it.",
    "The queries of the handlers that only call other queries or run in memory (GetPageRouteById, GetPageRouteLookup's cache, GetAllPageDirectoryRoutes' mapper, command handlers writing data, HasExceededMaxAuthenticationAttemptsQuery, custom definition lookups) are represented only by the queries listed here; the other handlers' queries are not translated separately.",
    "GetPageDirectoryEntityMicroSummariesByIdRange returns only the id and the title; the entity definition name and code come from a repository in code and are not in the query.",
    "IsPreviousVersion (a count of PagePublishStatusQueries) is returned as a count from a correlated subquery, and the caller computes the boolean.",
    "The handler GetUserMicroSummaryByEmailQueryHandler normalizes the email in code before the query; the translated query takes the normalized email as the parameter email.",
    "The collation SQL_Latin1_General_CP1_CI_AS makes the comparisons of strings case-insensitive in both the EF and the EclipseLink translations, so no adjustment was made.",
    "The duplicate-looking queries GetPageAccessRuleSetForUpdate and GetPageAccessRuleSetDetailsByPageId, and the pair GetPageDirectoryAccessRuleSetForUpdate and GetPageDirectoryAccessDetailsByPageDirectoryId, are kept as separate files because they belong to different handlers and take different parameter names.