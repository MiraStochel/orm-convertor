FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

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

public class ImageAsset
{
    public int ImageAssetId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    // Read from the column [ImageCropAnchorLocationId] (aliased in SQL).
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

public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    // The column [AccessRuleViolationActionId] of [PageDirectory] is nullable.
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

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    // Read from the column [ParentPageGroupId] (aliased in SQL).
    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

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

    // The column [IsSystemAccount] is nullable.
    public bool? IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    // The column [Name] is nullable.
    public string? Name { get; set; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler_GetUserAsync
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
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
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).AsList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler_GetAllLocales
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
            FROM [{{schema}}].[Locale] AS [l]
            WHERE [l].[IsActive] = CAST(1 AS bit)
            ORDER BY [l].[LocaleName]
            """;

        return connection.Query<Locale>(sql).AsList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler_Query
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName], [p].[IsArchived],
                   [p].[CreateDate], [p].[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS [p]
            WHERE [p].[IsArchived] = CAST(0 AS bit)
            ORDER BY [p].[Name], [p].[PageBlockTypeId]
            """;

        return connection.Query<PageBlockType>(sql).AsList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            ORDER BY [d].[PageDirectoryId]
            """;

        return connection.Query<PageDirectory>(sql).AsList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [g].[GroupName] AS [Name],
                   [g].[PageGroupId] AS [PageGroupId],
                   [g].[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS [g]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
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
                    WHERE [i].[PageGroupId] = [g].[PageGroupId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS [g]
            INNER JOIN [{{schema}}].[User] AS [u] ON [g].[CreatorId] = [u].[UserId]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name], [t].[Description],
                   [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            ORDER BY [t].[FileName]
            """;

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
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @pageId
            """;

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
        const string sql = """
            SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                    WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
            ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).AsList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
            ORDER BY
                CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN [v].[WorkFlowStatusId] = 4 THEN 1 ELSE 0 END DESC,
                [v].[CreateDate] DESC
            """;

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
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @pageDirectoryId
            """;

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
        const string sql = """
            SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
              AND [c].[AncestorPageDirectoryId] <> [c].[DescendantPageDirectoryId]
              AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                    WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
            ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).AsList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageDirectoryIds,
        string name = "Page Directory",
        string entityDefinitionCode = "COFDIR")
    {
        const string sql = """
            SELECT [d].[PageDirectoryId] AS [RootEntityId],
                   COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle],
                   @name AS [EntityDefinitionName],
                   @entityDefinitionCode AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query(sql, new { pageDirectoryIds, name, entityDefinitionCode }).AsList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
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
                    WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS [d]
            INNER JOIN [{{schema}}].[User] AS [u] ON [d].[CreatorId] = [u].[UserId]
            """;

        return connection.Query(sql).AsList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
            """;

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
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @pageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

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
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).AsList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @pageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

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
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                   [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[Page] AS [p]
            ORDER BY [p].[PageId]
            """;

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
        const string sql = """
            SELECT [v].[PageId] AS [PageId],
                   [v].[PageVersionId] AS [PageVersionId],
                   [v].[Title] AS [Title],
                   [v].[WorkFlowStatusId] AS [WorkFlowStatusId],
                   [v].[CreateDate] AS [CreateDate],
                   [v].[ExcludeFromSitemap] AS [ExcludeFromSitemap],
                   [v].[PageTemplateId] AS [PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            """;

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
        const string sql = """
            SELECT [t].[PageTemplateId] AS [PageTemplateId],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PageTemplateRegion] AS [r]
                            WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                              AND [r].[IsCustomEntityRegion] = CAST(0 AS bit))
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PageTemplateRegion] AS [r]
                            WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                              AND [r].[IsCustomEntityRegion] = CAST(1 AS bit))
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            """;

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
        const string sql = """
            SELECT [r].[PageAccessRuleId], [r].[PageId], [r].[UserAreaCode], [r].[RoleId], [r].[CreateDate], [r].[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS [r]
            ORDER BY [r].[UserAreaCode], [r].[RoleId]
            """;

        return connection.Query<PageAccessRule>(sql).AsList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler_QueryPages
{
    public static List<Page> QueryPages(IDbConnection connection, IEnumerable<int> pageIds, short publishStatusQueryId = 1)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                   [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            INNER JOIN [{{schema}}].[Page] AS [p] ON [q].[PageId] = [p].[PageId]
            WHERE [q].[PublishStatusQueryId] = @publishStatusQueryId
              AND [t].[IsArchived] = CAST(0 AS bit)
              AND [q].[PageId] IN @pageIds
            """;

        return connection.Query<Page>(sql, new { publishStatusQueryId, pageIds }).AsList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT TOP(2)
                [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name], [t].[Description],
                [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).AsList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionBlockIds,
        string entityDefinitionCode = "COFPGE",
        string name = "Page")
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @entityDefinitionCode AS [EntityDefinitionCode],
                   @name AS [EntityDefinitionName],
                   CASE WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId])
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [b].[PageVersionId] = [v].[PageVersionId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query(sql, new { pageVersionBlockIds, entityDefinitionCode, name }).AsList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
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
              AND [b].[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query(sql, new { pageVersionBlockId }).AsList();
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
    public static List<PageVersionBlock> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionBlockId }).AsList();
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
        const string sql = """
            SELECT [b].[PageVersionBlockId] AS [PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
              AND [b].[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY [b].[Ordering]
            """;

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).AsList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionIds,
        string entityDefinitionCode = "COFPGE",
        string name = "Page")
    {
        const string sql = """
            SELECT [v].[PageVersionId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @entityDefinitionCode AS [EntityDefinitionCode],
                   @name AS [EntityDefinitionName],
                   CASE WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId])
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            WHERE [v].[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query(sql, new { pageVersionIds, entityDefinitionCode, name }).AsList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler_Query
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                   [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                   [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
            ORDER BY
                CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                [v].[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).AsList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync
{
    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[RoleId], [r].[Title], [r].[RoleCode], [r].[UserAreaCode]
            FROM [{{schema}}].[Role] AS [r]
            WHERE [r].[RoleCode] IS NOT NULL
            """;

        return connection.Query<Role>(sql).AsList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[Email] AS [Email],
                [u].[FirstName] AS [FirstName],
                [u].[LastName] AS [LastName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UserId] = @userId
            """;

        return connection.Query(sql, new { userId }).AsList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id, int draft = 1)
    {
        const string sql = """
            SELECT TOP(2)
                [v].[MetaDescription] AS [MetaDescription],
                [v].[OpenGraphDescription] AS [OpenGraphDescription],
                [v].[OpenGraphImageId] AS [OpenGraphImageId],
                [v].[OpenGraphTitle] AS [OpenGraphTitle],
                [v].[PageId] AS [PageId],
                CASE WHEN [v].[ExcludeFromSitemap] = CAST(0 AS bit)
                     THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
                [v].[Title] AS [Title]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
              AND [v].[WorkFlowStatusId] = @draft
            """;

        return connection.Query(sql, new { id, draft }).AsList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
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
            WHERE [b].[PageVersionBlockId] = @id
            """;

        return connection.Query(sql, new { id }).AsList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[DeletedDate] IS NULL
              AND [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[UserId] = @id
            """;

        return connection.Query<User>(sql, new { id }).AsList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).AsList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string? email)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND ([u].[Email] = @email OR ([u].[Email] IS NULL AND @email IS NULL))
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            email
        }).AsList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler_Query
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).AsList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).AsList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).AsList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync
{
    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2) [u].[Email] AS [Email]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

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
    "A system prompt supplied by the interface (Claude Agent SDK) with environment information: working directory, platform and OS version, shell, current date, model name. Ignored, except that the model name is used for this report.",
    "A context note attached automatically by the interface containing the e-mail address of the user account. Ignored and not reproduced."
  ],
  "assumptions": [
    "A query is every live LINQ chain rooted at _dbContext. Each gets one file and one static class named <HandlerClass>_<SourceMethod>, with one method named after the source method that contains the chain (for example ExecuteAsync, Query, GetUserAsync). The methods are synchronous although some keep the Async suffix of the source name.",
    "Queries that exist only as commented-out code are not translated, because they are not live code and partly depend on extension methods that are not in the input (FilterByStatus, FilterActive and others). These are GetRegionsAsync, the non-SpecificVersion branches of the two QueryPageAsync methods, GetPagesAsync of GetPageRenderDetailsByIdRangeQueryHandler and the page count in GetPageTemplateDetailsByIdQueryHandler.",
    "GetPageVersionBlockRenderDetailsByIdQueryHandler gets three files: QueryBlock (the chain as written, returning PageVersionBlock rows), ExecuteAsync (QueryBlock composed with the projection PageBlock + BlockTypeFileName, as it is actually executed) and GetOrderedBlockIds.",
    "Parameter names: a parameter of the source method keeps its name (id, userAreaCode, uniqueUsername, pageVersionBlockId), a captured local keeps its name (userId, email, pageVersionId, versionIds, draft, publishStatusQueryId), and a captured member access x.Member becomes the camel-cased member name (query.PageId -> pageId, query.Id -> id, dbPage.PageDirectoryId -> pageDirectoryId, page.PageVersionId -> pageVersionId, pageVersionBlock.PageTemplateRegionId -> pageTemplateRegionId, definition.Name -> name, definition.EntityDefinitionCode -> entityDefinitionCode).",
    "Values the source derives from constants or from the entity definition repository are optional parameters with defaults recalled from Cofoundry and not verified here: draft = 1 (WorkFlowStatus.Draft), publishStatusQueryId = 1 (PublishStatusQuery.Latest), 'Page Directory'/'COFDIR' for the page directory entity definition and 'Page'/'COFPGE' for the page entity definition. Because optional parameters must be last, QueryPages takes pageIds before publishStatusQueryId.",
    "The inline constants (int)WorkFlowStatus.Draft and (int)WorkFlowStatus.Published are assumed to be 1 and 4.",
    "Entity classes hold only the scalar column properties. Navigation properties, interfaces, helper methods and [Obsolete] attributes are removed. Property names are kept from the input; ImageAsset.DefaultAnchorLocation reads column ImageCropAnchorLocationId and PageGroup.ParentGroupId reads column ParentPageGroupId through SQL aliases.",
    "Property types follow the columns where the input model and the table disagree on nullability: User.IsSystemAccount is bool?, PageDirectory.AccessRuleViolationActionId is int?, UserArea.Name is string?. EF Core itself would throw on a NULL in these columns.",
    "Include/ThenInclude only load related data and do not change which root rows are returned, since the required foreign keys are NOT NULL and enforced. They are therefore translated as the root rows only; related entities are not loaded. Joins are written only where a filter needs them (PageTemplate.IsArchived, PageBlockType.IsArchived).",
    "Where EF Core adds key columns to ORDER BY because of a collection Include, the same tie-break is reproduced: PageBlockTypeId after Name, PageDirectoryId, PageId, and AncestorPageDirectoryId/DescendantPageDirectoryId after Distance DESC.",
    "FirstOrDefault is translated as TOP(1) and SingleOrDefault as TOP(2), as EF Core does; the method returns the fetched rows as a list (0, 1 or at most 2 rows) and does not throw on a second row.",
    "GetPageVersionSummariesByPageIdQueryHandler.Query is translated without paging, because ToPagedResultAsync is not part of the input.",
    "GetRoleCodesAsync returns whole Role rows, because ToDictionaryAsync with key and element selectors runs on the client over full entities.",
    "Projections return List<dynamic> with one column per projected member under the member name. A member that is a whole entity is flattened into columns named <Member>_<Property> (for example PageGroup_GroupName, Creator_UserId, PageBlock_Ordering). A scalar projection (Email, PageVersionBlockId) is one column with that name.",
    "The definition name and code in the micro-summary projections are passed as SQL parameters and returned as columns EntityDefinitionName and EntityDefinitionCode.",
    "Comparisons against the char(3) column UserAreaCode use a DbString with IsAnsi = true (a varchar parameter), to keep the non-Unicode comparison EF Core performs with its char parameter. Other string parameters are sent as nvarchar.",
    "Email == email on the nullable Email column keeps the C# null semantics of EF Core (a null parameter matches NULL). Comparisons on non-nullable columns use plain '='.",
    "Collection parameters (Contains) use Dapper's list expansion (IN @list). An empty list returns no rows, as in EF Core; lists beyond the SQL Server limit of 2100 parameters are not supported.",
    "DateTime values are returned with DateTimeKind.Unspecified, whereas the IsUtc() conversions of the input mark them as Utc. The date and time values are identical, and process and server run in UTC.",
    "Query classes are placed in the namespace of the entities, Cofoundry.Domain.Data.",
    "No tool was used and nothing was looked up; the answer is based only on the message and prior knowledge of EF Core, Dapper and Cofoundry."
  ]
}
```