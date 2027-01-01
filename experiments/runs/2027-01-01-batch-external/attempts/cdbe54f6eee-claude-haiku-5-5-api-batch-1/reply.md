FILE: EmailDomain.cs | CSharpEntity
```csharp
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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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

FILE: PageTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTag
{
    public int PageId { get; set; }

    public int TagId { get; set; }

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

FILE: PageTemplate.cs | CSharpEntity
```csharp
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

    public bool IsSystemAccount { get; set; }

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

    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1)
                [UserId], [FirstName], [LastName], [DisplayName], [Email], [UniqueEmail], [Username], [UniqueUsername],
                [EmailDomainId], [Password], [PasswordHashVersion], [SecurityStamp], [DeletedDate], [DeactivatedDate],
                [LastPasswordChangeDate], [LastSignInDate], [PreviousSignInDate], [RequirePasswordChange], [RoleId],
                [UserAreaCode], [IsSystemAccount], [AccountVerifiedDate], [CreateDate], [CreatorId]
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [IsSystemAccount] = 0
              AND [DeletedDate] IS NULL
              AND [DeactivatedDate] IS NULL
              AND [UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT [LocaleId], [ParentLocaleId], [IETFLanguageTag], [LocaleName], [IsActive]
            FROM [{{schema}}].[Locale]
            WHERE [IsActive] = 1
            ORDER BY [LocaleName]
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<dynamic> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT b.[PageBlockTypeId], b.[Name], b.[Description], b.[FileName], b.[IsArchived], b.[CreateDate], b.[UpdateDate],
                   t.[PageBlockTypeTemplateId],
                   t.[Name] AS [TemplateName], t.[Description] AS [TemplateDescription],
                   t.[FileName] AS [TemplateFileName], t.[CreateDate] AS [TemplateCreateDate]
            FROM [{{schema}}].[PageBlockType] AS b
            LEFT JOIN [{{schema}}].[PageBlockTypeTemplate] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[IsArchived] = 0
            ORDER BY b.[Name], b.[PageBlockTypeId], t.[PageBlockTypeTemplateId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<dynamic> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
                   d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
                   ar.[PageDirectoryAccessRuleId], ar.[UserAreaCode] AS [AccessRuleUserAreaCode],
                   ar.[RoleId] AS [AccessRuleRoleId], ar.[CreateDate] AS [AccessRuleCreateDate], ar.[CreatorId] AS [AccessRuleCreatorId],
                   l.[PageDirectoryLocaleId], l.[LocaleId], l.[UrlPath] AS [LocaleUrlPath],
                   l.[CreateDate] AS [LocaleCreateDate], l.[CreatorId] AS [LocaleCreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS ar ON ar.[PageDirectoryId] = d.[PageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryLocale] AS l ON l.[PageDirectoryId] = d.[PageDirectoryId]
            ORDER BY d.[PageDirectoryId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT [GroupName] AS [Name], [PageGroupId], [ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup]
            ORDER BY [GroupName]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[PageGroupId], g.[GroupName], g.[ParentPageGroupId] AS [ParentGroupId],
                   g.[CreateDate], g.[CreatorId],
                   c.[FirstName] AS [CreatorFirstName], c.[LastName] AS [CreatorLastName],
                   c.[DisplayName] AS [CreatorDisplayName], c.[Username] AS [CreatorUsername], c.[Email] AS [CreatorEmail],
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = g.[CreatorId]
            ORDER BY g.[GroupName]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT [PageTemplateId], [PageTypeId], [FileName], [FullPath], [Name], [Description],
                   [CustomEntityDefinitionCode], [CustomEntityModelType], [IsArchived], [CreateDate], [UpdateDate]
            FROM [{{schema}}].[PageTemplate]
            WHERE [IsArchived] = 0
            ORDER BY [FileName]
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<dynamic> GetPageAccessRuleSetDetailsByPageId(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect],
                   r.[PageAccessRuleId], r.[UserAreaCode] AS [AccessRuleUserAreaCode], r.[RoleId] AS [AccessRuleRoleId]
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
            WHERE p.[PageId] = @pageId
            """;

        return connection.Query<dynamic>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdInheritedRules
{
    public static List<dynamic> GetInheritedPageDirectoryRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                   a.[PageDirectoryId], a.[ParentPageDirectoryId], a.[Name], a.[UrlPath], a.[AccessRuleViolationActionId],
                   a.[UserAreaCodeForSignInRedirect], a.[CreateDate], a.[CreatorId],
                   pp.[Depth], pp.[FullUrlPath],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [AccessRuleUserAreaCode], r.[RoleId] AS [AccessRuleRoleId]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] AS pp ON pp.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = a.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS x
                          WHERE x.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<dynamic> GetPageDetailsById(IDbConnection connection, int pageId)
    {
        const int draftWorkFlowStatusId = 1;
        const int publishedWorkFlowStatusId = 2;

        const string sql = """
            WITH sv AS
            (
                SELECT TOP (1) v.*
                FROM [{{schema}}].[PageVersion] AS v
                INNER JOIN [{{schema}}].[PageTemplate] AS pt ON pt.[PageTemplateId] = v.[PageTemplateId]
                WHERE pt.[IsArchived] = 0
                  AND v.[PageId] = @pageId
                ORDER BY CASE WHEN v.[WorkFlowStatusId] = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                         CASE WHEN v.[WorkFlowStatusId] = @publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                         v.[CreateDate] DESC
            )
            SELECT sv.*,
                   vc.[FirstName] AS [VersionCreatorFirstName], vc.[LastName] AS [VersionCreatorLastName],
                   vc.[DisplayName] AS [VersionCreatorDisplayName], vc.[Username] AS [VersionCreatorUsername],
                   vc.[Email] AS [VersionCreatorEmail],
                   p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
                   p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
                   p.[UserAreaCodeForSignInRedirect], p.[CreateDate] AS [PageCreateDate], p.[CreatorId] AS [PageCreatorId],
                   pc.[FirstName] AS [PageCreatorFirstName], pc.[LastName] AS [PageCreatorLastName],
                   pc.[DisplayName] AS [PageCreatorDisplayName], pc.[Username] AS [PageCreatorUsername],
                   pc.[Email] AS [PageCreatorEmail],
                   t.[FileName] AS [TemplateFileName], t.[Name] AS [TemplateName], t.[FullPath] AS [TemplateFullPath],
                   oi.[ImageAssetId] AS [OpenGraphImageAssetId], oi.[FileName] AS [OpenGraphImageFileName],
                   oi.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk], oi.[FileExtension] AS [OpenGraphImageFileExtension],
                   oi.[VerificationToken] AS [OpenGraphImageVerificationToken], oi.[WidthInPixels] AS [OpenGraphImageWidthInPixels],
                   oi.[HeightInPixels] AS [OpenGraphImageHeightInPixels], oi.[ImageCropAnchorLocationId] AS [OpenGraphImageDefaultAnchorLocation],
                   oi.[Title] AS [OpenGraphImageTitle], oi.[FileUpdateDate] AS [OpenGraphImageFileUpdateDate],
                   tg.[TagText]
            FROM sv
            INNER JOIN [{{schema}}].[User] AS vc ON vc.[UserId] = sv.[CreatorId]
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = sv.[PageId]
            INNER JOIN [{{schema}}].[User] AS pc ON pc.[UserId] = p.[CreatorId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = sv.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS oi ON oi.[ImageAssetId] = sv.[OpenGraphImageId]
            LEFT JOIN [{{schema}}].[PageTag] AS pt ON pt.[PageId] = p.[PageId]
            LEFT JOIN [{{schema}}].[Tag] AS tg ON tg.[TagId] = pt.[TagId]
            ORDER BY tg.[TagText]
            """;

        return connection.Query<dynamic>(sql, new { pageId, draftWorkFlowStatusId, publishedWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<dynamic> GetPageDirectoryAccessDetailsByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT d.[PageDirectoryId], d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [AccessRuleUserAreaCode], r.[RoleId] AS [AccessRuleRoleId]
            FROM [{{schema}}].[PageDirectory] AS d
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = d.[PageDirectoryId]
            WHERE d.[PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules
{
    public static List<dynamic> GetInheritedPageDirectoryRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                   a.[PageDirectoryId], a.[ParentPageDirectoryId], a.[Name], a.[UrlPath], a.[AccessRuleViolationActionId],
                   a.[UserAreaCodeForSignInRedirect], a.[CreateDate], a.[CreatorId],
                   pp.[Depth], pp.[FullUrlPath],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [AccessRuleUserAreaCode], r.[RoleId] AS [AccessRuleRoleId]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] AS pp ON pp.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = a.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS x
                          WHERE x.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummaries(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.[PageDirectoryId] AS [RootEntityId], COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
                   d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
                   c.[FirstName] AS [CreatorFirstName], c.[LastName] AS [CreatorLastName],
                   c.[DisplayName] AS [CreatorDisplayName], c.[Username] AS [CreatorUsername], c.[Email] AS [CreatorEmail],
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS pg WHERE pg.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = d.[CreatorId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<dynamic> GetRegions(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT r.[PageTemplateRegionId], r.[Name]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE v.[PageVersionId] = @pageVersionId
              AND t.[IsArchived] = 0
              AND r.[IsCustomEntityRegion] = 0
            ORDER BY r.[UpdateDate]
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdBlocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdBlocks
{
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler
{
    private const short SpecificVersionPublishStatus = 4;

    public static List<dynamic> GetPageRenderDetailsById(IDbConnection connection, int pageId, short publishStatus, int? pageVersionId)
    {
        if (publishStatus == SpecificVersionPublishStatus && !pageVersionId.HasValue)
        {
            throw new Exception("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }

        const string sql = """
            SELECT v.*,
                   p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
                   p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
                   p.[UserAreaCodeForSignInRedirect],
                   t.[FileName] AS [TemplateFileName], t.[Name] AS [TemplateName], t.[FullPath] AS [TemplateFullPath],
                   t.[CustomEntityModelType] AS [TemplateCustomEntityModelType],
                   oi.[ImageAssetId] AS [OpenGraphImageAssetId], oi.[FileName] AS [OpenGraphImageFileName],
                   oi.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk], oi.[FileExtension] AS [OpenGraphImageFileExtension],
                   oi.[VerificationToken] AS [OpenGraphImageVerificationToken], oi.[WidthInPixels] AS [OpenGraphImageWidthInPixels],
                   oi.[HeightInPixels] AS [OpenGraphImageHeightInPixels], oi.[ImageCropAnchorLocationId] AS [OpenGraphImageDefaultAnchorLocation],
                   oi.[Title] AS [OpenGraphImageTitle], oi.[FileUpdateDate] AS [OpenGraphImageFileUpdateDate],
                   r.[PageTemplateRegionId], r.[Name] AS [RegionName], r.[IsCustomEntityRegion]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = v.[PageId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS oi ON oi.[ImageAssetId] = v.[OpenGraphImageId]
            LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND (
                    (@publishStatus = @specificVersionPublishStatus AND v.[PageVersionId] = @pageVersionId)
                 OR (@publishStatus <> @specificVersionPublishStatus AND EXISTS (
                        SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                        WHERE q.[PageId] = v.[PageId]
                          AND q.[PageVersionId] = v.[PageVersionId]
                          AND q.[PublishStatusQueryId] = @publishStatus))
                  )
            """;

        return connection.Query<dynamic>(sql, new
        {
            pageId,
            publishStatus,
            pageVersionId,
            specificVersionPublishStatus = SpecificVersionPublishStatus
        }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdBlocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    private const short SpecificVersionPublishStatus = 4;

    public static List<dynamic> GetPageRenderDetailsByIdRange(IDbConnection connection, IEnumerable<int> pageIds, short publishStatus)
    {
        if (publishStatus == SpecificVersionPublishStatus)
        {
            throw new InvalidOperationException("PublishStatusQuery.SpecificVersion not supported in GetPageRenderDetailsByIdRangeQuery");
        }

        const string sql = """
            SELECT v.*,
                   p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
                   p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
                   p.[UserAreaCodeForSignInRedirect],
                   t.[FileName] AS [TemplateFileName], t.[Name] AS [TemplateName], t.[FullPath] AS [TemplateFullPath],
                   t.[CustomEntityModelType] AS [TemplateCustomEntityModelType],
                   oi.[ImageAssetId] AS [OpenGraphImageAssetId], oi.[FileName] AS [OpenGraphImageFileName],
                   oi.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk], oi.[FileExtension] AS [OpenGraphImageFileExtension],
                   oi.[VerificationToken] AS [OpenGraphImageVerificationToken], oi.[WidthInPixels] AS [OpenGraphImageWidthInPixels],
                   oi.[HeightInPixels] AS [OpenGraphImageHeightInPixels], oi.[ImageCropAnchorLocationId] AS [OpenGraphImageDefaultAnchorLocation],
                   oi.[Title] AS [OpenGraphImageTitle], oi.[FileUpdateDate] AS [OpenGraphImageFileUpdateDate],
                   r.[PageTemplateRegionId], r.[Name] AS [RegionName], r.[IsCustomEntityRegion]
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = v.[PageId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS oi ON oi.[ImageAssetId] = v.[OpenGraphImageId]
            LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE q.[PublishStatusQueryId] = @publishStatus
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds
            """;

        return connection.Query<dynamic>(sql, new { pageIds, publishStatus }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeBlocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    private const short SpecificVersionPublishStatus = 4;

    public static List<dynamic> GetPageRenderSummaryById(IDbConnection connection, int pageId, short publishStatus, int? pageVersionId)
    {
        if (publishStatus == SpecificVersionPublishStatus && !pageVersionId.HasValue)
        {
            throw new Exception("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }

        const string sql = """
            SELECT v.*,
                   oi.[ImageAssetId] AS [OpenGraphImageAssetId], oi.[FileName] AS [OpenGraphImageFileName],
                   oi.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk], oi.[FileExtension] AS [OpenGraphImageFileExtension],
                   oi.[VerificationToken] AS [OpenGraphImageVerificationToken], oi.[WidthInPixels] AS [OpenGraphImageWidthInPixels],
                   oi.[HeightInPixels] AS [OpenGraphImageHeightInPixels], oi.[ImageCropAnchorLocationId] AS [OpenGraphImageDefaultAnchorLocation],
                   oi.[Title] AS [OpenGraphImageTitle], oi.[FileUpdateDate] AS [OpenGraphImageFileUpdateDate]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS oi ON oi.[ImageAssetId] = v.[OpenGraphImageId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND (
                    (@publishStatus = @specificVersionPublishStatus AND v.[PageVersionId] = @pageVersionId)
                 OR (@publishStatus <> @specificVersionPublishStatus AND EXISTS (
                        SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                        WHERE q.[PageId] = v.[PageId]
                          AND q.[PageVersionId] = v.[PageVersionId]
                          AND q.[PublishStatusQueryId] = @publishStatus))
                  )
            """;

        return connection.Query<dynamic>(sql, new
        {
            pageId,
            publishStatus,
            pageVersionId,
            specificVersionPublishStatus = SpecificVersionPublishStatus
        }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler
{
    public static List<dynamic> GetPagesWithAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                   p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect],
                   r.[PageAccessRuleId], r.[UserAreaCode] AS [AccessRuleUserAreaCode], r.[RoleId] AS [AccessRuleRoleId]
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
            ORDER BY p.[PageId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupVersions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupVersions
{
    public static List<dynamic> GetPageVersionQueryResults(IDbConnection connection)
    {
        const string sql = """
            SELECT v.[PageId], v.[PageVersionId], v.[Title], v.[WorkFlowStatusId], v.[CreateDate],
                   v.[ExcludeFromSitemap], v.[PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupTemplates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupTemplates
{
    public static List<dynamic> GetPageTemplateQueryResults(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[PageTemplateId],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 0)
                             THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 1)
                             THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    private const short LatestPublishStatusQueryId = 1;

    public static List<dynamic> GetPageSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                   p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
                   c.[FirstName] AS [CreatorFirstName], c.[LastName] AS [CreatorLastName],
                   c.[DisplayName] AS [CreatorDisplayName], c.[Username] AS [CreatorUsername], c.[Email] AS [CreatorEmail]
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = q.[PageId]
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = p.[CreatorId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE q.[PublishStatusQueryId] = @publishStatusQueryId
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds
            """;

        return connection.Query<dynamic>(sql, new { pageIds, publishStatusQueryId = LatestPublishStatusQueryId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<dynamic> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                   t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate],
                   r.[PageTemplateRegionId], r.[Name] AS [RegionName], r.[IsCustomEntityRegion],
                   r.[CreateDate] AS [RegionCreateDate], r.[UpdateDate] AS [RegionUpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE t.[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<dynamic>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummaries(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId] AS [ChildEntityId], v.[PageId] AS [RootEntityId], v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = b.[PageVersionId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsById(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate],
                   bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
              AND b.[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY b.[Ordering]
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionEntityMicroSummaries(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.[PageVersionId] AS [ChildEntityId], v.[PageId] AS [RootEntityId], v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<dynamic> GetPageVersionSummaries(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        const int draftWorkFlowStatusId = 1;

        const string sql = """
            WITH pv AS
            (
                SELECT v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                       v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                       v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
                FROM [{{schema}}].[PageVersion] AS v
                INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
                WHERE t.[IsArchived] = 0
                  AND v.[PageId] = @pageId
                ORDER BY CASE WHEN v.[WorkFlowStatusId] = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                         v.[CreateDate] DESC
                OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY
            )
            SELECT pv.*,
                   c.[FirstName] AS [CreatorFirstName], c.[LastName] AS [CreatorLastName],
                   c.[DisplayName] AS [CreatorDisplayName], c.[Username] AS [CreatorUsername], c.[Email] AS [CreatorEmail],
                   oi.[ImageAssetId] AS [OpenGraphImageAssetId], oi.[FileName] AS [OpenGraphImageFileName],
                   oi.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk], oi.[FileExtension] AS [OpenGraphImageFileExtension],
                   oi.[VerificationToken] AS [OpenGraphImageVerificationToken], oi.[WidthInPixels] AS [OpenGraphImageWidthInPixels],
                   oi.[HeightInPixels] AS [OpenGraphImageHeightInPixels], oi.[Title] AS [OpenGraphImageTitle],
                   oi.[FileUpdateDate] AS [OpenGraphImageFileUpdateDate]
            FROM pv
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = pv.[CreatorId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS oi ON oi.[ImageAssetId] = pv.[OpenGraphImageId]
            ORDER BY CASE WHEN pv.[WorkFlowStatusId] = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     pv.[CreateDate] DESC
            """;

        return connection.Query<dynamic>(sql, new { pageId, pageNumber, pageSize, draftWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> GetRoleCodes(IDbConnection connection)
    {
        const string sql = """
            SELECT [RoleId], [Title], [RoleCode], [UserAreaCode]
            FROM [{{schema}}].[Role]
            WHERE [RoleCode] IS NOT NULL
            """;

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdateCurrentUserCommand(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email], u.[FirstName], u.[LastName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[IsSystemAccount] = 0
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
              AND u.[UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageAccessRuleSetCommand(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.[PageId], p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect],
                   r.[PageAccessRuleId], r.[UserAreaCode] AS [AccessRuleUserAreaCode], r.[RoleId] AS [AccessRuleRoleId]
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
            WHERE p.[PageId] = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageCommand(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.[PageId], t.[TagText]
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageTag] AS pt ON pt.[PageId] = p.[PageId]
            LEFT JOIN [{{schema}}].[Tag] AS t ON t.[TagId] = pt.[TagId]
            WHERE p.[PageId] = @id
            ORDER BY t.[TagText]
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDirectoryAccessRuleSetCommand(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT d.[PageDirectoryId], d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [AccessRuleUserAreaCode], r.[RoleId] AS [AccessRuleRoleId]
            FROM [{{schema}}].[PageDirectory] AS d
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = d.[PageDirectoryId]
            WHERE d.[PageDirectoryId] = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryCommand(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [PageDirectoryId], [ParentPageDirectoryId], [Name], [UrlPath], [AccessRuleViolationActionId],
                   [UserAreaCodeForSignInRedirect], [CreateDate], [CreatorId]
            FROM [{{schema}}].[PageDirectory]
            WHERE [PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDraftVersionCommand(IDbConnection connection, int id)
    {
        const int draftWorkFlowStatusId = 1;

        const string sql = """
            SELECT v.[MetaDescription], v.[OpenGraphDescription], v.[OpenGraphImageId], v.[OpenGraphTitle], v.[PageId],
                   CAST(CASE WHEN v.[ExcludeFromSitemap] = 1 THEN 0 ELSE 1 END AS bit) AS [ShowInSiteMap],
                   v.[Title]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
              AND v.[WorkFlowStatusId] = @draftWorkFlowStatusId
            """;

        return connection.Query<dynamic>(sql, new { id, draftWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageVersionBlockCommand(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageBlockTypeId], b.[PageBlockTypeTemplateId], b.[SerializedData],
                   bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> GetUpdateUserCommand(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [UserId], [FirstName], [LastName], [DisplayName], [Email], [UniqueEmail], [Username], [UniqueUsername],
                   [EmailDomainId], [Password], [PasswordHashVersion], [SecurityStamp], [DeletedDate], [DeactivatedDate],
                   [LastPasswordChangeDate], [LastSignInDate], [PreviousSignInDate], [RequirePasswordChange], [RoleId],
                   [UserAreaCode], [IsSystemAccount], [AccountVerifiedDate], [CreateDate], [CreatorId]
            FROM [{{schema}}].[User]
            WHERE [DeletedDate] IS NULL
              AND [IsSystemAccount] = 0
              AND [UserId] = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<dynamic> GetUserDetailsById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*,
                   c.[FirstName] AS [CreatorFirstName], c.[LastName] AS [CreatorLastName],
                   c.[DisplayName] AS [CreatorDisplayName], c.[Username] AS [CreatorUsername], c.[Email] AS [CreatorEmail],
                   r.[Title] AS [RoleTitle], r.[RoleCode] AS [RoleCode], r.[UserAreaCode] AS [RoleUserAreaCode]
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON r.[RoleId] = u.[RoleId]
            LEFT JOIN [{{schema}}].[User] AS c ON c.[UserId] = u.[CreatorId]
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> GetUserByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT [UserId], [FirstName], [LastName], [DisplayName], [Email], [UniqueEmail], [Username], [UniqueUsername],
                   [EmailDomainId], [Password], [PasswordHashVersion], [SecurityStamp], [DeletedDate], [DeactivatedDate],
                   [LastPasswordChangeDate], [LastSignInDate], [PreviousSignInDate], [RequirePasswordChange], [RoleId],
                   [UserAreaCode], [IsSystemAccount], [AccountVerifiedDate], [CreateDate], [CreatorId]
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [Email] = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> GetUserById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [UserId], [FirstName], [LastName], [DisplayName], [Email], [UniqueEmail], [Username], [UniqueUsername],
                   [EmailDomainId], [Password], [PasswordHashVersion], [SecurityStamp], [DeletedDate], [DeactivatedDate],
                   [LastPasswordChangeDate], [LastSignInDate], [PreviousSignInDate], [RequirePasswordChange], [RoleId],
                   [UserAreaCode], [IsSystemAccount], [AccountVerifiedDate], [CreateDate], [CreatorId]
            FROM [{{schema}}].[User]
            WHERE [UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT [UserId], [FirstName], [LastName], [DisplayName], [Email], [UniqueEmail], [Username], [UniqueUsername],
                   [EmailDomainId], [Password], [PasswordHashVersion], [SecurityStamp], [DeletedDate], [DeactivatedDate],
                   [LastPasswordChangeDate], [LastSignInDate], [PreviousSignInDate], [RequirePasswordChange], [RoleId],
                   [UserAreaCode], [IsSystemAccount], [AccountVerifiedDate], [CreateDate], [CreatorId]
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<dynamic> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*,
                   c.[FirstName] AS [CreatorFirstName], c.[LastName] AS [CreatorLastName],
                   c.[DisplayName] AS [CreatorDisplayName], c.[Username] AS [CreatorUsername], c.[Email] AS [CreatorEmail],
                   r.[Title] AS [RoleTitle], r.[RoleCode] AS [RoleCode], r.[UserAreaCode] AS [RoleUserAreaCode]
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON r.[RoleId] = u.[RoleId]
            LEFT JOIN [{{schema}}].[User] AS c ON c.[UserId] = u.[CreatorId]
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> GetUserEmail(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table]; the placeholder is used inside the brackets and nowhere else.",
    "All files use namespace Cofoundry.Domain.Data, the namespace of the input entity classes.",
    "Mapping files (CofoundryDbContext.cs and the *Map.cs files) produce no file of their own; their content is carried into the SQL: table names (including PageDirectoryLocale and the nameof-based names), HasColumnName aliases (ImageAsset.DefaultAnchorLocation reads column ImageCropAnchorLocationId; PageGroup.ParentGroupId reads column ParentPageGroupId), and the fixed lengths and types of the entity properties.",
    "Entity classes hold scalar columns only; navigation properties, collections, methods, [Obsolete] attributes and the NavigationPropertyNotInitializedException getters are dropped. Dapper cannot fill navigation properties.",
    "Include() navigations are translated into single SQL statements with LEFT or INNER JOINs, following the EF join kind (optional reference = LEFT, required reference or filtering Where = INNER). Collection Includes therefore yield one row per child, as the EF SQL does; the caller regroups these rows by the parent key. Those queries return List<dynamic> with aliased columns (for example VersionCreatorFirstName, CreatorFirstName, OpenGraphImageFileName, RegionName).",
    "For joined users only the columns FirstName, LastName, DisplayName, Username and Email are selected, and for joined images and templates only the columns the handler and its mapper plausibly read; the rest of those entities is not selected. This is an assumption about what the unseen mappers read.",
    "Dapper maps by column name with DefaultTypeMap.MatchNamesWithUnderscores = false, so every alias is spelled exactly as the entity property it fills.",
    "WorkFlowStatus numeric values are assumed: Draft = 1, Published = 2. They are written as local constants in the queries that use them.",
    "PublishStatusQuery numeric values are assumed: Latest = 1 (constant in GetPageSummariesByIdRangeQueryHandler) and SpecificVersion = 4 (constant in the queries that branch on it). The other statuses are passed through the publishStatus parameter as short, so the caller supplies the numeric value.",
    "FilterActive() is translated as 'the page template is not archived' (PageTemplate.IsArchived = 0). FilterByStatus() is translated as a match on PagePublishStatusQuery.PublishStatusQueryId; the executionContext.ExecutionDate argument is not used because the lookup table is already dated by the publish process.",
    "Commented-out LINQ is treated as the intended query where the method is otherwise broken or missing: GetRegions (the commented query stands in for the undefined dbRegions), the else branch of the render details and render summary queries (the commented query stands in for the undefined queryResult and the empty branch), and GetPagesAsync of the range render details query (the commented query stands in for the undefined dbResults).",
    "The render-details and render-summary methods have a single SQL statement that selects SpecificVersion by PageVersionId or the other statuses through EXISTS on PagePublishStatusQuery; the branch is chosen by the publishStatus parameter, as in the source.",
    "GetPageVersionSummariesByPageIdQueryHandler: PageNumber is 1-based and PageSize is applied with OFFSET/FETCH on the version rows before the joins. The total count of ToPagedResultAsync is not returned, because the method returns only a list.",
    "GetPageRouteLookupQueryHandler: the access-rule lookup (GetAccessRulesAsync) is not translated, because the handler never reads its result (the variable accessRules is unused). The in-memory ordering OrderByLatest() and the mapping are not translated; the caller applies them to the rows.",
    "GetPageTemplateDetailsByIdQueryHandler: the commented-out page count (CountAsync) is not translated, because it is not executed. The custom entity definition lookup is another handler and is not translated here.",
    "GetPageVersionBlockRenderDetailsByIdQueryHandler: GetCustomTemplate always returns null in the source, so it has no query. The ordered block ids are a separate method (GetPageVersionBlockRenderDetailsByIdOrderedBlockIds) so that the row list of the block query stays one row per block.",
    "GetUserDetailsByIdQueryHandler and GetUserSummaryByIdQueryHandler: the UserArea navigation is not Included in the EF query, so no UserArea columns are selected, although the mapper reads user.UserArea. The code follows the EF query as written.",
    "GetRoleDetailsByRoleCodeQueryHandler: the query returns all roles with a RoleCode; the dictionary building (duplicate keys would throw in ToDictionaryAsync) and the call to the internal role repository are done by the caller.",
    "Parameters are named after the source query properties: pageId, pageIds, pageDirectoryIds, pageVersionIds, pageVersionBlockIds, pageTemplateId, userId, userAreaCode, email, uniqueUsername, pageNumber, pageSize, publishStatus, pageVersionId and id for the ById commands (GetPatchableCommandByIdQuery.Id). The current user id of GetUpdateCurrentUserCommandByIdQueryHandler is the userId parameter, taken from executionContext.UserContext.UserId by the caller.",
    "The email in GetUserMicroSummaryByEmailQueryHandler and the unique username in GetUserMicroSummaryByUsernameQueryHandler are passed in already normalized or uniquified, because the normalization services are not part of the input.",
    "AuthenticateUserCredentialsQueryHandler: the lookup is translated with the uniqueUsername parameter; TOP (1) corresponds to FirstOrDefaultAsync without OrderBy.",
    "Every SELECT without ORDER BY in the source keeps no ORDER BY; where a TOP or OFFSET needs an order, the order of the EF query is used. Ties are not ordered, as in the EF query.",
    "Lists passed to IN @name are expanded by Dapper; an empty list yields no rows, as EF Contains does.",
    "Char columns such as UserAreaCode (char(3)) and VerificationToken (char(6)) are compared and returned as SQL Server char values, as EF does.",
    "Date columns use datetime2 as mapped by the IsUtc() configuration; no conversion is added, and the server and process run in UTC.",
    "Boolean flags are compared with the bit literals 0 and 1, and computed booleans (ShowInSiteMap, IsPreviousVersion, HasPageRegions, HasCustomEntityRegions) are cast to bit so Dapper returns bool.",
    "Dapper is used with default settings only; List<TRow> is produced by ToList() on the IEnumerable returned by Query.",
    "Obsolete page group and image group queries are translated as in the source, without special treatment.",
    "Nothing was run or tested; the SQL and the C# were written from the input alone."
  ]
}
```