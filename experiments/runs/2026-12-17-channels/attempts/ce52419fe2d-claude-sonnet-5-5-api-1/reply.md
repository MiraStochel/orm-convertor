FILE: User.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("User", Schema = "{{schema}}")]
public class User
{
    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Password { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime LastPasswordChangeDate { get; set; }
    public DateTime? PreviousSignInDate { get; set; }
    public DateTime? LastSignInDate { get; set; }
    public bool RequirePasswordChange { get; set; }
    public int? CreatorId { get; set; }
    public int RoleId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? PasswordHashVersion { get; set; }
    public bool? IsSystemAccount { get; set; }
    public int? EmailDomainId { get; set; }
    public string? UniqueEmail { get; set; }
    public string UniqueUsername { get; set; } = string.Empty;
    public string SecurityStamp { get; set; } = string.Empty;
    public DateTime? AccountVerifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public DateTime? DeactivatedDate { get; set; }
    public string? DisplayName { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("UserArea", Schema = "{{schema}}")]
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;
    public string? Name { get; set; }
}
```

FILE: Role.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Role", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Permission", Schema = "{{schema}}")]
public class Permission
{
    public int PermissionId { get; set; }
    public string? EntityDefinitionCode { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
}
```

FILE: RolePermission.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("RolePermission", Schema = "{{schema}}")]
public class RolePermission
{
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
}
```

FILE: EmailDomain.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("EmailDomain", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Locale", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Tag", Schema = "{{schema}}")]
public class Tag
{
    public int TagId { get; set; }
    public string TagText { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAsset", Schema = "{{schema}}")]
public class ImageAsset
{
    public int ImageAssetId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileNameOnDisk { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string VerificationToken { get; set; } = string.Empty;
    public int WidthInPixels { get; set; }
    public int HeightInPixels { get; set; }

    [Column("ImageCropAnchorLocationId")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAssetTag", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAssetGroup", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAssetGroupItem", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectory", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryClosure", Schema = "{{schema}}")]
public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }
    public int DescendantPageDirectoryId { get; set; }
    public int Distance { get; set; }
}
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryPath", Schema = "{{schema}}")]
public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }
    public int Depth { get; set; }
    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryLocale", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryAccessRule", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageTemplate", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageTemplateRegion", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageBlockType", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageBlockTypeTemplate", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Page", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageTag", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageGroup", Schema = "{{schema}}")]
public class PageGroup
{
    public int PageGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;

    [Column("ParentPageGroupId")]
    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageGroupItem", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageAccessRule", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageVersion", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageVersionBlock", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PagePublishStatusQuery", Schema = "{{schema}}")]
public class PagePublishStatusQuery
{
    public int PageId { get; set; }
    public short PublishStatusQueryId { get; set; }
    public int PageVersionId { get; set; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> AuthenticateUserCredentialsQuery(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) [u].*
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[IsSystemAccount] = 0
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        var areaCode = new DbString { Value = userAreaCode, IsAnsi = true, IsFixedLength = true, Length = 3 };

        return connection.Query<User>(sql, new { userAreaCode = areaCode, uniqueUsername }).ToList();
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
    public static List<Locale> GetAllActiveLocalesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [l].*
            FROM [{{schema}}].[Locale] AS [l]
            WHERE [l].[IsActive] = 1
            ORDER BY [l].[LocaleName]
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
    public static List<PageBlockType> GetAllPageBlockTypeSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].*
            FROM [{{schema}}].[PageBlockType] AS [p]
            WHERE [p].[IsArchived] = 0
            ORDER BY [p].[Name], [p].[PageBlockTypeId]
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
    public static List<PageDirectory> GetAllPageDirectoryRoutesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].*
            FROM [{{schema}}].[PageDirectory] AS [d]
            ORDER BY [d].[PageDirectoryId]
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
    public static List<dynamic> GetAllPageGroupMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [g].[GroupName] AS [Name],
                   [g].[PageGroupId] AS [PageGroupId],
                   [g].[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS [g]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [g].[PageGroupId], [g].[GroupName], [g].[ParentPageGroupId] AS [ParentGroupId],
                   [g].[CreateDate], [g].[CreatorId],
                   [u].*,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS [i] WHERE [i].[PageGroupId] = [g].[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS [g]
            INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [g].[CreatorId]
            ORDER BY [g].[GroupName]
            """;

        var rows = connection.Query<PageGroup, User, int, ExpandoObject>(
            sql,
            (pageGroup, creator, numPages) =>
            {
                var row = new ExpandoObject();
                IDictionary<string, object?> values = row;
                values["PageGroup"] = pageGroup;
                values["Creator"] = creator;
                values["NumPages"] = numPages;
                return row;
            },
            splitOn: "UserId,NumPages");

        return rows.Cast<dynamic>().ToList();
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
    public static List<PageTemplate> GetAllPageTemplateMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].*
            FROM [{{schema}}].[PageTemplate] AS [p]
            WHERE [p].[IsArchived] = 0
            ORDER BY [p].[FileName]
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> GetPageAccessRuleSetDetailsByPageIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT [p].*
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @PageId
            """;

        return connection.Query<Page>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT [c].*
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @PageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                  WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
            ORDER BY [c].[Distance] DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageDetailsByIdQuery(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (1) [v].*
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = 0
              AND [v].[PageId] = @id
            ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 0 THEN 1 ELSE 0 END DESC,
                     CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                     [v].[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT [d].*
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @PageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT [c].*
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @PageDirectoryId
              AND [c].[AncestorPageDirectoryId] <> [c].[DescendantPageDirectoryId]
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                  WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
            ORDER BY [c].[Distance] DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRangeQuery(
        IDbConnection connection,
        IEnumerable<int> PageDirectoryIds,
        string EntityDefinitionName,
        string EntityDefinitionCode)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId] AS [RootEntityId],
                   COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle],
                   @EntityDefinitionName AS [EntityDefinitionName],
                   @EntityDefinitionCode AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] IN @PageDirectoryIds
            """;

        return connection.Query(sql, new { PageDirectoryIds, EntityDefinitionName, EntityDefinitionCode }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> GetPageDirectoryTreeQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].*,
                   [u].*,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS [p] WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS [d]
            INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [d].[CreatorId]
            """;

        var rows = connection.Query<PageDirectory, User, int, ExpandoObject>(
            sql,
            (pageDirectory, creator, numPages) =>
            {
                var row = new ExpandoObject();
                IDictionary<string, object?> values = row;
                values["Creator"] = creator;
                values["PageDirectory"] = pageDirectory;
                values["NumPages"] = numPages;
                return row;
            },
            splitOn: "UserId,NumPages");

        return rows.Cast<dynamic>().ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQuery(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT [b].*
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [t].[IsArchived] = 0
              AND [b].[PageVersionId] = @PageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> GetPageRenderDetailsByIdQuery(IDbConnection connection, int PageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) [v].*
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = 0
              AND [v].[PageId] = @PageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { PageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocks.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT [b].*
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [t].[IsArchived] = 0
              AND [b].[PageVersionId] = @PageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageRenderDetailsByIdRangeQuery(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT [b].*
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [t].[IsArchived] = 0
              AND [b].[PageVersionId] IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> GetPageRenderSummaryByIdQuery(IDbConnection connection, int PageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) [v].*
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = 0
              AND [v].[PageId] = @PageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { PageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPages.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPages
{
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].*
            FROM [{{schema}}].[Page] AS [p]
            ORDER BY [p].[PageId]
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersions
{
    public static List<dynamic> GetPageVersions(IDbConnection connection)
    {
        const string sql = """
            SELECT [v].[PageId], [v].[PageVersionId], [v].[Title], [v].[WorkFlowStatusId],
                   [v].[CreateDate], [v].[ExcludeFromSitemap], [v].[PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = 0
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplates
{
    public static List<dynamic> GetPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageTemplateId],
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS [s]
                       WHERE [t].[PageTemplateId] = [s].[PageTemplateId] AND [s].[IsCustomEntityRegion] = 0)
                   THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS [s0]
                       WHERE [t].[PageTemplateId] = [s0].[PageTemplateId] AND [s0].[IsCustomEntityRegion] = 1)
                   THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = 0
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRules
{
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].*
            FROM [{{schema}}].[PageAccessRule] AS [r]
            ORDER BY [r].[UserAreaCode], [r].[RoleId]
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> GetPageSummariesByIdRangeQuery(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> PageIds)
    {
        const string sql = """
            SELECT [p].*
            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
            INNER JOIN [{{schema}}].[Page] AS [p] ON [p].[PageId] = [q].[PageId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [q].[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [q].[PublishStatusQueryId] = @publishStatusQueryId
              AND [t].[IsArchived] = 0
              AND [q].[PageId] IN @PageIds
            """;

        return connection.Query<Page>(sql, new { publishStatusQueryId, PageIds }).ToList();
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
    public static List<PageTemplate> GetPageTemplateDetailsByIdQuery(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT [l].*
            FROM [{{schema}}].[PageTemplate] AS [l]
            WHERE [l].[PageTemplateId] = @PageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(
        IDbConnection connection,
        IEnumerable<int> PageVersionBlockIds,
        string EntityDefinitionCode,
        string EntityDefinitionName)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @EntityDefinitionCode AS [EntityDefinitionCode],
                   @EntityDefinitionName AS [EntityDefinitionName],
                   CAST(CASE WHEN (
                       SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                       WHERE [q].[PageVersionId] = [v].[PageVersionId]) = 0
                   THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [m].[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [m].[PageVersionId]
            WHERE [t].[IsArchived] = 0
              AND [m].[PageVersionBlockId] IN @PageVersionBlockIds
            """;

        return connection.Query(sql, new { PageVersionBlockIds, EntityDefinitionCode, EntityDefinitionName }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsByIdQuery(IDbConnection connection, int PageVersionBlockId)
    {
        const string sql = """
            SELECT [b].*, [t].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [t].[IsArchived] = 0
              AND [b].[PageVersionBlockId] = @PageVersionBlockId
            """;

        var rows = connection.Query<PageVersionBlock, string, ExpandoObject>(
            sql,
            (pageBlock, blockTypeFileName) =>
            {
                var row = new ExpandoObject();
                IDictionary<string, object?> values = row;
                values["PageBlock"] = pageBlock;
                values["BlockTypeFileName"] = blockTypeFileName;
                return row;
            },
            new { PageVersionBlockId },
            splitOn: "BlockTypeFileName");

        return rows.Cast<dynamic>().ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int PageVersionId, int PageTemplateRegionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [t].[IsArchived] = 0
              AND [b].[PageVersionId] = @PageVersionId
              AND [b].[PageTemplateRegionId] = @PageTemplateRegionId
            ORDER BY [b].[Ordering]
            """;

        return connection.Query(sql, new { PageVersionId, PageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRangeQuery(
        IDbConnection connection,
        IEnumerable<int> PageVersionIds,
        string EntityDefinitionCode,
        string EntityDefinitionName)
    {
        const string sql = """
            SELECT [v].[PageVersionId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @EntityDefinitionCode AS [EntityDefinitionCode],
                   @EntityDefinitionName AS [EntityDefinitionName],
                   CAST(CASE WHEN (
                       SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                       WHERE [q].[PageVersionId] = [v].[PageVersionId]) = 0
                   THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            WHERE [v].[PageVersionId] IN @PageVersionIds
            """;

        return connection.Query(sql, new { PageVersionIds, EntityDefinitionCode, EntityDefinitionName }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> GetPageVersionSummariesByPageIdQuery(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [v].*
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = 0
              AND [v].[PageId] = @id
            ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 0 THEN 1 ELSE 0 END DESC,
                     [v].[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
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
    public static List<Role> GetRoleDetailsByRoleCodeQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].*
            FROM [{{schema}}].[Role] AS [r]
            WHERE [r].[RoleCode] IS NOT NULL
            """;

        return connection.Query<Role>(sql).ToList();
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
    public static List<dynamic> GetUpdateCurrentUserCommandByIdQuery(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [u].[Email], [u].[FirstName], [u].[LastName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[IsSystemAccount] = 0
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UserId] = @userId
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT [p].*
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @Id
            """;

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT [p].*
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @Id
            """;

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT [d].*
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @Id
            """;

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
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
    public static List<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT [d].*
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @Id
            """;

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDraftVersionCommandByIdQuery(IDbConnection connection, int Id, int draft)
    {
        const string sql = """
            SELECT [v].[MetaDescription],
                   [v].[OpenGraphDescription],
                   [v].[OpenGraphImageId],
                   [v].[OpenGraphTitle],
                   [v].[PageId],
                   CAST(CASE WHEN [v].[ExcludeFromSitemap] = 1 THEN 0 ELSE 1 END AS bit) AS [ShowInSiteMap],
                   [v].[Title]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = 0
              AND [v].[PageId] = @Id
              AND [v].[WorkFlowStatusId] = @draft
            """;

        return connection.Query(sql, new { Id, draft }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT [b].*, [t].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [b].[PageVersionBlockId] = @Id
            """;

        var rows = connection.Query<PageVersionBlock, string, ExpandoObject>(
            sql,
            (pageBlock, blockTypeFileName) =>
            {
                var row = new ExpandoObject();
                IDictionary<string, object?> values = row;
                values["PageBlock"] = pageBlock;
                values["BlockTypeFileName"] = blockTypeFileName;
                return row;
            },
            new { Id },
            splitOn: "BlockTypeFileName");

        return rows.Cast<dynamic>().ToList();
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
    public static List<User> GetUpdateUserCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT [u].*
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[DeletedDate] IS NULL
              AND [u].[IsSystemAccount] = 0
              AND [u].[UserId] = @Id
            """;

        return connection.Query<User>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> GetUserDetailsByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT [u].*
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> GetUserMicroSummaryByEmailQuery(IDbConnection connection, string UserAreaCode, string email)
    {
        const string sql = """
            SELECT [u].*
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @UserAreaCode
              AND [u].[Email] = @email
            """;

        var areaCode = new DbString { Value = UserAreaCode, IsAnsi = true, IsFixedLength = true, Length = 3 };

        return connection.Query<User>(sql, new { UserAreaCode = areaCode, email }).ToList();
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
    public static List<User> GetUserMicroSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT [u].*
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> GetUserMicroSummaryByUsernameQuery(IDbConnection connection, string UserAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT [u].*
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @UserAreaCode
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        var areaCode = new DbString { Value = UserAreaCode, IsAnsi = true, IsFixedLength = true, Length = 3 };

        return connection.Query<User>(sql, new { UserAreaCode = areaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> GetUserSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT [u].*
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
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
    public static List<dynamic> ValidateUserAccountVerificationByEmailQuery(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [u].[Email]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity files: one per table (29), mapped with [Table(name, Schema = \"{{schema}}\")] and [Column] where the property name differs from the column. Navigation properties, collections, methods, interfaces and [Obsolete] attributes were dropped. The *Map files, CofoundryDbContext and the handler-only types have no Dapper counterpart and produce no separate file.",
    "Entity property types follow the DDL columns where the EF classes differ from them. These are User.IsSystemAccount (bool?), PageDirectory.AccessRuleViolationActionId (int?), UserArea.Name (string?) and PageVersion.MetaDescription (string?). The namespace is the input's Cofoundry.Domain.Data.",
    "Includes cannot be represented because the entity classes carry no navigations. A query with Include returns the root entity rows only. Related rows are not loaded, and row filtering is unchanged because the FKs are enforced.",
    "Naming: the class is the handler class name when the handler yields one query file, otherwise <Handler>_<Method>. The method is the handler name without 'Handler' (for example GetPageDetailsByIdQuery) when the query sits in ExecuteAsync or is the handler's only query. Otherwise it is the private method name without 'Async' (for example GetPages, GetPageBlocks, MapInheritedRules). I dropped 'Async' because the methods are synchronous.",
    "Parameter names follow what the LINQ code reads. query.X becomes X (PageId, Id, UserId and so on). Locals and private-method parameters keep their own names (userAreaCode, uniqueUsername, id, email, userId, pageVersionId, versionIds). Captured locals that EF would send as SQL parameters (draft, publishStatusQueryId, pageVersionId) are method parameters. A parameter that the query object supplies keeps the name of the query property (UserAreaCode for query.UserAreaCode).",
    "Values read from outside the database (definition.Name, definition.EntityDefinitionCode in the three EntityMicroSummaries handlers) are parameters EntityDefinitionName and EntityDefinitionCode. I invented these two names, since the source gives none. They come back as constant columns of the dynamic rows.",
    "Enum constants inlined in SQL, from my knowledge of Cofoundry: WorkFlowStatus Draft = 0 and Published = 1. The caller's PublishStatusQuery.Latest value (0) is passed in as publishStatusQueryId.",
    "FirstOrDefault becomes TOP (1) with the source order, or unordered if the source has none. SingleOrDefault returns all matching rows with no TOP. Include-based ordering that EF adds by key is reproduced only where it was cheap (PageBlockType, PageDirectory).",
    "Projections return List<dynamic>. Scalar and flat projections are plain Dapper rows. Projections that carry whole entities (PageGroupSummary, PageDirectoryTree, block + file name) use multi-mapping and return ExpandoObject rows whose members are the entity objects (PageGroup, Creator, PageDirectory, PageBlock) plus NumPages or BlockTypeFileName. Single-column id lists are also List<dynamic> rows with that one column.",
    "EF's !boolColumn is written as column = 0 and nullable-date HasValue as IS NULL / IS NOT NULL. Char(3) user-area codes are passed as ANSI fixed-length DbString to match EF's char typing.",
    "Queries that the input marks as left out and shows only in comments (page regions via SelectMany, FilterByStatus queries, NumPages count, Templates over a summary) are not translated. Client-side LINQ, mappers, permission checks and caching are not data access and are not translated either.",
    "Paging (ToPagedResultAsync) in GetPageVersionSummariesByPageId is not part of the query text, so only the ordered base query is translated.",
    "No tool, search or extra context was used or supplied by the interface."
  ]
}
```