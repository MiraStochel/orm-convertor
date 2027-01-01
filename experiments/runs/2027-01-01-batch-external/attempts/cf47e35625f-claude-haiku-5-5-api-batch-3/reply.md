FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
    private String Name = "";
    private byte[] NameHash;
    private LocalDateTime CreateDate;
    @OneToMany(mappedBy = "EmailDomain", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();

    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Set<User> getUsers() { return Users; } public void setUsers(Set<User> Users) { this.Users = Users; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode = "";
    private String Name = "";
    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();
    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();
    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public Set<User> getUsers() { return Users; } public void setUsers(Set<User> Users) { this.Users = Users; }
    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; } public void setPageAccessRules(Set<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; } public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title = "";
    private String RoleCode;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();
    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();
    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public int getRoleId() { return RoleId; } public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; } public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Set<RolePermission> getRolePermissions() { return RolePermissions; } public void setRolePermissions(Set<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; } public void setPageAccessRules(Set<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; } public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode = "";
    @OneToMany(mappedBy = "Permission", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();

    public int getPermissionId() { return PermissionId; } public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
    public Set<RolePermission> getRolePermissions() { return RolePermissions; } public void setRolePermissions(Set<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {
    @Id
    private int RoleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @Id
    private int PermissionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; } public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Permission getPermission() { return Permission; } public void setPermission(Permission Permission) { this.Permission = Permission; }

    static class RolePermissionId implements Serializable {
        int RoleId;
        int PermissionId;
        @Override public boolean equals(Object o) { return o instanceof RolePermissionId k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return 31 * RoleId + PermissionId; }
    }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;
    private Integer ParentLocaleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;
    private String IETFLanguageTag = "";
    private String LocaleName = "";
    private boolean IsActive;
    @OneToMany(mappedBy = "ParentLocale", fetch = FetchType.LAZY)
    private Set<Locale> ChildLocales = new HashSet<>();

    public int getLocaleId() { return LocaleId; } public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; } public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean getIsActive() { return IsActive; } public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
    public Set<Locale> getChildLocales() { return ChildLocales; } public void setChildLocales(Set<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int TagId;
    private String TagText = "";
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; } public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName = "";
    private String FileNameOnDisk = "";
    private String FileExtension = "";
    private String VerificationToken = "";
    private int WidthInPixels;
    private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private String Title = "";
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;
    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();
    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetTag> ImageAssetTags = new HashSet<>();

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; } public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; } public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; } public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public int getWidthInPixels() { return WidthInPixels; } public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; } public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; } public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; } public void setTitle(String Title) { this.Title = Title; }
    public long getFileSizeInBytes() { return FileSizeInBytes; } public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; } public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; } public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; } public void setUpdater(User Updater) { this.Updater = Updater; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; } public void setImageAssetGroupItems(Set<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public Set<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; } public void setImageAssetTags(Set<ImageAssetTag> ImageAssetTags) { this.ImageAssetTags = ImageAssetTags; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int TagId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; } public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }

    static class ImageAssetTagId implements Serializable {
        int ImageAssetId;
        int TagId;
        @Override public boolean equals(Object o) { return o instanceof ImageAssetTagId k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * ImageAssetId + TagId; }
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;
    private String GroupName = "";
    private Integer ParentImageAssetGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "ImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();
    @OneToMany(mappedBy = "ParentImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroup> ChildImageAssetGroups = new HashSet<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; } public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; } public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; } public void setImageAssetGroupItems(Set<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public Set<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; } public void setChildImageAssetGroups(Set<ImageAssetGroup> ChildImageAssetGroups) { this.ChildImageAssetGroups = ChildImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int ImageAssetGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; } public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public int getOrdering() { return Ordering; } public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }

    static class ImageAssetGroupItemId implements Serializable {
        int ImageAssetId;
        int ImageAssetGroupId;
        @Override public boolean equals(Object o) { return o instanceof ImageAssetGroupItemId k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return 31 * ImageAssetId + ImageAssetGroupId; }
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath = "";
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<Page> Pages = new HashSet<>();
    @OneToMany(mappedBy = "ParentPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectory> ChildPageDirectories = new HashSet<>();
    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryLocale> PageDirectoryLocales = new HashSet<>();
    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> AccessRules = new HashSet<>();
    @OneToMany(mappedBy = "DescendantPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> AncestorPageDirectories = new HashSet<>();
    @OneToMany(mappedBy = "AncestorPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> DescendantPageDirectories = new HashSet<>();
    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; } public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<Page> getPages() { return Pages; } public void setPages(Set<Page> Pages) { this.Pages = Pages; }
    public Set<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; } public void setChildPageDirectories(Set<PageDirectory> ChildPageDirectories) { this.ChildPageDirectories = ChildPageDirectories; }
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; } public void setPageDirectoryLocales(Set<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(Set<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; } public void setAncestorPageDirectories(Set<PageDirectoryClosure> AncestorPageDirectories) { this.AncestorPageDirectories = AncestorPageDirectories; }
    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; } public void setDescendantPageDirectories(Set<PageDirectoryClosure> DescendantPageDirectories) { this.DescendantPageDirectories = DescendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; } public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;
    @Id
    private int DescendantPageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; } public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; } public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public int getDistance() { return Distance; } public void setDistance(int Distance) { this.Distance = Distance; }

    static class PageDirectoryClosureId implements Serializable {
        int AncestorPageDirectoryId;
        int DescendantPageDirectoryId;
        @Override public boolean equals(Object o) { return o instanceof PageDirectoryClosureId k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return 31 * AncestorPageDirectoryId + DescendantPageDirectoryId; }
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int PageDirectoryId;
    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int Depth;
    private String FullUrlPath = "";

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getDepth() { return Depth; } public void setDepth(int Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int LocaleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath = "";
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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
    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageTemplateRegion> PageTemplateRegions = new HashSet<>();
    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageVersion> PageVersions = new HashSet<>();

    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFullPath() { return FullPath; } public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; } public void setDescription(String Description) { this.Description = Description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Set<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; } public void setPageTemplateRegions(Set<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
    public Set<PageVersion> getPageVersions() { return PageVersions; } public void setPageVersions(Set<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private String Name = "";
    private LocalDateTime CreateDate;
    private boolean IsCustomEntityRegion;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplateRegion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(Set<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;
    private String Name = "";
    private String Description;
    private String FileName = "";
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new HashSet<>();
    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; } public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; } public void setPageBlockTemplates(Set<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(Set<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String Name = "";
    private String FileName = "";
    private LocalDateTime CreateDate;
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getDescription() { return Description; } public void setDescription(String Description) { this.Description = Description; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageId;
    private int PageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath = "";
    private int PageTypeId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode = "";
    private LocalDateTime PublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime LastPublishDate;
    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();
    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageTag> PageTags = new HashSet<>();
    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageVersion> PageVersions = new HashSet<>();
    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();
    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageAccessRule> AccessRules = new HashSet<>();

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; } public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; } public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; } public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; } public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(Set<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public Set<PageTag> getPageTags() { return PageTags; } public void setPageTags(Set<PageTag> PageTags) { this.PageTags = PageTags; }
    public Set<PageVersion> getPageVersions() { return PageVersions; } public void setPageVersions(Set<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public Set<PageAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(Set<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime CreateDate;

    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;
    private String GroupName = "";
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageGroup", fetch = FetchType.LAZY)
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();
    @OneToMany(mappedBy = "ParentPageGroup", fetch = FetchType.LAZY)
    private Set<PageGroup> ChildPageGroups = new HashSet<>();

    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; } public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; } public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(Set<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public Set<PageGroup> getChildPageGroups() { return ChildPageGroups; } public void setChildPageGroups(Set<PageGroup> ChildPageGroups) { this.ChildPageGroups = ChildPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {
    @Id
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int PageGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;
    private int Ordering;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime CreateDate;

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public PageGroup getPageGroup() { return PageGroup; } public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public int getOrdering() { return Ordering; } public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }

    static class PageGroupItemId implements Serializable {
        int PageId;
        int PageGroupId;
        @Override public boolean equals(Object o) { return o instanceof PageGroupItemId k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return 31 * PageId + PageGroupId; }
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagId.class)
public class PageTag {
    @Id
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int TagId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; } public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }

    static class PageTagId implements Serializable {
        int PageId;
        int TagId;
        @Override public boolean equals(Object o) { return o instanceof PageTagId k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * PageId + TagId; }
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }

    static class PagePublishStatusQueryId implements Serializable {
        int PageId;
        short PublishStatusQueryId;
        @Override public boolean equals(Object o) { return o instanceof PagePublishStatusQueryId k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return 31 * PageId + PublishStatusQueryId; }
    }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private int PageTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private int DisplayVersion;
    private String Title = "";
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();
    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; } public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; } public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(Set<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionBlockId;
    private int PageVersionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    private int PageTemplateRegionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;
    private int PageBlockTypeId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String SerializedData = "";
    private int Ordering;
    private Integer PageBlockTypeTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; } public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; } public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; } public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; } public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; } public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`User`", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username = "";
    private String UniqueUsername = "";
    private Integer EmailDomainId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; } public void setUserId(int UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; } public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; } public void setLastName(String LastName) { this.LastName = LastName; }
    public String getDisplayName() { return DisplayName; } public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
    public String getEmail() { return Email; } public void setEmail(String Email) { this.Email = Email; }
    public String getUniqueEmail() { return UniqueEmail; } public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUsername() { return Username; } public void setUsername(String Username) { this.Username = Username; }
    public String getUniqueUsername() { return UniqueUsername; } public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public Integer getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public EmailDomain getEmailDomain() { return EmailDomain; } public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
    public String getPassword() { return Password; } public void setPassword(String Password) { this.Password = Password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; } public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; } public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; } public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; } public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; } public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; } public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; } public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public boolean getIsSystemAccount() { return IsSystemAccount; } public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; } public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: GetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUser {
    public static TypedQuery<User> GetUser(EntityManager em, String UserAreaCode, String uniqueUsername) {
        String jpql = """
                select u from User u
                where u.UserAreaCode = :UserAreaCode
                and u.IsSystemAccount = false
                and u.DeletedDate is null
                and u.DeactivatedDate is null
                and u.UniqueUsername = :uniqueUsername
                """;
        return em.createQuery(jpql, User.class)
                .setParameter("UserAreaCode", UserAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUser.jpql | JpqlQuery
```jpql
select u from User u
where u.UserAreaCode = :UserAreaCode
and u.IsSystemAccount = false
and u.DeletedDate is null
and u.DeactivatedDate is null
and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> GetAllActiveLocales(EntityManager em) {
        String jpql = """
                select l from Locale l where l.IsActive = true order by l.LocaleName
                """;
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```jpql
select l from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypes {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypes(EntityManager em) {
        String jpql = """
                select p from PageBlockType p
                left join fetch p.PageBlockTemplates
                where p.IsArchived = false
                order by p.Name
                """;
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypes.jpql | JpqlQuery
```jpql
select p from PageBlockType p
left join fetch p.PageBlockTemplates
where p.IsArchived = false
order by p.Name
```

FILE: GetAllPageDirectories.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectories {
    public static TypedQuery<PageDirectory> GetAllPageDirectories(EntityManager em) {
        String jpql = """
                select d from PageDirectory d
                left join fetch d.AccessRules
                left join fetch d.PageDirectoryLocales
                """;
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectories.jpql | JpqlQuery
```jpql
select d from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query GetPageDirectoryTree(EntityManager em) {
        String jpql = """
                select d, d.Creator, (select count(p) from Page p where p.PageDirectory = d)
                from PageDirectory d
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```jpql
select d, d.Creator, (select count(p) from Page p where p.PageDirectory = d)
from PageDirectory d
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> PageDirectoryIds) {
        String jpql = """
                select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
                from PageDirectory d
                where d.PageDirectoryId in (:PageDirectoryIds)
                """;
        return em.createQuery(jpql).setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from PageDirectory d
where d.PageDirectoryId in (:PageDirectoryIds)
```

FILE: GetPageDirectoryWithAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryWithAccessRules {
    public static TypedQuery<PageDirectory> GetPageDirectoryWithAccessRules(EntityManager em, int PageDirectoryId) {
        String jpql = """
                select d from PageDirectory d
                left join fetch d.AccessRules
                where d.PageDirectoryId = :PageDirectoryId
                """;
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryWithAccessRules.jpql | JpqlQuery
```jpql
select d from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryInheritedAccessRules(EntityManager em, int PageDirectoryId) {
        String jpql = """
                select c from PageDirectoryClosure c
                join fetch c.AncestorPageDirectory a
                left join fetch a.AccessRules
                left join fetch a.PageDirectoryPath
                where c.DescendantPageDirectoryId = :PageDirectoryId
                and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
                and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
                order by c.Distance desc
                """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :PageDirectoryId
and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageWithAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithAccessRules {
    public static TypedQuery<Page> GetPageWithAccessRules(EntityManager em, int PageId) {
        String jpql = """
                select p from Page p
                left join fetch p.AccessRules
                where p.PageId = :PageId
                """;
        return em.createQuery(jpql, Page.class)
                .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageWithAccessRules.jpql | JpqlQuery
```jpql
select p from Page p
left join fetch p.AccessRules
where p.PageId = :PageId
```

FILE: GetPageInheritedAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> GetPageInheritedAccessRules(EntityManager em, int PageDirectoryId) {
        String jpql = """
                select c from PageDirectoryClosure c
                join fetch c.AncestorPageDirectory a
                left join fetch a.AccessRules
                left join fetch a.PageDirectoryPath
                where c.DescendantPageDirectoryId = :PageDirectoryId
                and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
                order by c.Distance desc
                """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :PageDirectoryId
and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query GetAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = """
                select g.GroupName, g.PageGroupId, g.ParentGroupId
                from PageGroup g
                order by g.GroupName
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```jpql
select g.GroupName, g.PageGroupId, g.ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query GetAllPageGroupSummaries(EntityManager em) {
        String jpql = """
                select g, g.Creator, (select count(i) from PageGroupItem i where i.PageGroup = g)
                from PageGroup g
                order by g.GroupName
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```jpql
select g, g.Creator, (select count(i) from PageGroupItem i where i.PageGroup = g)
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = """
                select p from PageTemplate p
                where p.IsArchived = false
                order by p.FileName
                """;
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```jpql
select p from PageTemplate p
where p.IsArchived = false
order by p.FileName
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsById(EntityManager em, int PageTemplateId) {
        String jpql = """
                select t from PageTemplate t
                left join fetch t.PageTemplateRegions
                where t.PageTemplateId = :PageTemplateId
                """;
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```jpql
select t from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :PageTemplateId
```

FILE: GetPageDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById {
    public static TypedQuery<PageVersion> GetPageDetailsById(EntityManager em, int PageId) {
        String jpql = """
                select v from PageVersion v
                left join fetch v.Creator
                left join fetch v.PageTemplate
                left join fetch v.Page p
                left join fetch p.Creator
                left join fetch p.PageTags pt
                left join fetch pt.Tag
                left join fetch v.OpenGraphImageAsset oga
                left join fetch oga.Creator
                where v.PageTemplate.IsArchived = false
                and v.PageId = :PageId
                order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                         case when v.WorkFlowStatusId = 2 then 1 else 0 end desc,
                         v.CreateDate desc
                """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsById.jpql | JpqlQuery
```jpql
select v from PageVersion v
left join fetch v.Creator
left join fetch v.PageTemplate
left join fetch v.Page p
left join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset oga
left join fetch oga.Creator
where v.PageTemplate.IsArchived = false
and v.PageId = :PageId
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         case when v.WorkFlowStatusId = 2 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetPageVersionBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocks {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocks(EntityManager em, int PageVersionId) {
        String jpql = """
                select b from PageVersionBlock b
                where b.PageBlockType.IsArchived = false
                and b.PageVersionId = :PageVersionId
                """;
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageVersionBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b
where b.PageBlockType.IsArchived = false
and b.PageVersionId = :PageVersionId
```

FILE: GetPageRegionDetailsByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRegionDetailsByPageVersionId {
    public static Query GetPageRegionDetailsByPageVersionId(EntityManager em, int PageVersionId) {
        String jpql = """
                select s.PageTemplateRegionId, s.Name
                from PageVersion v
                join v.PageTemplate t
                join t.PageTemplateRegions s
                where v.PageVersionId = :PageVersionId
                and t.IsArchived = false
                and s.IsCustomEntityRegion = false
                order by s.UpdateDate
                """;
        return em.createQuery(jpql).setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```jpql
select s.PageTemplateRegionId, s.Name
from PageVersion v
join v.PageTemplate t
join t.PageTemplateRegions s
where v.PageVersionId = :PageVersionId
and t.IsArchived = false
and s.IsCustomEntityRegion = false
order by s.UpdateDate
```

FILE: GetPageVersionForRenderSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRenderSpecificVersion {
    public static TypedQuery<PageVersion> GetPageVersionForRenderSpecificVersion(EntityManager em, int PageId, int PageVersionId) {
        String jpql = """
                select v from PageVersion v
                left join fetch v.Page
                left join fetch v.OpenGraphImageAsset
                join fetch v.PageTemplate t
                left join fetch t.PageTemplateRegions
                where t.IsArchived = false
                and v.PageId = :PageId
                and v.PageVersionId = :PageVersionId
                """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PageVersionId", PageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageVersionForRenderSpecificVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v
left join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
and v.PageId = :PageId
and v.PageVersionId = :PageVersionId
```

FILE: GetPageVersionForRenderByPublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRenderByPublishStatus {
    public static TypedQuery<PageVersion> GetPageVersionForRenderByPublishStatus(EntityManager em, int PageId, short PublishStatus) {
        String jpql = """
                select v from PagePublishStatusQuery q
                join q.PageVersion v
                left join fetch v.Page
                left join fetch v.OpenGraphImageAsset
                join fetch v.PageTemplate t
                left join fetch t.PageTemplateRegions
                where q.PageId = :PageId
                and q.PublishStatusQueryId = :PublishStatus
                and t.IsArchived = false
                """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PublishStatus", PublishStatus)
                .setMaxResults(1);
    }
}
```

FILE: GetPageVersionForRenderByPublishStatus.jpql | JpqlQuery
```jpql
select v from PagePublishStatusQuery q
join q.PageVersion v
left join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where q.PageId = :PageId
and q.PublishStatusQueryId = :PublishStatus
and t.IsArchived = false
```

FILE: GetPageVersionBlocksByVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageVersionBlocksByVersionIds {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByVersionIds(EntityManager em, List<Integer> versionIds) {
        String jpql = """
                select b from PageVersionBlock b
                where b.PageBlockType.IsArchived = false
                and b.PageVersionId in (:versionIds)
                """;
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageVersionBlocksByVersionIds.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b
where b.PageBlockType.IsArchived = false
and b.PageVersionId in (:versionIds)
```

FILE: GetPagesForRenderByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPagesForRenderByIdRange {
    public static TypedQuery<PagePublishStatusQuery> GetPagesForRenderByIdRange(EntityManager em, short PublishStatus, List<Integer> PageIds) {
        String jpql = """
                select q from PagePublishStatusQuery q
                join fetch q.PageVersion v
                left join fetch v.Page
                left join fetch v.OpenGraphImageAsset
                join fetch v.PageTemplate t
                left join fetch t.PageTemplateRegions
                where q.PublishStatusQueryId = :PublishStatus
                and q.PageId in (:PageIds)
                and t.IsArchived = false
                """;
        return em.createQuery(jpql, PagePublishStatusQuery.class)
                .setParameter("PublishStatus", PublishStatus)
                .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetPagesForRenderByIdRange.jpql | JpqlQuery
```jpql
select q from PagePublishStatusQuery q
join fetch q.PageVersion v
left join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where q.PublishStatusQueryId = :PublishStatus
and q.PageId in (:PageIds)
and t.IsArchived = false
```

FILE: GetPageVersionForSummarySpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSummarySpecificVersion {
    public static TypedQuery<PageVersion> GetPageVersionForSummarySpecificVersion(EntityManager em, int PageId, int PageVersionId) {
        String jpql = """
                select v from PageVersion v
                left join fetch v.OpenGraphImageAsset
                join v.PageTemplate t
                where t.IsArchived = false
                and v.PageId = :PageId
                and v.PageVersionId = :PageVersionId
                """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PageVersionId", PageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageVersionForSummarySpecificVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v
left join fetch v.OpenGraphImageAsset
join v.PageTemplate t
where t.IsArchived = false
and v.PageId = :PageId
and v.PageVersionId = :PageVersionId
```

FILE: GetPageVersionForSummaryByPublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSummaryByPublishStatus {
    public static TypedQuery<PageVersion> GetPageVersionForSummaryByPublishStatus(EntityManager em, int PageId, short PublishStatus) {
        String jpql = """
                select v from PagePublishStatusQuery q
                join q.PageVersion v
                left join fetch v.OpenGraphImageAsset
                join v.PageTemplate t
                where q.PageId = :PageId
                and q.PublishStatusQueryId = :PublishStatus
                and t.IsArchived = false
                """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PublishStatus", PublishStatus)
                .setMaxResults(1);
    }
}
```

FILE: GetPageVersionForSummaryByPublishStatus.jpql | JpqlQuery
```jpql
select v from PagePublishStatusQuery q
join q.PageVersion v
left join fetch v.OpenGraphImageAsset
join v.PageTemplate t
where q.PageId = :PageId
and q.PublishStatusQueryId = :PublishStatus
and t.IsArchived = false
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> GetPageRouteLookupPages(EntityManager em) {
        String jpql = """
                select p from Page p
                left join fetch p.AccessRules
                """;
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```jpql
select p from Page p
left join fetch p.AccessRules
```

FILE: GetPageRouteLookupVersionRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupVersionRows {
    public static Query GetPageRouteLookupVersionRows(EntityManager em) {
        String jpql = """
                select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
                from PageVersion v
                where v.PageTemplate.IsArchived = false
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupVersionRows.jpql | JpqlQuery
```jpql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
from PageVersion v
where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupTemplateFlags.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupTemplateFlags {
    public static Query GetPageRouteLookupTemplateFlags(EntityManager em) {
        String jpql = """
                select t.PageTemplateId,
                (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = false),
                (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = true)
                from PageTemplate t
                where t.IsArchived = false
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupTemplateFlags.jpql | JpqlQuery
```jpql
select t.PageTemplateId,
(select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = false),
(select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = true)
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    public static TypedQuery<PageAccessRule> GetPageRouteLookupAccessRules(EntityManager em) {
        String jpql = """
                select r from PageAccessRule r
                order by r.UserAreaCode, r.RoleId
                """;
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```jpql
select r from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> GetPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, List<Integer> PageIds) {
        String jpql = """
                select pg from PagePublishStatusQuery p
                join p.Page pg
                join fetch pg.Creator
                where p.PublishStatusQueryId = :publishStatusQueryId
                and p.PageVersion.PageTemplate.IsArchived = false
                and p.PageId in (:PageIds)
                """;
        return em.createQuery(jpql, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```jpql
select pg from PagePublishStatusQuery p
join p.Page pg
join fetch pg.Creator
where p.PublishStatusQueryId = :publishStatusQueryId
and p.PageVersion.PageTemplate.IsArchived = false
and p.PageId in (:PageIds)
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    public static Query GetPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, List<Integer> PageVersionBlockIds) {
        String jpql = """
                select b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title,
                (select count(s) from PagePublishStatusQuery s where s.PageVersion = b.PageVersion)
                from PageVersionBlock b
                where b.PageBlockType.IsArchived = false
                and b.PageVersionBlockId in (:PageVersionBlockIds)
                """;
        return em.createQuery(jpql).setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title,
(select count(s) from PagePublishStatusQuery s where s.PageVersion = b.PageVersion)
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
and b.PageVersionBlockId in (:PageVersionBlockIds)
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import