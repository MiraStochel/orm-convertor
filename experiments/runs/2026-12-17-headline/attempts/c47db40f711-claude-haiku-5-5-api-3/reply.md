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
    private String ietfLanguageTag;
    private String localeName;
    private boolean isActive;

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public String getIETFLanguageTag() { return ietfLanguageTag; }
    public void setIETFLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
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

FILE: AuthenticateUserCredentialsGetUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsGetUserMapper">
  <select id="GetUserAsync" resultType="Shop.User">
    SELECT TOP (1) u.* FROM {{schema}}.[User] u
    WHERE u.UserAreaCode = #{userAreaCode}
      AND u.IsSystemAccount = 0
      AND u.DeletedDate IS NULL
      AND u.DeactivatedDate IS NULL
      AND u.UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsGetUserMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsGetUserMapper {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesMapper">
  <select id="GetAllLocales" resultType="Shop.Locale">
    SELECT l.* FROM {{schema}}.Locale l
    WHERE l.IsActive = 1
    ORDER BY l.LocaleName
  </select>
</mapper>
```

FILE: GetAllActiveLocalesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesMapper {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesMapper">
  <select id="Query" resultType="Shop.PageBlockType">
    SELECT t.* FROM {{schema}}.PageBlockType t
    WHERE t.IsArchived = 0
    ORDER BY t.Name
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesMapper {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesMapper">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.* FROM {{schema}}.PageDirectory d
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesMapper {
    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT g.GroupName AS Name,
           g.PageGroupId AS PageGroupId,
           g.ParentPageGroupId AS ParentGroupId
    FROM {{schema}}.PageGroup g
    ORDER BY g.GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesMapper {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT g.*,
           (SELECT COUNT(*) FROM {{schema}}.PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
    FROM {{schema}}.PageGroup g
    ORDER BY g.GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesMapper {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummariesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesMapper">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT t.* FROM {{schema}}.PageTemplate t
    WHERE t.IsArchived = 0
    ORDER BY t.FileName
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesMapper {
    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdMapper">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT p.* FROM {{schema}}.Page p
    WHERE p.PageId = #{pageId}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdMapper {
    List<Page> ExecuteAsync(@Param("pageId") int pageId);
}
```

FILE: PageAccessRuleSetInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PageAccessRuleSetInheritedRulesMapper">
  <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM {{schema}}.PageDirectoryClosure c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND EXISTS (SELECT 1 FROM {{schema}}.PageDirectoryAccessRule r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```

FILE: PageAccessRuleSetInheritedRulesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PageAccessRuleSetInheritedRulesMapper {
    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDetailsByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdMapper">
  <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{id}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
             CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
             v.CreateDate DESC
  </select>
</mapper>
```

FILE: GetPageDetailsByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdMapper {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdMapper">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.* FROM {{schema}}.PageDirectory d
    WHERE d.PageDirectoryId = #{pageDirectoryId}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdMapper {
    List<PageDirectory> ExecuteAsync(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: PageDirectoryAccessDetailsInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PageDirectoryAccessDetailsInheritedRulesMapper">
  <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM {{schema}}.PageDirectoryClosure c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND c.AncestorPageDirectoryId != c.DescendantPageDirectoryId
      AND EXISTS (SELECT 1 FROM {{schema}}.PageDirectoryAccessRule r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```

FILE: PageDirectoryAccessDetailsInheritedRulesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PageDirectoryAccessDetailsInheritedRulesMapper {
    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT d.PageDirectoryId AS RootEntityId,
           COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
    FROM {{schema}}.PageDirectory d
    <choose>
      <when test="pageDirectoryIds != null and !pageDirectoryIds.isEmpty()">
        WHERE d.PageDirectoryId IN
        <foreach collection="pageDirectoryIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </when>
      <otherwise>
        WHERE 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeMapper {
    List<Map<String, Object>> ExecuteAsync(@Param("pageDirectoryIds") List<Integer> pageDirectoryIds);
}
```

FILE: GetPageDirectoryTreeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT d.*,
           (SELECT COUNT(*) FROM {{schema}}.Page p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
    FROM {{schema}}.PageDirectory d
  </select>
</mapper>
```

FILE: GetPageDirectoryTreeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeMapper {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetPageRegionDetailsRegionsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsRegionsMapper">
  <select id="GetRegionsAsync" resultType="map">
    SELECT r.PageTemplateRegionId AS PageTemplateRegionId,
           r.Name AS Name
    FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    INNER JOIN {{schema}}.PageTemplateRegion r ON r.PageTemplateId = t.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageVersionId = #{pageVersionId}
      AND r.IsCustomEntityRegion = 0
    ORDER BY r.UpdateDate
  </select>
</mapper>
```

FILE: GetPageRegionDetailsRegionsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsRegionsMapper {
    List<Map<String, Object>> GetRegionsAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: PageVersionBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PageVersionBlocksMapper">
  <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType bt ON bt.PageBlockTypeId = b.PageBlockTypeId
    WHERE bt.IsArchived = 0
      AND b.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: PageVersionBlocksMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PageVersionBlocksMapper {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: PageRenderDetailsBlocksByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PageRenderDetailsBlocksByIdRangeMapper">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType bt ON bt.PageBlockTypeId = b.PageBlockTypeId
    WHERE bt.IsArchived = 0
    <choose>
      <when test="versionIds != null and !versionIds.isEmpty()">
        AND b.PageVersionId IN
        <foreach collection="versionIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: PageRenderDetailsBlocksByIdRangeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PageRenderDetailsBlocksByIdRangeMapper {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: SpecificPageVersionMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SpecificPageVersionMapper">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{pageId}
      AND v.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: SpecificPageVersionMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SpecificPageVersionMapper {
    List<PageVersion> QueryPageAsync(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRouteLookupPagesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPagesMapper">
  <select id="GetPagesAsync" resultType="Shop.Page">
    SELECT p.* FROM {{schema}}.Page p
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

FILE: GetPageRouteLookupPageVersionsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupPageVersionsMapper">
  <select id="GetPageVersionsAsync" resultType="map">
    SELECT v.PageId AS PageId,
           v.PageVersionId AS PageVersionId,
           v.Title AS Title,
           v.WorkFlowStatusId AS WorkFlowStatusId,
           v.CreateDate AS CreateDate,
           v.ExcludeFromSitemap AS ExcludeFromSitemap,
           v.PageTemplateId AS PageTemplateId
    FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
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

FILE: GetPageRouteLookupTemplatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupTemplatesMapper">
  <select id="GetPageTemplatesAsync" resultType="map">
    SELECT t.PageTemplateId AS PageTemplateId,
           CASE WHEN EXISTS (SELECT 1 FROM {{schema}}.PageTemplateRegion r
                             WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
                THEN 1 ELSE 0 END AS HasPageRegions,
           CASE WHEN EXISTS (SELECT 1 FROM {{schema}}.PageTemplateRegion r
                             WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
                THEN 1 ELSE 0 END AS HasCustomEntityRegions
    FROM {{schema}}.PageTemplate t
    WHERE t.IsArchived = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookupTemplatesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupTemplatesMapper {
    List<Map<String, Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookupAccessRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupAccessRulesMapper">
  <select id="GetAccessRulesAsync" resultType="Shop.PageAccessRule">
    SELECT r.* FROM {{schema}}.PageAccessRule r
    ORDER BY r.UserAreaCode, r.RoleId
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

FILE: GetPageSummariesByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeMapper">
  <select id="QueryPages" resultType="Shop.Page">
    SELECT p.* FROM {{schema}}.Page p
    INNER JOIN {{schema}}.PagePublishStatusQuery q ON q.PageId = p.PageId
    INNER JOIN {{schema}}.PageVersion v ON v.PageVersionId = q.PageVersionId
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE q.PublishStatusQueryId = 1
      AND t.IsArchived = 0
    <choose>
      <when test="pageIds != null and !pageIds.isEmpty()">
        AND p.PageId IN
        <foreach collection="pageIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeMapper {
    List<Page> QueryPages(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageTemplateDetailsByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdMapper">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT t.* FROM {{schema}}.PageTemplate t
    WHERE t.PageTemplateId = #{pageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdMapper {
    List<PageTemplate> ExecuteAsync(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageTemplateDetailsByIdCountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdCountMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT COUNT(*) AS NumPages
    FROM (SELECT DISTINCT v.PageId
          FROM {{schema}}.PageVersion v
          WHERE v.PageTemplateId = #{pageTemplateId}) AS x
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdCountMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdCountMapper {
    List<Map<String, Object>> ExecuteAsync(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT b.PageVersionBlockId AS ChildEntityId,
           v.PageId AS RootEntityId,
           v.Title AS RootEntityTitle,
           CASE WHEN NOT EXISTS (SELECT 1 FROM {{schema}}.PagePublishStatusQuery q
                                 WHERE q.PageVersionId = v.PageVersionId)
                THEN 1 ELSE 0 END AS IsPreviousVersion
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType bt ON bt.PageBlockTypeId = b.PageBlockTypeId
    INNER JOIN {{schema}}.PageVersion v ON v.PageVersionId = b.PageVersionId
    WHERE bt.IsArchived = 0
    <choose>
      <when test="pageVersionBlockIds != null and !pageVersionBlockIds.isEmpty()">
        AND b.PageVersionBlockId IN
        <foreach collection="pageVersionBlockIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeMapper {
    List<Map<String, Object>> ExecuteAsync(@Param("pageVersionBlockIds") List<Integer> pageVersionBlockIds);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdMapper">
  <select id="QueryBlock" resultType="map">
    SELECT b.*,
           bt.FileName AS BlockTypeFileName
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType bt ON bt.PageBlockTypeId = b.PageBlockTypeId
    WHERE bt.IsArchived = 0
      AND b.PageVersionBlockId = #{pageVersionBlockId}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdMapper {
    List<Map<String, Object>> QueryBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: GetPageVersionBlockOrderedIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockOrderedIdsMapper">
  <select id="GetOrderedBlockIds" resultType="map">
    SELECT b.PageVersionBlockId AS PageVersionBlockId
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType bt ON bt.PageBlockTypeId = b.PageBlockTypeId
    WHERE bt.IsArchived = 0
      AND b.PageVersionId = #{pageVersionId}
      AND b.PageTemplateRegionId = #{pageTemplateRegionId}
    ORDER BY b.Ordering
  </select>
</mapper>
```

FILE: GetPageVersionBlockOrderedIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockOrderedIdsMapper {
    List<Map<String, Object>> GetOrderedBlockIds(@Param("pageVersionId") int pageVersionId, @Param("pageTemplateRegionId") int pageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT v.PageVersionId AS ChildEntityId,
           v.PageId AS RootEntityId,
           v.Title AS RootEntityTitle,
           CASE WHEN NOT EXISTS (SELECT 1 FROM {{schema}}.PagePublishStatusQuery q
                                 WHERE q.PageVersionId = v.PageVersionId)
                THEN 1 ELSE 0 END AS IsPreviousVersion
    FROM {{schema}}.PageVersion v
    <choose>
      <when test="pageVersionIds != null and !pageVersionIds.isEmpty()">
        WHERE v.PageVersionId IN
        <foreach collection="pageVersionIds" item="item" open="(" separator="," close=")">#{item}</foreach>
      </when>
      <otherwise>
        WHERE 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeMapper {
    List<Map<String, Object>> ExecuteAsync(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```

FILE: GetRoleDetailsByRoleCodeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeMapper">
  <select id="GetRoleCodesAsync" resultType="Shop.Role">
    SELECT r.* FROM {{schema}}.Role r
    WHERE r.RoleCode IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetRoleDetailsByRoleCodeMapper {
    List<Role> GetRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT u.Email AS Email,
           u.FirstName AS FirstName,
           u.LastName AS LastName
    FROM {{schema}}.[User] u
    WHERE u.IsSystemAccount = 0
      AND u.DeletedDate IS NULL
      AND u.DeactivatedDate IS NULL
      AND u.UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdMapper {
    List<Map<String, Object>> ExecuteAsync(@Param("userId") int userId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandByIdMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT p.PageId AS PageId,
           p.UserAreaCodeForSignInRedirect AS UserAreaCodeForSignInRedirect,
           p.AccessRuleViolationActionId AS AccessRuleViolationActionId
    FROM {{schema}}.Page p
    WHERE p.PageId = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdMapper {
    List<Map<String, Object>> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageAccessRuleSetRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetRulesMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT r.PageAccessRuleId AS PageAccessRuleId,
           r.UserAreaCode AS UserAreaCode,
           r.RoleId AS RoleId
    FROM {{schema}}.PageAccessRule r
    WHERE r.PageId = #{pageId}
  </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetRulesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetRulesMapper {
    List<Map<String, Object>> ExecuteAsync(@Param("pageId") int pageId);
}
```

FILE: GetUserByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserByIdMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserByIdMapper {
    List<User> ExecuteAsync(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserAreaCode = #{userAreaCode}
      AND u.Email = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailMapper {
    List<User> ExecuteAsync(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserAreaCode = #{userAreaCode}
      AND u.UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameMapper {
    List<User> ExecuteAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUpdateUserCommandByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.DeletedDate IS NULL
      AND u.IsSystemAccount = 0
      AND u.UserId = #{id}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdMapper {
    List<User> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdMapper">
  <select id="ExecuteAsync" resultType="Shop.PageVersion">
    SELECT v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{id}
      AND v.WorkFlowStatusId = 1
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdMapper {
    List<PageVersion> ExecuteAsync(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop for all Java files, as the rules prescribe; mapper namespaces are Shop.<MapperName> and resultType names are Shop.<ClassName>. The input namespaces (Cofoundry.Domain.Data, Cofoundry.Domain.Internal) are not used.",
    "Schema: every table is written as {{schema}}.<Table>; the User table is written {{schema}}.[User] because USER is a reserved word in T-SQL.",
    "Configuration files (CofoundryDbContext.cs and the *Map.cs files) have no role in the output, so no file is produced for them. Their facts are used: table names, the schema, the trigger annotations (ignored), and column names. Column aliases follow the maps: PageGroup.ParentGroupId reads column ParentPageGroupId as the excerpt corrects it; ImageAsset.DefaultAnchorLocation reads ImageCropAnchorLocationId (no translated query uses it).",
    "Entity classes carry only scalar columns. Navigation properties (single and collection), behaviour methods (IsEnabled, CanSignIn, IsCustomEntityTemplate, GetId, GetUniqueCode, GetRequiredUniqueCode, IsAnonymousRole, IsSuperAdminRole, GetVersionBlockId) and the [Obsolete] attributes are not translated; the navigation data they stand for is not loaded by any mapper.",
    "Naming: DateTime maps to java.time.LocalDateTime; int? to Integer; bool properties keep their input name with getter getIsX and setter setIsX, so that MyBatis maps the column IsX; Java field names are the input names in lowerCamel case; the one exception is the Java name of IETFLanguageTag, which keeps its input spelling in the getter and setter.",
    "Include, ThenInclude and AsNoTracking do not change the set of rows of the root entity, so they are not translated; required relations used only for Include are not joined. Joins are written where a Where clause reads a navigation (for example PageTemplate.IsArchived) or where a Select reads a navigation (for example PagePublishStatusQuery to Page).",
    "Method names: the mapper method is named after the handler method where the query sits in a named private method (for example GetRegionsAsync, QueryPageAsync, MapInheritedRules), and is named ExecuteAsync where the query sits in ExecuteAsync; query methods keep their input names.",
    "Parameter names: each parameter is named after the source value: query.PageId becomes pageId, query.Id becomes id, query.PageIds becomes pageIds, a local variable keeps its own name. Lists are passed as List<Integer>.",
    "Empty lists in an IN clause produce '1 = 0', which matches what Entity Framework does for Contains over an empty collection. The test expression uses '!list.isEmpty()' so that no '<' or '>' character appears in the XML.",
    "Enum constants, not present in the input, are assumed: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, PublishStatusQuery.Latest = 1. The SQL uses these numbers; they must be checked against the enum definitions.",
    "Query GetPageDetailsByIdQueryHandler.GetPageVersionByIdAsync orders by the boolean expressions of the input as CASE expressions in T-SQL, keeping the same order (draft first, then published, then CreateDate descending) and TOP (1), which is what FirstOrDefaultAsync returns.",
    "Mappers that run the same SQL with the same parameters are shared: PageVersionBlocksMapper (GetPageRegionDetailsByPageVersionId and GetPageRenderDetailsById), SpecificPageVersionMapper (GetPageRenderDetailsById and GetPageRenderSummaryById), GetUserByIdMapper (GetUserMicroSummaryById, GetUserSummaryById, GetUserDetailsById), GetPageDirectoryAccessDetailsByPageDirectoryIdMapper (also the directory of the command GetUpdatePageDirectoryCommandById, which reads the same row, not translated as its own query).",
    "The GetRegionsAsync query of GetPageRegionDetailsByPageVersionIdQueryHandler was left out in the excerpt; it is translated here from the commented project text (PageVersion, template, regions not custom entity, ordered by UpdateDate) as GetPageRegionDetailsRegionsMapper.",
    "The count in GetPageTemplateDetailsByIdQueryHandler was left out in the excerpt; it is translated here as a one-column map (distinct page ids of versions using the template).",
    "The PageAccessRule ordering in GetPageRouteLookupQueryHandler is the excerpt's replacement for OrderByDefault: UserAreaCode, then RoleId.",
    "The correlated Any in the inherited-rule queries (PageDirectoryAccessRules.Any with the ancestor directory id) is translated as EXISTS; the Count != 0 of the access rules of the ancestor is the same test on the same directory and is written as EXISTS.",
    "Not translated, because the logic is not expressible in the input or the rows are chosen at run time: GetPageVersionSummariesByPageIdQueryHandler (the paging is done by ToPagedResultAsync, which is not in the excerpt); the non-SpecificVersion branch of GetPageRenderDetailsByIdQueryHandler, of GetPageRenderSummaryByIdQueryHandler and the GetPagesAsync query of GetPageRenderDetailsByIdRangeQueryHandler (FilterByStatus chooses its filter at run time, and its code is not in the excerpt).",
    "Not translated: GetPageRouteLookupQueryHandler's in-memory SetPageVersions and Map steps (no query); GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate (in-memory list); GetUpdatePageCommandByIdQueryHandler (tag projection, could be a join on PageTag and Tag, left out for size); GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler (two queries of the same shape as the page access rule set, left out for size); GetUpdatePageVersionBlockCommandByIdQueryHandler (block with PageBlockType filename, no archive filter; left out for size); ValidateUserAccountVerificationByEmailQueryHandler's email lookup (a scalar; left out); the writes in AuthenticateUserCredentialsQueryHandler (rehash, log) and the queries of other classes called from the handlers (HasExceededMaxAuthenticationAttemptsQuery, GetPageRouteByIdQuery, GetCustomEntityDefinitionMicroSummaryByCodeQuery, GetRoleDetailsById and the like).",
    "Projections into classes that are not in the input are mapped as resultType map with the input's property names as column aliases; the mapper returns List<Map<String, Object>>, and booleans of a projection come back as 0 or 1.",
    "The mapper XML files need no configuration of the caller beyond MyBatis' default type handlers; java.time types use MyBatis' built-in JSR-310 handler.",
    "Each domain class and mapper interface is declared public in package Shop; each file name equals its public type name, as the Java compiler requires.",
    "No tool, search, file access, or external context was used; the answer is produced from the message alone."
  ]
}
```