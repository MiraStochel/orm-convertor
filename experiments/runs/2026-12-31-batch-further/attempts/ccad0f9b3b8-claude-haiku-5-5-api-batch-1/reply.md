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

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public string? Description { get; set; }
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

    public DateTime CreateDate { get; set; }

    public bool IsCustomEntityRegion { get; set; }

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

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int? PageBlockTypeTemplateId { get; set; }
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
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) *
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
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Locale]
            WHERE [IsActive] = 1
            ORDER BY [LocaleName], [LocaleId]
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageBlockType]
            WHERE [IsArchived] = 0
            ORDER BY [Name], [PageBlockTypeId]
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            ORDER BY [PageDirectoryId]
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT [GroupName] AS [Name], [PageGroupId], [ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup]
            ORDER BY [GroupName], [PageGroupId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE [IsArchived] = 0
            ORDER BY [FileName], [PageTemplateId]
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE [PageId] = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_Inherited.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_Inherited
{
    public static List<PageDirectoryClosure> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] c
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] r
                  WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
              )
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId]
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE [PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Inherited.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Inherited
{
    public static List<PageDirectoryClosure> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] c
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] r
                  WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
              )
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId]
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [Email], [FirstName], [LastName]
            FROM [{{schema}}].[User]
            WHERE [IsSystemAccount] = 0
              AND [DeletedDate] IS NULL
              AND [DeactivatedDate] IS NULL
              AND [UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [PageDirectoryId], [Name], [ParentPageDirectoryId]
            FROM [{{schema}}].[PageDirectory]
            WHERE [PageDirectoryId] = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageBlockTypeId], b.[PageBlockTypeTemplateId],
                   b.[SerializedData], t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [DeletedDate] IS NULL
              AND [IsSystemAccount] = 0
              AND [UserId] = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> Execute(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE [PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<string?> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [Email]
            FROM [{{schema}}].[User]
            WHERE [UserId] = @userId
            """;

        return connection.Query<string?>(sql, new { userId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT [RoleCode], [RoleId]
            FROM [{{schema}}].[Role]
            WHERE [RoleCode] IS NOT NULL
            ORDER BY [RoleId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_Pages.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_Pages
{
    public static List<Page> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            ORDER BY [PageId]
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_Versions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_Versions
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT v.[PageId], v.[PageVersionId], v.[Title], v.[WorkFlowStatusId],
                   v.[CreateDate], v.[ExcludeFromSitemap], v.[PageTemplateId]
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
            ORDER BY v.[PageVersionId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_Templates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_Templates
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[PageTemplateId],
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                       WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 0
                   ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                       WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 1
                   ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.[IsArchived] = 0
            ORDER BY t.[PageTemplateId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_AccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_AccessRules
{
    public static List<PageAccessRule> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            ORDER BY [UserAreaCode], [RoleId], [PageAccessRuleId]
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_Version.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_Version
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_Blocks.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_Blocks
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
            ORDER BY b.[PageVersionBlockId]
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_Blocks.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler_Blocks
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] IN @pageVersionIds
            ORDER BY b.[PageVersionBlockId]
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder is written literally as {{schema}} in every SQL text and no table annotation is used, since Dapper needs none.",
    "The EF mapping files (*Map.cs), the DbContext and the EF configuration calls have no Dapper counterpart and are not translated into files; table and column names are taken from the SQL definitions and the Map files' ToTable/HasColumnName calls.",
    "Entity classes keep the input property names and types and carry only the scalar columns; navigation properties and collections are dropped because Dapper maps columns only.",
    "Where a column name differs from the input property name, the SQL aliases the column instead of renaming the property: ImageAsset.DefaultAnchorLocation (column ImageCropAnchorLocationId) and PageGroup.ParentGroupId (column ParentPageGroupId, aliased in GetAllPageGroupMicroSummariesQueryHandler).",
    "Non-nullable bit columns and the nullable column IsSystemAccount are typed bool as in the input; the filters IsSystemAccount = 0 and the EF translation of !IsSystemAccount both exclude NULL rows.",
    "Queries whose EF code depends on WorkFlowStatus or PublishStatusQuery numeric values (not given in the input) are not translated: GetPageDetailsByIdQueryHandler, GetUpdatePageDraftVersionCommandByIdQueryHandler, GetPageVersionSummariesByPageIdQueryHandler, GetPageSummariesByIdRangeQueryHandler, GetPageRenderSummaryByIdQueryHandler, GetPageRenderDetailsByIdQueryHandler's status branch, and the status-dependent part of GetPageRenderDetailsByIdRangeQueryHandler.",
    "Queries whose result is produced by C# services are not translated because the translation cannot call them: GetUserMicroSummaryByEmailQueryHandler (email normalization), GetUserMicroSummaryByUsernameQueryHandler (username uniquification), and the definition-based micro summaries (entity definition name and code from the repository).",
    "The input's GetPageRegionDetailsByPageVersionIdQueryHandler is broken (its GetRegionsAsync returns an undefined variable and the region query is commented out); only its block query is translated, as GetPageRenderDetailsByIdQueryHandler_Blocks shares the same SQL.",
    "Commented-out EF code is ignored; the SQL written here is derived from the active LINQ code only.",
    "Projections that nest entities (GetAllPageGroupSummariesQueryHandler, GetPageDirectoryTreeQueryHandler) are not translated because a flat Dapper row cannot reproduce the nested result; the projections that are flat (GetAllPageGroupMicroSummariesQueryHandler, GetUpdateCurrentUserCommandByIdQueryHandler, GetUpdatePageDirectoryCommandByIdQueryHandler, GetUpdatePageVersionBlockCommandByIdQueryHandler, GetRoleDetailsByRoleCodeQueryHandler, GetPageRouteLookupQueryHandler_Versions and _Templates) use column aliases matching the source projection property names.",
    "Queries that the source maps through C# mappers (for example GetAllPageBlockTypeSummaries, GetAllPageTemplateMicroSummaries) return the entity rows, because the mapper output is not in the input.",
    "Methods return List<TRow> even for queries the source runs as FirstOrDefault or SingleOrDefault; the WHERE clause is the same, and TOP (1) is used only in AuthenticateUserCredentialsQueryHandler, as the source's FirstOrDefault.",
    "ORDER BY tie-breakers on the primary key were added where the source order was absent or partial, so that the row order is deterministic; the source's own ordering keys are kept first.",
    "Parameter names follow the source query properties (pageId, userId, id, pageTemplateId, userAreaCode, uniqueUsername, pageVersionIds); internal values that the source takes from an earlier step are passed as parameters named after the SQL parameter (pageDirectoryId for the inherited directory rules, pageId and pageVersionId for the version lookup).",
    "The inherited access-rule queries follow the source: closure rows whose ancestor directory has at least one access rule, ordered by Distance descending; the directory variant excludes the self-referencing row, and the page variant keeps it.",
    "The check reached the level where the framework accepted the mapping and everything compiled; queries were not run by the check, so the row comparison is not verified."
  ]
}
```