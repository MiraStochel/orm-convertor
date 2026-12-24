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

    public string? Name { get; set; }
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

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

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

    // Reads the column [ImageCropAnchorLocationId]; an SQL text selects it as
    // [ImageCropAnchorLocationId] AS [DefaultAnchorLocation].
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

    public int? AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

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

FILE: PageGroup.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    // Reads the column [ParentPageGroupId]; an SQL text selects it as
    // [ParentPageGroupId] AS [ParentGroupId].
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

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    private const string Sql = """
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

    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>(
            Sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    private const string Sql = """
        SELECT [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
        FROM [{{schema}}].[Locale] AS [l]
        WHERE [l].[IsActive] = CAST(1 AS bit)
        ORDER BY [l].[LocaleName]
        """;

    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        return connection.Query<Locale>(Sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    private const string Sql = """
        SELECT [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName], [p].[IsArchived],
            [p].[CreateDate], [p].[UpdateDate]
        FROM [{{schema}}].[PageBlockType] AS [p]
        WHERE [p].[IsArchived] = CAST(0 AS bit)
        ORDER BY [p].[Name], [p].[PageBlockTypeId]
        """;

    public static List<PageBlockType> Query(IDbConnection connection)
    {
        return connection.Query<PageBlockType>(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    private const string Sql = """
        SELECT [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        ORDER BY [p].[PageDirectoryId]
        """;

    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        return connection.Query<PageDirectory>(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    private const string Sql = """
        SELECT [p].[GroupName] AS [Name], [p].[PageGroupId], [p].[ParentPageGroupId] AS [ParentGroupId]
        FROM [{{schema}}].[PageGroup] AS [p]
        ORDER BY [p].[GroupName]
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    private const string Sql = """
        SELECT
            [p].[PageGroupId] AS [PageGroup_PageGroupId],
            [p].[GroupName] AS [PageGroup_GroupName],
            [p].[ParentPageGroupId] AS [PageGroup_ParentGroupId],
            [p].[CreateDate] AS [PageGroup_CreateDate],
            [p].[CreatorId] AS [PageGroup_CreatorId],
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
                FROM [{{schema}}].[PageGroupItem] AS [p0]
                WHERE [p].[PageGroupId] = [p0].[PageGroupId]
            ) AS [NumPages]
        FROM [{{schema}}].[PageGroup] AS [p]
        INNER JOIN [{{schema}}].[User] AS [u] ON [p].[CreatorId] = [u].[UserId]
        ORDER BY [p].[GroupName]
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    private const string Sql = """
        SELECT [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name],
            [p].[Description], [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType], [p].[IsArchived],
            [p].[CreateDate], [p].[UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS [p]
        WHERE [p].[IsArchived] = CAST(0 AS bit)
        ORDER BY [p].[FileName]
        """;

    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        return connection.Query<PageTemplate>(Sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        WHERE [p].[PageId] = @pageId
        """;

    public static List<Page> ExecuteAsync(IDbConnection connection, int pageId)
    {
        var rows = connection.Query<Page>(Sql, new { pageId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    private const string Sql = """
        SELECT [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId], [p].[Distance]
        FROM [{{schema}}].[PageDirectoryClosure] AS [p]
        WHERE [p].[DescendantPageDirectoryId] = @pageDirectoryId
            AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                WHERE [r].[PageDirectoryId] = [p].[AncestorPageDirectoryId])
        ORDER BY [p].[Distance] DESC, [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId]
        """;

    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<PageDirectoryClosure>(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4
    private const string Sql = """
        SELECT TOP(1)
            [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
            [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
            [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [p]
        INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageId] = @id
        ORDER BY
            CASE WHEN [p].[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
            CASE WHEN [p].[WorkFlowStatusId] = 4 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
            [p].[CreateDate] DESC
        """;

    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        return connection.Query<PageVersion>(Sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE [p].[PageDirectoryId] = @pageDirectoryId
        """;

    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int pageDirectoryId)
    {
        var rows = connection.Query<PageDirectory>(Sql, new { pageDirectoryId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    private const string Sql = """
        SELECT [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId], [p].[Distance]
        FROM [{{schema}}].[PageDirectoryClosure] AS [p]
        WHERE [p].[DescendantPageDirectoryId] = @pageDirectoryId
            AND [p].[AncestorPageDirectoryId] <> [p].[DescendantPageDirectoryId]
            AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                WHERE [r].[PageDirectoryId] = [p].[AncestorPageDirectoryId])
        ORDER BY [p].[Distance] DESC, [p].[AncestorPageDirectoryId], [p].[DescendantPageDirectoryId]
        """;

    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<PageDirectoryClosure>(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    // The entity definition of page directories: name 'Page Directory', code 'COFDIR'.
    private const string Sql = """
        SELECT
            [p].[PageDirectoryId] AS [RootEntityId],
            COALESCE([p].[Name], [p].[UrlPath]) AS [RootEntityTitle],
            N'Page Directory' AS [EntityDefinitionName],
            N'COFDIR' AS [EntityDefinitionCode]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE [p].[PageDirectoryId] IN @pageDirectoryIds
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        return connection.Query(Sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    private const string Sql = """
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
            [p].[PageDirectoryId] AS [PageDirectory_PageDirectoryId],
            [p].[ParentPageDirectoryId] AS [PageDirectory_ParentPageDirectoryId],
            [p].[Name] AS [PageDirectory_Name],
            [p].[UrlPath] AS [PageDirectory_UrlPath],
            [p].[AccessRuleViolationActionId] AS [PageDirectory_AccessRuleViolationActionId],
            [p].[UserAreaCodeForSignInRedirect] AS [PageDirectory_UserAreaCodeForSignInRedirect],
            [p].[CreateDate] AS [PageDirectory_CreateDate],
            [p].[CreatorId] AS [PageDirectory_CreatorId],
            (
                SELECT COUNT(*)
                FROM [{{schema}}].[Page] AS [p0]
                WHERE [p].[PageDirectoryId] = [p0].[PageDirectoryId]
            ) AS [NumPages]
        FROM [{{schema}}].[PageDirectory] AS [p]
        INNER JOIN [{{schema}}].[User] AS [u] ON [p].[CreatorId] = [u].[UserId]
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    private const string Sql = """
        SELECT
            [p].[PageVersionBlockId], [p].[PageVersionId], [p].[PageTemplateRegionId], [p].[PageBlockTypeId],
            [p].[SerializedData], [p].[Ordering], [p].[PageBlockTypeTemplateId], [p].[CreateDate], [p].[CreatorId],
            [p].[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS [p]
        INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageVersionId] = @pageVersionId
        """;

    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync
{
    private const string Sql = """
        SELECT TOP(1)
            [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
            [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
            [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [p]
        INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageId] = @pageId
            AND [p].[PageVersionId] = @pageVersionId
        """;

    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query<PageVersion>(Sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    private const string Sql = """
        SELECT
            [p].[PageVersionBlockId], [p].[PageVersionId], [p].[PageTemplateRegionId], [p].[PageBlockTypeId],
            [p].[SerializedData], [p].[Ordering], [p].[PageBlockTypeTemplateId], [p].[CreateDate], [p].[CreatorId],
            [p].[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS [p]
        INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageVersionId] = @pageVersionId
        """;

    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    private const string Sql = """
        SELECT
            [p].[PageVersionBlockId], [p].[PageVersionId], [p].[PageTemplateRegionId], [p].[PageBlockTypeId],
            [p].[SerializedData], [p].[Ordering], [p].[PageBlockTypeTemplateId], [p].[CreateDate], [p].[CreatorId],
            [p].[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS [p]
        INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageVersionId] IN @versionIds
        """;

    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        return connection.Query<PageVersionBlock>(Sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(1)
            [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
            [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
            [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [p]
        INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageId] = @pageId
            AND [p].[PageVersionId] = @pageVersionId
        """;

    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query<PageVersion>(Sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPagesAsync
{
    private const string Sql = """
        SELECT
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        ORDER BY [p].[PageId]
        """;

    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        return connection.Query<Page>(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersionsAsync
{
    private const string Sql = """
        SELECT
            [p].[PageId],
            [p].[PageVersionId],
            [p].[Title],
            [p].[WorkFlowStatusId],
            [p].[CreateDate],
            [p].[ExcludeFromSitemap],
            [p].[PageTemplateId]
        FROM [{{schema}}].[PageVersion] AS [p]
        INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
        """;

    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync
{
    private const string Sql = """
        SELECT
            [p].[PageTemplateId],
            CASE
                WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS [p0]
                    WHERE [p].[PageTemplateId] = [p0].[PageTemplateId]
                        AND [p0].[IsCustomEntityRegion] = CAST(0 AS bit))
                THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [HasPageRegions],
            CASE
                WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS [p1]
                    WHERE [p].[PageTemplateId] = [p1].[PageTemplateId]
                        AND [p1].[IsCustomEntityRegion] = CAST(1 AS bit))
                THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [HasCustomEntityRegions]
        FROM [{{schema}}].[PageTemplate] AS [p]
        WHERE [p].[IsArchived] = CAST(0 AS bit)
        """;

    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    private const string Sql = """
        SELECT [p].[PageAccessRuleId], [p].[PageId], [p].[UserAreaCode], [p].[RoleId], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageAccessRule] AS [p]
        ORDER BY [p].[UserAreaCode], [p].[RoleId]
        """;

    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        return connection.Query<PageAccessRule>(Sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    // PublishStatusQuery.Latest = 1
    private const string Sql = """
        SELECT
            [p2].[PageId], [p2].[PageDirectoryId], [p2].[LocaleId], [p2].[UrlPath], [p2].[PageTypeId],
            [p2].[CustomEntityDefinitionCode], [p2].[PublishStatusCode], [p2].[PublishDate], [p2].[LastPublishDate],
            [p2].[AccessRuleViolationActionId], [p2].[UserAreaCodeForSignInRedirect], [p2].[CreateDate], [p2].[CreatorId]
        FROM [{{schema}}].[PagePublishStatusQuery] AS [p]
        INNER JOIN [{{schema}}].[PageVersion] AS [p0] ON [p].[PageVersionId] = [p0].[PageVersionId]
        INNER JOIN [{{schema}}].[PageTemplate] AS [p1] ON [p0].[PageTemplateId] = [p1].[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS [p2] ON [p].[PageId] = [p2].[PageId]
        WHERE [p].[PublishStatusQueryId] = CAST(1 AS smallint)
            AND [p1].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageId] IN @pageIds
        """;

    public static List<Page> QueryPages(IDbConnection connection, IEnumerable<int> pageIds)
    {
        return connection.Query<Page>(Sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name],
            [p].[Description], [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType], [p].[IsArchived],
            [p].[CreateDate], [p].[UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS [p]
        WHERE [p].[PageTemplateId] = @pageTemplateId
        """;

    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        var rows = connection.Query<PageTemplate>(Sql, new { pageTemplateId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    // The entity definition of pages: code 'COFPGE', name 'Page'.
    private const string Sql = """
        SELECT
            [p].[PageVersionBlockId] AS [ChildEntityId],
            [p1].[PageId] AS [RootEntityId],
            [p1].[Title] AS [RootEntityTitle],
            N'COFPGE' AS [EntityDefinitionCode],
            N'Page' AS [EntityDefinitionName],
            CASE
                WHEN NOT EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS [p2]
                    WHERE [p1].[PageVersionId] = [p2].[PageVersionId])
                THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersionBlock] AS [p]
        INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
        INNER JOIN [{{schema}}].[PageVersion] AS [p1] ON [p].[PageVersionId] = [p1].[PageVersionId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageVersionBlockId] IN @pageVersionBlockIds
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        return connection.Query(Sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
            [p].[PageVersionId] AS [PageBlock_PageVersionId],
            [p].[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
            [p].[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
            [p].[SerializedData] AS [PageBlock_SerializedData],
            [p].[Ordering] AS [PageBlock_Ordering],
            [p].[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
            [p].[CreateDate] AS [PageBlock_CreateDate],
            [p].[CreatorId] AS [PageBlock_CreatorId],
            [p].[UpdateDate] AS [PageBlock_UpdateDate],
            [p0].[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS [p]
        INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageVersionBlockId] = @pageVersionBlockId
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, int pageVersionBlockId)
    {
        var rows = connection.Query(Sql, new { pageVersionBlockId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    private const string Sql = """
        SELECT [p].[PageVersionBlockId]
        FROM [{{schema}}].[PageVersionBlock] AS [p]
        INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageVersionId] = @pageVersionId
            AND [p].[PageTemplateRegionId] = @pageTemplateRegionId
        ORDER BY [p].[Ordering]
        """;

    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        return connection.Query(Sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    // The entity definition of pages: code 'COFPGE', name 'Page'.
    private const string Sql = """
        SELECT
            [p].[PageVersionId] AS [ChildEntityId],
            [p].[PageId] AS [RootEntityId],
            [p].[Title] AS [RootEntityTitle],
            N'COFPGE' AS [EntityDefinitionCode],
            N'Page' AS [EntityDefinitionName],
            CASE
                WHEN NOT EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS [p0]
                    WHERE [p].[PageVersionId] = [p0].[PageVersionId])
                THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersion] AS [p]
        WHERE [p].[PageVersionId] IN @pageVersionIds
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        return connection.Query(Sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    // WorkFlowStatus.Draft = 1
    private const string Sql = """
        SELECT
            [p].[PageVersionId], [p].[PageId], [p].[PageTemplateId], [p].[DisplayVersion], [p].[Title],
            [p].[MetaDescription], [p].[WorkFlowStatusId], [p].[ExcludeFromSitemap], [p].[OpenGraphTitle],
            [p].[OpenGraphDescription], [p].[OpenGraphImageId], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [p]
        INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageId] = @id
        ORDER BY
            CASE WHEN [p].[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
            [p].[CreateDate] DESC
        """;

    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        return connection.Query<PageVersion>(Sql, new { id }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    private const string Sql = """
        SELECT [r].[RoleId], [r].[Title], [r].[RoleCode], [r].[UserAreaCode]
        FROM [{{schema}}].[Role] AS [r]
        WHERE [r].[RoleCode] IS NOT NULL
        """;

    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        return connection.Query<Role>(Sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2) [u].[Email], [u].[FirstName], [u].[LastName]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[IsSystemAccount] = CAST(0 AS bit)
            AND [u].[DeletedDate] IS NULL
            AND [u].[DeactivatedDate] IS NULL
            AND [u].[UserId] = @userId
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        var rows = connection.Query(Sql, new { userId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        WHERE [p].[PageId] = @id
        """;

    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        var rows = connection.Query<Page>(Sql, new { id }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        WHERE [p].[PageId] = @id
        """;

    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        var rows = connection.Query<Page>(Sql, new { id }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE [p].[PageDirectoryId] = @id
        """;

    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        var rows = connection.Query<PageDirectory>(Sql, new { id }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE [p].[PageDirectoryId] = @id
        """;

    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        var rows = connection.Query<PageDirectory>(Sql, new { id }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    // WorkFlowStatus.Draft = 1
    private const string Sql = """
        SELECT TOP(2)
            [p].[MetaDescription],
            [p].[OpenGraphDescription],
            [p].[OpenGraphImageId],
            [p].[OpenGraphTitle],
            [p].[PageId],
            CASE WHEN [p].[ExcludeFromSitemap] = CAST(0 AS bit) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
            [p].[Title]
        FROM [{{schema}}].[PageVersion] AS [p]
        INNER JOIN [{{schema}}].[PageTemplate] AS [p0] ON [p].[PageTemplateId] = [p0].[PageTemplateId]
        WHERE [p0].[IsArchived] = CAST(0 AS bit)
            AND [p].[PageId] = @id
            AND [p].[WorkFlowStatusId] = 1
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        var rows = connection.Query(Sql, new { id }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [p].[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
            [p].[PageVersionId] AS [PageBlock_PageVersionId],
            [p].[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
            [p].[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
            [p].[SerializedData] AS [PageBlock_SerializedData],
            [p].[Ordering] AS [PageBlock_Ordering],
            [p].[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
            [p].[CreateDate] AS [PageBlock_CreateDate],
            [p].[CreatorId] AS [PageBlock_CreatorId],
            [p].[UpdateDate] AS [PageBlock_UpdateDate],
            [p0].[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS [p]
        INNER JOIN [{{schema}}].[PageBlockType] AS [p0] ON [p].[PageBlockTypeId] = [p0].[PageBlockTypeId]
        WHERE [p].[PageVersionBlockId] = @id
        """;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        var rows = connection.Query(Sql, new { id }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    private const string Sql = """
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

    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        var rows = connection.Query<User>(Sql, new { id }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserId] = @userId
        """;

    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        var rows = connection.Query<User>(Sql, new { userId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserAreaCode] = @userAreaCode
            AND [u].[Email] = @email
        """;

    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string email)
    {
        var rows = connection.Query<User>(
            Sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                email
            }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserId] = @userId
        """;

    public static List<User> Query(IDbConnection connection, int userId)
    {
        var rows = connection.Query<User>(Sql, new { userId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    private const string Sql = """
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

    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        var rows = connection.Query<User>(
            Sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    private const string Sql = """
        SELECT TOP(2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserId] = @userId
        """;

    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        var rows = connection.Query<User>(Sql, new { userId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    private const string Sql = """
        SELECT TOP(2) [u].[Email]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserId] = @userId
        """;

    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        var rows = connection.Query(Sql, new { userId }).ToList();
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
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
    "The interface attached an account context block containing the user's e-mail address; it was ignored and is not used or reproduced anywhere in the translation.",
    "The interface's system prompt supplied environment information (working directory, platform and shell, OS version, current date, the model name, and the statement that the assistant is a Claude agent built on the Claude Agent SDK); only the model name was used, for this report.",
    "No tool was called, no file was read or written, and no search was made."
  ],
  "assumptions": [
    "Nothing was compiled or run (rule 1), so the code and the SQL are untested.",
    "A 'query' is every live (not commented-out) LINQ statement that runs against the DbContext. Statements that the input shows only as comments (GetRegionsAsync, the non-SpecificVersion branches of QueryPageAsync, GetPagesAsync of the id-range handler, the page count in GetPageTemplateDetailsById, the block-type template lookup) are not translated.",
    "Naming of query files: a handler with one live query gives one file and one static class named exactly like the handler; a handler with several live queries gives one file and class per query named <HandlerName>_<SourceMethodName>. The single public static method is named after the source method that holds the LINQ statement (ExecuteAsync, Query, GetUserAsync, MapInheritedRules, ...), with the Async suffix kept although the method is synchronous.",
    "All query classes are in the namespace of the entities (Cofoundry.Domain.Data), as the form asks, not in Cofoundry.Domain or Cofoundry.Domain.Internal.",
    "Parameter names: a source method parameter or local variable keeps its name (userAreaCode, uniqueUsername, id, email, userId, pageVersionId, versionIds); a value read from an object (query.PageId, query.Id, query.PageDirectoryIds, dbPage.PageDirectoryId, page.PageVersionId, pageVersionBlock.PageTemplateRegionId) becomes a parameter named after the last member in camelCase (pageId, id, pageDirectoryIds, pageDirectoryId, pageVersionId, pageTemplateRegionId). Collection parameters are typed IEnumerable<int> and expanded by Dapper's IN @list.",
    "Local variables that hold enum constants are not parameters and are written into the SQL: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4, PublishStatusQuery.Latest = 1 (values recalled from Cofoundry; the input does not define the enums).",
    "The entity-definition values that the source reads from IEntityDefinitionRepository are written as constants: 'Page Directory' / 'COFDIR' for page directories and 'Page' / 'COFPGE' for pages (recalled from Cofoundry).",
    "Queries that return entities return only the rows of the root entity as List<Entity>; Include/ThenInclude data is not loaded, because the entity classes are plain column classes. The foreign keys of the schema guarantee that the joins EF adds for reference includes do not change the root rows.",
    "Where EF adds the root key to ORDER BY because of a collection include (GetAllPageBlockTypeSummaries, GetAllPageDirectoryRoutes, GetPageRouteLookup.GetPagesAsync, both MapInheritedRules), the same key ordering is added; other queries have exactly the ORDER BY of the source and no ORDER BY where the source has none.",
    "FirstOrDefault is TOP(1). SingleOrDefault is TOP(2) followed by an InvalidOperationException when two rows come back, as EF does; a list with zero or one row is returned otherwise.",
    "GetPageVersionSummariesByPageIdQueryHandler.Query(id) returns the whole ordered set; the paging that ToPagedResultAsync(query) applies outside the Query method is not translated, because its parameters are not in the input.",
    "GetRoleCodesAsync returns the Role rows (EF builds the dictionary on the client from the full entities).",
    "Projections return List<dynamic> with one column per projected member, named like the member (for example Name, PageGroupId, ParentGroupId; ShowInSiteMap; IsPreviousVersion). A member that is a whole entity is flattened into columns named <Member>_<Property> (PageGroup_*, Creator_*, PageDirectory_*, PageBlock_*) in the order of the initializer. A scalar projection (Email, PageVersionBlockId) is a row with that one column.",
    "Entity classes keep the property names of the input. Two properties differ from their column and are aliased in SQL: ImageAsset.DefaultAnchorLocation reads [ImageCropAnchorLocationId], PageGroup.ParentGroupId reads [ParentPageGroupId].",
    "Property types follow the columns where the input is stricter than the table: User.IsSystemAccount is bool? (bit NULL), PageDirectory.AccessRuleViolationActionId is int? (int NULL), UserArea.Name is string? (nvarchar NULL). Predicates on IsSystemAccount are written as = CAST(0 AS bit), as EF writes them, so NULL rows are excluded as in the source.",
    "Navigation properties, interfaces, helper methods (GetId, IsEnabled, CanSignIn, GetUniqueCode, ...) and [Obsolete] attributes are removed from the entity classes. The *Map.cs files are merged into the entity classes and the SQL; CofoundryDbContext.cs has no counterpart file because the form allows no repository or configuration class.",
    "CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input; they are assumed to map only the Creator/Updater foreign keys and the UTC flag of CreateDate/UpdateDate, with no column renames.",
    "IsUtc() only sets DateTimeKind.Utc on read in EF; the Dapper entities return the same instants with DateTimeKind.Unspecified.",
    "Parameters compared with char(3) columns (userAreaCode) are sent as ANSI strings through DbString so that the comparison uses the column's non-Unicode collation rules, as EF's char(3) parameter does; other string parameters are sent as nvarchar.",
    "The email and username parameters are assumed non-null, as the source guarantees before the query runs; EF's rewrite to IS NULL for a null parameter is not reproduced."
  ]
}
```