FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {
    private int emailDomainId;
    private String name;
    private byte[] nameHash;
    private LocalDateTime createDate;

    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAsset {
    private int imageAssetId;
    private String fileName;
    private String fileNameOnDisk;
    private String fileExtension;
    private String verificationToken;
    private int widthInPixels;
    private int heightInPixels;
    private Integer defaultAnchorLocation;
    private String title;
    private long fileSizeInBytes;
    private LocalDateTime fileUpdateDate;
    private LocalDateTime createDate;
    private int creatorId;
    private LocalDateTime updateDate;
    private int updaterId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroup {
    private int imageAssetGroupId;
    private String groupName;
    private Integer parentImageAssetGroupId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int imageAssetId;
    private int imageAssetGroupId;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int imageAssetId;
    private int tagId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private int localeId;
    private Integer parentLocaleId;
    private String IETFLanguageTag;
    private String localeName;
    private boolean isActive;

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Page {
    private int pageId;
    private int pageDirectoryId;
    private Integer localeId;
    private String urlPath;
    private int pageTypeId;
    private String customEntityDefinitionCode;
    private String publishStatusCode;
    private LocalDateTime publishDate;
    private LocalDateTime lastPublishDate;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int pageAccessRuleId;
    private int pageId;
    private String userAreaCode;
    private Integer roleId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {
    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int pageBlockTypeTemplateId;
    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private LocalDateTime createDate;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectory {
    private int pageDirectoryId;
    private Integer parentPageDirectoryId;
    private String name;
    private String urlPath;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int pageDirectoryAccessRuleId;
    private int pageDirectoryId;
    private String userAreaCode;
    private Integer roleId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int pageDirectoryLocaleId;
    private int pageDirectoryId;
    private int localeId;
    private String urlPath;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private int pageDirectoryId;
    private int depth;
    private String fullUrlPath;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroup {
    private int pageGroupId;
    private String groupName;
    private Integer parentGroupId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int pageId;
    private int pageGroupId;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private int pageId;
    private short publishStatusQueryId;
    private int pageVersionId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private int pageId;
    private int tagId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {
    private int pageTemplateId;
    private int pageTypeId;
    private String fileName;
    private String fullPath;
    private String name;
    private String description;
    private String customEntityDefinitionCode;
    private String customEntityModelType;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getCustomEntityModelType() { return customEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {
    private int pageTemplateRegionId;
    private int pageTemplateId;
    private String name;
    private boolean isCustomEntityRegion;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersion {
    private int pageVersionId;
    private int pageId;
    private int pageTemplateId;
    private int displayVersion;
    private String title;
    private String metaDescription;
    private int workFlowStatusId;
    private boolean excludeFromSitemap;
    private String openGraphTitle;
    private String openGraphDescription;
    private Integer openGraphImageId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public boolean getExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int pageVersionBlockId;
    private int pageVersionId;
    private int pageTemplateRegionId;
    private int pageBlockTypeId;
    private String serializedData;
    private int ordering;
    private Integer pageBlockTypeTemplateId;
    private LocalDateTime createDate;
    private int creatorId;
    private LocalDateTime updateDate;

    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private int permissionId;
    private String entityDefinitionCode;
    private String permissionCode;

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private int roleId;
    private String title;
    private String roleCode;
    private String userAreaCode;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private int roleId;
    private int permissionId;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Tag {
    private int tagId;
    private String tagText;
    private LocalDateTime createDate;

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class User {
    private int userId;
    private String firstName;
    private String lastName;
    private String displayName;
    private String email;
    private String uniqueEmail;
    private String username;
    private String uniqueUsername;
    private Integer emailDomainId;
    private String password;
    private Integer passwordHashVersion;
    private String securityStamp;
    private LocalDateTime deletedDate;
    private LocalDateTime deactivatedDate;
    private LocalDateTime lastPasswordChangeDate;
    private LocalDateTime lastSignInDate;
    private LocalDateTime previousSignInDate;
    private boolean requirePasswordChange;
    private int roleId;
    private String userAreaCode;
    private boolean isSystemAccount;
    private LocalDateTime accountVerifiedDate;
    private LocalDateTime createDate;
    private Integer creatorId;

    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getDisplayName() { return displayName; }
    public void setDisplayName(String displayName) { this.displayName = displayName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public String getUniqueEmail() { return uniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    public LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    public boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String userAreaCode;
    private String name;

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQueryHandler">
  <select id="getUser" resultType="Shop.User">
    SELECT TOP (1) * FROM [{{schema}}].[User]
    WHERE UserAreaCode = #{userAreaCode}
      AND IsSystemAccount = 0
      AND DeletedDate IS NULL
      AND DeactivatedDate IS NULL
      AND UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandler {
    List<User> getUser(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQueryHandler">
  <select id="getAllActiveLocales" resultType="Shop.Locale">
    SELECT * FROM [{{schema}}].[Locale]
    WHERE IsActive = 1
    ORDER BY LocaleName
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQueryHandler {
    List<Locale> getAllActiveLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQueryHandler">
  <select id="getAllPageBlockTypeSummaries" resultType="Shop.PageBlockType">
    SELECT * FROM [{{schema}}].[PageBlockType]
    WHERE IsArchived = 0
    ORDER BY Name
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandler {
    List<PageBlockType> getAllPageBlockTypeSummaries();
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesQueryHandler">
  <select id="getAllPageDirectoryRoutes" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryHandler {
    List<PageDirectory> getAllPageDirectoryRoutes();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQueryHandler">
  <select id="getAllPageGroupMicroSummaries" resultType="map">
    SELECT g.PageGroupId, g.GroupName AS Name, g.ParentPageGroupId AS ParentGroupId
    FROM [{{schema}}].[PageGroup] g
    ORDER BY g.GroupName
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

FILE: GetAllPageGroupSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesQueryHandler">
  <select id="getAllPageGroupSummaries" resultType="map">
    SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId AS ParentGroupId, g.CreateDate, g.CreatorId,
      (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
    FROM [{{schema}}].[PageGroup] g
    ORDER BY g.GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryHandler {
    List<Map<String, Object>> getAllPageGroupSummaries();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQueryHandler">
  <select id="getAllPageTemplateMicroSummaries" resultType="Shop.PageTemplate">
    SELECT * FROM [{{schema}}].[PageTemplate]
    WHERE IsArchived = 0
    ORDER BY FileName
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandler {
    List<PageTemplate> getAllPageTemplateMicroSummaries();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_Page.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQueryHandler_Page">
  <select id="getPage" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
    WHERE PageId = #{pageId}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_Page.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_Page {
    List<Page> getPage(@Param("pageId") int pageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules">
  <select id="getInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules {
    List<PageDirectoryClosure> getInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdQueryHandler">
  <select id="getPageVersionById" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{pageId}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
             CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
             v.CreateDate DESC
  </select>
</mapper>
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryHandler {
    List<PageVersion> getPageVersionById(@Param("pageId") int pageId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Directory.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Directory">
  <select id="getPageDirectory" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
    WHERE PageDirectoryId = #{pageDirectoryId}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Directory.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Directory {
    List<PageDirectory> getPageDirectory(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules">
  <select id="getInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND c.AncestorPageDirectoryId != c.DescendantPageDirectoryId
      AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules {
    List<PageDirectoryClosure> getInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler">
  <select id="getPageDirectoryEntityMicroSummariesByIdRange" resultType="map">
    SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
    FROM [{{schema}}].[PageDirectory] d
    <choose>
      <when test="pageDirectoryIds.isEmpty()">WHERE 1 = 0</when>
      <otherwise>
        WHERE d.PageDirectoryId IN (<foreach collection="pageDirectoryIds" item="item" separator=",">#{item}</foreach>)
      </otherwise>
    </choose>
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
    List<Map<String, Object>> getPageDirectoryEntityMicroSummariesByIdRange(@Param("pageDirectoryIds") List<Integer> pageDirectoryIds);
}
```

FILE: GetPageDirectoryTreeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQueryHandler">
  <select id="getPageDirectoryTree" resultType="map">
    SELECT d.*,
      (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
    FROM [{{schema}}].[PageDirectory] d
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

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_Blocks.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQueryHandler_Blocks">
  <select id="getPageVersionBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_Blocks.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandler_Blocks {
    List<PageVersionBlock> getPageVersionBlocks(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_SpecificVersion.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryHandler_SpecificVersion">
  <select id="getSpecificPageVersion" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{pageId}
      AND v.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler_SpecificVersion.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler_SpecificVersion {
    List<PageVersion> getSpecificPageVersion(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_Blocks.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryHandler_Blocks">
  <select id="getPageVersionBlocks" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler_Blocks.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler_Blocks {
    List<PageVersionBlock> getPageVersionBlocks(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_Blocks.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQueryHandler_Blocks">
  <select id="getPageVersionBlocksByVersionIds" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
    <choose>
      <when test="pageVersionIds.isEmpty()">AND 1 = 0</when>
      <otherwise>
        AND b.PageVersionId IN (<foreach collection="pageVersionIds" item="item" separator=",">#{item}</foreach>)
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_Blocks.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryHandler_Blocks {
    List<PageVersionBlock> getPageVersionBlocksByVersionIds(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_SpecificVersion.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdQueryHandler_SpecificVersion">
  <select id="getSpecificPageVersion" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{pageId}
      AND v.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQueryHandler_SpecificVersion.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryHandler_SpecificVersion {
    List<PageVersion> getSpecificPageVersion(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRouteLookupQueryHandler_Pages.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_Pages">
  <select id="getAllPages" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_Pages.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryHandler_Pages {
    List<Page> getAllPages();
}
```

FILE: GetPageRouteLookupQueryHandler_PageVersions.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_PageVersions">
  <select id="getPageVersionRoutes" resultType="map">
    SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_PageVersions.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandler_PageVersions {
    List<Map<String, Object>> getPageVersionRoutes();
}
```

FILE: GetPageRouteLookupQueryHandler_PageTemplates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_PageTemplates">
  <select id="getPageTemplateRoutes" resultType="map">
    SELECT t.PageTemplateId,
      CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                             WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
           THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
      CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                             WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
           THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.IsArchived = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_PageTemplates.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandler_PageTemplates {
    List<Map<String, Object>> getPageTemplateRoutes();
}
```

FILE: GetPageRouteLookupQueryHandler_AccessRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_AccessRules">
  <select id="getAllPageAccessRules" resultType="Shop.PageAccessRule">
    SELECT * FROM [{{schema}}].[PageAccessRule]
    ORDER BY UserAreaCode, RoleId
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_AccessRules.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryHandler_AccessRules {
    List<PageAccessRule> getAllPageAccessRules();
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQueryHandler">
  <select id="getPageSummariesByIdRange" resultType="Shop.Page">
    SELECT p.* FROM [{{schema}}].[PagePublishStatusQuery] q
    INNER JOIN [{{schema}}].[Page] p ON p.PageId = q.PageId
    INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE q.PublishStatusQueryId = 1
      AND t.IsArchived = 0
    <choose>
      <when test="pageIds.isEmpty()">AND 1 = 0</when>
      <otherwise>
        AND p.PageId IN (<foreach collection="pageIds" item="item" separator=",">#{item}</foreach>)
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryHandler {
    List<Page> getPageSummariesByIdRange(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQueryHandler">
  <select id="getPageTemplate" resultType="Shop.PageTemplate">
    SELECT * FROM [{{schema}}].[PageTemplate]
    WHERE PageTemplateId = #{pageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryHandler {
    List<PageTemplate> getPageTemplate(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler">
  <select id="getPageVersionBlockEntityMicroSummariesByIdRange" resultType="map">
    SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                             WHERE q.PageVersionId = v.PageVersionId)
           THEN 0 ELSE 1 END AS bit) AS IsPreviousVersion
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
    WHERE t.IsArchived = 0
    <choose>
      <when test="pageVersionBlockIds.isEmpty()">AND 1 = 0</when>
      <otherwise>
        AND b.PageVersionBlockId IN (<foreach collection="pageVersionBlockIds" item="item" separator=",">#{item}</foreach>)
      </otherwise>
    </choose>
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
    List<Map<String, Object>> getPageVersionBlockEntityMicroSummariesByIdRange(@Param("pageVersionBlockIds") List<Integer> pageVersionBlockIds);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_Block.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryHandler_Block">
  <select id="getBlock" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionBlockId = #{pageVersionBlockId}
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
    List<Map<String, Object>> getBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds">
  <select id="getOrderedBlockIds" resultType="Shop.PageVersionBlock">
    SELECT b.PageVersionBlockId
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionId = #{pageVersionId}
      AND b.PageTemplateRegionId = #{pageTemplateRegionId}
    ORDER BY b.Ordering
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler_OrderedBlockIds {
    List<PageVersionBlock> getOrderedBlockIds(@Param("pageVersionId") int pageVersionId, @Param("pageTemplateRegionId") int pageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQueryHandler">
  <select id="getPageVersionEntityMicroSummariesByIdRange" resultType="map">
    SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                             WHERE q.PageVersionId = v.PageVersionId)
           THEN 0 ELSE 1 END AS bit) AS IsPreviousVersion
    FROM [{{schema}}].[PageVersion] v
    <choose>
      <when test="pageVersionIds.isEmpty()">WHERE 1 = 0</when>
      <otherwise>
        WHERE v.PageVersionId IN (<foreach collection="pageVersionIds" item="item" separator=",">#{item}</foreach>)
      </otherwise>
    </choose>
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
    List<Map<String, Object>> getPageVersionEntityMicroSummariesByIdRange(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageIdQueryHandler">
  <select id="getPageVersionSummariesByPageId" resultType="Shop.PageVersion">
    SELECT v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{pageId}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
    OFFSET ((#{pageNumber} - 1) * #{pageSize}) ROWS FETCH NEXT #{pageSize} ROWS ONLY
  </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQueryHandler {
    List<PageVersion> getPageVersionSummariesByPageId(@Param("pageId") int pageId, @Param("pageNumber") int pageNumber, @Param("pageSize") int pageSize);
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQueryHandler">
  <select id="getRoleCodes" resultType="Shop.Role">
    SELECT RoleId, RoleCode FROM [{{schema}}].[Role]
    WHERE RoleCode IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetRoleDetailsByRoleCodeQueryHandler {
    List<Role> getRoleCodes();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQueryHandler">
  <select id="getCurrentUserCommand" resultType="map">
    SELECT u.Email, u.FirstName, u.LastName
    FROM [{{schema}}].[User] u
    WHERE u.IsSystemAccount = 0
      AND u.DeletedDate IS NULL
      AND u.DeactivatedDate IS NULL
      AND u.UserId = #{userId}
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

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandByIdQueryHandler">
  <select id="getPage" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
    WHERE PageId = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdQueryHandler {
    List<Page> getPage(@Param("id") int id);
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandByIdQueryHandler">
  <select id="getPage" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
    WHERE PageId = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQueryHandler {
    List<Page> getPage(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler">
  <select id="getPageDirectory" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
    WHERE PageDirectoryId = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {
    List<PageDirectory> getPageDirectory(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQueryHandler">
  <select id="getPageDirectory" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
    WHERE PageDirectoryId = #{id}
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
  <select id="getDraftVersion" resultType="map">
    SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId,
      CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
      v.Title
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{id}
      AND v.WorkFlowStatusId = 1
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
    List<Map<String, Object>> getDraftVersion(@Param("id") int id);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandByIdQueryHandler">
  <select id="getBlockCommand" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE b.PageVersionBlockId = #{id}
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
    List<Map<String, Object>> getBlockCommand(@Param("id") int id);
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdQueryHandler">
  <select id="getUpdateUser" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE DeletedDate IS NULL
      AND IsSystemAccount = 0
      AND UserId = #{id}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryHandler {
    List<User> getUpdateUser(@Param("id") int id);
}
```

FILE: GetUserDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQueryHandler">
  <select id="getUserDetails" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryHandler {
    List<User> getUserDetails(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQueryHandler">
  <select id="getUserByEmail" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserAreaCode = #{userAreaCode}
      AND Email = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryHandler {
    List<User> getUserByEmail(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQueryHandler">
  <select id="getUserById" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryHandler {
    List<User> getUserById(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQueryHandler">
  <select id="getUserByUsername" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserAreaCode = #{userAreaCode}
      AND UniqueUsername = #{username}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryHandler {
    List<User> getUserByUsername(@Param("userAreaCode") String userAreaCode, @Param("username") String username);
}
```

FILE: GetUserSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQueryHandler">
  <select id="getUserSummary" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryHandler {
    List<User> getUserSummary(@Param("userId") int userId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailQueryHandler">
  <select id="getUserEmail" resultType="Shop.User">
    SELECT u.Email FROM [{{schema}}].[User] u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryHandler {
    List<User> getUserEmail(@Param("userId") int userId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not provided to me by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in package Shop; mapper namespace is Shop plus the interface name; each interface is named after its file.",
    "Table names are written as [{{schema}}].[Name] with brackets, because USER is a reserved word in T-SQL. Every table of the input is covered by this form.",
    "Entity classes carry only scalar properties. Navigation properties (single and collection, including the Include targets) are not translated; the mappers therefore return the principal rows of each query with navigations left null/empty. Collections loaded by Include are not materialised, so the row set of the principal entity is preserved but the included child rows are not returned.",
    "Java fields use lower camel case; accessors keep the C# property names (e.g. getIsActive, getIETFLanguageTag). MyBatis matches columns to properties case-insensitively, so column labels equal the C# names.",
    "Behaviour methods of the domain classes (User.isEnabled/canSignIn, Permission.getUniqueCode, PageTemplate.isCustomEntityTemplate, Role.isAnonymousRole/isSuperAdminRole, Page.getId and similar) are not translated; they are not data access.",
    "Mapping configuration files (*Map.cs) and CofoundryDbContext.cs have no output file of their own; table names, schema, and column renames (PageGroup.ParentGroupId -> ParentPageGroupId, ImageAsset.DefaultAnchorLocation -> ImageCropAnchorLocationId) are carried into the SQL and entity classes. Required relations, key and trigger configuration have no MyBatis counterpart.",
    "Single-table queries use SELECT *; PARTIAL auto-mapping ignores columns without a property. Projections use resultType map with column aliases matching the C# member names.",
    "FirstOrDefault without ordering is written as SELECT TOP (1); SingleOrDefault on a key is written without TOP.",
    "Workflow status values are assumed: Draft = 1, Published = 2 (WorkFlowStatus enum). These constants are written into the SQL.",
    "PublishStatusQuery.Latest is assumed to be 1 and is written into the SQL of GetPageSummariesByIdRangeQueryHandler.",
    "Boolean C# properties are read from bit columns and mapped to Java boolean with getIs/setIs accessors; nullable values use wrapper types (Integer, LocalDateTime).",
    "DateTime values are java.time.LocalDateTime; the server and the caller run in UTC, so no conversion is applied.",
    "GetPageVersionSummariesByPageIdQuery is paged by ToPagedResultAsync. The paging fields are assumed to be pageNumber and pageSize (1-based page number); the mapper takes them as parameters and applies OFFSET/FETCH. The paged total count is not produced.",
    "Ordering within projections without an explicit ORDER BY (GetPageRouteLookupQueryHandler_PageVersions, _PageTemplates) follows the C# code, which orders in memory via OrderByLatest and dictionaries.",
    "Parameters derived in C# are passed in already computed: the normalized email (GetUserMicroSummaryByEmailQueryHandler), the uniquified username (GetUserMicroSummaryByUsernameQueryHandler and AuthenticateUserCredentialsQueryHandler), and the page directory id of a page (GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules). The mapper does not normalize or uniquify.",
    "Queries over several entities that the handler builds through an extension (FilterActive, FilterByStatus, FilterByPageId, FilterCanSignIn, ToPagedResultAsync) are written out explicitly where the condition is plain; FilterActive and FilterByStatus have no known definition and are not translated.",
    "GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler and GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler and GetPageVersionEntityMicroSummariesByIdRangeQueryHandler: EntityDefinitionName and EntityDefinitionCode come from IEntityDefinitionRepository, not from the database, so they are not in the SQL.",
    "GetPageDirectoryTreeQueryHandler, GetAllPageGroupSummariesQueryHandler and the other handlers that select Creator or Role: the joined creator/role columns are not selected; NumPages is computed as a correlated COUNT.",
    "Not translated because the source does not compile or has no live query: GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync (commented query, returns undefined dbRegions); GetPageRenderDetailsByIdQueryHandler.QueryPageAsync else branch (commented, undefined queryResult); GetPageRenderSummaryByIdQueryHandler.QueryPageAsync else branch (no result assigned); GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync (commented, undefined dbResults); GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate (no database access).",
    "Queries issued through other handlers or services (IQueryExecutor, IDomainRepository, caches, IInternalRoleRepository, mappers and permission services) are not part of this translation.",
    "The ValidateUserAccountVerificationByEmailQueryHandler userId is taken from the authorized task token, not from its source query; it is passed as a parameter named userId.",
    "The ImageAsset, ImageAssetGroup, ImageAssetGroupItem, ImageAssetTag, PageGroupItem and PageGroup entities are translated although no live query reads them except PageGroup in two mappers; the obsolete grouping tables are kept because the input maps them.",
    "Result of a single-id lookup is returned as a List because the interface shape requires List<TRow>; the caller reads the first element."
  ]
}
```