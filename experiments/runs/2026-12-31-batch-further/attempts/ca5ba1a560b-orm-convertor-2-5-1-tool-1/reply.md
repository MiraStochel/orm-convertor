FILE: EmailDomain.java | JavaEntity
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
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "Name", length = 255, nullable = false, columnDefinition = "nvarchar(255)")
    private String Name;

    @Column(name = "NameHash", length = 32, nullable = false)
    private byte[] NameHash;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users = new ArrayList<>();

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        this.EmailDomainId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public byte[] getNameHash() {
        return NameHash;
    }

    public void setNameHash(byte[] value) {
        this.NameHash = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public List<User> getUsers() {
        return Users;
    }

    public void setUsers(List<User> value) {
        this.Users = value;
    }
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
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", nullable = false, insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", nullable = false, insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public static class ImageAssetGroupItemId implements Serializable {
        private Integer ImageAssetId;
        private Integer ImageAssetGroupId;

        public ImageAssetGroupItemId() {
        }

        public ImageAssetGroupItemId(Integer ImageAssetId, Integer ImageAssetGroupId) {
            this.ImageAssetId = ImageAssetId;
            this.ImageAssetGroupId = ImageAssetGroupId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ImageAssetGroupItemId other
                && Objects.equals(ImageAssetId, other.ImageAssetId)
                && Objects.equals(ImageAssetGroupId, other.ImageAssetGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, ImageAssetGroupId);
        }
    }

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        this.ImageAssetId = value;
    }

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        this.ImageAssetGroupId = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        this.Ordering = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        this.ImageAsset = value;
    }

    public ImageAssetGroup getImageAssetGroup() {
        return ImageAssetGroup;
    }

    public void setImageAssetGroup(ImageAssetGroup value) {
        this.ImageAssetGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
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
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "GroupName", length = 64, nullable = false, columnDefinition = "nvarchar(64)")
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId", nullable = true, insertable = false, updatable = false)
    private Integer ParentImageAssetGroupId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", nullable = true)
    private ImageAssetGroup ParentImageAssetGroup;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        this.ImageAssetGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        this.GroupName = value;
    }

    public Integer getParentImageAssetGroupId() {
        return ParentImageAssetGroupId;
    }

    public void setParentImageAssetGroupId(Integer value) {
        this.ParentImageAssetGroupId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public ImageAssetGroup getParentImageAssetGroup() {
        return ParentImageAssetGroup;
    }

    public void setParentImageAssetGroup(ImageAssetGroup value) {
        this.ParentImageAssetGroup = value;
    }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() {
        return ImageAssetGroupItems;
    }

    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) {
        this.ImageAssetGroupItems = value;
    }

    public List<ImageAssetGroup> getChildImageAssetGroups() {
        return ChildImageAssetGroups;
    }

    public void setChildImageAssetGroups(List<ImageAssetGroup> value) {
        this.ChildImageAssetGroups = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Column(name = "FileName", length = 130, nullable = false, columnDefinition = "nvarchar(130)")
    private String FileName;

    @Column(name = "FileNameOnDisk", length = 50, nullable = false)
    private String FileNameOnDisk;

    @Column(name = "Title", length = 130, nullable = false, columnDefinition = "nvarchar(130)")
    private String Title;

    @Column(name = "FileExtension", length = 30, nullable = false, columnDefinition = "nvarchar(30)")
    private String FileExtension;

    @Column(name = "VerificationToken", length = 6, nullable = false, columnDefinition = "char(6)")
    @Convert(converter = ImageAsset.FixedWidth6.class)
    private String VerificationToken;

    @Column(name = "ImageCropAnchorLocationId", nullable = true)
    private Integer DefaultAnchorLocation;

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @Column(name = "UpdateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false, insertable = false, updatable = false)
    private int UpdaterId;

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UpdaterId", referencedColumnName = "UserId", nullable = false)
    private User Updater;

    @Converter
    public static class FixedWidth6 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-6s", value);
        }
    }

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        this.ImageAssetId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public String getFileNameOnDisk() {
        return FileNameOnDisk;
    }

    public void setFileNameOnDisk(String value) {
        this.FileNameOnDisk = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public String getFileExtension() {
        return FileExtension;
    }

    public void setFileExtension(String value) {
        this.FileExtension = value;
    }

    public String getVerificationToken() {
        return VerificationToken;
    }

    public void setVerificationToken(String value) {
        this.VerificationToken = value;
    }

    public Integer getDefaultAnchorLocation() {
        return DefaultAnchorLocation;
    }

    public void setDefaultAnchorLocation(Integer value) {
        this.DefaultAnchorLocation = value;
    }

    public int getWidthInPixels() {
        return WidthInPixels;
    }

    public void setWidthInPixels(int value) {
        this.WidthInPixels = value;
    }

    public int getHeightInPixels() {
        return HeightInPixels;
    }

    public void setHeightInPixels(int value) {
        this.HeightInPixels = value;
    }

    public long getFileSizeInBytes() {
        return FileSizeInBytes;
    }

    public void setFileSizeInBytes(long value) {
        this.FileSizeInBytes = value;
    }

    public LocalDateTime getFileUpdateDate() {
        return FileUpdateDate;
    }

    public void setFileUpdateDate(LocalDateTime value) {
        this.FileUpdateDate = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public int getUpdaterId() {
        return UpdaterId;
    }

    public void setUpdaterId(int value) {
        this.UpdaterId = value;
    }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() {
        return ImageAssetGroupItems;
    }

    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) {
        this.ImageAssetGroupItems = value;
    }

    public List<ImageAssetTag> getImageAssetTags() {
        return ImageAssetTags;
    }

    public void setImageAssetTags(List<ImageAssetTag> value) {
        this.ImageAssetTags = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }

    public User getUpdater() {
        return Updater;
    }

    public void setUpdater(User value) {
        this.Updater = value;
    }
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
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", nullable = false, insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", nullable = false, insertable = false, updatable = false)
    private Tag Tag;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public static class ImageAssetTagId implements Serializable {
        private Integer ImageAssetId;
        private Integer TagId;

        public ImageAssetTagId() {
        }

        public ImageAssetTagId(Integer ImageAssetId, Integer TagId) {
            this.ImageAssetId = ImageAssetId;
            this.TagId = TagId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ImageAssetTagId other
                && Objects.equals(ImageAssetId, other.ImageAssetId)
                && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, TagId);
        }
    }

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        this.ImageAssetId = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        this.TagId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        this.ImageAsset = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        this.Tag = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "FileName", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String FileName;

    @Column(name = "Name", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String Name;

    @Column(name = "FullPath", length = 400, nullable = false, columnDefinition = "nvarchar(400)")
    private String FullPath;

    @Column(name = "CustomEntityDefinitionCode", length = 6, nullable = true, columnDefinition = "char(6)")
    @Convert(converter = PageTemplate.FixedWidth6.class)
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400, nullable = true, columnDefinition = "nvarchar(400)")
    private String CustomEntityModelType;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "Description", nullable = true, columnDefinition = "nvarchar(255)")
    private String Description;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    @Converter
    public static class FixedWidth6 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-6s", value);
        }
    }

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        this.PageTemplateId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getFullPath() {
        return FullPath;
    }

    public void setFullPath(String value) {
        this.FullPath = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        this.CustomEntityDefinitionCode = value;
    }

    public String getCustomEntityModelType() {
        return CustomEntityModelType;
    }

    public void setCustomEntityModelType(String value) {
        this.CustomEntityModelType = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        this.PageTypeId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        this.IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public List<PageTemplateRegion> getPageTemplateRegions() {
        return PageTemplateRegions;
    }

    public void setPageTemplateRegions(List<PageTemplateRegion> value) {
        this.PageTemplateRegions = value;
    }

    public List<PageVersion> getPageVersions() {
        return PageVersions;
    }

    public void setPageVersions(List<PageVersion> value) {
        this.PageVersions = value;
    }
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
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;

    @Column(name = "Name", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String Name;

    @Column(name = "PageTemplateId", nullable = false, insertable = false, updatable = false)
    private int PageTemplateId;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime UpdateDate;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", nullable = false)
    private PageTemplate PageTemplate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer value) {
        this.PageTemplateRegionId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public int getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(int value) {
        this.PageTemplateId = value;
    }

    public boolean isIsCustomEntityRegion() {
        return IsCustomEntityRegion;
    }

    public void setIsCustomEntityRegion(boolean value) {
        this.IsCustomEntityRegion = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        this.PageTemplate = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        this.PageVersionBlocks = value;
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
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "IETFLanguageTag", length = 16, nullable = false, columnDefinition = "nvarchar(16)")
    private String IETFLanguageTag;

    @Column(name = "LocaleName", length = 64, nullable = false, columnDefinition = "nvarchar(64)")
    private String LocaleName;

    @Column(name = "ParentLocaleId", nullable = true, insertable = false, updatable = false)
    private Integer ParentLocaleId;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", referencedColumnName = "LocaleId", nullable = true)
    private Locale ParentLocale;

    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales = new ArrayList<>();

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        this.LocaleId = value;
    }

    public String getIETFLanguageTag() {
        return IETFLanguageTag;
    }

    public void setIETFLanguageTag(String value) {
        this.IETFLanguageTag = value;
    }

    public String getLocaleName() {
        return LocaleName;
    }

    public void setLocaleName(String value) {
        this.LocaleName = value;
    }

    public Integer getParentLocaleId() {
        return ParentLocaleId;
    }

    public void setParentLocaleId(Integer value) {
        this.ParentLocaleId = value;
    }

    public boolean isIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        this.IsActive = value;
    }

    public Locale getParentLocale() {
        return ParentLocale;
    }

    public void setParentLocale(Locale value) {
        this.ParentLocale = value;
    }

    public List<Locale> getChildLocales() {
        return ChildLocales;
    }

    public void setChildLocales(List<Locale> value) {
        this.ChildLocales = value;
    }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "UrlPath", length = 200, nullable = false, columnDefinition = "nvarchar(200)")
    private String UrlPath;

    @Column(name = "CustomEntityDefinitionCode", length = 6, nullable = true, columnDefinition = "char(6)")
    @Convert(converter = Page.FixedWidth6.class)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", length = 1, nullable = false, columnDefinition = "char(1)")
    @Convert(converter = Page.FixedWidth1.class)
    private String PublishStatusCode;

    @Column(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private int PageDirectoryId;

    @Column(name = "LocaleId", nullable = true, insertable = false, updatable = false)
    private Integer LocaleId;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "PublishDate", secondPrecision = 7, nullable = true)
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate", secondPrecision = 7, nullable = true)
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, nullable = true, insertable = false, updatable = false, columnDefinition = "char(3)")
    @Convert(converter = Page.FixedWidth3.class)
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", nullable = false)
    private PageDirectory PageDirectory;

    @ManyToOne
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", nullable = true)
    private Locale Locale;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", nullable = true)
    private UserArea UserAreaForSignInRedirect;

    @OneToMany(mappedBy = "Page")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageVersion> PageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    @Converter
    public static class FixedWidth1 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-1s", value);
        }
    }

    @Converter
    public static class FixedWidth3 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-3s", value);
        }
    }

    @Converter
    public static class FixedWidth6 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-6s", value);
        }
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        this.UrlPath = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        this.CustomEntityDefinitionCode = value;
    }

    public String getPublishStatusCode() {
        return PublishStatusCode;
    }

    public void setPublishStatusCode(String value) {
        this.PublishStatusCode = value;
    }

    public int getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(int value) {
        this.PageDirectoryId = value;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        this.LocaleId = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        this.PageTypeId = value;
    }

    public LocalDateTime getPublishDate() {
        return PublishDate;
    }

    public void setPublishDate(LocalDateTime value) {
        this.PublishDate = value;
    }

    public LocalDateTime getLastPublishDate() {
        return LastPublishDate;
    }

    public void setLastPublishDate(LocalDateTime value) {
        this.LastPublishDate = value;
    }

    public int getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(int value) {
        this.AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        this.UserAreaCodeForSignInRedirect = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        this.Locale = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        this.UserAreaForSignInRedirect = value;
    }

    public List<PageGroupItem> getPageGroupItems() {
        return PageGroupItems;
    }

    public void setPageGroupItems(List<PageGroupItem> value) {
        this.PageGroupItems = value;
    }

    public List<PageTag> getPageTags() {
        return PageTags;
    }

    public void setPageTags(List<PageTag> value) {
        this.PageTags = value;
    }

    public List<PageVersion> getPageVersions() {
        return PageVersions;
    }

    public void setPageVersions(List<PageVersion> value) {
        this.PageVersions = value;
    }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() {
        return PagePublishStatusQueries;
    }

    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) {
        this.PagePublishStatusQueries = value;
    }

    public List<PageAccessRule> getAccessRules() {
        return AccessRules;
    }

    public void setAccessRules(List<PageAccessRule> value) {
        this.AccessRules = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer PageAccessRuleId;

    @Column(name = "UserAreaCode", length = 3, nullable = false, insertable = false, updatable = false, columnDefinition = "char(3)")
    @Convert(converter = PageAccessRule.FixedWidth3.class)
    private String UserAreaCode;

    @Column(name = "PageId", nullable = false, insertable = false, updatable = false)
    private int PageId;

    @Column(name = "RoleId", nullable = true, insertable = false, updatable = false)
    private Integer RoleId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", nullable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", nullable = false)
    private UserArea UserArea;

    @ManyToOne
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", nullable = true)
    private Role Role;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    @Converter
    public static class FixedWidth3 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-3s", value);
        }
    }

    public Integer getPageAccessRuleId() {
        return PageAccessRuleId;
    }

    public void setPageAccessRuleId(Integer value) {
        this.PageAccessRuleId = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public int getPageId() {
        return PageId;
    }

    public void setPageId(int value) {
        this.PageId = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "Name", length = 200, nullable = true, columnDefinition = "nvarchar(200)")
    private String Name;

    @Column(name = "UrlPath", length = 200, nullable = false, columnDefinition = "nvarchar(200)")
    private String UrlPath;

    @Column(name = "ParentPageDirectoryId", nullable = true, insertable = false, updatable = false)
    private Integer ParentPageDirectoryId;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, nullable = true, insertable = false, updatable = false, columnDefinition = "char(3)")
    @Convert(converter = PageDirectory.FixedWidth3.class)
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", referencedColumnName = "PageDirectoryId", nullable = true)
    private PageDirectory ParentPageDirectory;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", nullable = true)
    private UserArea UserAreaForSignInRedirect;

    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory")
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    @Converter
    public static class FixedWidth3 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-3s", value);
        }
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        this.PageDirectoryId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        this.UrlPath = value;
    }

    public Integer getParentPageDirectoryId() {
        return ParentPageDirectoryId;
    }

    public void setParentPageDirectoryId(Integer value) {
        this.ParentPageDirectoryId = value;
    }

    public int getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(int value) {
        this.AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        this.UserAreaCodeForSignInRedirect = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getParentPageDirectory() {
        return ParentPageDirectory;
    }

    public void setParentPageDirectory(PageDirectory value) {
        this.ParentPageDirectory = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        this.UserAreaForSignInRedirect = value;
    }

    public List<Page> getPages() {
        return Pages;
    }

    public void setPages(List<Page> value) {
        this.Pages = value;
    }

    public List<PageDirectory> getChildPageDirectories() {
        return ChildPageDirectories;
    }

    public void setChildPageDirectories(List<PageDirectory> value) {
        this.ChildPageDirectories = value;
    }

    public List<PageDirectoryLocale> getPageDirectoryLocales() {
        return PageDirectoryLocales;
    }

    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) {
        this.PageDirectoryLocales = value;
    }

    public List<PageDirectoryAccessRule> getAccessRules() {
        return AccessRules;
    }

    public void setAccessRules(List<PageDirectoryAccessRule> value) {
        this.AccessRules = value;
    }

    public List<PageDirectoryClosure> getAncestorPageDirectories() {
        return AncestorPageDirectories;
    }

    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) {
        this.AncestorPageDirectories = value;
    }

    public List<PageDirectoryClosure> getDescendantPageDirectories() {
        return DescendantPageDirectories;
    }

    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) {
        this.DescendantPageDirectories = value;
    }

    public PageDirectoryPath getPageDirectoryPath() {
        return PageDirectoryPath;
    }

    public void setPageDirectoryPath(PageDirectoryPath value) {
        this.PageDirectoryPath = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "FullUrlPath", nullable = false, columnDefinition = "nvarchar(255)")
    private String FullUrlPath;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", nullable = false, unique = true)
    private PageDirectory PageDirectory;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        this.PageDirectoryId = value;
    }

    public String getFullUrlPath() {
        return FullUrlPath;
    }

    public void setFullUrlPath(String value) {
        this.FullUrlPath = value;
    }

    public int getDepth() {
        return Depth;
    }

    public void setDepth(int value) {
        this.Depth = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }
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
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId")
    private Integer AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private Integer DescendantPageDirectoryId;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    @ManyToOne(optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", referencedColumnName = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @ManyToOne(optional = false)
    @JoinColumn(name = "DescendantPageDirectoryId", referencedColumnName = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    public static class PageDirectoryClosureId implements Serializable {
        private Integer AncestorPageDirectoryId;
        private Integer DescendantPageDirectoryId;

        public PageDirectoryClosureId() {
        }

        public PageDirectoryClosureId(Integer AncestorPageDirectoryId, Integer DescendantPageDirectoryId) {
            this.AncestorPageDirectoryId = AncestorPageDirectoryId;
            this.DescendantPageDirectoryId = DescendantPageDirectoryId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageDirectoryClosureId other
                && Objects.equals(AncestorPageDirectoryId, other.AncestorPageDirectoryId)
                && Objects.equals(DescendantPageDirectoryId, other.DescendantPageDirectoryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
        }
    }

    public Integer getAncestorPageDirectoryId() {
        return AncestorPageDirectoryId;
    }

    public void setAncestorPageDirectoryId(Integer value) {
        this.AncestorPageDirectoryId = value;
    }

    public Integer getDescendantPageDirectoryId() {
        return DescendantPageDirectoryId;
    }

    public void setDescendantPageDirectoryId(Integer value) {
        this.DescendantPageDirectoryId = value;
    }

    public int getDistance() {
        return Distance;
    }

    public void setDistance(int value) {
        this.Distance = value;
    }

    public PageDirectory getAncestorPageDirectory() {
        return AncestorPageDirectory;
    }

    public void setAncestorPageDirectory(PageDirectory value) {
        this.AncestorPageDirectory = value;
    }

    public PageDirectory getDescendantPageDirectory() {
        return DescendantPageDirectory;
    }

    public void setDescendantPageDirectory(PageDirectory value) {
        this.DescendantPageDirectory = value;
    }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer PageDirectoryAccessRuleId;

    @Column(name = "UserAreaCode", length = 3, nullable = false, insertable = false, updatable = false, columnDefinition = "char(3)")
    @Convert(converter = PageDirectoryAccessRule.FixedWidth3.class)
    private String UserAreaCode;

    @Column(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private int PageDirectoryId;

    @Column(name = "RoleId", nullable = true, insertable = false, updatable = false)
    private Integer RoleId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", nullable = false)
    private PageDirectory PageDirectory;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", nullable = false)
    private UserArea UserArea;

    @ManyToOne
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", nullable = true)
    private Role Role;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    @Converter
    public static class FixedWidth3 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-3s", value);
        }
    }

    public Integer getPageDirectoryAccessRuleId() {
        return PageDirectoryAccessRuleId;
    }

    public void setPageDirectoryAccessRuleId(Integer value) {
        this.PageDirectoryAccessRuleId = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public int getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(int value) {
        this.PageDirectoryId = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private Integer PageDirectoryLocaleId;

    @Column(name = "UrlPath", length = 64, nullable = false, columnDefinition = "nvarchar(64)")
    private String UrlPath;

    @Column(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private int PageDirectoryId;

    @Column(name = "LocaleId", nullable = false, insertable = false, updatable = false)
    private int LocaleId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", nullable = false)
    private PageDirectory PageDirectory;

    @ManyToOne(optional = false)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", nullable = false)
    private Locale Locale;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public Integer getPageDirectoryLocaleId() {
        return PageDirectoryLocaleId;
    }

    public void setPageDirectoryLocaleId(Integer value) {
        this.PageDirectoryLocaleId = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        this.UrlPath = value;
    }

    public int getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(int value) {
        this.PageDirectoryId = value;
    }

    public int getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(int value) {
        this.LocaleId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        this.Locale = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "Name", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String Name;

    @Column(name = "FileName", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String FileName;

    @Column(name = "PageBlockTypeId", nullable = false, insertable = false, updatable = false)
    private int PageBlockTypeId;

    @Column(name = "Description", nullable = true, columnDefinition = "nvarchar(255)")
    private String Description;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", nullable = false)
    private PageBlockType PageBlockType;

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        this.PageBlockTypeTemplateId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public int getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(int value) {
        this.PageBlockTypeId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        this.PageBlockType = value;
    }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;

    @Column(name = "Name", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String Name;

    @Column(name = "FileName", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String FileName;

    @Column(name = "Description", nullable = true, columnDefinition = "nvarchar(255)")
    private String Description;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        this.PageBlockTypeId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        this.IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public List<PageBlockTypeTemplate> getPageBlockTemplates() {
        return PageBlockTemplates;
    }

    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) {
        this.PageBlockTemplates = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        this.PageVersionBlocks = value;
    }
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
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageGroupId", referencedColumnName = "PageGroupId", nullable = false, insertable = false, updatable = false)
    private PageGroup PageGroup;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public static class PageGroupItemId implements Serializable {
        private Integer PageId;
        private Integer PageGroupId;

        public PageGroupItemId() {
        }

        public PageGroupItemId(Integer PageId, Integer PageGroupId) {
            this.PageId = PageId;
            this.PageGroupId = PageGroupId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageGroupItemId other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(PageGroupId, other.PageGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PageGroupId);
        }
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        this.PageGroupId = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        this.Ordering = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public PageGroup getPageGroup() {
        return PageGroup;
    }

    public void setPageGroup(PageGroup value) {
        this.PageGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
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
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "GroupName", length = 64, nullable = false, columnDefinition = "nvarchar(64)")
    private String GroupName;

    @Column(name = "ParentPageGroupId", nullable = true, insertable = false, updatable = false)
    private Integer ParentGroupId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", referencedColumnName = "PageGroupId", nullable = true)
    private PageGroup ParentPageGroup;

    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        this.PageGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        this.GroupName = value;
    }

    public Integer getParentGroupId() {
        return ParentGroupId;
    }

    public void setParentGroupId(Integer value) {
        this.ParentGroupId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageGroup getParentPageGroup() {
        return ParentPageGroup;
    }

    public void setParentPageGroup(PageGroup value) {
        this.ParentPageGroup = value;
    }

    public List<PageGroupItem> getPageGroupItems() {
        return PageGroupItems;
    }

    public void setPageGroupItems(List<PageGroupItem> value) {
        this.PageGroupItems = value;
    }

    public List<PageGroup> getChildPageGroups() {
        return ChildPageGroups;
    }

    public void setChildPageGroups(List<PageGroup> value) {
        this.ChildPageGroups = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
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
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", nullable = false, insertable = false, updatable = false)
    private Tag Tag;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public static class PageTagId implements Serializable {
        private Integer PageId;
        private Integer TagId;

        public PageTagId() {
        }

        public PageTagId(Integer PageId, Integer TagId) {
            this.PageId = PageId;
            this.TagId = TagId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageTagId other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, TagId);
        }
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        this.TagId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        this.Tag = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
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
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer PageVersionId;

    @Column(name = "Title", length = 300, nullable = false, columnDefinition = "nvarchar(300)")
    private String Title;

    @Column(name = "MetaDescription", length = 300, nullable = false, columnDefinition = "nvarchar(300)")
    private String MetaDescription;

    @Column(name = "OpenGraphTitle", length = 300, nullable = true, columnDefinition = "nvarchar(300)")
    private String OpenGraphTitle;

    @Column(name = "PageId", nullable = false, insertable = false, updatable = false)
    private int PageId;

    @Column(name = "PageTemplateId", nullable = false, insertable = false, updatable = false)
    private int PageTemplateId;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphDescription", nullable = true, columnDefinition = "nvarchar(255)")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId", nullable = true, insertable = false, updatable = false)
    private Integer OpenGraphImageId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", nullable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", nullable = false)
    private PageTemplate PageTemplate;

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", referencedColumnName = "ImageAssetId", nullable = true)
    private ImageAsset OpenGraphImageAsset;

    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        this.PageVersionId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public String getMetaDescription() {
        return MetaDescription;
    }

    public void setMetaDescription(String value) {
        this.MetaDescription = value;
    }

    public String getOpenGraphTitle() {
        return OpenGraphTitle;
    }

    public void setOpenGraphTitle(String value) {
        this.OpenGraphTitle = value;
    }

    public int getPageId() {
        return PageId;
    }

    public void setPageId(int value) {
        this.PageId = value;
    }

    public int getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(int value) {
        this.PageTemplateId = value;
    }

    public int getDisplayVersion() {
        return DisplayVersion;
    }

    public void setDisplayVersion(int value) {
        this.DisplayVersion = value;
    }

    public int getWorkFlowStatusId() {
        return WorkFlowStatusId;
    }

    public void setWorkFlowStatusId(int value) {
        this.WorkFlowStatusId = value;
    }

    public boolean isExcludeFromSitemap() {
        return ExcludeFromSitemap;
    }

    public void setExcludeFromSitemap(boolean value) {
        this.ExcludeFromSitemap = value;
    }

    public String getOpenGraphDescription() {
        return OpenGraphDescription;
    }

    public void setOpenGraphDescription(String value) {
        this.OpenGraphDescription = value;
    }

    public Integer getOpenGraphImageId() {
        return OpenGraphImageId;
    }

    public void setOpenGraphImageId(Integer value) {
        this.OpenGraphImageId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        this.PageTemplate = value;
    }

    public ImageAsset getOpenGraphImageAsset() {
        return OpenGraphImageAsset;
    }

    public void setOpenGraphImageAsset(ImageAsset value) {
        this.OpenGraphImageAsset = value;
    }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() {
        return PagePublishStatusQueries;
    }

    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) {
        this.PagePublishStatusQueries = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        this.PageVersionBlocks = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer PageVersionBlockId;

    @Column(name = "SerializedData", nullable = false, columnDefinition = "nvarchar(255)")
    private String SerializedData;

    @Column(name = "PageVersionId", nullable = false, insertable = false, updatable = false)
    private int PageVersionId;

    @Column(name = "PageTemplateRegionId", nullable = false, insertable = false, updatable = false)
    private int PageTemplateRegionId;

    @Column(name = "PageBlockTypeId", nullable = false, insertable = false, updatable = false)
    private int PageBlockTypeId;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId", nullable = true, insertable = false, updatable = false)
    private Integer PageBlockTypeTemplateId;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private int CreatorId;

    @Column(name = "UpdateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime UpdateDate;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", nullable = false)
    private PageVersion PageVersion;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateRegionId", referencedColumnName = "PageTemplateRegionId", nullable = false)
    private PageTemplateRegion PageTemplateRegion;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", nullable = false)
    private PageBlockType PageBlockType;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", referencedColumnName = "PageBlockTypeTemplateId", nullable = true)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = false)
    private User Creator;

    public Integer getPageVersionBlockId() {
        return PageVersionBlockId;
    }

    public void setPageVersionBlockId(Integer value) {
        this.PageVersionBlockId = value;
    }

    public String getSerializedData() {
        return SerializedData;
    }

    public void setSerializedData(String value) {
        this.SerializedData = value;
    }

    public int getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(int value) {
        this.PageVersionId = value;
    }

    public int getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(int value) {
        this.PageTemplateRegionId = value;
    }

    public int getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(int value) {
        this.PageBlockTypeId = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        this.Ordering = value;
    }

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        this.PageBlockTypeTemplateId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        this.PageVersion = value;
    }

    public PageTemplateRegion getPageTemplateRegion() {
        return PageTemplateRegion;
    }

    public void setPageTemplateRegion(PageTemplateRegion value) {
        this.PageTemplateRegion = value;
    }

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        this.PageBlockType = value;
    }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() {
        return PageBlockTypeTemplate;
    }

    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) {
        this.PageBlockTypeTemplate = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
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
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false, insertable = false, updatable = false)
    private int PageVersionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", nullable = false)
    private PageVersion PageVersion;

    public static class PagePublishStatusQueryId implements Serializable {
        private Integer PageId;
        private Short PublishStatusQueryId;

        public PagePublishStatusQueryId() {
        }

        public PagePublishStatusQueryId(Integer PageId, Short PublishStatusQueryId) {
            this.PageId = PageId;
            this.PublishStatusQueryId = PublishStatusQueryId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PagePublishStatusQueryId other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(PublishStatusQueryId, other.PublishStatusQueryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PublishStatusQueryId);
        }
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public Short getPublishStatusQueryId() {
        return PublishStatusQueryId;
    }

    public void setPublishStatusQueryId(Short value) {
        this.PublishStatusQueryId = value;
    }

    public int getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(int value) {
        this.PageVersionId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        this.PageVersion = value;
    }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @Column(name = "PermissionCode", length = 6, nullable = false, columnDefinition = "char(6)")
    @Convert(converter = Permission.FixedWidth6.class)
    private String PermissionCode;

    @Column(name = "EntityDefinitionCode", length = 6, nullable = true, columnDefinition = "char(6)")
    @Convert(converter = Permission.FixedWidth6.class)
    private String EntityDefinitionCode;

    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @Converter
    public static class FixedWidth6 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-6s", value);
        }
    }

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        this.PermissionId = value;
    }

    public String getPermissionCode() {
        return PermissionCode;
    }

    public void setPermissionCode(String value) {
        this.PermissionCode = value;
    }

    public String getEntityDefinitionCode() {
        return EntityDefinitionCode;
    }

    public void setEntityDefinitionCode(String value) {
        this.EntityDefinitionCode = value;
    }

    public List<RolePermission> getRolePermissions() {
        return RolePermissions;
    }

    public void setRolePermissions(List<RolePermission> value) {
        this.RolePermissions = value;
    }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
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
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "Title", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String Title;

    @Column(name = "RoleCode", length = 3, nullable = true, columnDefinition = "char(3)")
    @Convert(converter = Role.FixedWidth3.class)
    private String RoleCode;

    @Column(name = "UserAreaCode", length = 3, nullable = false, insertable = false, updatable = false, columnDefinition = "char(3)")
    @Convert(converter = Role.FixedWidth3.class)
    private String UserAreaCode;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", nullable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    @Converter
    public static class FixedWidth3 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-3s", value);
        }
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public String getRoleCode() {
        return RoleCode;
    }

    public void setRoleCode(String value) {
        this.RoleCode = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public List<RolePermission> getRolePermissions() {
        return RolePermissions;
    }

    public void setRolePermissions(List<RolePermission> value) {
        this.RolePermissions = value;
    }

    public List<PageAccessRule> getPageAccessRules() {
        return PageAccessRules;
    }

    public void setPageAccessRules(List<PageAccessRule> value) {
        this.PageAccessRules = value;
    }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() {
        return PageDirectoryAccessRules;
    }

    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) {
        this.PageDirectoryAccessRules = value;
    }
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
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId")
    private Integer RoleId;

    @Id
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", nullable = false, insertable = false, updatable = false)
    private Role Role;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PermissionId", referencedColumnName = "PermissionId", nullable = false, insertable = false, updatable = false)
    private Permission Permission;

    public static class RolePermissionId implements Serializable {
        private Integer RoleId;
        private Integer PermissionId;

        public RolePermissionId() {
        }

        public RolePermissionId(Integer RoleId, Integer PermissionId) {
            this.RoleId = RoleId;
            this.PermissionId = PermissionId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof RolePermissionId other
                && Objects.equals(RoleId, other.RoleId)
                && Objects.equals(PermissionId, other.PermissionId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(RoleId, PermissionId);
        }
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        this.PermissionId = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public Permission getPermission() {
        return Permission;
    }

    public void setPermission(Permission value) {
        this.Permission = value;
    }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "TagText", length = 32, nullable = false, columnDefinition = "nvarchar(32)")
    private String TagText;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        this.TagId = value;
    }

    public String getTagText() {
        return TagText;
    }

    public void setTagText(String value) {
        this.TagText = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private Integer UserId;

    @Column(name = "FirstName", length = 32, nullable = true, columnDefinition = "nvarchar(32)")
    private String FirstName;

    @Column(name = "LastName", length = 32, nullable = true, columnDefinition = "nvarchar(32)")
    private String LastName;

    @Column(name = "DisplayName", length = 150, nullable = true, columnDefinition = "nvarchar(150)")
    private String DisplayName;

    @Column(name = "Email", length = 150, nullable = true, columnDefinition = "nvarchar(150)")
    private String Email;

    @Column(name = "UniqueEmail", length = 150, nullable = true, columnDefinition = "nvarchar(150)")
    private String UniqueEmail;

    @Column(name = "Username", length = 150, nullable = false, columnDefinition = "nvarchar(150)")
    private String Username;

    @Column(name = "UniqueUsername", length = 150, nullable = false, columnDefinition = "nvarchar(150)")
    private String UniqueUsername;

    @Column(name = "UserAreaCode", length = 3, nullable = false, insertable = false, updatable = false, columnDefinition = "char(3)")
    @Convert(converter = User.FixedWidth3.class)
    private String UserAreaCode;

    @Column(name = "SecurityStamp", nullable = false, columnDefinition = "nvarchar(255)")
    private String SecurityStamp;

    @Column(name = "EmailDomainId", nullable = true, insertable = false, updatable = false)
    private Integer EmailDomainId;

    @Column(name = "Password", nullable = true, columnDefinition = "nvarchar(255)")
    private String Password;

    @Column(name = "PasswordHashVersion", nullable = true)
    private Integer PasswordHashVersion;

    @Column(name = "DeletedDate", secondPrecision = 7, nullable = true)
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate", secondPrecision = 7, nullable = true)
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate", secondPrecision = 7, nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate", secondPrecision = 7, nullable = true)
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate", secondPrecision = 7, nullable = true)
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false, insertable = false, updatable = false)
    private int RoleId;

    @Column(name = "IsSystemAccount", nullable = false)
    private boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate", secondPrecision = 7, nullable = true)
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", secondPrecision = 7, nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = true, insertable = false, updatable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", referencedColumnName = "EmailDomainId", nullable = true)
    private EmailDomain EmailDomain;

    @ManyToOne(optional = false)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", nullable = false)
    private Role Role;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", nullable = false)
    private UserArea UserArea;

    @ManyToOne
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", nullable = true)
    private User Creator;

    @Converter
    public static class FixedWidth3 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-3s", value);
        }
    }

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        this.UserId = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String value) {
        this.DisplayName = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public String getUniqueEmail() {
        return UniqueEmail;
    }

    public void setUniqueEmail(String value) {
        this.UniqueEmail = value;
    }

    public String getUsername() {
        return Username;
    }

    public void setUsername(String value) {
        this.Username = value;
    }

    public String getUniqueUsername() {
        return UniqueUsername;
    }

    public void setUniqueUsername(String value) {
        this.UniqueUsername = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public String getSecurityStamp() {
        return SecurityStamp;
    }

    public void setSecurityStamp(String value) {
        this.SecurityStamp = value;
    }

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        this.EmailDomainId = value;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String value) {
        this.Password = value;
    }

    public Integer getPasswordHashVersion() {
        return PasswordHashVersion;
    }

    public void setPasswordHashVersion(Integer value) {
        this.PasswordHashVersion = value;
    }

    public LocalDateTime getDeletedDate() {
        return DeletedDate;
    }

    public void setDeletedDate(LocalDateTime value) {
        this.DeletedDate = value;
    }

    public LocalDateTime getDeactivatedDate() {
        return DeactivatedDate;
    }

    public void setDeactivatedDate(LocalDateTime value) {
        this.DeactivatedDate = value;
    }

    public LocalDateTime getLastPasswordChangeDate() {
        return LastPasswordChangeDate;
    }

    public void setLastPasswordChangeDate(LocalDateTime value) {
        this.LastPasswordChangeDate = value;
    }

    public LocalDateTime getLastSignInDate() {
        return LastSignInDate;
    }

    public void setLastSignInDate(LocalDateTime value) {
        this.LastSignInDate = value;
    }

    public LocalDateTime getPreviousSignInDate() {
        return PreviousSignInDate;
    }

    public void setPreviousSignInDate(LocalDateTime value) {
        this.PreviousSignInDate = value;
    }

    public boolean isRequirePasswordChange() {
        return RequirePasswordChange;
    }

    public void setRequirePasswordChange(boolean value) {
        this.RequirePasswordChange = value;
    }

    public int getRoleId() {
        return RoleId;
    }

    public void setRoleId(int value) {
        this.RoleId = value;
    }

    public boolean isIsSystemAccount() {
        return IsSystemAccount;
    }

    public void setIsSystemAccount(boolean value) {
        this.IsSystemAccount = value;
    }

    public LocalDateTime getAccountVerifiedDate() {
        return AccountVerifiedDate;
    }

    public void setAccountVerifiedDate(LocalDateTime value) {
        this.AccountVerifiedDate = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        this.CreatorId = value;
    }

    public EmailDomain getEmailDomain() {
        return EmailDomain;
    }

    public void setEmailDomain(EmailDomain value) {
        this.EmailDomain = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @Column(name = "Name", length = 20, nullable = false, columnDefinition = "nvarchar(20)")
    private String Name;

    @OneToMany(mappedBy = "UserArea")
    private List<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<User> getUsers() {
        return Users;
    }

    public void setUsers(List<User> value) {
        this.Users = value;
    }

    public List<PageAccessRule> getPageAccessRules() {
        return PageAccessRules;
    }

    public void setPageAccessRules(List<PageAccessRule> value) {
        this.PageAccessRules = value;
    }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() {
        return PageDirectoryAccessRules;
    }

    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) {
        this.PageDirectoryAccessRules = value;
    }
}
```

FILE: GetUserAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserAsyncQuery {
public static TypedQuery<User> getUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
    return em.createQuery("""
        select u
        from User u
        where u.UserAreaCode = :userAreaCode and (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UniqueUsername = :uniqueUsername
        """, User.class)
        .setParameter("userAreaCode", userAreaCode)
        .setParameter("uniqueUsername", uniqueUsername)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :userAreaCode and (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllLocalesQuery {
public static TypedQuery<Locale> getAllLocales(EntityManager em) {
    return em.createQuery("""
        select l
        from Locale l
        where l.IsActive = true
        order by l.LocaleName asc
        """, Locale.class);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select l
from Locale l
where l.IsActive = true
order by l.LocaleName asc
```

FILE: QueryQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class QueryQuery {
public static TypedQuery<PageBlockType> query(EntityManager em) {
    return em.createQuery("""
        select p
        from PageBlockType p
        where p.IsArchived = false
        order by p.Name asc
        """, PageBlockType.class);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select p
from PageBlockType p
where p.IsArchived = false
order by p.Name asc
```

FILE: ExecuteAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsyncQuery {
public static TypedQuery<PageDirectory> executeAsync(EntityManager em) {
    return em.createQuery("""
        select p
        from PageDirectory p
        """, PageDirectory.class);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select p
from PageDirectory p
```

FILE: ExecuteAsync02Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync02Query {
public static TypedQuery<PageGroup> executeAsync02(EntityManager em) {
    return em.createQuery("""
        select p
        from PageGroup p
        order by p.GroupName asc
        """, PageGroup.class);
}
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select p
from PageGroup p
order by p.GroupName asc
```

FILE: ExecuteAsync03Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync03Query {
public static TypedQuery<PageGroup> executeAsync03(EntityManager em) {
    return em.createQuery("""
        select p
        from PageGroup p
        order by p.GroupName asc
        """, PageGroup.class);
}
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select p
from PageGroup p
order by p.GroupName asc
```

FILE: ExecuteAsync04Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync04Query {
public static TypedQuery<PageTemplate> executeAsync04(EntityManager em) {
    return em.createQuery("""
        select p
        from PageTemplate p
        where p.IsArchived = false
        order by p.FileName asc
        """, PageTemplate.class);
}
}
```

FILE: JpqlQuery7.jpql | JpqlQuery
```jpql
select p
from PageTemplate p
where p.IsArchived = false
order by p.FileName asc
```

FILE: ExecuteAsync05Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync05Query {
public static TypedQuery<Page> executeAsync05(EntityManager em, int query_PageId) {
    return em.createQuery("""
        select p
        from Page p
        where p.PageId = :query_PageId
        """, Page.class)
        .setParameter("query_PageId", query_PageId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery8.jpql | JpqlQuery
```jpql
select p
from Page p
where p.PageId = :query_PageId
```

FILE: MapInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MapInheritedRulesQuery {
public static TypedQuery<PageDirectoryClosure> mapInheritedRules(EntityManager em, int dbPage_PageDirectoryId) {
    return em.createQuery("""
        select p
        from PageDirectoryClosure p
        where p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and (p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
        order by p.Distance desc
        """, PageDirectoryClosure.class)
        .setParameter("dbPage_PageDirectoryId", dbPage_PageDirectoryId);
}
}
```

FILE: JpqlQuery9.jpql | JpqlQuery
```jpql
select p
from PageDirectoryClosure p
where p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and (p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
order by p.Distance desc
```

FILE: GetPageVersionByIdAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionByIdAsyncQuery {
public static TypedQuery<PageVersion> getPageVersionByIdAsync(EntityManager em, int id) {
    return em.createQuery("""
        select p
        from PageVersion p
            join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :id
        order by p.CreateDate desc
        """, PageVersion.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery10.jpql | JpqlQuery
```jpql
select p
from PageVersion p
    join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :id
order by p.CreateDate desc
```

FILE: ExecuteAsync06Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync06Query {
public static TypedQuery<PageDirectory> executeAsync06(EntityManager em, int query_PageDirectoryId) {
    return em.createQuery("""
        select p
        from PageDirectory p
        where p.PageDirectoryId = :query_PageDirectoryId
        """, PageDirectory.class)
        .setParameter("query_PageDirectoryId", query_PageDirectoryId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery11.jpql | JpqlQuery
```jpql
select p
from PageDirectory p
where p.PageDirectoryId = :query_PageDirectoryId
```

FILE: MapInheritedRules02Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MapInheritedRules02Query {
public static TypedQuery<PageDirectoryClosure> mapInheritedRules02(EntityManager em, int dbPageDirectory_PageDirectoryId) {
    return em.createQuery("""
        select p
        from PageDirectoryClosure p
        where p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and p.AncestorPageDirectoryId <> p.DescendantPageDirectoryId and (p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
        order by p.Distance desc
        """, PageDirectoryClosure.class)
        .setParameter("dbPageDirectory_PageDirectoryId", dbPageDirectory_PageDirectoryId);
}
}
```

FILE: JpqlQuery12.jpql | JpqlQuery
```jpql
select p
from PageDirectoryClosure p
where p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and p.AncestorPageDirectoryId <> p.DescendantPageDirectoryId and (p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
order by p.Distance desc
```

FILE: ExecuteAsync07Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class ExecuteAsync07Query {
public static TypedQuery<PageDirectory> executeAsync07(EntityManager em, Collection<Integer> query_PageDirectoryIds) {
    return em.createQuery("""
        select p
        from PageDirectory p
        where p.PageDirectoryId in :query_PageDirectoryIds
        """, PageDirectory.class)
        .setParameter("query_PageDirectoryIds", query_PageDirectoryIds);
}
}
```

FILE: JpqlQuery13.jpql | JpqlQuery
```jpql
select p
from PageDirectory p
where p.PageDirectoryId in :query_PageDirectoryIds
```

FILE: ExecuteAsync08Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync08Query {
public static TypedQuery<PageDirectory> executeAsync08(EntityManager em) {
    return em.createQuery("""
        select p
        from PageDirectory p
        """, PageDirectory.class);
}
}
```

FILE: JpqlQuery14.jpql | JpqlQuery
```jpql
select p
from PageDirectory p
```

FILE: GetPageVersionBlocksAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionBlocksAsyncQuery {
public static TypedQuery<PageVersionBlock> getPageVersionBlocksAsync(EntityManager em, int query_PageVersionId) {
    return em.createQuery("""
        select p
        from PageVersionBlock p
            join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionId = :query_PageVersionId
        """, PageVersionBlock.class)
        .setParameter("query_PageVersionId", query_PageVersionId);
}
}
```

FILE: JpqlQuery15.jpql | JpqlQuery
```jpql
select p
from PageVersionBlock p
    join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionId = :query_PageVersionId
```

FILE: QueryPageAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class QueryPageAsyncQuery {
public static TypedQuery<PageVersion> queryPageAsync(EntityManager em, int query_PageId, int pageVersionId) {
    return em.createQuery("""
        select p
        from PageVersion p
            join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
        """, PageVersion.class)
        .setParameter("query_PageId", query_PageId)
        .setParameter("pageVersionId", pageVersionId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery16.jpql | JpqlQuery
```jpql
select p
from PageVersion p
    join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
```

FILE: GetPageBlocksAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageBlocksAsyncQuery {
public static TypedQuery<PageVersionBlock> getPageBlocksAsync(EntityManager em, int page_PageVersionId) {
    return em.createQuery("""
        select p
        from PageVersionBlock p
            join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionId = :page_PageVersionId
        """, PageVersionBlock.class)
        .setParameter("page_PageVersionId", page_PageVersionId);
}
}
```

FILE: JpqlQuery17.jpql | JpqlQuery
```jpql
select p
from PageVersionBlock p
    join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionId = :page_PageVersionId
```

FILE: GetPageBlocksAsync02Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class GetPageBlocksAsync02Query {
public static TypedQuery<PageVersionBlock> getPageBlocksAsync02(EntityManager em, Collection<Integer> versionIds) {
    return em.createQuery("""
        select p
        from PageVersionBlock p
            join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionId in :versionIds
        """, PageVersionBlock.class)
        .setParameter("versionIds", versionIds);
}
}
```

FILE: JpqlQuery18.jpql | JpqlQuery
```jpql
select p
from PageVersionBlock p
    join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionId in :versionIds
```

FILE: QueryPageAsync02Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class QueryPageAsync02Query {
public static TypedQuery<PageVersion> queryPageAsync02(EntityManager em, int query_PageId, int pageVersionId) {
    return em.createQuery("""
        select p
        from PageVersion p
            join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
        """, PageVersion.class)
        .setParameter("query_PageId", query_PageId)
        .setParameter("pageVersionId", pageVersionId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery19.jpql | JpqlQuery
```jpql
select p
from PageVersion p
    join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
```

FILE: GetPagesAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPagesAsyncQuery {
public static TypedQuery<Page> getPagesAsync(EntityManager em) {
    return em.createQuery("""
        select p
        from Page p
        """, Page.class);
}
}
```

FILE: JpqlQuery20.jpql | JpqlQuery
```jpql
select p
from Page p
```

FILE: GetPageVersionsAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionsAsyncQuery {
public static TypedQuery<PageVersion> getPageVersionsAsync(EntityManager em) {
    return em.createQuery("""
        select p
        from PageVersion p
            join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false
        """, PageVersion.class);
}
}
```

FILE: JpqlQuery21.jpql | JpqlQuery
```jpql
select p
from PageVersion p
    join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false
```

FILE: GetPageTemplatesAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplatesAsyncQuery {
public static TypedQuery<PageTemplate> getPageTemplatesAsync(EntityManager em) {
    return em.createQuery("""
        select p
        from PageTemplate p
        where p.IsArchived = false
        """, PageTemplate.class);
}
}
```

FILE: JpqlQuery22.jpql | JpqlQuery
```jpql
select p
from PageTemplate p
where p.IsArchived = false
```

FILE: GetAccessRulesAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccessRulesAsyncQuery {
public static TypedQuery<PageAccessRule> getAccessRulesAsync(EntityManager em) {
    return em.createQuery("""
        select p
        from PageAccessRule p
        order by p.UserAreaCode asc, p.RoleId asc
        """, PageAccessRule.class);
}
}
```

FILE: JpqlQuery23.jpql | JpqlQuery
```jpql
select p
from PageAccessRule p
order by p.UserAreaCode asc, p.RoleId asc
```

FILE: QueryPagesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class QueryPagesQuery {
public static TypedQuery<PagePublishStatusQuery> queryPages(EntityManager em, short publishStatusQueryId, Collection<Integer> query_PageIds) {
    return em.createQuery("""
        select p
        from PagePublishStatusQuery p
            join PageVersion p_PageVersion on p.PageVersionId = p_PageVersion.PageVersionId
            join PageTemplate p_PageVersion_PageTemplate on p_PageVersion.PageTemplateId = p_PageVersion_PageTemplate.PageTemplateId
        where p.PublishStatusQueryId = :publishStatusQueryId and p_PageVersion_PageTemplate.IsArchived = false and p.PageId in :query_PageIds
        """, PagePublishStatusQuery.class)
        .setParameter("publishStatusQueryId", publishStatusQueryId)
        .setParameter("query_PageIds", query_PageIds);
}
}
```

FILE: JpqlQuery24.jpql | JpqlQuery
```jpql
select p
from PagePublishStatusQuery p
    join PageVersion p_PageVersion on p.PageVersionId = p_PageVersion.PageVersionId
    join PageTemplate p_PageVersion_PageTemplate on p_PageVersion.PageTemplateId = p_PageVersion_PageTemplate.PageTemplateId
where p.PublishStatusQueryId = :publishStatusQueryId and p_PageVersion_PageTemplate.IsArchived = false and p.PageId in :query_PageIds
```

FILE: ExecuteAsync09Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync09Query {
public static TypedQuery<PageTemplate> executeAsync09(EntityManager em, int query_PageTemplateId) {
    return em.createQuery("""
        select p
        from PageTemplate p
        where p.PageTemplateId = :query_PageTemplateId
        """, PageTemplate.class)
        .setParameter("query_PageTemplateId", query_PageTemplateId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery25.jpql | JpqlQuery
```jpql
select p
from PageTemplate p
where p.PageTemplateId = :query_PageTemplateId
```

FILE: ExecuteAsync10Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class ExecuteAsync10Query {
public static TypedQuery<PageVersionBlock> executeAsync10(EntityManager em, Collection<Integer> query_PageVersionBlockIds) {
    return em.createQuery("""
        select p
        from PageVersionBlock p
            join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionBlockId in :query_PageVersionBlockIds
        """, PageVersionBlock.class)
        .setParameter("query_PageVersionBlockIds", query_PageVersionBlockIds);
}
}
```

FILE: JpqlQuery26.jpql | JpqlQuery
```jpql
select p
from PageVersionBlock p
    join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionBlockId in :query_PageVersionBlockIds
```

FILE: GetOrderedBlockIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetOrderedBlockIdsQuery {
public static Query getOrderedBlockIds(EntityManager em, int pageVersionBlock_PageVersionId, int pageVersionBlock_PageTemplateRegionId) {
    return em.createQuery("""
        select p.PageVersionBlockId as PageVersionBlockId
        from PageVersionBlock p
            join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and (p.PageVersionId = :pageVersionBlock_PageVersionId and p.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId)
        order by p.Ordering asc
        """)
        .setParameter("pageVersionBlock_PageVersionId", pageVersionBlock_PageVersionId)
        .setParameter("pageVersionBlock_PageTemplateRegionId", pageVersionBlock_PageTemplateRegionId);
}
}
```

FILE: JpqlQuery27.jpql | JpqlQuery
```jpql
select p.PageVersionBlockId as PageVersionBlockId
from PageVersionBlock p
    join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and (p.PageVersionId = :pageVersionBlock_PageVersionId and p.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId)
order by p.Ordering asc
```

FILE: QueryBlockQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class QueryBlockQuery {
public static TypedQuery<PageVersionBlock> queryBlock(EntityManager em, int pageVersionBlockId) {
    return em.createQuery("""
        select p
        from PageVersionBlock p
            join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionBlockId = :pageVersionBlockId
        """, PageVersionBlock.class)
        .setParameter("pageVersionBlockId", pageVersionBlockId);
}
}
```

FILE: JpqlQuery28.jpql | JpqlQuery
```jpql
select p
from PageVersionBlock p
    join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionBlockId = :pageVersionBlockId
```

FILE: ExecuteAsync11Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class ExecuteAsync11Query {
public static TypedQuery<PageVersion> executeAsync11(EntityManager em, Collection<Integer> query_PageVersionIds) {
    return em.createQuery("""
        select p
        from PageVersion p
        where p.PageVersionId in :query_PageVersionIds
        """, PageVersion.class)
        .setParameter("query_PageVersionIds", query_PageVersionIds);
}
}
```

FILE: JpqlQuery29.jpql | JpqlQuery
```jpql
select p
from PageVersion p
where p.PageVersionId in :query_PageVersionIds
```

FILE: Query02Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class Query02Query {
public static TypedQuery<PageVersion> query02(EntityManager em, int id) {
    return em.createQuery("""
        select p
        from PageVersion p
            join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :id
        order by p.CreateDate desc
        """, PageVersion.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery30.jpql | JpqlQuery
```jpql
select p
from PageVersion p
    join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :id
order by p.CreateDate desc
```

FILE: GetRoleCodesAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRoleCodesAsyncQuery {
public static TypedQuery<Role> getRoleCodesAsync(EntityManager em) {
    return em.createQuery("""
        select r
        from Role r
        where r.RoleCode is not null
        """, Role.class);
}
}
```

FILE: JpqlQuery31.jpql | JpqlQuery
```jpql
select r
from Role r
where r.RoleCode is not null
```

FILE: ExecuteAsync12Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync12Query {
public static TypedQuery<User> executeAsync12(EntityManager em, int userId) {
    return em.createQuery("""
        select u
        from User u
        where (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UserId = :userId
        """, User.class)
        .setParameter("userId", userId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery32.jpql | JpqlQuery
```jpql
select u
from User u
where (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UserId = :userId
```

FILE: ExecuteAsync13Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync13Query {
public static TypedQuery<Page> executeAsync13(EntityManager em, int query_Id) {
    return em.createQuery("""
        select p
        from Page p
        where p.PageId = :query_Id
        """, Page.class)
        .setParameter("query_Id", query_Id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery33.jpql | JpqlQuery
```jpql
select p
from Page p
where p.PageId = :query_Id
```

FILE: ExecuteAsync14Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync14Query {
public static TypedQuery<Page> executeAsync14(EntityManager em, int query_Id) {
    return em.createQuery("""
        select p
        from Page p
        where p.PageId = :query_Id
        """, Page.class)
        .setParameter("query_Id", query_Id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery34.jpql | JpqlQuery
```jpql
select p
from Page p
where p.PageId = :query_Id
```

FILE: ExecuteAsync15Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync15Query {
public static TypedQuery<PageDirectory> executeAsync15(EntityManager em, int query_Id) {
    return em.createQuery("""
        select p
        from PageDirectory p
        where p.PageDirectoryId = :query_Id
        """, PageDirectory.class)
        .setParameter("query_Id", query_Id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery35.jpql | JpqlQuery
```jpql
select p
from PageDirectory p
where p.PageDirectoryId = :query_Id
```

FILE: ExecuteAsync16Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync16Query {
public static TypedQuery<PageDirectory> executeAsync16(EntityManager em, int query_Id) {
    return em.createQuery("""
        select p
        from PageDirectory p
        where p.PageDirectoryId = :query_Id
        """, PageDirectory.class)
        .setParameter("query_Id", query_Id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery36.jpql | JpqlQuery
```jpql
select p
from PageDirectory p
where p.PageDirectoryId = :query_Id
```

FILE: ExecuteAsync17Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync17Query {
public static TypedQuery<PageVersion> executeAsync17(EntityManager em, int query_Id, int draft) {
    return em.createQuery("""
        select p
        from PageVersion p
            join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :query_Id and p.WorkFlowStatusId = :draft
        """, PageVersion.class)
        .setParameter("query_Id", query_Id)
        .setParameter("draft", draft)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery37.jpql | JpqlQuery
```jpql
select p
from PageVersion p
    join PageTemplate p_PageTemplate on p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :query_Id and p.WorkFlowStatusId = :draft
```

FILE: ExecuteAsync18Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ExecuteAsync18Query {
public static Query executeAsync18(EntityManager em, int query_Id) {
    return em.createQuery("""
        select p_PageBlockType.FileName as BlockTypeFileName
        from PageVersionBlock p
            join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p.PageVersionBlockId = :query_Id
        """)
        .setParameter("query_Id", query_Id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery38.jpql | JpqlQuery
```jpql
select p_PageBlockType.FileName as BlockTypeFileName
from PageVersionBlock p
    join PageBlockType p_PageBlockType on p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p.PageVersionBlockId = :query_Id
```

FILE: ExecuteAsync19Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync19Query {
public static TypedQuery<User> executeAsync19(EntityManager em, int query_Id) {
    return em.createQuery("""
        select u
        from User u
        where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :query_Id
        """, User.class)
        .setParameter("query_Id", query_Id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery39.jpql | JpqlQuery
```jpql
select u
from User u
where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :query_Id
```

FILE: ExecuteAsync20Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync20Query {
public static TypedQuery<User> executeAsync20(EntityManager em, int query_UserId) {
    return em.createQuery("""
        select u
        from User u
        where u.UserId = :query_UserId
        """, User.class)
        .setParameter("query_UserId", query_UserId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery40.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserId = :query_UserId
```

FILE: ExecuteAsync21Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync21Query {
public static TypedQuery<User> executeAsync21(EntityManager em, String query_UserAreaCode, String email) {
    return em.createQuery("""
        select u
        from User u
        where u.UserAreaCode = :query_UserAreaCode and u.Email = :email
        """, User.class)
        .setParameter("query_UserAreaCode", query_UserAreaCode)
        .setParameter("email", email)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery41.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :query_UserAreaCode and u.Email = :email
```

FILE: Query03Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class Query03Query {
public static TypedQuery<User> query03(EntityManager em, int query_UserId) {
    return em.createQuery("""
        select u
        from User u
        where u.UserId = :query_UserId
        """, User.class)
        .setParameter("query_UserId", query_UserId);
}
}
```

FILE: JpqlQuery42.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserId = :query_UserId
```

FILE: ExecuteAsync22Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync22Query {
public static TypedQuery<User> executeAsync22(EntityManager em, String query_UserAreaCode, String uniqueUsername) {
    return em.createQuery("""
        select u
        from User u
        where u.UserAreaCode = :query_UserAreaCode and u.UniqueUsername = :uniqueUsername
        """, User.class)
        .setParameter("query_UserAreaCode", query_UserAreaCode)
        .setParameter("uniqueUsername", uniqueUsername)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery43.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :query_UserAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: ExecuteAsync23Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ExecuteAsync23Query {
public static TypedQuery<User> executeAsync23(EntityManager em, int query_UserId) {
    return em.createQuery("""
        select u
        from User u
        where u.UserId = :query_UserId
        """, User.class)
        .setParameter("query_UserId", query_UserId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery44.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserId = :query_UserId
```

FILE: RunAdditionalValidationAsyncQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class RunAdditionalValidationAsyncQuery {
public static Query runAdditionalValidationAsync(EntityManager em, int userId) {
    return em.createQuery("""
        select u.Email as Email
        from User u
        where u.UserId = :userId
        """)
        .setParameter("userId", userId)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery45.jpql | JpqlQuery
```jpql
select u.Email as Email
from User u
where u.UserId = :userId
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call HasDefaultSchema(…) has an argument that is neither a literal, nameof nor a lambda naming a member, so what it states is not read and was dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call MapCofoundryContent() is outside the fluent configuration the tool reads; it and the rest of its chain (ApplyConfiguration(…), ApplyConfiguration(…)) were dropped (decision 132).",
    "Loss (EmailDomain, unit EmailDomainMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (EmailDomain.CreateDate, unit EmailDomainMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetGroup, unit ImageAssetGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAsset, unit ImageAssetMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (ImageAsset.VerificationToken, unit ImageAssetMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAsset.FileUpdateDate, unit ImageAssetMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The statement 'UpdateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetTag, unit ImageAssetTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Locale, unit LocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule, unit PageAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule.UserAreaCode, unit PageAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageBlockType, unit PageBlockTypeMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockType.Description, unit PageBlockTypeMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.CreateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.UpdateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.Description, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.CreateDate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageDirectoryAccessRule, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryAccessRule.UserAreaCode, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryClosure, unit PageDirectoryClosureMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryLocale, unit PageDirectoryLocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryLocaleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectory, unit PageDirectoryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryPath.FullUrlPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageGroupItem, unit PageGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageGroup, unit PageGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Page, unit PageMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Page.PublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Page.LastPublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PagePublishStatusQuery, unit PagePublishStatusQueryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTag, unit PageTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageTemplate, unit PageTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplate.Description, unit PageTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.CreateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.UpdateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion, unit PageTemplateRegionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplateRegion.CreateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion.UpdateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageVersionBlock, unit PageVersionBlockMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageVersionBlock.SerializedData, unit PageVersionBlockMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionBlockMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageVersion, unit PageVersionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Permission, unit PermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Permission.PermissionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Permission.EntityDefinitionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role, unit RoleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Role.RoleCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role.UserAreaCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (RolePermission, unit RolePermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag, unit TagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag.CreateDate, unit TagMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (UserArea, unit UserAreaMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (UserArea.UserAreaCode, unit UserAreaMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User, unit UserMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (User.Password, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.UserAreaCode, unit UserMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.SecurityStamp, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastPasswordChangeDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.PreviousSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.CreateDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeactivatedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeletedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The class 'CofoundryDbContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit EmailDomainMap.cs, artifact CSharp): The class 'EmailDomainMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (ImageAsset.ImageAssetGroupItems, unit ImageAsset.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroup, unit ImageAssetGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The class 'ImageAssetGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The class 'ImageAssetGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The class 'ImageAssetMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The class 'ImageAssetTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit LocaleMap.cs, artifact CSharp): The class 'LocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (Page.PageGroupItems, unit Page.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The class 'PageAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeMap.cs, artifact CSharp): The class 'PageBlockTypeMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeTemplateMap.cs, artifact CSharp): The class 'PageBlockTypeTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The class 'PageDirectoryAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryClosureMap.cs, artifact CSharp): The class 'PageDirectoryClosureMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The class 'PageDirectoryLocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The class 'PageDirectoryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryPathMap.cs, artifact CSharp): The class 'PageDirectoryPathMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (PageGroup, unit PageGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (PageGroupItem, unit PageGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The class 'PageGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The class 'PageGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageMap.cs, artifact CSharp): The class 'PageMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PagePublishStatusQueryMap.cs, artifact CSharp): The class 'PagePublishStatusQueryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTagMap.cs, artifact CSharp): The class 'PageTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateMap.cs, artifact CSharp): The class 'PageTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateRegionMap.cs, artifact CSharp): The class 'PageTemplateRegionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The class 'PageVersionBlockMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The class 'PageVersionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PermissionMap.cs, artifact CSharp): The class 'PermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RoleMap.cs, artifact CSharp): The class 'RoleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RolePermissionMap.cs, artifact CSharp): The class 'RolePermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit TagMap.cs, artifact CSharp): The class 'TagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserAreaMap.cs, artifact CSharp): The class 'UserAreaMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserMap.cs, artifact CSharp): The class 'UserMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharp): The class 'AuthenticateUserCredentialsQueryHandler' hands a query over to the framework in its member 'GetUserAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllActiveLocalesQueryHandler.cs, artifact CSharp): The class 'GetAllActiveLocalesQueryHandler' hands a query over to the framework in its member 'GetAllLocales', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageBlockTypeSummariesQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharp): The class 'GetAllPageDirectoryRoutesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageTemplateMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageTemplateMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageAccessRuleSetDetailsByPageIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionByIdAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryTreeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRegionDetailsByPageVersionIdQueryHandler.cs, artifact CSharp): The class 'GetPageRegionDetailsByPageVersionIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdRangeQueryHandler' hands a query over to the framework in its member 'GetPageBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderSummaryByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRouteLookupQueryHandler.cs, artifact CSharp): The class 'GetPageRouteLookupQueryHandler' hands a query over to the framework in its member 'GetPagesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'QueryPages', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageTemplateDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetOrderedBlockIds', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionSummariesByPageIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharp): The class 'GetRoleDetailsByRoleCodeQueryHandler' hands a query over to the framework in its member 'GetRoleCodesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateCurrentUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDraftVersionCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageVersionBlockCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetUserDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByEmailQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByUsernameQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserSummaryByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharp): The class 'ValidateUserAccountVerificationByEmailQueryHandler' hands a query over to the framework in its member 'RunAdditionalValidationAsync', so it is read as the code around its queries and not as an entity.",
    "Supplied (EmailDomain): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (EmailDomain.Name): Database type VarChar supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.EmailDomainId): Database type Integer supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.NameHash): Database type Binary supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.NameHash): Length 32 supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (ImageAssetGroupItem): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAssetGroupItem.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.ImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroup): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAssetGroup.ImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.GroupName): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.ParentImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAsset): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAsset.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileNameOnDisk): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.Title): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileExtension): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.VerificationToken): Database type Char supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.VerificationToken): Length 6 supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.DefaultAnchorLocation): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.WidthInPixels): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.HeightInPixels): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileSizeInBytes): Database type BigInt supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileUpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileUpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdaterId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAssetTag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAssetTag.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (PageTemplate): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageTemplate.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.FullPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CustomEntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CustomEntityModelType): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.PageTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.IsArchived): Database type Boolean supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplateRegion): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageTemplateRegion.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.PageTemplateRegionId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.IsCustomEntityRegion): Database type Boolean supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (Locale): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Locale.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.IETFLanguageTag): Database type VarChar supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.LocaleName): Database type VarChar supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.ParentLocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.IsActive): Database type Boolean supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Page): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Page.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CustomEntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishStatusCode): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LastPublishDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LastPublishDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.AccessRuleViolationActionId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.UserAreaCodeForSignInRedirect): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.UserAreaCodeForSignInRedirect): Length 3 supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (PageAccessRule): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageAccessRule.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.PageAccessRuleId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageDirectory): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectory.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.ParentPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.AccessRuleViolationActionId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Conflict (PageDirectory.AccessRuleViolationActionId): The source states the property is not nullable, the catalog column 'AccessRuleViolationActionId' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PageDirectory.UserAreaCodeForSignInRedirect): Database type Char supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.UserAreaCodeForSignInRedirect): Length 3 supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectoryPath): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryPath.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryPath.FullUrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryPath.Depth): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryClosure): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryClosure.AncestorPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryClosure.DescendantPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryClosure.Distance): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryAccessRule): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryAccessRule.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.PageDirectoryAccessRuleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryLocale): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryLocale.PageDirectoryLocaleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageBlockTypeTemplate): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageBlockTypeTemplate.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.PageBlockTypeTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockType): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageBlockType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.IsArchived): Database type Boolean supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageGroupItem): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageGroupItem.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.PageGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroup): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageGroup.GroupName): Database type VarChar supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.ParentGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.PageGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageTag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageTag.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageVersion): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageVersion.Title): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.MetaDescription): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Conflict (PageVersion.MetaDescription): The source states the property is not nullable, the catalog column 'MetaDescription' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PageVersion.OpenGraphTitle): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.DisplayVersion): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.WorkFlowStatusId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.ExcludeFromSitemap): Database type Boolean supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.OpenGraphDescription): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.OpenGraphImageId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersionBlock): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageVersionBlock.SerializedData): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageVersionBlockId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageTemplateRegionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageBlockTypeTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PagePublishStatusQuery): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PagePublishStatusQuery.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (PagePublishStatusQuery.PublishStatusQueryId): Database type SmallInt supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (PagePublishStatusQuery.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (Permission): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Permission.PermissionCode): Database type Char supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.PermissionCode): Length 6 supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.PermissionId): Database type Integer supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.EntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.EntityDefinitionCode): Length 6 supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Role): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Role.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleCode): Database type Char supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleCode): Length 3 supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (RolePermission): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (RolePermission.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.RolePermission'.",
    "Supplied (RolePermission.PermissionId): Database type Integer supplied by the database catalog from '{{schema}}.RolePermission'.",
    "Supplied (Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Tag.TagText): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (User): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (User.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Email): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UniqueEmail): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Username): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UniqueUsername): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.SecurityStamp): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.EmailDomainId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Password): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PasswordHashVersion): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeletedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeletedDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeactivatedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeactivatedDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastPasswordChangeDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastPasswordChangeDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastSignInDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastSignInDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PreviousSignInDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PreviousSignInDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.RequirePasswordChange): Database type Boolean supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.IsSystemAccount): Database type Boolean supplied by the database catalog from '{{schema}}.User'.",
    "Conflict (User.IsSystemAccount): The source states the property is not nullable, the catalog column 'IsSystemAccount' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (User.AccountVerifiedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.AccountVerifiedDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (UserArea): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserArea.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.UserArea'.",
    "Supplied (UserArea.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.UserArea'.",
    "Supplied (UserArea.Name): Database type VarChar supplied by the database catalog from '{{schema}}.UserArea'.",
    "Conflict (UserArea.Name): The source states the property is not nullable, the catalog column 'Name' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ImageAssetGroupItem): The whole primary key of '{{schema}}.ImageAssetGroupItem' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (ImageAssetTag): The whole primary key of '{{schema}}.ImageAssetTag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (PageDirectoryClosure): The whole primary key of '{{schema}}.PageDirectoryClosure' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (PageGroupItem): The whole primary key of '{{schema}}.PageGroupItem' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (PageTag): The whole primary key of '{{schema}}.PageTag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (RolePermission): The whole primary key of '{{schema}}.RolePermission' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Conflict (ImageAsset.ImageAssetGroupItems): The source states key columns for the collection towards 'ImageAssetGroupItem' that do not match the catalog's FK_ImageAssetGroupItem_ImageAsset (ImageAssetId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (UserArea.PageAccessRules): The source states key columns for the collection towards 'PageAccessRule' that do not match the catalog's FK_PageAccessRule_UserArea (UserAreaCode). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (UserArea.PageDirectoryAccessRules): The source states key columns for the collection towards 'PageDirectoryAccessRule' that do not match the catalog's FK_PageDirectoryAccessRule_UserArea (UserAreaCode). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Page.PageGroupItems): The source states key columns for the collection towards 'PageGroupItem' that do not match the catalog's FK_PageGroupItem_Page (PageId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Page.PageVersions): The source states key columns for the collection towards 'PageVersion' that do not match the catalog's FK_PageVersion_Page (PageId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (PageBlockType.PageVersionBlocks): The source states key columns for the collection towards 'PageVersionBlock' that do not match the catalog's FK_PageVersionBlock_PageBlockType (PageBlockTypeId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (PageVersion.PageVersionBlocks): The source states key columns for the collection towards 'PageVersionBlock' that do not match the catalog's FK_PageVersionBlock_PageVersion (PageVersionId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (PageVersion.PagePublishStatusQueries): The source states key columns for the collection towards 'PagePublishStatusQuery' that do not match the catalog's FK_PagePublishStatusQuery_PageVersion (PageVersionId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Permission.RolePermissions): The source states key columns for the collection towards 'RolePermission' that do not match the catalog's FK_RolePermission_Permission (PermissionId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (UserArea.Users): The source states key columns for the collection towards 'User' that do not match the catalog's FK_User_UserArea (UserAreaCode). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Loss (ImageAsset): The class ImageAsset lists IUpdateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAsset inherits from it - properties, possibly the key - the conversion does not see, and ImageAsset is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroup): The class ImageAssetGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroup inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroupItem): The class ImageAssetGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroupItem inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetTag): The class ImageAssetTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetTag inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Page): The class Page lists IEntityAccessRestrictable<PageAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Page inherits from it - properties, possibly the key - the conversion does not see, and Page is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageAccessRule): The class PageAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectory): The class PageDirectory lists IEntityAccessRestrictable<PageDirectoryAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectory inherits from it - properties, possibly the key - the conversion does not see, and PageDirectory is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryAccessRule): The class PageDirectoryAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryLocale): The class PageDirectoryLocale lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryLocale inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryLocale is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroup): The class PageGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroup inherits from it - properties, possibly the key - the conversion does not see, and PageGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroupItem): The class PageGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroupItem inherits from it - properties, possibly the key - the conversion does not see, and PageGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageTag): The class PageTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageTag inherits from it - properties, possibly the key - the conversion does not see, and PageTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersion): The class PageVersion lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersion inherits from it - properties, possibly the key - the conversion does not see, and PageVersion is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersionBlock): The class PageVersionBlock lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersionBlock inherits from it - properties, possibly the key - the conversion does not see, and PageVersionBlock is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Convention (EmailDomain.EmailDomainId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (EmailDomain.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (EmailDomain.NameHash, artifact JavaEntity): The initializer '[]' is not a literal both languages spell alike; it was dropped.",
    "Convention (ImageAssetGroupItem, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'ImageAssetGroupItemId' by convention (decision 077).",
    "Convention (ImageAssetGroup.ImageAssetGroupId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (ImageAssetGroup.GroupName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (ImageAsset.ImageAssetId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (ImageAsset.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset.FileNameOnDisk, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset.Title, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset.FileExtension, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (ImageAsset.VerificationToken, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'VerificationToken' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter ImageAsset.FixedWidth6, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (ImageAsset.VerificationToken, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (ImageAssetTag, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'ImageAssetTagId' by convention (decision 077).",
    "Convention (PageTemplate.PageTemplateId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageTemplate.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageTemplate.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageTemplate.FullPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageTemplate.CustomEntityDefinitionCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'CustomEntityDefinitionCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter PageTemplate.FixedWidth6, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Convention (PageTemplate.Description, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Convention (PageTemplateRegion.PageTemplateRegionId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageTemplateRegion.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (Locale.LocaleId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (Locale.IETFLanguageTag, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (Locale.LocaleName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (Page.PageId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (Page.UrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (Page.CustomEntityDefinitionCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'CustomEntityDefinitionCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter Page.FixedWidth6, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Convention (Page.PublishStatusCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'PublishStatusCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter Page.FixedWidth1, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (Page.PublishStatusCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (Page.UserAreaCodeForSignInRedirect, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'UserAreaCodeForSignInRedirect' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter Page.FixedWidth3, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Convention (PageAccessRule.PageAccessRuleId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (PageAccessRule.UserAreaCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'UserAreaCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter PageAccessRule.FixedWidth3, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (PageAccessRule.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageDirectory.PageDirectoryId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageDirectory.UrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageDirectory.UserAreaCodeForSignInRedirect, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'UserAreaCodeForSignInRedirect' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter PageDirectory.FixedWidth3, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Convention (PageDirectoryPath.FullUrlPath, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Loss (PageDirectoryPath.FullUrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageDirectoryClosure, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'PageDirectoryClosureId' by convention (decision 077).",
    "Convention (PageDirectoryAccessRule.PageDirectoryAccessRuleId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (PageDirectoryAccessRule.UserAreaCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'UserAreaCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter PageDirectoryAccessRule.FixedWidth3, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (PageDirectoryAccessRule.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageDirectoryLocale.PageDirectoryLocaleId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageDirectoryLocale.UrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageBlockTypeTemplate.PageBlockTypeTemplateId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageBlockTypeTemplate.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageBlockTypeTemplate.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageBlockTypeTemplate.Description, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Convention (PageBlockType.PageBlockTypeId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageBlockType.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageBlockType.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageBlockType.Description, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Convention (PageGroupItem, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'PageGroupItemId' by convention (decision 077).",
    "Convention (PageGroup.PageGroupId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageGroup.GroupName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageTag, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'PageTagId' by convention (decision 077).",
    "Convention (PageVersion.PageVersionId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (PageVersion.Title, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PageVersion.OpenGraphDescription, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Convention (PageVersionBlock.PageVersionBlockId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (PageVersionBlock.SerializedData, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Loss (PageVersionBlock.SerializedData, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (PagePublishStatusQuery, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'PagePublishStatusQueryId' by convention (decision 077).",
    "Convention (Permission.PermissionId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (Permission.PermissionCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'PermissionCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter Permission.FixedWidth6, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (Permission.PermissionCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (Permission.EntityDefinitionCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'EntityDefinitionCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter Permission.FixedWidth6, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Convention (Role.RoleId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (Role.Title, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (Role.RoleCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'RoleCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter Role.FixedWidth3, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Convention (Role.UserAreaCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'UserAreaCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter Role.FixedWidth3, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (Role.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (RolePermission, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'RolePermissionId' by convention (decision 077).",
    "Convention (Tag.TagId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (Tag.TagText, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (User.UserId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (User.Username, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (User.UniqueUsername, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (User.UserAreaCode, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'UserAreaCode' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter User.FixedWidth3, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (User.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (User.SecurityStamp, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Loss (User.SecurityStamp, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (User.Password, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Loss (UserArea.UserAreaCode, artifact JavaEntity): The key column 'UserAreaCode' is fixed-width and Jakarta Persistence applies no converter to an identifier, so EclipseLink hands the key over without the trailing spaces SQL pads it with (decision 169).",
    "Loss (UserArea.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserArea.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (query GetUserAsync, unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query Query, unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync02, unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupMicroSummary()\n            {\n                Name = g.GroupName,\n                PageGroupId = g.PageGroupId,\n                ParentGroupId = g.ParentGroupId\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync03, unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupSummaryQueryModel()\n            {\n                PageGroup = g,\n                Creator = g.Creator,\n                NumPages = g\n                    .PageGroupItems\n                    .Count()\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Published' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new RootEntityMicroSummary()\n            {\n                RootEntityId = d.PageDirectoryId,\n                RootEntityTitle = d.Name ?? d.UrlPath,\n                EntityDefinitionName = definition.Name,\n                EntityDefinitionCode = definition.EntityDefinitionCode\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The projection 'new PageDirectoryTreeNodeQueryModel()\n               {\n                   Creator = d.Creator,\n                   PageDirectory = d,\n                   NumPages = d.Pages.Count()\n               }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query GetPagesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionsAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageVersionQueryResult()\n            {\n                PageId = v.PageId,\n                PageVersionId = v.PageVersionId,\n                Title = v.Title,\n                WorkFlowStatusId = v.WorkFlowStatusId,\n                CreateDate = v.CreateDate,\n                ExcludeFromSitemap = v.ExcludeFromSitemap,\n                PageTemplateId = v.PageTemplateId,\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageTemplateQueryResult()\n            {\n                PageTemplateId = t.PageTemplateId,\n                HasPageRegions = t.PageTemplateRegions.Any(s => !s.IsCustomEntityRegion),\n                HasCustomEntityRegions = t.PageTemplateRegions.Any(s => s.IsCustomEntityRegion)\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projected expression 'p.Page' uses 'p.Page', a navigation of the entity rather than a column, which no operand of the query representation stands for, and was dropped.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query reads 'publishStatusQueryId', a local the member computes before the query as '(short)PublishStatusQuery.Latest'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = m.PageVersionBlockId,\n                RootEntityId = m.PageVersion.PageId,\n                RootEntityTitle = m.PageVersion.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = m.PageVersion.PagePublishStatusQueries.Count == 0\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = v.PageVersionId,\n                RootEntityId = v.PageId,\n                RootEntityTitle = v.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = v.PagePublishStatusQueries.Count == 0 // not draft or latest published version\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'v.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetRoleCodesAsync, unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdateCurrentUserCommand()\n            {\n                Email = u.Email,\n                FirstName = u.FirstName,\n                LastName = u.LastName\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'executionContext.UserContext.UserId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!executionContext.UserContext.UserId.HasValue) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync16, unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdatePageDraftVersionCommand\n            {\n                MetaDescription = v.MetaDescription,\n                OpenGraphDescription = v.OpenGraphDescription,\n                OpenGraphImageId = v.OpenGraphImageId,\n                OpenGraphTitle = v.OpenGraphTitle,\n                PageId = v.PageId,\n                ShowInSiteMap = !v.ExcludeFromSitemap,\n                Title = v.Title\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'draft', a local the member computes before the query as '(int)WorkFlowStatus.Draft'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): The projected expression 'b' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync19, unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'email', a local the member computes before the query as '_userDataFormatter.NormalizeEmail(query.UserAreaCode, query.Email)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Email)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (email == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Convention (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The query reads 'uniqueUsername', a local the member computes before the query as '_userDataFormatter.UniquifyUsername(query.UserAreaCode, query.Username)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Username)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (uniqueUsername == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'tokenResult.Data.UserId'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult == null) { throw new InvalidUserAccountVerificationRequestExc...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!tokenResult.IsSuccess) { return; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult.Data.UserAreaCode != query.UserAreaCode) { throw new InvalidU...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition."
  ]
}
```
