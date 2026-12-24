FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Row of the table [{{schema}}].[EmailDomain].
/// </summary>
public class EmailDomain
{
    public int EmailDomainId { get; set; }

    public string Name { get; set; } = string.Empty;

    public byte[] NameHash { get; set; } = Array.Empty<byte>();

    public DateTime CreateDate { get; set; }
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Row of the table [{{schema}}].[ImageAsset]. The property
/// <see cref="DefaultAnchorLocation"/> reads the column [ImageCropAnchorLocationId],
/// so an SQL text selects it as "[ImageCropAnchorLocationId] AS [DefaultAnchorLocation]".
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[ImageAssetGroup].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[ImageAssetGroupItem].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[ImageAssetTag].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[Locale].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[Page].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageAccessRule].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageBlockType].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageBlockTypeTemplate].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageDirectory]. The column
/// [AccessRuleViolationActionId] is nullable in the table, so the property is nullable.
/// </summary>
public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int? AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Row of the table [{{schema}}].[PageDirectoryAccessRule].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageDirectoryClosure].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageDirectoryLocale].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageDirectoryPath].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageGroup]. The property <see cref="ParentGroupId"/>
/// reads the column [ParentPageGroupId], so an SQL text selects it as
/// "[ParentPageGroupId] AS [ParentGroupId]".
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageGroupItem].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PagePublishStatusQuery].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageTag].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageTemplate].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageTemplateRegion].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageVersion].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[PageVersionBlock].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[Permission].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[Role].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[RolePermission].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[Tag].
/// </summary>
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

/// <summary>
/// Row of the table [{{schema}}].[User]. The column [IsSystemAccount] is nullable
/// in the table, so the property is nullable.
/// </summary>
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

    public bool? IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Row of the table [{{schema}}].[UserArea]. The column [Name] is nullable
/// in the table, so the property is nullable.
/// </summary>
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string? Name { get; set; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT TOP(1)
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[IsSystemAccount] = CAST(0 AS bit)
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
              AND u.[UniqueUsername] = @uniqueUsername";

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = @"
            SELECT l.[LocaleId], l.[ParentLocaleId], l.[IETFLanguageTag], l.[LocaleName], l.[IsActive]
            FROM [{{schema}}].[Locale] AS l
            WHERE l.[IsActive] = CAST(1 AS bit)
            ORDER BY l.[LocaleName]";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.[PageBlockTypeId], t.[Name], t.[Description], t.[FileName], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS t
            WHERE t.[IsArchived] = CAST(0 AS bit)
            ORDER BY t.[Name], t.[PageBlockTypeId]";

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                   d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            ORDER BY d.[PageDirectoryId]";

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.[GroupName] AS [Name], g.[PageGroupId] AS [PageGroupId], g.[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.[GroupName]";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT
                g.[PageGroupId] AS [PageGroup_PageGroupId],
                g.[GroupName] AS [PageGroup_GroupName],
                g.[ParentPageGroupId] AS [PageGroup_ParentGroupId],
                g.[CreateDate] AS [PageGroup_CreateDate],
                g.[CreatorId] AS [PageGroup_CreatorId],
                u.[UserId] AS [Creator_UserId],
                u.[FirstName] AS [Creator_FirstName],
                u.[LastName] AS [Creator_LastName],
                u.[DisplayName] AS [Creator_DisplayName],
                u.[Email] AS [Creator_Email],
                u.[UniqueEmail] AS [Creator_UniqueEmail],
                u.[Username] AS [Creator_Username],
                u.[UniqueUsername] AS [Creator_UniqueUsername],
                u.[EmailDomainId] AS [Creator_EmailDomainId],
                u.[Password] AS [Creator_Password],
                u.[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                u.[SecurityStamp] AS [Creator_SecurityStamp],
                u.[DeletedDate] AS [Creator_DeletedDate],
                u.[DeactivatedDate] AS [Creator_DeactivatedDate],
                u.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                u.[LastSignInDate] AS [Creator_LastSignInDate],
                u.[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                u.[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                u.[RoleId] AS [Creator_RoleId],
                u.[UserAreaCode] AS [Creator_UserAreaCode],
                u.[IsSystemAccount] AS [Creator_IsSystemAccount],
                u.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                u.[CreateDate] AS [Creator_CreateDate],
                u.[CreatorId] AS [Creator_CreatorId],
                (SELECT COUNT(*)
                 FROM [{{schema}}].[PageGroupItem] AS i
                 WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS u ON u.[UserId] = g.[CreatorId]
            ORDER BY g.[GroupName]";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                   t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = CAST(0 AS bit)
            ORDER BY t.[FileName]";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                   p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @pageId";

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                    WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId]";

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4
        const string sql = @"
            SELECT TOP(1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND v.[PageId] = @id
            ORDER BY
                CASE WHEN v.[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
                CASE WHEN v.[WorkFlowStatusId] = 4 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
                v.[CreateDate] DESC";

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                   d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @pageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                    WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId]";

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageDirectoryIds,
        string entityDefinitionName,
        string entityDefinitionCode)
    {
        const string sql = @"
            SELECT d.[PageDirectoryId] AS [RootEntityId],
                   COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle],
                   @entityDefinitionName AS [EntityDefinitionName],
                   @entityDefinitionCode AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] IN @pageDirectoryIds";

        return connection.Query(sql, new { pageDirectoryIds, entityDefinitionName, entityDefinitionCode }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT
                u.[UserId] AS [Creator_UserId],
                u.[FirstName] AS [Creator_FirstName],
                u.[LastName] AS [Creator_LastName],
                u.[DisplayName] AS [Creator_DisplayName],
                u.[Email] AS [Creator_Email],
                u.[UniqueEmail] AS [Creator_UniqueEmail],
                u.[Username] AS [Creator_Username],
                u.[UniqueUsername] AS [Creator_UniqueUsername],
                u.[EmailDomainId] AS [Creator_EmailDomainId],
                u.[Password] AS [Creator_Password],
                u.[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                u.[SecurityStamp] AS [Creator_SecurityStamp],
                u.[DeletedDate] AS [Creator_DeletedDate],
                u.[DeactivatedDate] AS [Creator_DeactivatedDate],
                u.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                u.[LastSignInDate] AS [Creator_LastSignInDate],
                u.[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                u.[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                u.[RoleId] AS [Creator_RoleId],
                u.[UserAreaCode] AS [Creator_UserAreaCode],
                u.[IsSystemAccount] AS [Creator_IsSystemAccount],
                u.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                u.[CreateDate] AS [Creator_CreateDate],
                u.[CreatorId] AS [Creator_CreatorId],
                d.[PageDirectoryId] AS [PageDirectory_PageDirectoryId],
                d.[ParentPageDirectoryId] AS [PageDirectory_ParentPageDirectoryId],
                d.[Name] AS [PageDirectory_Name],
                d.[UrlPath] AS [PageDirectory_UrlPath],
                d.[AccessRuleViolationActionId] AS [PageDirectory_AccessRuleViolationActionId],
                d.[UserAreaCodeForSignInRedirect] AS [PageDirectory_UserAreaCodeForSignInRedirect],
                d.[CreateDate] AS [PageDirectory_CreateDate],
                d.[CreatorId] AS [PageDirectory_CreatorId],
                (SELECT COUNT(*)
                 FROM [{{schema}}].[Page] AS p
                 WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS u ON u.[UserId] = d.[CreatorId]";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND b.[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
            SELECT TOP(1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND b.[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND b.[PageVersionId] IN @versionIds";

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
            SELECT TOP(1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPagesAsync
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                   p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            ORDER BY p.[PageId]";

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersionsAsync
{
    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT v.[PageId] AS [PageId],
                   v.[PageVersionId] AS [PageVersionId],
                   v.[Title] AS [Title],
                   v.[WorkFlowStatusId] AS [WorkFlowStatusId],
                   v.[CreateDate] AS [CreateDate],
                   v.[ExcludeFromSitemap] AS [ExcludeFromSitemap],
                   v.[PageTemplateId] AS [PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync
{
    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.[PageTemplateId] AS [PageTemplateId],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PageTemplateRegion] AS r
                            WHERE r.[PageTemplateId] = t.[PageTemplateId]
                              AND r.[IsCustomEntityRegion] = CAST(0 AS bit))
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PageTemplateRegion] AS r
                            WHERE r.[PageTemplateId] = t.[PageTemplateId]
                              AND r.[IsCustomEntityRegion] = CAST(1 AS bit))
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = CAST(0 AS bit)";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.[UserAreaCode], r.[RoleId]";

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        const string sql = @"
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                   p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = q.[PageId]
            WHERE q.[PublishStatusQueryId] = @publishStatusQueryId
              AND t.[IsArchived] = CAST(0 AS bit)
              AND q.[PageId] IN @pageIds";

        return connection.Query<Page>(sql, new { publishStatusQueryId, pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        const string sql = @"
            SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                   t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[PageTemplateId] = @pageTemplateId";

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionBlockIds,
        string entityDefinitionCode,
        string entityDefinitionName)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   @entityDefinitionCode AS [EntityDefinitionCode],
                   @entityDefinitionName AS [EntityDefinitionName],
                   CASE WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS q
                            WHERE q.[PageVersionId] = v.[PageVersionId])
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = b.[PageVersionId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND b.[PageVersionBlockId] IN @pageVersionBlockIds";

        return connection.Query(sql, new { pageVersionBlockIds, entityDefinitionCode, entityDefinitionName }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
                   b.[PageVersionId] AS [PageBlock_PageVersionId],
                   b.[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
                   b.[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
                   b.[SerializedData] AS [PageBlock_SerializedData],
                   b.[Ordering] AS [PageBlock_Ordering],
                   b.[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
                   b.[CreateDate] AS [PageBlock_CreateDate],
                   b.[CreatorId] AS [PageBlock_CreatorId],
                   b.[UpdateDate] AS [PageBlock_UpdateDate],
                   t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND b.[PageVersionBlockId] = @pageVersionBlockId";

        return connection.Query(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId] AS [PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND b.[PageVersionId] = @pageVersionId
              AND b.[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY b.[Ordering]";

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock
{
    public static List<PageVersionBlock> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND b.[PageVersionBlockId] = @pageVersionBlockId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionIds,
        string entityDefinitionCode,
        string entityDefinitionName)
    {
        const string sql = @"
            SELECT v.[PageVersionId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   @entityDefinitionCode AS [EntityDefinitionCode],
                   @entityDefinitionName AS [EntityDefinitionName],
                   CASE WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS q
                            WHERE q.[PageVersionId] = v.[PageVersionId])
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.[PageVersionId] IN @pageVersionIds";

        return connection.Query(sql, new { pageVersionIds, entityDefinitionCode, entityDefinitionName }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        // WorkFlowStatus.Draft = 1
        const string sql = @"
            SELECT v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                   v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                   v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND v.[PageId] = @id
            ORDER BY
                CASE WHEN v.[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
                v.[CreateDate] DESC";

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.[RoleId], r.[Title], r.[RoleCode], r.[UserAreaCode]
            FROM [{{schema}}].[Role] AS r
            WHERE r.[RoleCode] IS NOT NULL";

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.[Email] AS [Email], u.[FirstName] AS [FirstName], u.[LastName] AS [LastName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[IsSystemAccount] = CAST(0 AS bit)
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
              AND u.[UserId] = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                   p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @id";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                   p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @id";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                   d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @id";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                   d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @id";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id, int draft)
    {
        const string sql = @"
            SELECT v.[MetaDescription] AS [MetaDescription],
                   v.[OpenGraphDescription] AS [OpenGraphDescription],
                   v.[OpenGraphImageId] AS [OpenGraphImageId],
                   v.[OpenGraphTitle] AS [OpenGraphTitle],
                   v.[PageId] AS [PageId],
                   CASE WHEN v.[ExcludeFromSitemap] = CAST(0 AS bit) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
                   v.[Title] AS [Title]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
              AND v.[PageId] = @id
              AND v.[WorkFlowStatusId] = @draft";

        return connection.Query(sql, new { id, draft }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT b.[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
                   b.[PageVersionId] AS [PageBlock_PageVersionId],
                   b.[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
                   b.[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
                   b.[SerializedData] AS [PageBlock_SerializedData],
                   b.[Ordering] AS [PageBlock_Ordering],
                   b.[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
                   b.[CreateDate] AS [PageBlock_CreateDate],
                   b.[CreatorId] AS [PageBlock_CreatorId],
                   b.[UpdateDate] AS [PageBlock_UpdateDate],
                   t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id";

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                   u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                   u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                   u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                   u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[DeletedDate] IS NULL
              AND u.[IsSystemAccount] = CAST(0 AS bit)
              AND u.[UserId] = @id";

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                   u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                   u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                   u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                   u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
            SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                   u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                   u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                   u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                   u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND (u.[Email] = @email OR (u.[Email] IS NULL AND @email IS NULL))";

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            email
        }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                   u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                   u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                   u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                   u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                   u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                   u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                   u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                   u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[UniqueUsername] = @uniqueUsername";

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                   u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                   u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                   u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                   u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.[Email] AS [Email]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId";

        return connection.Query(sql, new { userId }).ToList();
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
    "A system-reminder block injected by the interface with the e-mail address of the user account: ignored and not reproduced.",
    "An environment block injected by the interface (working directory, platform, shell, OS version, current date): ignored.",
    "The system prompt of the interface, used only to name the model in this report."
  ],
  "assumptions": [
    "Unit of translation: every EF Core query that the input still contains as live code is one query file. Queries that the input only shows as comments (GetRegionsAsync, the PagePublishStatusQueries branches of the render handlers, GetPagesAsync of GetPageRenderDetailsByIdRangeQueryHandler, the page count of GetPageTemplateDetailsByIdQueryHandler, GetCustomTemplate) are not translated.",
    "Naming: a handler with one live query keeps its file name and class name (e.g. GetAllActiveLocalesQueryHandler.cs / GetAllActiveLocalesQueryHandler) and the method has the name of the source method that holds the query (ExecuteAsync, GetUserAsync, Query, ...). A handler with several live queries gets one file per query named <Handler>_<SourceMethod>.cs with a class of the same name. Methods keep the source name including the 'Async' suffix although they are synchronous, as the required signature returns List<TRow>.",
    "QueryBlock(int pageVersionBlockId) of GetPageVersionBlockRenderDetailsByIdQueryHandler is a composable base query that the source only executes with the projection of ExecuteAsync; it is translated both on its own (..._QueryBlock) and composed with the projection (..._ExecuteAsync).",
    "All query classes are in the namespace of the entity classes (Cofoundry.Domain.Data), as the form of the answer requires, although the source handlers are in Cofoundry.Domain.Internal / Cofoundry.Domain.",
    "Parameters: the handler argument types (the *Query objects, IExecutionContext, PageRenderDetails, the entity definition) are not part of the input, so each value captured by a query became one scalar or list parameter. Locals and method parameters keep their names (userAreaCode, uniqueUsername, id, userId, pageVersionId, versionIds, draft, publishStatusQueryId, email, pageVersionBlockId); a captured member access is named after the member in camelCase (query.PageId -> pageId, query.Id -> id, query.UserId -> userId, query.PageDirectoryIds -> pageDirectoryIds, query.PageIds -> pageIds, query.PageVersionIds -> pageVersionIds, query.PageVersionBlockIds -> pageVersionBlockIds, query.PageTemplateId -> pageTemplateId, query.UserAreaCode -> userAreaCode, dbPage.PageDirectoryId / dbPageDirectory.PageDirectoryId -> pageDirectoryId, page.PageVersionId -> pageVersionId, pageVersionBlock.PageVersionId / .PageTemplateRegionId -> pageVersionId / pageTemplateRegionId). definition.Name and definition.EntityDefinitionCode became the parameters entityDefinitionName and entityDefinitionCode and are returned as columns through the SQL. Parameters are ordered by first appearance in the query expression. Collection parameters are IEnumerable<int> and are expanded by Dapper (IN @list).",
    "Enum constants written inline in the source are taken from prior knowledge of Cofoundry: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4. Where the source passes them through a local (draft, publishStatusQueryId) they are parameters.",
    "Terminal operators: FirstOrDefaultAsync is translated as SELECT TOP(1) (GetUserAsync, GetPageVersionByIdAsync, QueryPageAsync); SingleOrDefaultAsync returns all matching rows without TOP and does not throw when more than one row matches (EF Core would throw); ToDictionaryAsync / ToArrayAsync / ToListAsync return the rows of the query. The paging of ToPagedResultAsync in GetPageVersionSummariesByPageIdQueryHandler is outside the Query(int id) method and is not applied.",
    "Include / ThenInclude: the entity classes carry no navigation properties, so a query with Include returns the rows of its root entity only. Joins that EF Core emits only to load a required navigation are omitted because the foreign keys of the DDL (assumed enabled and trusted) guarantee that they filter nothing; joins needed for a filter or a projected value are kept. Where EF Core appends the key of the root to ORDER BY because of a collection Include, the same ordering is written (PageBlockType: Name, PageBlockTypeId; PageDirectory: PageDirectoryId; Page: PageId; PageDirectoryClosure: Distance DESC, AncestorPageDirectoryId, DescendantPageDirectoryId).",
    "Projections return List<dynamic> with one column per projected member under the member name. A projected whole entity is flattened into columns prefixed with the member name and an underscore (PageGroup_*, Creator_*, PageDirectory_*, PageBlock_*), in the order of the projection; renamed columns appear under the property name (PageGroup_ParentGroupId). A scalar projection (GetOrderedBlockIds, the Email of RunAdditionalValidationAsync) is a one-column dynamic row named PageVersionBlockId / Email.",
    "The map classes (*Map.cs) and CofoundryDbContext.cs have no Dapper counterpart (no configuration is allowed): table names, the schema {{schema}} and the two column renames (ImageAsset.DefaultAnchorLocation <- ImageCropAnchorLocationId, PageGroup.ParentGroupId <- ParentPageGroupId) are expressed in the SQL texts and documented on the entity classes. Navigation properties, interfaces, methods and [Obsolete] attributes of the entities are dropped.",
    "Entity property types follow the columns: User.IsSystemAccount (bit NULL) is bool?, PageDirectory.AccessRuleViolationActionId (int NULL) is int?, UserArea.Name (nvarchar NULL) is string?; all other types are those of the input. Predicates keep the EF Core semantics for a column it treats as required (e.g. !u.IsSystemAccount is IsSystemAccount = 0, so NULL rows are excluded, as in the SQL EF Core generates).",
    "The userAreaCode parameters compared with the char(3) column UserAreaCode are sent as non-Unicode strings (Dapper DbString with IsAnsi = true), as EF Core does for a column mapped with IsCharType(3), so the comparison uses the non-Unicode rules of the SQL collation. u.Email == email is written null-safe to keep the C# null semantics of EF Core.",
    "DateTime values are returned by Dapper with DateTimeKind.Unspecified; the IsUtc() value converters of the EF model (Kind = Utc) are not reproduced, the ticks are identical and the process runs in UTC.",
    "Table and column names are bracketed ([{{schema}}].[User], ...) because User, Role and Page collide with or resemble T-SQL keywords; {{schema}} is assumed to be replaced with a bare schema name, as in the DDL."
  ]
}
```