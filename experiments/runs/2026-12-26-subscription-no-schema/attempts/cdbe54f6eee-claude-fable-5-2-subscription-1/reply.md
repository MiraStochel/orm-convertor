FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[EmailDomain]; key: EmailDomainId.
public class EmailDomain
{
    public int EmailDomainId { get; set; }

    public string Name { get; set; } = string.Empty;

    public byte[] NameHash { get; set; } = [];

    public DateTime CreateDate { get; set; }
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[ImageAsset]; key: ImageAssetId.
// The property DefaultAnchorLocation reads the column [ImageCropAnchorLocationId] (aliased in SQL).
public class ImageAsset
{
    public int ImageAssetId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    public int? DefaultAnchorLocation { get; set; }

    public string Title { get; set; } = string.Empty;

    public long FileSizeInBytes { get; set; }

    public DateTime FileUpdateDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int UpdaterId { get; set; }
}
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[ImageAssetGroup]; key: ImageAssetGroupId.
public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentImageAssetGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[ImageAssetGroupItem]; key: (ImageAssetId, ImageAssetGroupId).
public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }

    public int ImageAssetGroupId { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[ImageAssetTag]; key: (ImageAssetId, TagId).
public class ImageAssetTag
{
    public int ImageAssetId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: Locale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[Locale]; key: LocaleId.
public class Locale
{
    public int LocaleId { get; set; }

    public int? ParentLocaleId { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
```

FILE: Page.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[Page]; key: PageId.
public class Page
{
    public int PageId { get; set; }

    public int PageDirectoryId { get; set; }

    public int? LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int PageTypeId { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string PublishStatusCode { get; set; } = string.Empty;

    public DateTime? PublishDate { get; set; }

    public DateTime? LastPublishDate { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageAccessRule]; key: PageAccessRuleId.
public class PageAccessRule
{
    public int PageAccessRuleId { get; set; }

    public int PageId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageBlockType]; key: PageBlockTypeId.
public class PageBlockType
{
    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageBlockTypeTemplate]; key: PageBlockTypeTemplateId.
public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageDirectory]; key: PageDirectoryId.
public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageDirectoryAccessRule]; key: PageDirectoryAccessRuleId.
public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }

    public int PageDirectoryId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageDirectoryClosure]; key: (AncestorPageDirectoryId, DescendantPageDirectoryId).
public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }

    public int DescendantPageDirectoryId { get; set; }

    public int Distance { get; set; }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageDirectoryLocale]; key: PageDirectoryLocaleId.
public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }

    public int PageDirectoryId { get; set; }

    public int LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageDirectoryPath]; key: PageDirectoryId.
public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }

    public int Depth { get; set; }

    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageGroup]; key: PageGroupId.
// The property ParentGroupId reads the column [ParentPageGroupId] (aliased in SQL).
public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageGroupItem]; key: (PageId, PageGroupId).
public class PageGroupItem
{
    public int PageId { get; set; }

    public int PageGroupId { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PagePublishStatusQuery]; key: (PageId, PublishStatusQueryId).
public class PagePublishStatusQuery
{
    public int PageId { get; set; }

    public short PublishStatusQueryId { get; set; }

    public int PageVersionId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageTag]; key: (PageId, TagId).
public class PageTag
{
    public int PageId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageTemplate]; key: PageTemplateId.
public class PageTemplate
{
    public int PageTemplateId { get; set; }

    public int PageTypeId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FullPath { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string? CustomEntityModelType { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageTemplateRegion]; key: PageTemplateRegionId.
public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }

    public int PageTemplateId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsCustomEntityRegion { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageVersion]; key: PageVersionId.
public class PageVersion
{
    public int PageVersionId { get; set; }

    public int PageId { get; set; }

    public int PageTemplateId { get; set; }

    public int DisplayVersion { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? MetaDescription { get; set; }

    public int WorkFlowStatusId { get; set; }

    public bool ExcludeFromSitemap { get; set; }

    public string? OpenGraphTitle { get; set; }

    public string? OpenGraphDescription { get; set; }

    public int? OpenGraphImageId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[PageVersionBlock]; key: PageVersionBlockId.
public class PageVersionBlock
{
    public int PageVersionBlockId { get; set; }

    public int PageVersionId { get; set; }

    public int PageTemplateRegionId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string SerializedData { get; set; } = string.Empty;

    public int Ordering { get; set; }

    public int? PageBlockTypeTemplateId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: Permission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[Permission]; key: PermissionId.
public class Permission
{
    public int PermissionId { get; set; }

    public string? EntityDefinitionCode { get; set; }

    public string PermissionCode { get; set; } = string.Empty;
}
```

FILE: Role.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[Role]; key: RoleId.
public class Role
{
    public int RoleId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? RoleCode { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;
}
```

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[RolePermission]; key: (RoleId, PermissionId).
public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[Tag]; key: TagId.
public class Tag
{
    public int TagId { get; set; }

    public string TagText { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
}
```

FILE: User.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[User]; key: UserId.
public class User
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? DisplayName { get; set; }

    public string? Email { get; set; }

    public string? UniqueEmail { get; set; }

    public string Username { get; set; } = string.Empty;

    public string UniqueUsername { get; set; } = string.Empty;

    public int? EmailDomainId { get; set; }

    public string? Password { get; set; }

    public int? PasswordHashVersion { get; set; }

    public string SecurityStamp { get; set; } = string.Empty;

    public DateTime? DeletedDate { get; set; }

    public DateTime? DeactivatedDate { get; set; }

    public DateTime LastPasswordChangeDate { get; set; }

    public DateTime? LastSignInDate { get; set; }

    public DateTime? PreviousSignInDate { get; set; }

    public bool RequirePasswordChange { get; set; }

    public int RoleId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public bool IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Table: [{{schema}}].[UserArea]; key: UserAreaCode.
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT TOP(1)
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
    [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
    [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
    [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
    [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserAreaCode] = @userAreaCode
  AND [u].[IsSystemAccount] = CAST(0 AS bit)
  AND [u].[DeletedDate] IS NULL
  AND [u].[DeactivatedDate] IS NULL
  AND [u].[UniqueUsername] = @uniqueUsername";

        return connection.Query<User>(
            sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).AsList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
FROM [{{schema}}].[Locale] AS [l]
WHERE [l].[IsActive] = CAST(1 AS bit)
ORDER BY [l].[LocaleName]";

        return connection.Query<Locale>(sql).AsList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [t].[PageBlockTypeId], [t].[Name], [t].[Description], [t].[FileName], [t].[IsArchived],
    [t].[CreateDate], [t].[UpdateDate]
FROM [{{schema}}].[PageBlockType] AS [t]
WHERE [t].[IsArchived] = CAST(0 AS bit)
ORDER BY [t].[Name], [t].[PageBlockTypeId]";

        return connection.Query<PageBlockType>(sql).AsList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]
ORDER BY [d].[PageDirectoryId]";

        return connection.Query<PageDirectory>(sql).AsList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [g].[GroupName] AS [Name],
    [g].[PageGroupId] AS [PageGroupId],
    [g].[ParentPageGroupId] AS [ParentGroupId]
FROM [{{schema}}].[PageGroup] AS [g]
ORDER BY [g].[GroupName]";

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [g].[PageGroupId] AS [PageGroup_PageGroupId],
    [g].[GroupName] AS [PageGroup_GroupName],
    [g].[ParentPageGroupId] AS [PageGroup_ParentGroupId],
    [g].[CreateDate] AS [PageGroup_CreateDate],
    [g].[CreatorId] AS [PageGroup_CreatorId],
    [u].[UserId] AS [Creator_UserId],
    [u].[FirstName] AS [Creator_FirstName],
    [u].[LastName] AS [Creator_LastName],
    [u].[DisplayName] AS [Creator_DisplayName],
    [u].[Email] AS [Creator_Email],
    [u].[UniqueEmail] AS [Creator_UniqueEmail],
    [u].[Username] AS [Creator_Username],
    [u].[UniqueUsername] AS [Creator_UniqueUsername],
    [u].[EmailDomainId] AS [Creator_EmailDomainId],
    [u].[Password] AS [Creator_Password],
    [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
    [u].[SecurityStamp] AS [Creator_SecurityStamp],
    [u].[DeletedDate] AS [Creator_DeletedDate],
    [u].[DeactivatedDate] AS [Creator_DeactivatedDate],
    [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
    [u].[LastSignInDate] AS [Creator_LastSignInDate],
    [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
    [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
    [u].[RoleId] AS [Creator_RoleId],
    [u].[UserAreaCode] AS [Creator_UserAreaCode],
    [u].[IsSystemAccount] AS [Creator_IsSystemAccount],
    [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
    [u].[CreateDate] AS [Creator_CreateDate],
    [u].[CreatorId] AS [Creator_CreatorId],
    (
        SELECT COUNT(*)
        FROM [{{schema}}].[PageGroupItem] AS [i]
        WHERE [g].[PageGroupId] = [i].[PageGroupId]
    ) AS [NumPages]
FROM [{{schema}}].[PageGroup] AS [g]
INNER JOIN [{{schema}}].[User] AS [u] ON [g].[CreatorId] = [u].[UserId]
ORDER BY [g].[GroupName]";

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name], [t].[Description],
    [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
FROM [{{schema}}].[PageTemplate] AS [t]
WHERE [t].[IsArchived] = CAST(0 AS bit)
ORDER BY [t].[FileName]";

        return connection.Query<PageTemplate>(sql).AsList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int pageId)
    {
        const string sql = @"
SELECT TOP(2)
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
    [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]
WHERE [p].[PageId] = @pageId";

        return connection.Query<Page>(sql, new { pageId }).AsList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
SELECT
    [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
FROM [{{schema}}].[PageDirectoryClosure] AS [c]
INNER JOIN [{{schema}}].[PageDirectory] AS [d] ON [c].[AncestorPageDirectoryId] = [d].[PageDirectoryId]
WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
  AND EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
        WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]";

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).AsList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP(1)
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
    [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
    [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
INNER JOIN [{{schema}}].[User] AS [u] ON [v].[CreatorId] = [u].[UserId]
INNER JOIN [{{schema}}].[Page] AS [p] ON [v].[PageId] = [p].[PageId]
INNER JOIN [{{schema}}].[User] AS [u0] ON [p].[CreatorId] = [u0].[UserId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [v].[PageId] = @id
ORDER BY
    CASE WHEN [v].[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
    CASE WHEN [v].[WorkFlowStatusId] = 4 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
    [v].[CreateDate] DESC";

        return connection.Query<PageVersion>(sql, new { id }).AsList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
SELECT TOP(2)
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @pageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).AsList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
SELECT
    [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
FROM [{{schema}}].[PageDirectoryClosure] AS [c]
INNER JOIN [{{schema}}].[PageDirectory] AS [d] ON [c].[AncestorPageDirectoryId] = [d].[PageDirectoryId]
WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
  AND [c].[AncestorPageDirectoryId] <> [c].[DescendantPageDirectoryId]
  AND EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
        WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]";

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).AsList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageDirectoryIds,
        string name = "Page Directory",
        string entityDefinitionCode = "COFDIR")
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId] AS [RootEntityId],
    COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle],
    @name AS [EntityDefinitionName],
    @entityDefinitionCode AS [EntityDefinitionCode]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] IN @pageDirectoryIds";

        return connection.Query(sql, new { pageDirectoryIds, name, entityDefinitionCode }).AsList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [u].[UserId] AS [Creator_UserId],
    [u].[FirstName] AS [Creator_FirstName],
    [u].[LastName] AS [Creator_LastName],
    [u].[DisplayName] AS [Creator_DisplayName],
    [u].[Email] AS [Creator_Email],
    [u].[UniqueEmail] AS [Creator_UniqueEmail],
    [u].[Username] AS [Creator_Username],
    [u].[UniqueUsername] AS [Creator_UniqueUsername],
    [u].[EmailDomainId] AS [Creator_EmailDomainId],
    [u].[Password] AS [Creator_Password],
    [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
    [u].[SecurityStamp] AS [Creator_SecurityStamp],
    [u].[DeletedDate] AS [Creator_DeletedDate],
    [u].[DeactivatedDate] AS [Creator_DeactivatedDate],
    [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
    [u].[LastSignInDate] AS [Creator_LastSignInDate],
    [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
    [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
    [u].[RoleId] AS [Creator_RoleId],
    [u].[UserAreaCode] AS [Creator_UserAreaCode],
    [u].[IsSystemAccount] AS [Creator_IsSystemAccount],
    [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
    [u].[CreateDate] AS [Creator_CreateDate],
    [u].[CreatorId] AS [Creator_CreatorId],
    [d].[PageDirectoryId] AS [PageDirectory_PageDirectoryId],
    [d].[ParentPageDirectoryId] AS [PageDirectory_ParentPageDirectoryId],
    [d].[Name] AS [PageDirectory_Name],
    [d].[UrlPath] AS [PageDirectory_UrlPath],
    [d].[AccessRuleViolationActionId] AS [PageDirectory_AccessRuleViolationActionId],
    [d].[UserAreaCodeForSignInRedirect] AS [PageDirectory_UserAreaCodeForSignInRedirect],
    [d].[CreateDate] AS [PageDirectory_CreateDate],
    [d].[CreatorId] AS [PageDirectory_CreatorId],
    (
        SELECT COUNT(*)
        FROM [{{schema}}].[Page] AS [p]
        WHERE [d].[PageDirectoryId] = [p].[PageDirectoryId]
    ) AS [NumPages]
FROM [{{schema}}].[PageDirectory] AS [d]
INNER JOIN [{{schema}}].[User] AS [u] ON [d].[CreatorId] = [u].[UserId]";

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
    [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
    [b].[UpdateDate]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [b].[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
SELECT TOP(1)
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
    [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
    [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
INNER JOIN [{{schema}}].[Page] AS [p] ON [v].[PageId] = [p].[PageId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [v].[PageId] = @pageId
  AND [v].[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
    [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
    [b].[UpdateDate]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [b].[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
    [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
    [b].[UpdateDate]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [b].[PageVersionId] IN @versionIds";

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).AsList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
SELECT TOP(1)
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
    [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
    [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [v].[PageId] = @pageId
  AND [v].[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPagesAsync
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
    [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]
ORDER BY [p].[PageId]";

        return connection.Query<Page>(sql).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersionsAsync
{
    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [v].[PageId] AS [PageId],
    [v].[PageVersionId] AS [PageVersionId],
    [v].[Title] AS [Title],
    [v].[WorkFlowStatusId] AS [WorkFlowStatusId],
    [v].[CreateDate] AS [CreateDate],
    [v].[ExcludeFromSitemap] AS [ExcludeFromSitemap],
    [v].[PageTemplateId] AS [PageTemplateId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = CAST(0 AS bit)";

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync
{
    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [t].[PageTemplateId] AS [PageTemplateId],
    CASE WHEN EXISTS (
            SELECT 1
            FROM [{{schema}}].[PageTemplateRegion] AS [r]
            WHERE [t].[PageTemplateId] = [r].[PageTemplateId]
              AND [r].[IsCustomEntityRegion] = CAST(0 AS bit))
         THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
    CASE WHEN EXISTS (
            SELECT 1
            FROM [{{schema}}].[PageTemplateRegion] AS [r0]
            WHERE [t].[PageTemplateId] = [r0].[PageTemplateId]
              AND [r0].[IsCustomEntityRegion] = CAST(1 AS bit))
         THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
FROM [{{schema}}].[PageTemplate] AS [t]
WHERE [t].[IsArchived] = CAST(0 AS bit)";

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [r].[PageAccessRuleId], [r].[PageId], [r].[UserAreaCode], [r].[RoleId], [r].[CreateDate], [r].[CreatorId]
FROM [{{schema}}].[PageAccessRule] AS [r]
ORDER BY [r].[UserAreaCode], [r].[RoleId]";

        return connection.Query<PageAccessRule>(sql).AsList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        const string sql = @"
SELECT
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
    [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
INNER JOIN [{{schema}}].[Page] AS [p] ON [q].[PageId] = [p].[PageId]
WHERE [q].[PublishStatusQueryId] = @publishStatusQueryId
  AND [t].[IsArchived] = CAST(0 AS bit)
  AND [q].[PageId] IN @pageIds";

        return connection.Query<Page>(sql, new { publishStatusQueryId, pageIds }).AsList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        const string sql = @"
SELECT TOP(2)
    [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name], [t].[Description],
    [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
FROM [{{schema}}].[PageTemplate] AS [t]
WHERE [t].[PageTemplateId] = @pageTemplateId";

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).AsList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionBlockIds,
        string entityDefinitionCode = "COFPGE",
        string name = "Page")
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId] AS [ChildEntityId],
    [v].[PageId] AS [RootEntityId],
    [v].[Title] AS [RootEntityTitle],
    @entityDefinitionCode AS [EntityDefinitionCode],
    @name AS [EntityDefinitionName],
    CASE WHEN (
            SELECT COUNT(*)
            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
            WHERE [v].[PageVersionId] = [q].[PageVersionId]) = 0
         THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [b].[PageVersionId] = [v].[PageVersionId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [b].[PageVersionBlockId] IN @pageVersionBlockIds";

        return connection.Query(sql, new { pageVersionBlockIds, entityDefinitionCode, name }).AsList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
SELECT TOP(2)
    [b].[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
    [b].[PageVersionId] AS [PageBlock_PageVersionId],
    [b].[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
    [b].[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
    [b].[SerializedData] AS [PageBlock_SerializedData],
    [b].[Ordering] AS [PageBlock_Ordering],
    [b].[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
    [b].[CreateDate] AS [PageBlock_CreateDate],
    [b].[CreatorId] AS [PageBlock_CreatorId],
    [b].[UpdateDate] AS [PageBlock_UpdateDate],
    [t].[FileName] AS [BlockTypeFileName]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [b].[PageVersionBlockId] = @pageVersionBlockId";

        return connection.Query(sql, new { pageVersionBlockId }).AsList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId] AS [PageVersionBlockId]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [b].[PageVersionId] = @pageVersionId
  AND [b].[PageTemplateRegionId] = @pageTemplateRegionId
ORDER BY [b].[Ordering]";

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).AsList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionIds,
        string entityDefinitionCode = "COFPGE",
        string name = "Page")
    {
        const string sql = @"
SELECT
    [v].[PageVersionId] AS [ChildEntityId],
    [v].[PageId] AS [RootEntityId],
    [v].[Title] AS [RootEntityTitle],
    @entityDefinitionCode AS [EntityDefinitionCode],
    @name AS [EntityDefinitionName],
    CASE WHEN (
            SELECT COUNT(*)
            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
            WHERE [v].[PageVersionId] = [q].[PageVersionId]) = 0
         THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
FROM [{{schema}}].[PageVersion] AS [v]
WHERE [v].[PageVersionId] IN @pageVersionIds";

        return connection.Query(sql, new { pageVersionIds, entityDefinitionCode, name }).AsList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
    [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
    [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
INNER JOIN [{{schema}}].[User] AS [u] ON [v].[CreatorId] = [u].[UserId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [v].[PageId] = @id
ORDER BY
    CASE WHEN [v].[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
    [v].[CreateDate] DESC";

        return connection.Query<PageVersion>(sql, new { id }).AsList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [r].[RoleId], [r].[Title], [r].[RoleCode], [r].[UserAreaCode]
FROM [{{schema}}].[Role] AS [r]
WHERE [r].[RoleCode] IS NOT NULL";

        return connection.Query<Role>(sql).AsList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[Email] AS [Email],
    [u].[FirstName] AS [FirstName],
    [u].[LastName] AS [LastName]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[IsSystemAccount] = CAST(0 AS bit)
  AND [u].[DeletedDate] IS NULL
  AND [u].[DeactivatedDate] IS NULL
  AND [u].[UserId] = @userId";

        return connection.Query(sql, new { userId }).AsList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP(2)
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
    [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]
WHERE [p].[PageId] = @id";

        return connection.Query<Page>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP(2)
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
    [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]
WHERE [p].[PageId] = @id";

        return connection.Query<Page>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP(2)
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @id";

        return connection.Query<PageDirectory>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP(2)
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @id";

        return connection.Query<PageDirectory>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id, int draft)
    {
        const string sql = @"
SELECT TOP(2)
    [v].[MetaDescription] AS [MetaDescription],
    [v].[OpenGraphDescription] AS [OpenGraphDescription],
    [v].[OpenGraphImageId] AS [OpenGraphImageId],
    [v].[OpenGraphTitle] AS [OpenGraphTitle],
    [v].[PageId] AS [PageId],
    CASE WHEN [v].[ExcludeFromSitemap] = CAST(0 AS bit) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
    [v].[Title] AS [Title]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = CAST(0 AS bit)
  AND [v].[PageId] = @id
  AND [v].[WorkFlowStatusId] = @draft";

        return connection.Query(sql, new { id, draft }).AsList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP(2)
    [b].[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
    [b].[PageVersionId] AS [PageBlock_PageVersionId],
    [b].[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
    [b].[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
    [b].[SerializedData] AS [PageBlock_SerializedData],
    [b].[Ordering] AS [PageBlock_Ordering],
    [b].[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
    [b].[CreateDate] AS [PageBlock_CreateDate],
    [b].[CreatorId] AS [PageBlock_CreatorId],
    [b].[UpdateDate] AS [PageBlock_UpdateDate],
    [t].[FileName] AS [BlockTypeFileName]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [b].[PageVersionBlockId] = @id";

        return connection.Query(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
    [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
    [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
    [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
    [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[DeletedDate] IS NULL
  AND [u].[IsSystemAccount] = CAST(0 AS bit)
  AND [u].[UserId] = @id";

        return connection.Query<User>(sql, new { id }).AsList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
    [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
    [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
    [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
    [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
INNER JOIN [{{schema}}].[Role] AS [r] ON [u].[RoleId] = [r].[RoleId]
WHERE [u].[UserId] = @userId";

        return connection.Query<User>(sql, new { userId }).AsList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
    [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
    [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
    [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
    [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserAreaCode] = @userAreaCode
  AND ([u].[Email] = @email OR ([u].[Email] IS NULL AND @email IS NULL))";

        return connection.Query<User>(
            sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                email
            }).AsList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
    [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
    [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
    [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
    [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserId] = @userId";

        return connection.Query<User>(sql, new { userId }).AsList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
    [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
    [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
    [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
    [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserAreaCode] = @userAreaCode
  AND [u].[UniqueUsername] = @uniqueUsername";

        return connection.Query<User>(
            sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).AsList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
    [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
    [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
    [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
    [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
INNER JOIN [{{schema}}].[Role] AS [r] ON [u].[RoleId] = [r].[RoleId]
WHERE [u].[UserId] = @userId";

        return connection.Query<User>(sql, new { userId }).AsList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT TOP(2)
    [u].[Email] AS [Email]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserId] = @userId";

        return connection.Query(sql, new { userId }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system-supplied userEmail context entry (the user's e-mail address); ignored and not used anywhere in the translation.",
    "The environment block of the system prompt (working directory, platform, shell, OS version, current date, model name and id); used only to name the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the code is written from the message and from prior knowledge of EF Core, Dapper and the Cofoundry project only.",
    "Query naming: a handler with one live EF query becomes one static class with the handler's class name (file = handler file name). A handler with several live queries becomes one class per query named <HandlerClass>_<SourceMethod>. The method is named after the source method in which the DbSet query chain starts (for example GetUserAsync, Query, QueryBlock, ExecuteAsync, MapInheritedRules), including the Async suffix, although it runs synchronously.",
    "Parameter naming: a captured local variable or method parameter keeps its name (id, userId, pageVersionId, draft, publishStatusQueryId, versionIds, userAreaCode, uniqueUsername, email). A captured member access keeps the member name in camelCase (query.PageId -> pageId, query.Id -> id, dbPage.PageDirectoryId -> pageDirectoryId, page.PageVersionId -> pageVersionId, definition.Name -> name). Parameters are ordered by first appearance in the query expression. Id collections are typed IEnumerable<int> and expanded by Dapper (IN @list).",
    "Queries that exist only as commented-out code were not translated because the input holds no live query for them: GetRegionsAsync in GetPageRegionDetailsByPageVersionIdQueryHandler, the PagePublishStatusQueries branches in GetPageRenderDetailsByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler and GetPageRenderSummaryByIdQueryHandler, and the distinct page count in GetPageTemplateDetailsByIdQueryHandler.",
    "CofoundryDbContext.cs and the *Map.cs files have no file of their own in Dapper. Their mapping (table names, the two renamed columns, keys) is carried by the SQL texts and by a comment in each entity file; every table is written as [{{schema}}].[Table], assuming {{schema}} is replaced with a bare schema name.",
    "Entity classes hold only the scalar column properties, with the names and types of the input. Navigation properties, collection properties, interfaces, helper methods and Obsolete attributes were dropped. ImageAsset.DefaultAnchorLocation and PageGroup.ParentGroupId keep their property names and are read through column aliases from ImageCropAnchorLocationId and ParentPageGroupId.",
    "Include and ThenInclude: the method returns the root entity rows only; related entities are not materialised. Required reference navigations that EF would INNER JOIN are joined so the root row set matches; optional references and collections (LEFT JOIN in EF) are omitted because they do not change the root rows. Where EF adds key columns to ORDER BY for a collection include, the same root ordering is reproduced.",
    "FirstOrDefault is translated as TOP(1). SingleOrDefault is translated as TOP(2), as EF Core generates it; the method returns the 0 to 2 rows and does not throw where EF would throw on a second row.",
    "Projections return List<dynamic> of flat Dapper rows whose columns are named after the projected members in source order. A projected entity member is flattened to <Member>_<Property> (PageGroup_GroupName, Creator_UserId, PageBlock_Ordering). A scalar projection (GetOrderedBlockIds, the Email of ValidateUserAccountVerificationByEmail) returns rows with a single column named after the property.",
    "WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 are inlined as constants in the ORDER BY of GetPageDetailsByIdQueryHandler and GetPageVersionSummariesByPageIdQueryHandler; the enum is not in the input and the values come from knowledge of Cofoundry.",
    "definition.Name and definition.EntityDefinitionCode, evaluated client-side by EF in the projection, are passed as parameters and returned as the columns EntityDefinitionName and EntityDefinitionCode. They are optional parameters whose defaults are the Cofoundry values as remembered (Page Directory / COFDIR, Page / COFPGE).",
    "IsCharType(n) is assumed to map to char(n) non-Unicode, IsNVarCharMaxType to nvarchar(max), and IsUnicode(false) with a max length to varchar. The userAreaCode parameters are therefore sent as ANSI strings through DbString so the comparison is non-Unicode as in EF; all other string parameters are sent as nvarchar.",
    "IsUtc only marks DateTime values as DateTimeKind.Utc on read. Dapper returns the same instants with Kind Unspecified, so the ticks are equal but the Kind differs.",
    "CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input; they are assumed to configure only the UTC handling of CreateDate and UpdateDate and the Creator and Updater foreign keys (CreatorId, UpdaterId), with no column renames.",
    "GetPageVersionSummariesByPageIdQueryHandler: the method Query(int id) is translated without paging, because ToPagedResultAsync and its paging values are not part of the input.",
    "GetRoleDetailsByRoleCodeQueryHandler: ToDictionaryAsync with key and element selectors runs on the client over full Role entities, so the translation returns the Role rows.",
    "GetPageSummariesByIdRangeQueryHandler: the Include on PagePublishStatusQuery is not applied by EF after Select(p => p.Page), so Page rows are returned through inner joins on PageVersion, PageTemplate and Page.",
    "EF Core null semantics are reproduced for the nullable column User.Email (a null @email matches rows whose Email is NULL); for non-nullable columns a null parameter yields no rows, as in EF.",
    "Column names equal property names except for the two renames above, and table names equal the entity class names, as the ToTable(nameof(...)) calls and EF conventions give them."
  ]
}
```