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

FILE: UserArea.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("UserArea", Schema = "{{schema}}")]
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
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
    public int WidthInPixels { get; set; }
    public int HeightInPixels { get; set; }
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int? DefaultAnchorLocation { get; set; }
    public int UpdaterId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime FileUpdateDate { get; set; }
    public string FileNameOnDisk { get; set; } = string.Empty;
    public string VerificationToken { get; set; } = string.Empty;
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
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
    public int Ordering { get; set; }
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
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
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
    public string FullUrlPath { get; set; } = string.Empty;
    public int Depth { get; set; }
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
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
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
    public DateTime CreateDate { get; set; }
    public bool IsCustomEntityRegion { get; set; }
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
    public DateTime CreateDate { get; set; }
    public bool IsArchived { get; set; }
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
    public string FileName { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public string? Description { get; set; }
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
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public string? CustomEntityDefinitionCode { get; set; }
    public string PublishStatusCode { get; set; } = string.Empty;
    public DateTime? PublishDate { get; set; }
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public DateTime? LastPublishDate { get; set; }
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
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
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
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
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
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public bool ExcludeFromSitemap { get; set; }
    public string? OpenGraphTitle { get; set; }
    public string? OpenGraphDescription { get; set; }
    public int? OpenGraphImageId { get; set; }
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
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int? PageBlockTypeTemplateId { get; set; }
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

FILE: GetUserAsyncQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserAsyncQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[IsSystemAccount] = 0
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
              AND u.[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.[IsActive] = 1
            ORDER BY l.[LocaleName]
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageBlockType] AS t
            WHERE t.[IsArchived] = 0
            ORDER BY t.[Name]
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[GroupName] AS [Name], g.[PageGroupId], g.[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.[GroupName]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[PageGroupId], g.[GroupName], g.[ParentPageGroupId] AS [ParentGroupId],
                   g.[CreateDate], g.[CreatorId],
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i
                    WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.[GroupName]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = 0
            ORDER BY t.[FileName]
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageByIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRulesByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRulesByPageIdQuery
{
    public static List<PageAccessRule> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            WHERE r.[PageId] = @pageId
            """;

        return connection.Query<PageAccessRule>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDirectoryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryByIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessRulesByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessRulesByPageDirectoryIdQuery
{
    public static List<PageDirectoryAccessRule> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.[PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetInheritedPageDirectoryRulesForPageQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryRulesForPageQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                   a.*,
                   p.[FullUrlPath] AS [AncestorFullUrlPath], p.[Depth] AS [AncestorDepth]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] AS p ON p.[PageDirectoryId] = a.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                          WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetInheritedPageDirectoryRulesForDirectoryQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryRulesForDirectoryQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                   a.*,
                   p.[FullUrlPath] AS [AncestorFullUrlPath], p.[Depth] AS [AncestorDepth]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] AS p ON p.[PageDirectoryId] = a.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                          WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.[PageDirectoryId] AS [RootEntityId],
                   COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p
                    WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRegionsByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionsByPageVersionIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionId)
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

FILE: GetPageVersionBlocksByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetLatestPageVersionByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetLatestPageVersionByPageIdQuery
{
    private const int DraftWorkFlowStatusId = 1;
    private const int PublishedWorkFlowStatusId = 2;

    public static List<PageVersion> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
            ORDER BY CASE WHEN v.[WorkFlowStatusId] = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.[WorkFlowStatusId] = @publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new
        {
            pageId,
            draftWorkFlowStatusId = DraftWorkFlowStatusId,
            publishedWorkFlowStatusId = PublishedWorkFlowStatusId
        }).ToList();
    }
}
```

FILE: GetPageVersionForSpecificVersionQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForSpecificVersionQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdsQuery
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetAllPagesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPagesQuery
{
    public static List<Page> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageVersionRouteRowsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionRouteRowsQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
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

FILE: GetPageTemplateRouteRowsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateRouteRowsQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[PageTemplateId],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId]
                                            AND r.[IsCustomEntityRegion] = 0)
                             THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId]
                                            AND r.[IsCustomEntityRegion] = 1)
                             THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageAccessRulesQuery
{
    public static List<PageAccessRule> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.[UserAreaCode], r.[RoleId]
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    private const short LatestPublishStatusQueryId = 1;

    public static List<Page> Execute(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = q.[PageId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE q.[PublishStatusQueryId] = @publishStatusQueryId
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds
            """;

        return connection.Query<Page>(sql, new
        {
            publishStatusQueryId = LatestPublishStatusQueryId,
            pageIds
        }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static List<PageTemplate> Execute(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateRegionsByPageTemplateIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateRegionsByPageTemplateIdQuery
{
    public static List<PageTemplateRegion> Execute(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageTemplateRegion] AS r
            WHERE r.[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplateRegion>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                          WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 0 ELSE 1 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = b.[PageVersionId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*, t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*, t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetOrderedPageVersionBlockIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetOrderedPageVersionBlockIdsQuery
{
    public static List<int> Execute(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
              AND b.[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY b.[Ordering]
            """;

        return connection.Query<int>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.[PageVersionId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                          WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 0 ELSE 1 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    private const int DraftWorkFlowStatusId = 1;

    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
            ORDER BY CASE WHEN v.[WorkFlowStatusId] = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.[CreateDate] DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY
            """;

        return connection.Query<PageVersion>(sql, new
        {
            pageId,
            pageNumber,
            pageSize,
            draftWorkFlowStatusId = DraftWorkFlowStatusId
        }).ToList();
    }
}
```

FILE: GetRoleCodesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleCodesQuery
{
    public static List<Role> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[Role] AS r
            WHERE r.[RoleCode] IS NOT NULL
            """;

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int userId)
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

FILE: GetPageTagTextsByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTagTextsByPageIdQuery
{
    public static List<string> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT t.[TagText]
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON t.[TagId] = pt.[TagId]
            WHERE pt.[PageId] = @pageId
            ORDER BY t.[TagText]
            """;

        return connection.Query<string>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    private const int DraftWorkFlowStatusId = 1;

    public static List<dynamic> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT v.[PageId], v.[Title], v.[MetaDescription], v.[OpenGraphTitle],
                   v.[OpenGraphDescription], v.[OpenGraphImageId],
                   CAST(CASE WHEN v.[ExcludeFromSitemap] = 0 THEN 1 ELSE 0 END AS bit) AS [ShowInSiteMap]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[WorkFlowStatusId] = @draftWorkFlowStatusId
            """;

        return connection.Query<dynamic>(sql, new { pageId, draftWorkFlowStatusId = DraftWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.[DeletedDate] IS NULL
              AND u.[IsSystemAccount] = 0
              AND u.[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return new List<User>();
        }

        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[Email] = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return new List<User>();
        }

        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[UniqueUsername] = @username
            """;

        return connection.Query<User>(sql, new { userAreaCode, username }).ToList();
    }
}
```

FILE: GetUserEmailByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailByIdQuery
{
    public static List<string?> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<string?>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Schema: {{schema}} is written as the schema of every table in every SQL text and in every [Table] attribute of the entity classes.",
    "Entity classes hold only the columns of their table as properties (typed after the columns, with bool?/int? etc. where the database column is nullable). Navigation properties, collections and methods of the input entities are not translated, because Dapper maps only columns.",
    "Entity typing: User.IsSystemAccount is bool? because the column is NULL-able, although the input property is bool. Locale, PageVersion.ExcludeFromSitemap, PageTemplate.IsArchived etc. stay bool because their columns are NOT NULL.",
    "Property names are kept as in the input. Where a column has another name (ImageAsset.DefaultAnchorLocation -> ImageCropAnchorLocationId, PageGroup.ParentGroupId -> ParentPageGroupId) the SQL uses an alias. No query in this translation reads ImageAsset, so that alias is written only where PageGroup is read; any future query over ImageAsset must alias ImageCropAnchorLocationId to DefaultAnchorLocation.",
    "The [Obsolete] attributes of the input entity classes (PageGroup, PageGroupItem, ImageAssetGroup, ImageAssetGroupItem) are not carried over.",
    "Mapping files (*Map.cs), CofoundryDbContext.cs and the configuration calls (ToTable, HasKey, HasMaxLength, IsCharType, IsUtc, HasTrigger, ValueGeneratedNever, HasColumnName) produce no code: table and column names are written directly in the SQL and the entity classes; lengths and triggers have no Dapper counterpart.",
    "Constant WorkFlowStatus values are assumed: Draft = 1 and Published = 2 (GetLatestPageVersionByPageIdQuery, GetPageVersionSummariesByPageIdQuery, GetUpdatePageDraftVersionCommandByIdQuery). The enum values are not in the input; they must be checked.",
    "Constant PublishStatusQuery.Latest = 1 (GetPageSummariesByIdRangeQuery) is assumed; it is not in the input.",
    "FilterActive() is not in the input. It is assumed to mean PageTemplate.IsArchived = 0 (used in GetPageRegionsByPageVersionIdQuery and the regions query).",
    "Include() navigations are not populated: the query returns the rows of the main entity, and the nested objects (Creator, Role, UserArea, PageTemplate, Page, PageDirectoryPath in the tree, PageBlockTemplates, PageDirectoryLocales, AccessRules, PageTags, PagePublishStatusQueries) are read by separate queries or left out. PageDirectoryPath is only joined in the inherited-rule queries (FullUrlPath, Depth). The Creator join of GetAllPageGroupSummariesQuery and GetPageDirectoryTreeQuery is left out.",
    "GetAllPageBlockTypeSummariesQuery returns the PageBlockType rows only; the Include of PageBlockTemplates is not translated.",
    "GetPageDetailsByIdQuery: GetPageVersionByIdAsync is translated as GetLatestPageVersionByPageIdQuery (TOP 1, same ordering). The page, creator, tags and open graph data it includes are read by GetPageByIdQuery, GetPageTagTextsByPageIdQuery and the other queries.",
    "GetPageAccessRuleSetDetailsByPageIdQuery and GetPageDirectoryAccessDetailsByPageDirectoryIdQuery: each is split into the page or directory query, the access-rule query and the inherited-rule query. The page-directory variant excludes the self-referencing closure row; the page variant does not (as in the input).",
    "GetPageRegionDetailsByPageVersionIdQuery: GetRegionsAsync is entirely commented out and its return statement references an undefined dbRegions. The regions query is therefore taken from the commented LINQ; the block query is taken from the active code.",
    "GetPageRenderDetailsByIdQuery, GetPageRenderDetailsByIdRangeQuery and GetPageRenderSummaryByIdQuery: the SpecificVersion branches are translated. The else branches are commented out and reference undefined variables (queryResult, dbResults); they are not translated. GetPageRenderDetailsByIdRangeQuery is therefore not translated as a whole, because its page list depends on FilterByStatus, whose enum values and rules are not in the input.",
    "GetPageVersionBlockRenderDetailsByIdQuery: GetCustomTemplate uses no database access (its lookup is commented out) and is not translated. The list of block ids in the same region is translated as GetOrderedPageVersionBlockIdsQuery.",
    "GetPageDirectoryEntityMicroSummariesByIdRangeQuery: EntityDefinitionName and EntityDefinitionCode come from IEntityDefinitionRepository, not from the database, and are not returned; the caller fills them in.",
    "GetPageVersionSummariesByPageIdQuery: ToPagedResultAsync is replaced by OFFSET/FETCH with pageNumber (1-based) and pageSize, which are assumed to be the names and semantics of the paging properties of the source query. The total-count query of ToPagedResultAsync is not translated.",
    "Single-result calls (SingleOrDefaultAsync) are translated as lists. For primary-key lookups there is at most one row. GetUpdatePageDraftVersionCommandByIdQuery may return several rows if several drafts exist, where EF would throw; the caller must handle a list of more than one row.",
    "FirstOrDefaultAsync without OrderBy is translated as TOP (1) with no ORDER BY, which is what EF produces; the row returned is therefore unspecified in both versions.",
    "GetUserAsyncQuery, GetUserMicroSummaryByEmailQuery and GetUserMicroSummaryByUsernameQuery receive already-formatted values: the uniquified username (UniquifyUsername) and the normalized email (NormalizeEmail) must be computed by the caller, because the formatters are not in the input. The blank-input early returns of the handlers are replicated.",
    "!u.IsSystemAccount is translated as IsSystemAccount = 0; both forms exclude NULL rows, which is the behaviour of EF's negation on this column.",
    "ORDER BY in SQL uses the database collation SQL_Latin1_General_CP1_CI_AS. The input sorts tags with OrderBy(t => t) in memory (GetPageTagTextsByPageIdQuery, GetUpdatePageCommandById), which uses .NET comparison. Results can differ for strings that collate differently; no ordering was added in C#.",
    "DateTime values: EF's IsUtc() converter returns DateTime with Kind = Utc; Dapper returns Kind = Unspecified. The values are the same; the caller must treat them as UTC (the process and server run in UTC).",
    "char(n) columns (UserAreaCode, RoleCode, PermissionCode, PageTemplate codes, VerificationToken, PublishStatusCode) are returned padded to their length, as EF returns them.",
    "Parameters: string parameters are passed as Dapper strings (nvarchar), as EF does. Collection parameters (IEnumerable<int>) are expanded by Dapper; an empty list yields a query that returns no rows.",
    "Shared queries: the same SQL used by several handlers is written once (GetPageByIdQuery, GetPageAccessRulesByPageIdQuery, GetPageDirectoryByIdQuery, GetPageDirectoryAccessRulesByPageDirectoryIdQuery, GetPageVersionBlocksByPageVersionIdQuery, GetPageVersionForSpecificVersionQuery, GetUserByIdQuery, GetPageSummariesByIdRangeQuery).",
    "Handler logic that calls other queries or repositories is not translated as query files: GetAllActiveLocalesQueryHandler's cache, GetPageRouteLookupQuery's calls to GetAllPageDirectoryRoutesQuery and GetAllActiveLocalesQuery (the latter is translated), GetPageRenderDetails' calls to GetPageRouteByIdQuery and GetAllPageBlockTypeSummariesQuery, the permission checks, the command handlers (LogSuccessfulAuthenticationCommand etc.) and the internal role repository. Their own SQL is covered by the query files above.",
    "GetAllPageDirectoryRoutesQuery returns PageDirectory rows; the Include of AccessRules and PageDirectoryLocales is not translated. PageDirectoryLocale is an entity only (no query reads it here).",
    "GetPageTemplateDetailsByIdQuery: the page count in the commented code is not translated; the regions are translated as GetPageTemplateRegionsByPageTemplateIdQuery.",
    "GetUpdateUserCommandByIdQuery uses ! UserArea lookups and permission checks that are not in SQL; only the user row is translated.",
    "The GetRoleDetailsByRoleCodeQuery's role-code dictionary is translated as GetRoleCodesQuery, which returns the Role rows; the dictionary is built by the caller.",
    "No connection, transaction, timeout or Dapper setting is configured; the translation uses the connection it is given, as the input's contexts did."
  ]
}
```