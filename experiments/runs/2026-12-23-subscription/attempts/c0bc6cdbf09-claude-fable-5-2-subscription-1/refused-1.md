.TagId = tagId;
        }

        public int getPageId() { return PageId; }
        public void setPageId(int value) { this.PageId = value; }

        public int getTagId() { return TagId; }
        public void setTagId(int value) { this.TagId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof PrimaryKey)) {
                return false;
            }
            PrimaryKey other = (PrimaryKey) o;
            return PageId == other.PageId && TagId == other.TagId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, TagId);
        }
    }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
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
@Access(AccessType.FIELD)
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Convert(converter = FixedChar6Converter.class)
    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String CustomEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { this.FullPath = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { this.CustomEntityModelType = value; }

    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { this.PageTemplateRegions = value; }

    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { this.PageVersions = value; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
@Access(AccessType.FIELD)
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { this.IsCustomEntityRegion = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
@Access(AccessType.FIELD)
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title;

    @Column(name = "MetaDescription", length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { this.DisplayVersion = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { this.MetaDescription = value; }

    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { this.WorkFlowStatusId = value; }

    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { this.ExcludeFromSitemap = value; }

    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { this.OpenGraphTitle = value; }

    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { this.OpenGraphDescription = value; }

    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { this.OpenGraphImageId = value; }

    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { this.OpenGraphImageAsset = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Access(AccessType.FIELD)
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId", nullable = false)
    private int PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { this.PageVersionBlockId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }

    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { this.PageTemplateRegion = value; }

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }

    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { this.SerializedData = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { this.PageBlockTypeTemplateId = value; }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { this.PageBlockTypeTemplate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @Convert(converter = FixedChar6Converter.class)
    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @Convert(converter = FixedChar6Converter.class)
    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { this.EntityDefinitionCode = value; }

    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { this.PermissionCode = value; }

    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title;

    @Convert(converter = FixedChar3Converter.class)
    @Column(name = "RoleCode", length = 3)
    private String RoleCode;

    @Convert(converter = FixedChar3Converter.class)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { this.RoleCode = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }

    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Access(AccessType.FIELD)
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.PrimaryKey.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { this.Permission = value; }

    public static class PrimaryKey implements Serializable {

        private int RoleId;
        private int PermissionId;

        public PrimaryKey() {
        }

        public PrimaryKey(int roleId, int permissionId) {
            this.RoleId = roleId;
            this.PermissionId = permissionId;
        }

        public int getRoleId() { return RoleId; }
        public void setRoleId(int value) { this.RoleId = value; }

        public int getPermissionId() { return PermissionId; }
        public void setPermissionId(int value) { this.PermissionId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof PrimaryKey)) {
                return false;
            }
            PrimaryKey other = (PrimaryKey) o;
            return RoleId == other.RoleId && PermissionId == other.PermissionId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(RoleId, PermissionId);
        }
    }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Access(AccessType.FIELD)
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public String getTagText() { return TagText; }
    public void setTagText(String value) { this.TagText = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Access(AccessType.FIELD)
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
    private int UserId;

    @Column(name = "FirstName", length = 32)
    private String FirstName;

    @Column(name = "LastName", length = 32)
    private String LastName;

    @Column(name = "DisplayName", length = 150)
    private String DisplayName;

    @Column(name = "Email", length = 150)
    private String Email;

    @Column(name = "UniqueEmail", length = 150)
    private String UniqueEmail;

    @Column(name = "Username", nullable = false, length = 150)
    private String Username;

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String UniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Convert(converter = FixedChar3Converter.class)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int value) { this.UserId = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { this.DisplayName = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }

    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { this.UniqueEmail = value; }

    public String getUsername() { return Username; }
    public void setUsername(String value) { this.Username = value; }

    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { this.UniqueUsername = value; }

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { this.EmailDomainId = value; }

    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { this.EmailDomain = value; }

    public String getPassword() { return Password; }
    public void setPassword(String value) { this.Password = value; }

    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { this.PasswordHashVersion = value; }

    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { this.SecurityStamp = value; }

    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { this.DeletedDate = value; }

    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { this.DeactivatedDate = value; }

    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { this.LastPasswordChangeDate = value; }

    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { this.LastSignInDate = value; }

    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { this.PreviousSignInDate = value; }

    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { this.RequirePasswordChange = value; }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean value) { this.IsSystemAccount = value; }

    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { this.AccountVerifiedDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Access(AccessType.FIELD)
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "Name", length = 20)
    private String Name;

    @OneToMany(mappedBy = "UserArea")
    private List<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { this.Users = value; }

    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandler_GetUserAsync {

    public static TypedQuery<User> authenticateUserCredentialsQueryHandler_GetUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> q = em.createQuery(jpql, User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandler_GetAllLocales {

    public static TypedQuery<Locale> getAllActiveLocalesQueryHandler_GetAllLocales(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler_Query {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQueryHandler_Query(EntityManager em) {
        String jpql = "SELECT p FROM PageBlockType p WHERE p.IsArchived = FALSE ORDER BY p.Name, p.PageBlockTypeId";
        TypedQuery<PageBlockType> q = em.createQuery(jpql, PageBlockType.class);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "p.PageBlockTemplates");
        return q;
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.jpql | JpqlQuery
```
SELECT p FROM PageBlockType p WHERE p.IsArchived = FALSE ORDER BY p.Name, p.PageBlockTypeId
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutesQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT d FROM PageDirectory d ORDER BY d.PageDirectoryId";
        TypedQuery<PageDirectory> q = em.createQuery(jpql, PageDirectory.class);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "d.AccessRules");
        q.setHint("eclipselink.batch", "d.PageDirectoryLocales");
        return q;
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d ORDER BY d.PageDirectoryId
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync {

    public static Query getAllPageGroupMicroSummariesQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler_ExecuteAsync {

    public static Query getAllPageGroupSummariesQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT g, c, (SELECT COUNT(i.PageId) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT g, c, (SELECT COUNT(i.PageId) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync(EntityManager em, int query_PageId) {
        String jpql = "SELECT i FROM Page i WHERE i.PageId = :query_PageId";
        TypedQuery<Page> q = em.createQuery(jpql, Page.class);
        q.setParameter("query_PageId", query_PageId);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "i.AccessRules");
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT i FROM Page i WHERE i.PageId = :query_PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules(EntityManager em, int dbPage_PageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectoryClosure d JOIN FETCH d.AncestorPageDirectory a LEFT JOIN FETCH a.PageDirectoryPath WHERE d.DescendantPageDirectoryId = :dbPage_PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId";
        TypedQuery<PageDirectoryClosure> q = em.createQuery(jpql, PageDirectoryClosure.class);
        q.setParameter("dbPage_PageDirectoryId", dbPage_PageDirectoryId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d JOIN FETCH d.AncestorPageDirectory a LEFT JOIN FETCH a.PageDirectoryPath WHERE d.DescendantPageDirectoryId = :dbPage_PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync {

    public static TypedQuery<PageVersion> getPageDetailsByIdQueryHandler_GetPageVersionByIdAsync(EntityManager em, int id) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset i LEFT JOIN FETCH i.Creator WHERE t.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> q = em.createQuery(jpql, PageVersion.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset i LEFT JOIN FETCH i.Creator WHERE t.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync(EntityManager em, int query_PageDirectoryId) {
        String jpql = "SELECT i FROM PageDirectory i WHERE i.PageDirectoryId = :query_PageDirectoryId";
        TypedQuery<PageDirectory> q = em.createQuery(jpql, PageDirectory.class);
        q.setParameter("query_PageDirectoryId", query_PageDirectoryId);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "i.AccessRules");
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT i FROM PageDirectory i WHERE i.PageDirectoryId = :query_PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules(EntityManager em, int dbPageDirectory_PageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectoryClosure d JOIN FETCH d.AncestorPageDirectory a LEFT JOIN FETCH a.PageDirectoryPath WHERE d.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId";
        TypedQuery<PageDirectoryClosure> q = em.createQuery(jpql, PageDirectoryClosure.class);
        q.setParameter("dbPageDirectory_PageDirectoryId", dbPageDirectory_PageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d JOIN FETCH d.AncestorPageDirectory a LEFT JOIN FETCH a.PageDirectoryPath WHERE d.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync {

    public static Query getPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync(EntityManager em, Collection<Integer> query_PageDirectoryIds) {
        String jpql = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :query_PageDirectoryIds";
        List<Integer> ids = new ArrayList<>();
        if (query_PageDirectoryIds != null) {
            ids.addAll(query_PageDirectoryIds);
        }
        if (ids.isEmpty()) {
            // An empty list matches no row in EF Core; IN (NULL) matches no row either.
            ids.add(null);
        }
        Query q = em.createQuery(jpql);
        q.setParameter("query_PageDirectoryIds", ids);
        return q;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :query_PageDirectoryIds
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler_ExecuteAsync {

    public static Query getPageDirectoryTreeQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT c, d, (SELECT COUNT(p.PageId) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId) FROM PageDirectory d JOIN d.Creator c";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT c, d, (SELECT COUNT(p.PageId) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId) FROM PageDirectory d JOIN d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync(EntityManager em, int query_PageVersionId) {
        String jpql = "SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId = :query_PageVersionId";
        TypedQuery<PageVersionBlock> q = em.createQuery(jpql, PageVersionBlock.class);
        q.setParameter("query_PageVersionId", query_PageVersionId);
        return q;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId = :query_PageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync {

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryHandler_QueryPageAsync(EntityManager em, int query_PageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t WHERE t.IsArchived = FALSE AND v.PageId = :query_PageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> q = em.createQuery(jpql, PageVersion.class);
        q.setParameter("query_PageId", query_PageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t WHERE t.IsArchived = FALSE AND v.PageId = :query_PageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync(EntityManager em, int page_PageVersionId) {
        String jpql = "SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId = :page_PageVersionId";
        TypedQuery<PageVersionBlock> q = em.createQuery(jpql, PageVersionBlock.class);
        q.setParameter("page_PageVersionId", page_PageVersionId);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId = :page_PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;

public class GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync(EntityManager em, Collection<Integer> versionIds) {
        String jpql = "SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId IN :versionIds";
        List<Integer> ids = new ArrayList<>();
        if (versionIds != null) {
            ids.addAll(versionIds);
        }
        if (ids.isEmpty()) {
            // An empty list matches no row in EF Core; IN (NULL) matches no row either.
            ids.add(null);
        }
        TypedQuery<PageVersionBlock> q = em.createQuery(jpql, PageVersionBlock.class);
        q.setParameter("versionIds", ids);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler_QueryPageAsync {

    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQueryHandler_QueryPageAsync(EntityManager em, int query_PageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :query_PageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> q = em.createQuery(jpql, PageVersion.class);
        q.setParameter("query_PageId", query_PageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :query_PageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetPagesAsync {

    public static TypedQuery<Page> getPageRouteLookupQueryHandler_GetPagesAsync(EntityManager em) {
        String jpql = "SELECT p FROM Page p ORDER BY p.PageId";
        TypedQuery<Page> q = em.createQuery(jpql, Page.class);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "p.AccessRules");
        return q;
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.jpql | JpqlQuery
```
SELECT p FROM Page p ORDER BY p.PageId
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageVersionsAsync {

    public static Query getPageRouteLookupQueryHandler_GetPageVersionsAsync(EntityManager em) {
        String jpql = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync {

    public static Query getPageRouteLookupQueryHandler_GetPageTemplatesAsync(EntityManager em) {
        String jpql = "SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT s FROM PageTemplateRegion s WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END, CASE WHEN EXISTS (SELECT s2 FROM PageTemplateRegion s2 WHERE s2.PageTemplateId = t.PageTemplateId AND s2.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.IsArchived = FALSE";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.jpql | JpqlQuery
```
SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT s FROM PageTemplateRegion s WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END, CASE WHEN EXISTS (SELECT s2 FROM PageTemplateRegion s2 WHERE s2.PageTemplateId = t.PageTemplateId AND s2.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.IsArchived = FALSE
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetAccessRulesAsync {

    public static TypedQuery<PageAccessRule> getPageRouteLookupQueryHandler_GetAccessRulesAsync(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;

public class GetPageSummariesByIdRangeQueryHandler_QueryPages {

    public static TypedQuery<Page> getPageSummariesByIdRangeQueryHandler_QueryPages(EntityManager em, short publishStatusQueryId, Collection<Integer> query_PageIds) {
        String jpql = "SELECT pg FROM PagePublishStatusQuery p JOIN p.Page pg WHERE p.PublishStatusQueryId = :publishStatusQueryId AND p.PageVersion.PageTemplate.IsArchived = FALSE AND p.PageId IN :query_PageIds";
        List<Integer> ids = new ArrayList<>();
        if (query_PageIds != null) {
            ids.addAll(query_PageIds);
        }
        if (ids.isEmpty()) {
            // An empty list matches no row in EF Core; IN (NULL) matches no row either.
            ids.add(null);
        }
        TypedQuery<Page> q = em.createQuery(jpql, Page.class);
        q.setParameter("publishStatusQueryId", publishStatusQueryId);
        q.setParameter("query_PageIds", ids);
        return q;
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.jpql | JpqlQuery
```
SELECT pg FROM PagePublishStatusQuery p JOIN p.Page pg WHERE p.PublishStatusQueryId = :publishStatusQueryId AND p.PageVersion.PageTemplate.IsArchived = FALSE AND p.PageId IN :query_PageIds
```

FILE: GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsByIdQueryHandler_ExecuteAsync(EntityManager em, int query_PageTemplateId) {
        String jpql = "SELECT l FROM PageTemplate l WHERE l.PageTemplateId = :query_PageTemplateId";
        TypedQuery<PageTemplate> q = em.createQuery(jpql, PageTemplate.class);
        q.setParameter("query_PageTemplateId", query_PageTemplateId);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "l.PageTemplateRegions");
        return q;
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT l FROM PageTemplate l WHERE l.PageTemplateId = :query_PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync {

    public static Query getPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync(EntityManager em, Collection<Integer> query_PageVersionBlockIds) {
        String jpql = "SELECT m.PageVersionBlockId, v.PageId, v.Title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN TRUE ELSE FALSE END FROM PageVersionBlock m JOIN m.PageVersion v WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionBlockId IN :query_PageVersionBlockIds";
        List<Integer> ids = new ArrayList<>();
        if (query_PageVersionBlockIds != null) {
            ids.addAll(query_PageVersionBlockIds);
        }
        if (ids.isEmpty()) {
            // An empty list matches no row in EF Core; IN (NULL) matches no row either.
            ids.add(null);
        }
        Query query = em.createQuery(jpql);
        query.setParameter("query_PageVersionBlockIds", ids);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId, v.PageId, v.Title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN TRUE ELSE FALSE END FROM PageVersionBlock m JOIN m.PageVersion v WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionBlockId IN :query_PageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync {

    public static Query getPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync(EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId";
        Query q = em.createQuery(jpql);
        q.setParameter("pageVersionBlockId", pageVersionBlockId);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds {

    public static Query getPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds(EntityManager em, int pageVersionBlock_PageVersionId, int pageVersionBlock_PageTemplateRegionId) {
        String jpql = "SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId = :pageVersionBlock_PageVersionId AND m.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId ORDER BY m.Ordering";
        Query q = em.createQuery(jpql);
        q.setParameter("pageVersionBlock_PageVersionId", pageVersionBlock_PageVersionId);
        q.setParameter("pageVersionBlock_PageTemplateRegionId", pageVersionBlock_PageTemplateRegionId);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionId = :pageVersionBlock_PageVersionId AND m.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId ORDER BY m.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync {

    public static Query getPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync(EntityManager em, Collection<Integer> query_PageVersionIds) {
        String jpql = "SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.PageVersionId IN :query_PageVersionIds";
        List<Integer> ids = new ArrayList<>();
        if (query_PageVersionIds != null) {
            ids.addAll(query_PageVersionIds);
        }
        if (ids.isEmpty()) {
            // An empty list matches no row in EF Core; IN (NULL) matches no row either.
            ids.add(null);
        }
        Query query = em.createQuery(jpql);
        query.setParameter("query_PageVersionIds", ids);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.PageVersionId IN :query_PageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler_Query {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQueryHandler_Query(EntityManager em, int id) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> q = em.createQuery(jpql, PageVersion.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync {

    public static TypedQuery<Role> getRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync(EntityManager em) {
        String jpql = "SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.jpql | JpqlQuery
```
SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync {

    public static Query getUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int userId) {
        String jpql = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";
        Query q = em.createQuery(jpql);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int query_Id) {
        String jpql = "SELECT i FROM Page i WHERE i.PageId = :query_Id";
        TypedQuery<Page> q = em.createQuery(jpql, Page.class);
        q.setParameter("query_Id", query_Id);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "i.AccessRules");
        return q;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT i FROM Page i WHERE i.PageId = :query_Id
```

FILE: GetUpdatePageCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<Page> getUpdatePageCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int query_Id) {
        String jpql = "SELECT i FROM Page i WHERE i.PageId = :query_Id";
        TypedQuery<Page> q = em.createQuery(jpql, Page.class);
        q.setParameter("query_Id", query_Id);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "i.PageTags");
        return q;
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT i FROM Page i WHERE i.PageId = :query_Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int query_Id) {
        String jpql = "SELECT i FROM PageDirectory i WHERE i.PageDirectoryId = :query_Id";
        TypedQuery<PageDirectory> q = em.createQuery(jpql, PageDirectory.class);
        q.setParameter("query_Id", query_Id);
        q.setHint("eclipselink.batch.type", "IN");
        q.setHint("eclipselink.batch", "i.AccessRules");
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT i FROM PageDirectory i WHERE i.PageDirectoryId = :query_Id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int query_Id) {
        String jpql = "SELECT i FROM PageDirectory i WHERE i.PageDirectoryId = :query_Id";
        TypedQuery<PageDirectory> q = em.createQuery(jpql, PageDirectory.class);
        q.setParameter("query_Id", query_Id);
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT i FROM PageDirectory i WHERE i.PageDirectoryId = :query_Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync {

    public static Query getUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int query_Id, int draft) {
        String jpql = "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = FALSE THEN TRUE ELSE FALSE END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :query_Id AND v.WorkFlowStatusId = :draft";
        Query q = em.createQuery(jpql);
        q.setParameter("query_Id", query_Id);
        q.setParameter("draft", draft);
        return q;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = FALSE THEN TRUE ELSE FALSE END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :query_Id AND v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync {

    public static Query getUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int query_Id) {
        String jpql = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :query_Id";
        Query q = em.createQuery(jpql);
        q.setParameter("query_Id", query_Id);
        return q;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :query_Id
```

FILE: GetUpdateUserCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<User> getUpdateUserCommandByIdQueryHandler_ExecuteAsync(EntityManager em, int query_Id) {
        String jpql = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :query_Id";
        TypedQuery<User> q = em.createQuery(jpql, User.class);
        q.setParameter("query_Id", query_Id);
        return q;
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :query_Id
```

FILE: GetUserDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<User> getUserDetailsByIdQueryHandler_ExecuteAsync(EntityManager em, int query_UserId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :query_UserId";
        TypedQuery<User> q = em.createQuery(jpql, User.class);
        q.setParameter("query_UserId", query_UserId);
        return q;
    }
}
```

FILE: GetUserDetailsByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :query_UserId
```

FILE: GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync {

    public static TypedQuery<User> getUserMicroSummaryByEmailQueryHandler_ExecuteAsync(EntityManager em, String query_UserAreaCode, String email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :query_UserAreaCode AND u.Email = :email";
        TypedQuery<User> q = em.createQuery(jpql, User.class);
        q.setParameter("query_UserAreaCode", query_UserAreaCode);
        q.setParameter("email", email);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :query_UserAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler_Query {

    public static TypedQuery<User> getUserMicroSummaryByIdQueryHandler_Query(EntityManager em, int query_UserId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :query_UserId";
        TypedQuery<User> q = em.createQuery(jpql, User.class);
        q.setParameter("query_UserId", query_UserId);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :query_UserId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync {

    public static TypedQuery<User> getUserMicroSummaryByUsernameQueryHandler_ExecuteAsync(EntityManager em, String query_UserAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :query_UserAreaCode AND u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> q = em.createQuery(jpql, User.class);
        q.setParameter("query_UserAreaCode", query_UserAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :query_UserAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler_ExecuteAsync {

    public static TypedQuery<User> getUserSummaryByIdQueryHandler_ExecuteAsync(EntityManager em, int query_UserId) {
        String jpql = "SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :query_UserId";
        TypedQuery<User> q = em.createQuery(jpql, User.class);
        q.setParameter("query_UserId", query_UserId);
        return q;
    }
}
```

FILE: GetUserSummaryByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :query_UserId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync {

    public static Query validateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync(EntityManager em, int userId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :userId";
        Query q = em.createQuery(jpql);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface carrying the user's e-mail address - ignored, not used and not repeated here.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date, model name) - ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is unverified against EclipseLink 5.0.0 and SQL Server.",
    "Package: every class is in `package Shop;` as the task text writes it literally, although the input namespaces are Cofoundry.Domain.Data / Cofoundry.Domain.Internal / Cofoundry.Domain.",
    "Query names: the input has no single unique name per query, so each query file is named `<HandlerClass>_<C# method that holds the query>`; the static method has the same name with a lower-case first letter and the .jpql file has the class name.",
    "Parameter names follow EF Core 10 naming: a captured local keeps its name (`userAreaCode`, `id`, `pageVersionId`, `draft`, `versionIds`), a captured member access joins with an underscore (`query.PageId` -> `query_PageId`, `dbPage.PageDirectoryId` -> `dbPage_PageDirectoryId`). Parameters are ordered by first appearance in the LINQ query.",
    "Only queries that are live code in the input are translated. Queries that exist only as commented-out lines are not: GetPageRegionDetailsByPageVersionId.GetRegionsAsync, the PagePublishStatusQueries branches of GetPageRenderDetailsById / GetPageRenderSummaryById, GetPageRenderDetailsByIdRange.GetPagesAsync, the page count in GetPageTemplateDetailsById, GetCustomTemplate.",
    "GetPageVersionBlockRenderDetailsById: QueryBlock is never executed alone and is folded into the ExecuteAsync projection query.",
    "WorkFlowStatus is not in the input; Draft = 1 and Published = 4 are assumed and inlined as constants where the source uses the enum constant inside the lambda.",
    "CreateAuditableMappingHelper / UpdateAuditableMappingHelper and MapCofoundryContent are not in the input; assumed to map Creator via CreatorId, Updater via UpdaterId, and to apply the shown *Map configurations. SettingMap and RewriteRuleMap have no source and are not translated.",
    "CofoundryDbContext.cs and the *Map.cs files have no Java file of their own; their content is folded into the entity annotations (the caller builds the persistence unit).",
    "Non-mapped helper methods of the entities (GetId, IsEnabled, CanSignIn, GetUniqueCode, IsAnonymousRole, ...) are omitted.",
    "Entities use field access with fields spelled exactly like the C# properties (PascalCase), so JPQL paths use those names; getters/setters are getX/setX.",
    "Each foreign key is mapped twice as in EF: the scalar column is the writable basic attribute, the navigation is a read-only @ManyToOne/@OneToOne on the same column.",
    "Composite keys use @IdClass with a public static nested class `PrimaryKey` inside the entity file.",
    "Columns that are nullable in the DDL but non-nullable in C# use wrapper types: User.IsSystemAccount (Boolean), PageDirectory.AccessRuleViolationActionId (Integer). PageVersion.MetaDescription follows the DDL (nullable).",
    "Table User is a T-SQL reserved word and is mapped as a delimited identifier (\"User\"); EclipseLink then also delimits the schema, which relies on QUOTED_IDENTIFIER ON as stated.",
    "EclipseLink right-trims CHAR columns, EF Core does not; @Converter classes FixedChar1/3/6Converter pad char(n) attributes back to full length. UserArea.UserAreaCode is an @Id and is left unconverted, so it would come back trimmed if a code were shorter than 3 characters.",
    "datetime2 maps to java.time.LocalDateTime; IsUtc() only sets DateTimeKind and has no counterpart.",
    "With weaving off, EclipseLink loads to-one references eagerly (FetchType.LAZY is declared but reverted); collections stay lazy.",
    "Include of a to-one navigation is a JOIN FETCH / LEFT JOIN FETCH (nested ones via EclipseLink's aliased fetch joins). Include of a root-level collection is an eclipselink.batch hint (type IN) rather than a collection JOIN FETCH, so each root is returned once as in EF. Nested collection includes (AncestorPageDirectory.AccessRules, Page.PageTags, PageTemplate.PageTemplateRegions) are loaded lazily on access.",
    "Where EF adds key ordering for a collection Include, the primary key is added to ORDER BY as tie-breaker (or as the only ordering for unordered queries) to reproduce EF's row order.",
    "FirstOrDefault is setMaxResults(1); SingleOrDefault sets no limit (EF would throw on more than one row).",
    "GetPageVersionSummariesByPageId.Query is returned without paging; ToPagedResultAsync paging is left to the caller (setFirstResult/setMaxResults).",
    "Projections return Object[] rows in the order of the C# initializer; a single-column projection returns the scalar. Client-side values (definition.Name, definition.EntityDefinitionCode) are not part of the query. Counts come back as Long, boolean expressions as CASE ... THEN TRUE ELSE FALSE END.",
    "ORDER BY on a boolean expression is written as CASE WHEN ... THEN 1 ELSE 0 END DESC, relying on EclipseLink accepting scalar expressions in ORDER BY; scalar and EXISTS subqueries in the SELECT clause rely on EclipseLink's JPQL support for them.",
    "Collection parameters are java.util.Collection<Integer>; a null or empty collection is bound as a single NULL so that IN matches no row, as an empty list does in EF Core.",
    "GetRoleCodesAsync: ToDictionaryAsync runs client-side, so the query returns whole Role entities. GetPageSummariesByIdRange: the Includes are dropped because the query projects p.Page.",
    "EF's rewrite of `column == null-valued parameter` to IS NULL is not reproduced; the handlers guard against null before these queries run.",
    "AsNoTracking and HasTrigger have no effect on the returned rows and have no counterpart; no native SQL was needed, so there is no SqlQuery file."
  ]
}
```