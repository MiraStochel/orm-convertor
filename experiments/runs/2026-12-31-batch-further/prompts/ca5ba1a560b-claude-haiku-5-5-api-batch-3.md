Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Entity Framework Core 10.0.10. Translate it into EclipseLink 5.0.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless EclipseLink requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), mapped with `jakarta.persistence` annotations (`@Entity`, `@Table`, `@Id`, `@IdClass`, `@Column`, …), with a getter and a setter for every mapped field; each file imports what it uses.
- **One query file per query**, role `JavaQuery`: a complete Java source file - the package of the entity classes (`package Shop;`), its imports (`jakarta.persistence.EntityManager`, `jakarta.persistence.TypedQuery`, …) and one public class, named after the file, holding one public static method `public static TypedQuery<TEntity> methodName(EntityManager em, …)`, or `Query` where the query returns a projection, which returns `em.createQuery(jpql, TEntity.class)` (or `em.createQuery(jpql)`) with every parameter set and does not run it; beside it the JPQL text alone as a file of role `JpqlQuery` (`MethodName.jpql`). The caller compiles the file as it is, together with the entity classes, on a class path that holds EclipseLink and Jakarta Persistence; every import stands in the file, and any type outside the package is imported or written with its full name.
- Where you write a query as native SQL (`em.createNativeQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.eclipse.persistence:eclipselink` of the version named above with its dependencies - Jakarta Persistence among them - and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.jpql` for `JpqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no `persistence.xml`, no configuration, no connection string.

## How the query is called

Each query method takes the entity manager (`EntityManager em`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation and lets the framework accept it.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The persistence unit is built in code from the classes of the answer marked `@Entity`, `@Embeddable`, `@MappedSuperclass` or `@Converter`. There is no `persistence.xml` and no `orm.xml`, and a `package-info` is not listed.
- Its properties: `eclipselink.target-database` = `SQLServer`; `eclipselink.weaving` = `false`; `eclipselink.cache.shared.default` = `false`; shared cache mode `NONE`; validation mode `NONE`; transaction type `RESOURCE_LOCAL`; no schema generation. Every other property has its default: `eclipselink.jpa.uppercase-column-names` is not set, parameters are bound, and there is no session or descriptor customizer.
- The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[User]
(
    [UserId] int IDENTITY(1, 1) NOT NULL,
    [FirstName] nvarchar(32) NULL,
    [LastName] nvarchar(32) NULL,
    [Email] nvarchar(150) NULL,
    [Username] nvarchar(150) NOT NULL,
    [Password] nvarchar(max) NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [LastPasswordChangeDate] datetime2(7) NOT NULL,
    [PreviousSignInDate] datetime2(7) NULL,
    [LastSignInDate] datetime2(7) NULL,
    [RequirePasswordChange] bit NOT NULL DEFAULT ((0)),
    [CreatorId] int NULL,
    [RoleId] int NOT NULL,
    [UserAreaCode] char(3) NOT NULL,
    [PasswordHashVersion] int NULL,
    [IsSystemAccount] bit NULL,
    [EmailDomainId] int NULL,
    [UniqueEmail] nvarchar(150) NULL,
    [UniqueUsername] nvarchar(150) NOT NULL,
    [SecurityStamp] nvarchar(max) NOT NULL,
    [AccountVerifiedDate] datetime2(7) NULL,
    [DeletedDate] datetime2(7) NULL,
    [DeactivatedDate] datetime2(7) NULL,
    [DisplayName] nvarchar(150) NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([UserId])
);

CREATE TABLE [{{schema}}].[UserArea]
(
    [UserAreaCode] char(3) NOT NULL,
    [Name] nvarchar(20) NULL,
    CONSTRAINT [PK_UserArea] PRIMARY KEY ([UserAreaCode])
);

CREATE TABLE [{{schema}}].[Role]
(
    [RoleId] int IDENTITY(1, 1) NOT NULL,
    [Title] nvarchar(50) NOT NULL,
    [RoleCode] char(3) NULL,
    [UserAreaCode] char(3) NOT NULL,
    CONSTRAINT [PK_Role] PRIMARY KEY ([RoleId])
);

CREATE TABLE [{{schema}}].[Permission]
(
    [PermissionId] int IDENTITY(1, 1) NOT NULL,
    [EntityDefinitionCode] char(6) NULL,
    [PermissionCode] char(6) NOT NULL,
    CONSTRAINT [PK_Permission] PRIMARY KEY ([PermissionId])
);

CREATE TABLE [{{schema}}].[RolePermission]
(
    [RoleId] int NOT NULL,
    [PermissionId] int NOT NULL,
    CONSTRAINT [PK_RolePermission] PRIMARY KEY ([RoleId], [PermissionId])
);

CREATE TABLE [{{schema}}].[EmailDomain]
(
    [EmailDomainId] int IDENTITY(1, 1) NOT NULL,
    [Name] nvarchar(255) NOT NULL,
    [NameHash] binary(32) NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_EmailDomain] PRIMARY KEY ([EmailDomainId])
);

CREATE TABLE [{{schema}}].[Locale]
(
    [LocaleId] int IDENTITY(1, 1) NOT NULL,
    [ParentLocaleId] int NULL,
    [IETFLanguageTag] nvarchar(16) NOT NULL,
    [LocaleName] nvarchar(64) NOT NULL,
    [IsActive] bit NOT NULL DEFAULT ((0)),
    CONSTRAINT [PK_Locale] PRIMARY KEY ([LocaleId])
);

CREATE TABLE [{{schema}}].[Tag]
(
    [TagId] int IDENTITY(1, 1) NOT NULL,
    [TagText] nvarchar(32) NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_Tag] PRIMARY KEY ([TagId])
);

CREATE TABLE [{{schema}}].[ImageAsset]
(
    [ImageAssetId] int IDENTITY(1, 1) NOT NULL,
    [FileName] nvarchar(130) NOT NULL,
    [WidthInPixels] int NOT NULL,
    [HeightInPixels] int NOT NULL,
    [FileExtension] nvarchar(30) NOT NULL,
    [FileSizeInBytes] bigint NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    [UpdateDate] datetime2(7) NOT NULL,
    [ImageCropAnchorLocationId] int NULL,
    [UpdaterId] int NOT NULL,
    [Title] nvarchar(130) NOT NULL,
    [FileUpdateDate] datetime2(7) NOT NULL,
    [FileNameOnDisk] varchar(50) NOT NULL,
    [VerificationToken] char(6) NOT NULL,
    CONSTRAINT [PK_ImageAsset] PRIMARY KEY ([ImageAssetId])
);

CREATE TABLE [{{schema}}].[ImageAssetTag]
(
    [ImageAssetId] int NOT NULL,
    [TagId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    CONSTRAINT [PK_ImageAssetTag] PRIMARY KEY ([ImageAssetId], [TagId])
);

CREATE TABLE [{{schema}}].[ImageAssetGroup]
(
    [ImageAssetGroupId] int IDENTITY(1, 1) NOT NULL,
    [GroupName] nvarchar(64) NOT NULL,
    [ParentImageAssetGroupId] int NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    CONSTRAINT [PK_ImageAssetGroup] PRIMARY KEY ([ImageAssetGroupId])
);

CREATE TABLE [{{schema}}].[ImageAssetGroupItem]
(
    [ImageAssetId] int NOT NULL,
    [ImageAssetGroupId] int NOT NULL,
    [CreatorId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [Ordering] int NOT NULL,
    CONSTRAINT [PK_ImageAssetGroupItem] PRIMARY KEY ([ImageAssetId], [ImageAssetGroupId])
);

CREATE TABLE [{{schema}}].[PageDirectory]
(
    [PageDirectoryId] int IDENTITY(1, 1) NOT NULL,
    [ParentPageDirectoryId] int NULL,
    [Name] nvarchar(200) NULL,
    [UrlPath] nvarchar(200) NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    [AccessRuleViolationActionId] int NULL,
    [UserAreaCodeForSignInRedirect] char(3) NULL,
    CONSTRAINT [PK_PageDirectory] PRIMARY KEY ([PageDirectoryId])
);

CREATE TABLE [{{schema}}].[PageDirectoryClosure]
(
    [AncestorPageDirectoryId] int NOT NULL,
    [DescendantPageDirectoryId] int NOT NULL,
    [Distance] int NOT NULL,
    CONSTRAINT [PK_PageDirectoryClosure] PRIMARY KEY ([AncestorPageDirectoryId], [DescendantPageDirectoryId])
);

CREATE TABLE [{{schema}}].[PageDirectoryPath]
(
    [PageDirectoryId] int NOT NULL,
    [FullUrlPath] nvarchar(max) NOT NULL,
    [Depth] int NOT NULL,
    CONSTRAINT [PK_PageDirectoryPath] PRIMARY KEY ([PageDirectoryId])
);

CREATE TABLE [{{schema}}].[PageDirectoryLocale]
(
    [PageDirectoryLocaleId] int IDENTITY(1, 1) NOT NULL,
    [PageDirectoryId] int NOT NULL,
    [LocaleId] int NOT NULL,
    [UrlPath] nvarchar(64) NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    CONSTRAINT [PK_PageDirectoryLocale] PRIMARY KEY ([PageDirectoryLocaleId])
);

CREATE TABLE [{{schema}}].[PageDirectoryAccessRule]
(
    [PageDirectoryAccessRuleId] int IDENTITY(1, 1) NOT NULL,
    [PageDirectoryId] int NOT NULL,
    [UserAreaCode] char(3) NOT NULL,
    [RoleId] int NULL,
    [CreatorId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_PageDirectoryAccessRule] PRIMARY KEY ([PageDirectoryAccessRuleId])
);

CREATE TABLE [{{schema}}].[PageTemplate]
(
    [PageTemplateId] int IDENTITY(1, 1) NOT NULL,
    [FileName] nvarchar(100) NOT NULL,
    [Description] nvarchar(max) NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [FullPath] nvarchar(400) NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [CustomEntityDefinitionCode] char(6) NULL,
    [CustomEntityModelType] nvarchar(400) NULL,
    [PageTypeId] int NOT NULL,
    [IsArchived] bit NOT NULL,
    [UpdateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_PageTemplate] PRIMARY KEY ([PageTemplateId])
);

CREATE TABLE [{{schema}}].[PageTemplateRegion]
(
    [PageTemplateRegionId] int IDENTITY(1, 1) NOT NULL,
    [PageTemplateId] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [IsCustomEntityRegion] bit NOT NULL,
    [UpdateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_PageTemplateRegion] PRIMARY KEY ([PageTemplateRegionId])
);

CREATE TABLE [{{schema}}].[PageBlockType]
(
    [PageBlockTypeId] int IDENTITY(1, 1) NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [Description] nvarchar(max) NULL,
    [FileName] nvarchar(50) NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [IsArchived] bit NOT NULL,
    [UpdateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_PageBlockType] PRIMARY KEY ([PageBlockTypeId])
);

CREATE TABLE [{{schema}}].[PageBlockTypeTemplate]
(
    [PageBlockTypeTemplateId] int IDENTITY(1, 1) NOT NULL,
    [PageBlockTypeId] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [FileName] nvarchar(50) NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [Description] nvarchar(max) NULL,
    CONSTRAINT [PK_PageBlockTypeTemplate] PRIMARY KEY ([PageBlockTypeTemplateId])
);

CREATE TABLE [{{schema}}].[Page]
(
    [PageId] int IDENTITY(1, 1) NOT NULL,
    [PageDirectoryId] int NOT NULL,
    [LocaleId] int NULL,
    [UrlPath] nvarchar(200) NOT NULL,
    [PageTypeId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    [CustomEntityDefinitionCode] char(6) NULL,
    [PublishStatusCode] char(1) NOT NULL,
    [PublishDate] datetime2(7) NULL,
    [AccessRuleViolationActionId] int NOT NULL,
    [UserAreaCodeForSignInRedirect] char(3) NULL,
    [LastPublishDate] datetime2(7) NULL,
    CONSTRAINT [PK_Page] PRIMARY KEY ([PageId])
);

CREATE TABLE [{{schema}}].[PageTag]
(
    [PageId] int NOT NULL,
    [TagId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    CONSTRAINT [PK_PageTag] PRIMARY KEY ([PageId], [TagId])
);

CREATE TABLE [{{schema}}].[PageGroup]
(
    [PageGroupId] int IDENTITY(1, 1) NOT NULL,
    [GroupName] nvarchar(64) NOT NULL,
    [ParentPageGroupId] int NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    CONSTRAINT [PK_PageGroup] PRIMARY KEY ([PageGroupId])
);

CREATE TABLE [{{schema}}].[PageGroupItem]
(
    [PageId] int NOT NULL,
    [PageGroupId] int NOT NULL,
    [Ordering] int NOT NULL,
    [CreatorId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_PageGroupItem] PRIMARY KEY ([PageId], [PageGroupId])
);

CREATE TABLE [{{schema}}].[PageAccessRule]
(
    [PageAccessRuleId] int IDENTITY(1, 1) NOT NULL,
    [PageId] int NOT NULL,
    [UserAreaCode] char(3) NOT NULL,
    [RoleId] int NULL,
    [CreatorId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    CONSTRAINT [PK_PageAccessRule] PRIMARY KEY ([PageAccessRuleId])
);

CREATE TABLE [{{schema}}].[PageVersion]
(
    [PageVersionId] int IDENTITY(1, 1) NOT NULL,
    [PageId] int NOT NULL,
    [PageTemplateId] int NOT NULL,
    [Title] nvarchar(300) NOT NULL,
    [MetaDescription] nvarchar(300) NULL,
    [WorkFlowStatusId] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    [ExcludeFromSitemap] bit NOT NULL DEFAULT ((0)),
    [OpenGraphTitle] nvarchar(300) NULL,
    [OpenGraphDescription] nvarchar(max) NULL,
    [OpenGraphImageId] int NULL,
    [DisplayVersion] int NOT NULL,
    CONSTRAINT [PK_PageVersion] PRIMARY KEY ([PageVersionId])
);

CREATE TABLE [{{schema}}].[PageVersionBlock]
(
    [PageVersionBlockId] int IDENTITY(1, 1) NOT NULL,
    [PageVersionId] int NOT NULL,
    [PageTemplateRegionId] int NOT NULL,
    [PageBlockTypeId] int NOT NULL,
    [SerializedData] nvarchar(max) NOT NULL,
    [Ordering] int NOT NULL,
    [CreateDate] datetime2(7) NOT NULL,
    [CreatorId] int NOT NULL,
    [UpdateDate] datetime2(7) NOT NULL,
    [PageBlockTypeTemplateId] int NULL,
    CONSTRAINT [PK_PageVersionBlock] PRIMARY KEY ([PageVersionBlockId])
);

CREATE TABLE [{{schema}}].[PagePublishStatusQuery]
(
    [PageId] int NOT NULL,
    [PublishStatusQueryId] smallint NOT NULL,
    [PageVersionId] int NOT NULL,
    CONSTRAINT [PK_PagePublishStatusQuery] PRIMARY KEY ([PageId], [PublishStatusQueryId])
);

ALTER TABLE [{{schema}}].[User] ADD CONSTRAINT [FK_User_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[User] ADD CONSTRAINT [FK_User_Role] FOREIGN KEY ([RoleId]) REFERENCES [{{schema}}].[Role] ([RoleId]);
ALTER TABLE [{{schema}}].[User] ADD CONSTRAINT [FK_User_UserArea] FOREIGN KEY ([UserAreaCode]) REFERENCES [{{schema}}].[UserArea] ([UserAreaCode]);
ALTER TABLE [{{schema}}].[Role] ADD CONSTRAINT [FK_Role_UserArea] FOREIGN KEY ([UserAreaCode]) REFERENCES [{{schema}}].[UserArea] ([UserAreaCode]);
ALTER TABLE [{{schema}}].[RolePermission] ADD CONSTRAINT [FK_RolePermission_Permission] FOREIGN KEY ([PermissionId]) REFERENCES [{{schema}}].[Permission] ([PermissionId]);
ALTER TABLE [{{schema}}].[RolePermission] ADD CONSTRAINT [FK_RolePermission_Role] FOREIGN KEY ([RoleId]) REFERENCES [{{schema}}].[Role] ([RoleId]);
ALTER TABLE [{{schema}}].[Locale] ADD CONSTRAINT [FK_Locale_ParentLocale] FOREIGN KEY ([ParentLocaleId]) REFERENCES [{{schema}}].[Locale] ([LocaleId]);
ALTER TABLE [{{schema}}].[ImageAsset] ADD CONSTRAINT [FK_ImageAsset_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[ImageAsset] ADD CONSTRAINT [FK_ImageAsset_UpdaterUser] FOREIGN KEY ([UpdaterId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[ImageAssetTag] ADD CONSTRAINT [FK_ImageAssetTag_ImageAsset] FOREIGN KEY ([ImageAssetId]) REFERENCES [{{schema}}].[ImageAsset] ([ImageAssetId]);
ALTER TABLE [{{schema}}].[ImageAssetTag] ADD CONSTRAINT [FK_ImageAssetTag_Tag] FOREIGN KEY ([TagId]) REFERENCES [{{schema}}].[Tag] ([TagId]);
ALTER TABLE [{{schema}}].[ImageAssetTag] ADD CONSTRAINT [FK_ImageAssetTag_User] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[ImageAssetGroup] ADD CONSTRAINT [FK_ImageAssetGroup_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[ImageAssetGroup] ADD CONSTRAINT [FK_ImageAssetGroup_ParentImageAssetGroup] FOREIGN KEY ([ParentImageAssetGroupId]) REFERENCES [{{schema}}].[ImageAssetGroup] ([ImageAssetGroupId]);
ALTER TABLE [{{schema}}].[ImageAssetGroupItem] ADD CONSTRAINT [FK_ImageAssetGroupItem_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[ImageAssetGroupItem] ADD CONSTRAINT [FK_ImageAssetGroupItem_ImageAsset] FOREIGN KEY ([ImageAssetId]) REFERENCES [{{schema}}].[ImageAsset] ([ImageAssetId]);
ALTER TABLE [{{schema}}].[ImageAssetGroupItem] ADD CONSTRAINT [FK_ImageAssetGroupItem_ImageAssetGroup] FOREIGN KEY ([ImageAssetGroupId]) REFERENCES [{{schema}}].[ImageAssetGroup] ([ImageAssetGroupId]);
ALTER TABLE [{{schema}}].[PageDirectory] ADD CONSTRAINT [FK_PageDirectory_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageDirectory] ADD CONSTRAINT [FK_PageDirectory_ParentPageDirectory] FOREIGN KEY ([ParentPageDirectoryId]) REFERENCES [{{schema}}].[PageDirectory] ([PageDirectoryId]);
ALTER TABLE [{{schema}}].[PageDirectory] ADD CONSTRAINT [FK_PageDirectory_UserAreaForSignInRedirect] FOREIGN KEY ([UserAreaCodeForSignInRedirect]) REFERENCES [{{schema}}].[UserArea] ([UserAreaCode]);
ALTER TABLE [{{schema}}].[PageDirectoryClosure] ADD CONSTRAINT [FK_PageDirectoryClosure_AncestorPageDirectory] FOREIGN KEY ([AncestorPageDirectoryId]) REFERENCES [{{schema}}].[PageDirectory] ([PageDirectoryId]);
ALTER TABLE [{{schema}}].[PageDirectoryClosure] ADD CONSTRAINT [FK_PageDirectoryClosure_DescendantPageDirectory] FOREIGN KEY ([DescendantPageDirectoryId]) REFERENCES [{{schema}}].[PageDirectory] ([PageDirectoryId]);
ALTER TABLE [{{schema}}].[PageDirectoryPath] ADD CONSTRAINT [FK_PageDirectoryPath_PageDirectory] FOREIGN KEY ([PageDirectoryId]) REFERENCES [{{schema}}].[PageDirectory] ([PageDirectoryId]);
ALTER TABLE [{{schema}}].[PageDirectoryLocale] ADD CONSTRAINT [FK_PageDirectoryLocale_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageDirectoryLocale] ADD CONSTRAINT [FK_PageDirectoryLocale_Locale] FOREIGN KEY ([LocaleId]) REFERENCES [{{schema}}].[Locale] ([LocaleId]);
ALTER TABLE [{{schema}}].[PageDirectoryLocale] ADD CONSTRAINT [FK_PageDirectoryLocale_PageDirectory] FOREIGN KEY ([PageDirectoryId]) REFERENCES [{{schema}}].[PageDirectory] ([PageDirectoryId]);
ALTER TABLE [{{schema}}].[PageDirectoryAccessRule] ADD CONSTRAINT [FK_PageDirectoryAccessRule_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageDirectoryAccessRule] ADD CONSTRAINT [FK_PageDirectoryAccessRule_Page] FOREIGN KEY ([PageDirectoryId]) REFERENCES [{{schema}}].[PageDirectory] ([PageDirectoryId]);
ALTER TABLE [{{schema}}].[PageDirectoryAccessRule] ADD CONSTRAINT [FK_PageDirectoryAccessRule_Role] FOREIGN KEY ([RoleId]) REFERENCES [{{schema}}].[Role] ([RoleId]);
ALTER TABLE [{{schema}}].[PageDirectoryAccessRule] ADD CONSTRAINT [FK_PageDirectoryAccessRule_UserArea] FOREIGN KEY ([UserAreaCode]) REFERENCES [{{schema}}].[UserArea] ([UserAreaCode]);
ALTER TABLE [{{schema}}].[PageTemplateRegion] ADD CONSTRAINT [FK_PageTemplateRegion_PageTemplate] FOREIGN KEY ([PageTemplateId]) REFERENCES [{{schema}}].[PageTemplate] ([PageTemplateId]);
ALTER TABLE [{{schema}}].[PageBlockTypeTemplate] ADD CONSTRAINT [FK_PageBlockTypeTemplate_PageBlockType] FOREIGN KEY ([PageBlockTypeId]) REFERENCES [{{schema}}].[PageBlockType] ([PageBlockTypeId]);
ALTER TABLE [{{schema}}].[Page] ADD CONSTRAINT [FK_Page_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[Page] ADD CONSTRAINT [FK_Page_Locale] FOREIGN KEY ([LocaleId]) REFERENCES [{{schema}}].[Locale] ([LocaleId]);
ALTER TABLE [{{schema}}].[Page] ADD CONSTRAINT [FK_Page_PageDirectory] FOREIGN KEY ([PageDirectoryId]) REFERENCES [{{schema}}].[PageDirectory] ([PageDirectoryId]);
ALTER TABLE [{{schema}}].[Page] ADD CONSTRAINT [FK_Page_UserAreasForSignInRedirect] FOREIGN KEY ([UserAreaCodeForSignInRedirect]) REFERENCES [{{schema}}].[UserArea] ([UserAreaCode]);
ALTER TABLE [{{schema}}].[PageTag] ADD CONSTRAINT [FK_PageTag_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageTag] ADD CONSTRAINT [FK_PageTag_Page] FOREIGN KEY ([PageId]) REFERENCES [{{schema}}].[Page] ([PageId]);
ALTER TABLE [{{schema}}].[PageTag] ADD CONSTRAINT [FK_PageTag_Tag] FOREIGN KEY ([TagId]) REFERENCES [{{schema}}].[Tag] ([TagId]);
ALTER TABLE [{{schema}}].[PageGroup] ADD CONSTRAINT [FK_PageGroup_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageGroup] ADD CONSTRAINT [FK_PageGroup_ParentPageGroup] FOREIGN KEY ([ParentPageGroupId]) REFERENCES [{{schema}}].[PageGroup] ([PageGroupId]);
ALTER TABLE [{{schema}}].[PageGroupItem] ADD CONSTRAINT [FK_PageGroupItem_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageGroupItem] ADD CONSTRAINT [FK_PageGroupItem_Page] FOREIGN KEY ([PageId]) REFERENCES [{{schema}}].[Page] ([PageId]);
ALTER TABLE [{{schema}}].[PageGroupItem] ADD CONSTRAINT [FK_PageGroupItem_PageGroup] FOREIGN KEY ([PageGroupId]) REFERENCES [{{schema}}].[PageGroup] ([PageGroupId]);
ALTER TABLE [{{schema}}].[PageAccessRule] ADD CONSTRAINT [FK_PageAccessRule_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageAccessRule] ADD CONSTRAINT [FK_PageAccessRule_Page] FOREIGN KEY ([PageId]) REFERENCES [{{schema}}].[Page] ([PageId]);
ALTER TABLE [{{schema}}].[PageAccessRule] ADD CONSTRAINT [FK_PageAccessRule_Role] FOREIGN KEY ([RoleId]) REFERENCES [{{schema}}].[Role] ([RoleId]);
ALTER TABLE [{{schema}}].[PageAccessRule] ADD CONSTRAINT [FK_PageAccessRule_UserArea] FOREIGN KEY ([UserAreaCode]) REFERENCES [{{schema}}].[UserArea] ([UserAreaCode]);
ALTER TABLE [{{schema}}].[PageVersion] ADD CONSTRAINT [FK_PageVersion_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageVersion] ADD CONSTRAINT [FK_PageVersion_OpenGraphImageAsset] FOREIGN KEY ([OpenGraphImageId]) REFERENCES [{{schema}}].[ImageAsset] ([ImageAssetId]);
ALTER TABLE [{{schema}}].[PageVersion] ADD CONSTRAINT [FK_PageVersion_Page] FOREIGN KEY ([PageId]) REFERENCES [{{schema}}].[Page] ([PageId]);
ALTER TABLE [{{schema}}].[PageVersion] ADD CONSTRAINT [FK_PageVersion_PageTemplate] FOREIGN KEY ([PageTemplateId]) REFERENCES [{{schema}}].[PageTemplate] ([PageTemplateId]);
ALTER TABLE [{{schema}}].[PageVersionBlock] ADD CONSTRAINT [FK_PageVersionBlock_CreatorUser] FOREIGN KEY ([CreatorId]) REFERENCES [{{schema}}].[User] ([UserId]);
ALTER TABLE [{{schema}}].[PageVersionBlock] ADD CONSTRAINT [FK_PageVersionBlock_PageBlockType] FOREIGN KEY ([PageBlockTypeId]) REFERENCES [{{schema}}].[PageBlockType] ([PageBlockTypeId]);
ALTER TABLE [{{schema}}].[PageVersionBlock] ADD CONSTRAINT [FK_PageVersionBlock_PageBlockTypeTemplate] FOREIGN KEY ([PageBlockTypeTemplateId]) REFERENCES [{{schema}}].[PageBlockTypeTemplate] ([PageBlockTypeTemplateId]);
ALTER TABLE [{{schema}}].[PageVersionBlock] ADD CONSTRAINT [FK_PageVersionBlock_PageTemplateRegion] FOREIGN KEY ([PageTemplateRegionId]) REFERENCES [{{schema}}].[PageTemplateRegion] ([PageTemplateRegionId]);
ALTER TABLE [{{schema}}].[PageVersionBlock] ADD CONSTRAINT [FK_PageVersionBlock_PageVersion] FOREIGN KEY ([PageVersionId]) REFERENCES [{{schema}}].[PageVersion] ([PageVersionId]);
ALTER TABLE [{{schema}}].[PagePublishStatusQuery] ADD CONSTRAINT [FK_PagePublishStatusQuery_Page] FOREIGN KEY ([PageId]) REFERENCES [{{schema}}].[Page] ([PageId]);
ALTER TABLE [{{schema}}].[PagePublishStatusQuery] ADD CONSTRAINT [FK_PagePublishStatusQuery_PageVersion] FOREIGN KEY ([PageVersionId]) REFERENCES [{{schema}}].[PageVersion] ([PageVersionId]);
```

## The input

FILE: CofoundryDbContext.cs
```csharp
using Cofoundry.Core.EntityFramework;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The main Cofoundry entity framework DbContext representing all the main 
/// entities in the Cofoundry database. Direct access to the <see cref="CofoundryDbContext"/>
/// is discouraged, instead we advise you use the domain queries and commands
/// available in the Cofoundry data repositories, see <see href="https://www.cofoundry.org/docs/framework/data-access"/>
/// </summary>
public partial class CofoundryDbContext : DbContext
{

    private readonly ICofoundryDbContextInitializer _cofoundryDbContextInitializer;

    public CofoundryDbContext(ICofoundryDbContextInitializer cofoundryDbContextInitializer)
    {
        _cofoundryDbContextInitializer = cofoundryDbContextInitializer;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        _cofoundryDbContextInitializer.Configure(this, optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema(DbConstants.CofoundrySchema)
            .MapCofoundryContent()
            .ApplyConfiguration(new SettingMap())
            .ApplyConfiguration(new RewriteRuleMap());
    }

    /// <summary>
    /// A domain used as part of an email address i.e. the part after
    /// the '@'. These are stored as "unique" email domains, whereby
    /// multiple domains that resolve to the same mailboxes will only have
    /// a single EmailDomain entry in the database.
    /// </summary>
    public DbSet<EmailDomain> EmailDomains { get; set; }

    [Obsolete("The document asset grouping system will be revised in an upcomming release.")]
    [Obsolete("The document asset grouping system will be revised in an upcomming release.")]
    [Obsolete("The image asset grouping system will be revised in an upcomming release.")]
    public DbSet<ImageAssetGroupItem> ImageAssetGroupItems { get; set; }

    [Obsolete("The image asset grouping system will be revised in an upcomming release.")]
    public DbSet<ImageAssetGroup> ImageAssetGroups { get; set; }

    /// <summary>
    /// Represents an image that has been uploaded to the CMS.
    /// </summary>
    public DbSet<ImageAsset> ImageAssets { get; set; }

    public DbSet<ImageAssetTag> ImageAssetTags { get; set; }

    /// <summary>
    /// A Page Template represents a physical view template file and is used
    /// by a Page to render out content. 
    /// </summary>
    public DbSet<PageTemplate> PageTemplates { get; set; }

    /// <summary>
    /// Each PageTemplate can have zero or more regions which are defined in the 
    /// template file using the CofoundryTemplate helper, 
    /// e.g. @Cofoundry.Template.Region("MyRegionName"). These regions represent
    /// areas where page blocks can be placed (i.e. insert content).
    /// </summary>
    public DbSet<PageTemplateRegion> PageTemplateRegions { get; set; }

    public DbSet<Locale> Locales { get; set; }

    /// <summary>
    /// Pages represent the dynamically navigable pages of your website. Each page uses a template 
    /// which defines the regions of content that users can edit. Pages are a versioned entity and 
    /// therefore have many page version records. At one time a page may only have one draft 
    /// version, but can have many published versions; the latest published version is the one that 
    /// is rendered when the page is published. 
    /// </summary>
    public DbSet<Page> Pages { get; set; }

    /// <summary>
    /// <para>
    /// Access rules are used to restrict access to a website resource to users
    /// fulfilling certain criteria such as a specific user area or role. Page
    /// access rules are used to define the rules at a <see cref="Page"/> level, 
    /// however rules are also inherited from the directories the page is parented to.
    /// </para>
    /// <para>
    /// Note that access rules do not apply to users from the Cofoundry Admin user
    /// area. They aren't intended to be used to restrict editor access in the admin UI 
    /// but instead are used to restrict public access to website pages and routes.
    /// </para>
    /// </summary>
    public DbSet<PageAccessRule> PageAccessRules { get; set; }

    /// <summary>
    /// Represents a folder in the dynamic web page heirarchy. There is always a 
    /// single root directory.
    /// </summary>
    public DbSet<PageDirectory> PageDirectories { get; set; }

    /// <summary>
    /// Information about the full directory path and it's position in the directory 
    /// heirachy. This table is automatically updated whenever changes are made to the page 
    /// directory heirarchy and should be treated as read-only.
    /// </summary>
    public DbSet<PageDirectoryPath> PageDirectoryPaths { get; set; }

    /// <summary>
    /// <para>
    /// A "closure table" for the page directory heirarchy structure that connects
    /// every page directory with each of it's ancestor directories. The table also
    /// includes a self-referencing node (the same ancestor and descendant id).
    /// </para>
    /// <para>
    /// This table is automatically updated whenever changes are made to the page 
    /// directory heirarchy and should be treated as read-only.
    /// </para>
    /// </summary>
    public DbSet<PageDirectoryClosure> PageDirectoryClosures { get; set; }

    /// <summary>
    /// <para>
    /// Access rules are used to restrict access to a website resource to users
    /// fulfilling certain criteria such as a specific user area or role. Page
    /// directory access rules are used to define the rules at a <see cref="PageDirectory"/> 
    /// level. These rules are inherited by child directories and pages.
    /// </para>
    /// <para>
    /// Note that access rules do not apply to users from the Cofoundry Admin user
    /// area. They aren't intended to be used to restrict editor access in the admin UI 
    /// but instead are used to restrict public access to website pages and routes.
    /// </para>
    /// </summary>
    public DbSet<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; }

    public DbSet<PageDirectoryLocale> PageDirectoryLocales { get; set; }

    /// <summary>
    /// A block can optionally have display templates associated with it, 
    /// which will give the user a choice about how the data is rendered out
    /// e.g. 'Wide', 'Headline', 'Large', 'Reversed'. If no template is set then 
    /// the default view is used for rendering.
    /// </summary>
    public DbSet<PageBlockTypeTemplate> PageBlockTypeTemplates { get; set; }

    /// <summary>
    /// Page block types represent a type of content that can be inserted into a content 
    /// region of a page which could be simple content like 'RawHtml', 'Image' or 
    /// 'PlainText'. Custom and more complex block types can be defined by a 
    /// developer. Block types are typically created when the application
    /// starts up in the auto-update process.
    /// </summary>
    public DbSet<PageBlockType> PageBlockTypes { get; set; }

    [Obsolete("The page grouping system will be revised in an upcomming release.")]
    public DbSet<PageGroupItem> PageGroupItems { get; set; }

    [Obsolete("The page grouping system will be revised in an upcomming release.")]
    public DbSet<PageGroup> PageGroups { get; set; }

    public DbSet<PageTag> PageTags { get; set; }

    /// <summary>
    /// Pages are a versioned entity and therefore have many page version
    /// records. At one time a page may only have one draft version, but
    /// can have many published versions; the latest published version is
    /// the one that is rendered when the page is published. 
    /// </summary>
    public DbSet<PageVersion> PageVersions { get; set; }

    public DbSet<PageVersionBlock> PageVersionBlocks { get; set; }

    /// <summary>
    /// Lookup cache used for quickly finding the correct version for a
    /// specific publish status query e.g. 'Latest', 'Published', 
    /// 'PreferPublished'. These records are generated when pages
    /// are published or unpublished.
    /// </summary>
    public DbSet<PagePublishStatusQuery> PagePublishStatusQueries { get; set; }

    /// <summary>
    /// A permission represents an type action a user can
    /// be permitted to perform. Typically this is associated
    /// with a specified entity type, but doesn't have to be e.g.
    /// "read pages", "access dashboard", "delete images". The 
    /// combination of EntityDefinitionCode and PermissionCode
    /// must be unique
    /// </summary>
    public DbSet<Permission> Permissions { get; set; }

    /// <summary>
    /// Roles are an assignable collection of permissions. Every user has to 
    /// be assigned to one role.
    /// </summary>
    public DbSet<Role> Roles { get; set; }

    public DbSet<RolePermission> RolePermissions { get; set; }

    public DbSet<Tag> Tags { get; set; }

    /// <summary>
    /// Represents the user in the Cofoundry custom identity system. Users can be partitioned into
    /// different 'User Areas' that enabled the identity system use by the Cofoundry administration area 
    /// to be reused for other purposes, but this isn't a common scenario and often there will only be the Cofoundry UserArea.
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// Users can be partitioned into different 'User Areas' that enabled the identity system use by the Cofoundry administration area 
    /// to be reused for other purposes, but this isn't a common scenario and often there will only be the Cofoundry UserArea. UserAreas
    /// are defined in code by defining an IUserAreaDefinition
    /// </summary>
    public DbSet<UserArea> UserAreas { get; set; }

}
```

FILE: EmailDomain.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A domain used as part of an email address i.e. the part after
/// the '@'. These are stored as "unique" email domains, whereby
/// multiple domains that resolve to the same mailboxes will only have
/// a single EmailDomain entry in the database.
/// </summary>
public class EmailDomain
{
    /// <summary>
    /// Database id of the record.
    /// </summary>
    public int EmailDomainId { get; set; }

    /// <summary>
    /// The name of the domain, which should be in a valid lowercased
    /// format e.g. "example.com" or "müller.example.com".
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// An unsalted SHA256 hash representing the unique name of the domain.
    /// The default implementation uses the <see cref="System.Uri.IdnHost"/> variation of 
    /// the domain when parsed by <see cref="System.Uri"/> to better support international 
    /// domain names.
    /// </summary>
    public byte[] NameHash { get; set; } = [];

    /// <summary>
    /// Date and time at which the email domain record was added
    /// to the system.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Users with an email that belongs to this domain.
    /// </summary>
    public ICollection<User> Users { get; set; } = new List<User>();
}
```

FILE: EmailDomainMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class EmailDomainMap : IEntityTypeConfiguration<EmailDomain>
{
    public void Configure(EntityTypeBuilder<EmailDomain> builder)
    {
        builder.ToTable(nameof(EmailDomain), DbConstants.CofoundrySchema);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(s => s.CreateDate).IsUtc();
    }
}
```

FILE: ImageAsset.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents an image file that has been uploaded to the CMS.
/// </summary>
public class ImageAsset : IUpdateAuditable
{
    /// <summary>
    /// Database if of the image asset.
    /// </summary>
    public int ImageAssetId { get; set; }

    /// <summary>
    /// Original filename without an extension.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// File name used internally for storing the file on disk (without 
    /// extension). This is typically in the format {ImageAssetId}-{FileStamp}.
    /// </summary>
    /// <remarks>
    /// For files created before file stamps were used this may
    /// contain only the image asset id.
    /// </remarks>
    public string FileNameOnDisk { get; set; } = string.Empty;

    /// <summary>
    /// Original file extension without the leading dot.
    /// </summary>
    public string FileExtension { get; set; } = string.Empty;

    /// <summary>
    /// A random string token that can be used to verify a file request
    /// and mitigate enumeration attacks.
    /// </summary>
    public string VerificationToken { get; set; } = string.Empty;

    /// <summary>
    /// The width of the image file in pixels.
    /// </summary>
    public int WidthInPixels { get; set; }

    /// <summary>
    /// The height of the image file in pixels.
    /// </summary>
    public int HeightInPixels { get; set; }

    /// <summary>
    /// The focal point to use when using dynamic cropping
    /// by default. 
    /// </summary>
    public int? DefaultAnchorLocation { get; set; }

    /// <summary>
    /// The title or alt text for an image. Recommended to be up 
    /// 125 characters to accomodate screen readers.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Size of the image file on disk.
    /// </summary>
    public long FileSizeInBytes { get; set; }

    /// <summary>
    /// The date the file was last updated. Used for cache busting
    /// the asset file in web requests.
    /// </summary>
    public DateTime FileUpdateDate { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAsset>(nameof(Creator));
        set;
    }

    /// <inheritdoc/>
    public DateTime UpdateDate { get; set; }

    /// <inheritdoc/>
    public int UpdaterId { get; set; }

    /// <inheritdoc/>
    public User Updater
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAsset>(nameof(Creator));
        set;
    }

    [Obsolete("The image asset grouping system will be revised in an upcomming release.")]
    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    /// <summary>
    /// Tags can be used to categorize an entity.
    /// </summary>
    public ICollection<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();
}
```

FILE: ImageAssetGroup.cs
```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroup : ICreateAuditable
{
    public int ImageAssetGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentImageAssetGroupId { get; set; }

    public ImageAssetGroup? ParentImageAssetGroup { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAssetGroup>(nameof(Creator));
        set;
    }

    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public ICollection<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new List<ImageAssetGroup>();
}
```

FILE: ImageAssetGroupItem.cs
```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroupItem : ICreateAuditable
{
    public int ImageAssetId { get; set; }

    public ImageAsset ImageAsset
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAssetGroupItem>(nameof(ImageAsset));
        set;
    }

    public int ImageAssetGroupId { get; set; }

    public ImageAssetGroup ImageAssetGroup
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAssetGroupItem>(nameof(ImageAssetGroup));
        set;
    }

    public int Ordering { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAssetGroupItem>(nameof(Creator));
        set;
    }
}
```

FILE: ImageAssetGroupItemMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroupItemMap : IEntityTypeConfiguration<ImageAssetGroupItem>
{
    public void Configure(EntityTypeBuilder<ImageAssetGroupItem> builder)
    {
        builder.ToTable(nameof(ImageAssetGroupItem), DbConstants.CofoundrySchema);
        builder.HasKey(s => new { s.ImageAssetId, s.ImageAssetGroupId });

        builder.Property(s => s.ImageAssetId).ValueGeneratedNever();

        builder.Property(s => s.ImageAssetGroupId).ValueGeneratedNever();

        builder.HasOne(s => s.ImageAssetGroup)
            .WithMany(s => s.ImageAssetGroupItems)
            .HasForeignKey(d => d.ImageAssetGroupId);

        builder.HasOne(s => s.ImageAsset)
            .WithMany(s => s.ImageAssetGroupItems)
            .HasForeignKey(d => d.ImageAssetId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: ImageAssetGroupMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroupMap : IEntityTypeConfiguration<ImageAssetGroup>
{
    public void Configure(EntityTypeBuilder<ImageAssetGroup> builder)
    {
        builder.ToTable(nameof(ImageAssetGroup), DbConstants.CofoundrySchema);
        builder.HasKey(s => s.ImageAssetGroupId);

        builder.Property(s => s.GroupName)
            .IsRequired()
            .HasMaxLength(64);

        builder.HasOne(s => s.ParentImageAssetGroup)
            .WithMany(s => s.ChildImageAssetGroups)
            .HasForeignKey(d => d.ParentImageAssetGroupId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: ImageAssetMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class ImageAssetMap : IEntityTypeConfiguration<ImageAsset>
{
    public void Configure(EntityTypeBuilder<ImageAsset> builder)
    {
        builder.ToTable(nameof(ImageAsset), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.ImageAsset_CascadeDelete");
        });

        builder.Property(s => s.FileName)
            .IsRequired()
            .HasMaxLength(130);

        builder.Property(s => s.FileNameOnDisk)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(130);

        builder.Property(s => s.FileExtension)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(s => s.VerificationToken)
            .IsRequired()
            .IsCharType(6);

        builder.Property(s => s.DefaultAnchorLocation).HasColumnName("ImageCropAnchorLocationId");

        builder.Property(s => s.FileUpdateDate).IsUtc();

        UpdateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: ImageAssetTag.cs
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetTag : IEntityTag, ICreateAuditable
{
    public int ImageAssetId { get; set; }

    public ImageAsset ImageAsset
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAssetTag>(nameof(ImageAsset));
        set;
    }

    public int TagId { get; set; }

    public Tag Tag
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<Tag>(nameof(Tag));
        set;
    }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<ImageAssetTag>(nameof(Creator));
        set;
    }
}
```

FILE: ImageAssetTagMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class ImageAssetTagMap : IEntityTypeConfiguration<ImageAssetTag>
{
    public void Configure(EntityTypeBuilder<ImageAssetTag> builder)
    {
        builder.ToTable(nameof(ImageAssetTag), DbConstants.CofoundrySchema);
        builder.HasKey(s => new { s.ImageAssetId, s.TagId });

        builder.Property(s => s.ImageAssetId)
            .ValueGeneratedNever();

        builder.Property(s => s.TagId)
            .ValueGeneratedNever();

        builder.HasOne(s => s.ImageAsset)
            .WithMany(s => s.ImageAssetTags)
            .HasForeignKey(d => d.ImageAssetId);

        builder.HasOne(s => s.Tag)
            .WithMany()
            .HasForeignKey(d => d.TagId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: Locale.cs
```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    public int LocaleId { get; set; }

    public int? ParentLocaleId { get; set; }

    public Locale? ParentLocale { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public ICollection<Locale> ChildLocales { get; set; } = new List<Locale>();
}
```

FILE: LocaleMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class LocaleMap : IEntityTypeConfiguration<Locale>
{
    public void Configure(EntityTypeBuilder<Locale> builder)
    {
        builder.ToTable(nameof(Locale), DbConstants.CofoundrySchema);
        builder.HasKey(s => s.LocaleId);

        builder.Property(s => s.IETFLanguageTag)
            .IsRequired()
            .HasMaxLength(16);

        builder.Property(s => s.LocaleName)
            .IsRequired()
            .HasMaxLength(64);

        builder.HasOne(s => s.ParentLocale)
            .WithMany(s => s.ChildLocales)
            .HasForeignKey(d => d.ParentLocaleId);
    }
}
```

FILE: Page.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Pages represent the dynamically navigable pages of your website. Each page uses a template 
/// which defines the regions of content that users can edit. Pages are a versioned entity and 
/// therefore have many page version records. At one time a page may only have one draft 
/// version, but can have many published versions; the latest published version is the one that 
/// is rendered when the page is published. 
/// </summary>
public class Page : IEntityAccessRestrictable<PageAccessRule>, ICreateAuditable, IEntityPublishable
{
    /// <summary>
    /// The auto-incrementing database id of the page.
    /// </summary>
    public int PageId { get; set; }

    /// <summary>
    /// The id of the <see cref="PageDirectory"/> this page is in.
    /// </summary>
    public int PageDirectoryId { get; set; }

    /// <summary>
    /// The <see cref="Data.PageDirectory"/> this page is in.
    /// </summary>
    public PageDirectory PageDirectory
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<Page>(nameof(PageDirectory));
        set;
    }

    /// <summary>
    /// Optional id of the <see cref="Locale"/> if used in a localized site.
    /// </summary>
    public int? LocaleId { get; set; }

    /// <summary>
    /// Optional <see cref="Locale"/> of the page if used in a localized site.
    /// </summary>
    public Locale? Locale { get; set; }

    /// <summary>
    /// The path of the page within the directory. This must be
    /// unique within the directory the page is parented to.
    /// </summary>
    public string UrlPath { get; set; } = string.Empty;

    /// <summary>
    /// Most pages are generic pages but they could have some sort of
    /// special function e.g. NotFound, CustomEntityDetails. This is the
    /// numeric representation of the domain <see cref="Cofoundry.Domain.PageType"/> 
    /// enum.
    /// </summary>
    public int PageTypeId { get; set; }

    /// <summary>
    /// If this is of <see cref="PageType.CustomEntityDetails"/>, this is used
    /// to look up the routing.
    /// </summary>
    public string? CustomEntityDefinitionCode { get; set; }


    /// <inheritdoc/>
    public string PublishStatusCode { get; set; } = string.Empty;

    /// <inheritdoc/>
    public DateTime? PublishDate { get; set; }

    /// <inheritdoc/>
    public DateTime? LastPublishDate { get; set; }

    /// <inheritdoc/>
    public int AccessRuleViolationActionId { get; set; }

    /// <inheritdoc/>
    public string? UserAreaCodeForSignInRedirect { get; set; }

    /// <inheritdoc/>
    public UserArea? UserAreaForSignInRedirect { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<Page>(nameof(Creator));
        set;
    }

    [Obsolete("The page grouping system will be revised in an upcomming release.")]
    public ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    /// <summary>
    /// Tags can be used to categorize an entity.
    /// </summary>
    public ICollection<PageTag> PageTags { get; set; } = new List<PageTag>();

    /// <summary>
    /// Pages are a versioned entity and therefore have many page version
    /// records. At one time a page may only have one draft version, but
    /// can have many published versions; the latest published version is
    /// the one that is rendered when the page is published. 
    /// </summary>
    public ICollection<PageVersion> PageVersions { get; set; } = new List<PageVersion>();

    /// <summary>
    /// Lookup cache used for quickly finding the correct version for a
    /// specific publish status query e.g. 'Latest', 'Published', 'PreferPublished'
    /// </summary>
    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    /// <summary>
    /// <para>
    /// Access rules are used to restrict access to a website resource to users
    /// fulfilling certain criteria such as a specific user area or role. Page
    /// access rules are used to define the rules at a <see cref="Page"/> level, 
    /// however rules are also inherited from the directories the page is parented to.
    /// </para>
    /// <para>
    /// Note that access rules do not apply to users from the Cofoundry Admin user
    /// area. They aren't intended to be used to restrict editor access in the admin UI 
    /// but instead are used to restrict public access to website pages and routes.
    /// </para>
    /// </summary>
    public ICollection<PageAccessRule> AccessRules { get; set; } = new List<PageAccessRule>();

    /// <inheritdoc/>
    public int GetId()
    {
        return PageId;
    }
}
```

FILE: PageAccessRule.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// <para>
/// Access rules are used to restrict access to a website resource to users
/// fulfilling certain criteria such as a specific user area or role. Page
/// access rules are used to define the rules at a <see cref="Page"/> level, 
/// however rules are also inherited from the directories the page is parented to.
/// </para>
/// <para>
/// Note that access rules do not apply to users from the Cofoundry Admin user
/// area. They aren't intended to be used to restrict editor access in the admin UI 
/// but instead are used to restrict public access to website pages and routes.
/// </para>
/// </summary>
public class PageAccessRule : IEntityAccessRule
{
    /// <summary>
    /// Database primary key.
    /// </summary>
    public int PageAccessRuleId { get; set; }

    /// <summary>
    /// Id of the <see cref="Page"/> that this rule controls access to.
    /// </summary>
    public int PageId { get; set; }

    /// <summary>
    /// <see cref="Page"/> that this rule controls access to.
    /// </summary>
    public Page Page
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageAccessRule>(nameof(Page));
        set;
    }

    /// <inheritdoc/>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <inheritdoc/>
    public UserArea UserArea
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageAccessRule>(nameof(UserArea));
        set;
    }

    /// <inheritdoc/>
    public int? RoleId { get; set; }

    /// <inheritdoc/>
    public Role? Role { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageAccessRule>(nameof(Creator));
        set;
    }

    /// <inheritdoc/>
    public int GetId()
    {
        return PageAccessRuleId;
    }
}
```

FILE: PageAccessRuleMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageAccessRuleMap : IEntityTypeConfiguration<PageAccessRule>
{
    public void Configure(EntityTypeBuilder<PageAccessRule> builder)
    {
        builder.ToTable(nameof(PageAccessRule), DbConstants.CofoundrySchema);

        builder.Property(s => s.UserAreaCode)
            .IsRequired()
            .IsCharType(3);

        builder
            .HasOne(s => s.Page)
            .WithMany(d => d.AccessRules)
            .HasForeignKey(s => s.PageId);

        builder
            .HasOne(s => s.Role)
            .WithMany(d => d.PageAccessRules)
            .HasForeignKey(s => s.RoleId);

        builder
            .HasOne(s => s.UserArea)
            .WithMany(d => d.PageAccessRules)
            .HasForeignKey(s => s.UserAreaCode);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageBlockType.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Page block types represent a type of content that can be inserted into a content 
/// region of a page which could be simple content like 'RawHtml', 'Image' or 
/// 'PlainText'. Custom and more complex block types can be defined by a 
/// developer. Block types are typically created when the application
/// starts up in the auto-update process.
/// </summary>
public class PageBlockType
{
    /// <summary>
    /// Database Id of this instance
    /// </summary>
    public int PageBlockTypeId { get; set; }

    /// <summary>
    /// A human readable name that is displayed when selecting block types.
    /// The name should ideally be unique but this is not enforced as long as
    /// the filename is unique.
    /// </summary>
    /// <remarks>
    /// Regarding uniqueness, an edge case might be if you wanted to have 
    /// multiple blocks, each used in different templates but with the same 
    /// name e.g. two blocks with file names 'HomepageContent' and 'AboutContent'
    /// that were both named 'Content' because int he context of the templates there 
    /// would be no conflict.
    /// </remarks>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// An optional paragraph of description text that is displayed in the
    /// user interface to help someone decide which block type to choose.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name of the view file (without extension) that gets rendered 
    /// with the block data. This file name needs to be unique.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// This is basically a soft delete, with archived templates
    /// not allowed to be assigned but allowed to be kept in place 
    /// to support references to previous page versions.
    /// </summary>
    public bool IsArchived { get; set; }

    /// <summary>
    /// Date the block type was created.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Date the block type was last updated.
    /// </summary>
    public DateTime UpdateDate { get; set; }

    /// <summary>
    /// A page block can optionally have one or more templates in addition to the 
    /// default template. This allows for a user to display content in multiple 
    /// ways.
    /// </summary>
    public ICollection<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new List<PageBlockTypeTemplate>();

    /// <summary>
    /// The page blocks this type is used in.
    /// </summary>
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();

}
```

FILE: PageBlockTypeMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageBlockTypeMap : IEntityTypeConfiguration<PageBlockType>
{
    public void Configure(EntityTypeBuilder<PageBlockType> builder)
    {
        builder.ToTable(nameof(PageBlockType), DbConstants.CofoundrySchema);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Description)
            .IsNVarCharMaxType();

        builder.Property(s => s.FileName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.CreateDate).IsUtc();
        builder.Property(s => s.UpdateDate).IsUtc();
    }
}
```

FILE: PageBlockTypeTemplate.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A block can optionally have display templates associated with it, 
/// which will give the user a choice about how the data is rendered out
/// e.g. 'Wide', 'Headline', 'Large', 'Reversed'. If no template is set then 
/// the default view is used for rendering.
/// </summary>
public class PageBlockTypeTemplate
{
    /// <summary>
    /// Database id of the block type template record.
    /// </summary>
    public int PageBlockTypeTemplateId { get; set; }

    /// <summary>
    /// Database id of the block type record this template belongs to.
    /// </summary>
    public int PageBlockTypeId { get; set; }

    /// <summary>
    /// The block type this template belongs to. One block type can
    /// 0 or more templates.
    /// </summary>
    public PageBlockType PageBlockType
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageBlockTypeTemplate>(nameof(PageBlockType));
        set;
    }

    /// <summary>
    /// The display name for the template in the administration UI
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// An optional description used to help users pick a block
    /// type template from a list of options.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name of the template view file without an extensions 
    /// e.g. 'H1', 'ReversedContent'. Must be unique to the block
    /// type.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Date the record was created.
    /// </summary>
    public DateTime CreateDate { get; set; }
}
```

FILE: PageBlockTypeTemplateMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplateMap : IEntityTypeConfiguration<PageBlockTypeTemplate>
{
    public void Configure(EntityTypeBuilder<PageBlockTypeTemplate> builder)
    {
        builder.ToTable(nameof(PageBlockTypeTemplate), DbConstants.CofoundrySchema);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.FileName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Description)
            .IsNVarCharMaxType();

        builder.HasOne(s => s.PageBlockType)
            .WithMany(s => s.PageBlockTemplates)
            .HasForeignKey(d => d.PageBlockTypeId);

        builder.Property(s => s.CreateDate).IsUtc();
    }
}
```

FILE: PageDirectory.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents a folder in the dynamic web page heirarchy. There is always a 
/// single root directory.
/// </summary>
public class PageDirectory : IEntityAccessRestrictable<PageDirectoryAccessRule>, ICreateAuditable
{
    /// <summary>
    /// Database primary key.
    /// </summary>
    public int PageDirectoryId { get; set; }

    /// <summary>
    /// Id of the parent <see cref="PageDirectory"/>. This can only be null for the 
    /// root directory.
    /// </summary>
    public int? ParentPageDirectoryId { get; set; }

    /// <summary>
    /// The parent <see cref="PageDirectory"/>. This can only be null for the 
    /// root directory.
    /// </summary>
    public PageDirectory? ParentPageDirectory { get; set; }

    /// <summary>
    /// User friendly display name of the directory.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Url slug used to create a path for this directory. Should not
    /// contain any slashes, just alpha-numerical with dashes.
    /// </summary>
    public string UrlPath { get; set; } = string.Empty;

    /// <inheritdoc/>
    public int AccessRuleViolationActionId { get; set; }

    /// <inheritdoc/>
    public string? UserAreaCodeForSignInRedirect { get; set; }

    /// <inheritdoc/>
    public UserArea? UserAreaForSignInRedirect { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectory>(nameof(Creator));
        set;
    }

    /// <summary>
    /// A directory can have zero or more pages. A <see cref="Page"/>
    /// without a <see cref="Page.UrlPath"/> is treated as the root or
    /// index page in a directory.
    /// </summary>
    public ICollection<Page> Pages { get; set; } = new List<Page>();

    /// <summary>
    /// A directory can have zero or more child directories, creating
    /// a heirachical structure.
    /// </summary>
    public ICollection<PageDirectory> ChildPageDirectories { get; set; } = new List<PageDirectory>();

    public ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();

    /// <summary>
    /// <para>
    /// Access rules are used to restrict access to a website resource to users
    /// fulfilling certain criteria such as a specific user area or role. Page
    /// directory access rules are used to define the rules at a <see cref="PageDirectory"/> 
    /// level. These rules are inherited by child directories and pages.
    /// </para>
    /// <para>
    /// Note that access rules do not apply to users from the Cofoundry Admin user
    /// area. They aren't intended to be used to restrict editor access in the admin UI 
    /// but instead are used to restrict public access to website pages and routes.
    /// </para>
    /// </summary>
    public ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();

    /// <summary>
    /// Records from the <see cref="PageDirectoryClosure"/> table where this directory is the descendant
    /// in the relationship i.e. this can be used to reference ancestors. The records will 
    /// include a self-referencing node. The <see cref="PageDirectoryClosure"/> table is automatically 
    /// generated and this collection should not be amended manually.
    /// </summary>
    public ICollection<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new List<PageDirectoryClosure>();

    /// <summary>
    /// Records from the <see cref="PageDirectoryClosure"/> table where this directory is the ancestor
    /// in the relationship i.e. this can be used to reference descendants. The records will 
    /// include a self-referencing node. The <see cref="PageDirectoryClosure"/> table is automatically 
    /// generated and this collection should not be amended manually.
    /// </summary>
    public ICollection<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new List<PageDirectoryClosure>();

    /// <summary>
    /// Information about the full directory path and it's position in the directory 
    /// heirachy. This table is automatically updated whenever changes are made to the page 
    /// directory heirarchy and should be treated as read-only.
    /// </summary>
    public PageDirectoryPath PageDirectoryPath
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryPath>(nameof(PageDirectoryPath));
        set;
    }

    /// <inheritdoc/>
    public int GetId()
    {
        return PageDirectoryId;
    }
}
```

FILE: PageDirectoryAccessRule.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// <para>
/// Access rules are used to restrict access to a website resource to users
/// fulfilling certain criteria such as a specific user area or role. Page
/// directory access rules are used to define the rules at a <see cref="PageDirectory"/> 
/// level. These rules are inherited by child directories and pages.
/// </para>
/// <para>
/// Note that access rules do not apply to users from the Cofoundry Admin user
/// area. They aren't intended to be used to restrict editor access in the admin UI 
/// but instead are used to restrict public access to website pages and routes.
/// </para>
/// </summary>
public class PageDirectoryAccessRule : IEntityAccessRule
{
    /// <summary>
    /// Database primary key.
    /// </summary>
    public int PageDirectoryAccessRuleId { get; set; }

    /// <summary>
    /// Id of the <see cref="Data.PageDirectory"/> that this rule controls access 
    /// to, as well as any child directories or pages.
    /// </summary>
    public int PageDirectoryId { get; set; }

    /// <summary>
    /// <see cref="Data.PageDirectory"/> that this rule controls access to,
    /// as well as any child directories or pages.
    /// </summary>
    public PageDirectory PageDirectory
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryAccessRule>(nameof(PageDirectory));
        set;
    }

    /// <inheritdoc/>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <inheritdoc/>
    public UserArea UserArea
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryAccessRule>(nameof(UserArea));
        set;
    }

    /// <inheritdoc/>
    public int? RoleId { get; set; }

    /// <inheritdoc/>
    public Role? Role { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryAccessRule>(nameof(Creator));
        set;
    }

    /// <inheritdoc/>
    public int GetId()
    {
        return PageDirectoryAccessRuleId;
    }
}
```

FILE: PageDirectoryAccessRuleMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRuleMap : IEntityTypeConfiguration<PageDirectoryAccessRule>
{
    public void Configure(EntityTypeBuilder<PageDirectoryAccessRule> builder)
    {
        builder.ToTable(nameof(PageDirectoryAccessRule), DbConstants.CofoundrySchema);

        builder.Property(s => s.UserAreaCode)
            .IsRequired()
            .IsCharType(3);

        builder
            .HasOne(s => s.Creator)
            .WithMany()
            .HasForeignKey(s => s.CreatorId);

        builder
            .HasOne(s => s.PageDirectory)
            .WithMany(d => d.AccessRules)
            .HasForeignKey(s => s.PageDirectoryId);

        builder
            .HasOne(s => s.Role)
            .WithMany(d => d.PageDirectoryAccessRules)
            .HasForeignKey(s => s.RoleId);

        builder
            .HasOne(s => s.UserArea)
            .WithMany(d => d.PageDirectoryAccessRules)
            .HasForeignKey(s => s.UserAreaCode);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageDirectoryClosure.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// <para>
/// A "closure table" for the page directory heirarchy structure that connects
/// every page directory with each of it's ancestor directories. The table also
/// includes a self-referencing node (the same ancestor and descendant id).
/// </para>
/// <para>
/// This table is automatically updated whenever changes are made to the page 
/// directory heirarchy and should be treated as read-only.
/// </para>
/// </summary>
public class PageDirectoryClosure
{
    /// <summary>
    /// The id of a page directory that is an ancestor of <see cref="DescendantPageDirectoryId"/>. 
    /// The table includes a self-referencing node, so this can also be the same value as the 
    /// <see cref="DescendantPageDirectoryId"/>.
    /// </summary>
    public int AncestorPageDirectoryId { get; set; }

    /// <summary>
    /// The page directory that is an ancestor of <see cref="DescendantPageDirectory"/>. 
    /// The table includes a self-referencing node, so this can also be the same as 
    /// <see cref="DescendantPageDirectory"/>.
    /// </summary>
    public PageDirectory AncestorPageDirectory
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryClosure>(nameof(AncestorPageDirectory));
        set;
    }

    /// <summary>
    /// The id of page directory that is a descendant of <see cref="AncestorPageDirectoryId"/>. 
    /// The table includes a self-referencing node, so this can also be the same value as the 
    /// <see cref="AncestorPageDirectoryId"/>.
    /// </summary>
    public int DescendantPageDirectoryId { get; set; }

    /// <summary>
    /// The page directory that is a descendant of <see cref="AncestorPageDirectory"/>. 
    /// The table includes a self-referencing node, so this can also be the same as 
    /// <see cref="AncestorPageDirectory"/>.
    /// </summary>
    public PageDirectory DescendantPageDirectory
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryClosure>(nameof(DescendantPageDirectory));
        set;
    }

    /// <summary>
    /// The number of levels between the <see cref="AncestorPageDirectory"/> and the
    /// <see cref="DescendantPageDirectory"/>. For paths connected to the root node, this 
    /// will be the depth of the directory in the tree structure, and for the self-referencing 
    /// node this will be zero.
    /// </summary>
    public int Distance { get; set; }
}
```

FILE: PageDirectoryClosureMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageDirectoryClosureMap : IEntityTypeConfiguration<PageDirectoryClosure>
{
    public void Configure(EntityTypeBuilder<PageDirectoryClosure> builder)
    {
        builder.ToTable(nameof(PageDirectoryClosure), DbConstants.CofoundrySchema);
        builder.HasKey(s => new { s.AncestorPageDirectoryId, s.DescendantPageDirectoryId });

        builder.HasOne(s => s.AncestorPageDirectory)
            .WithMany(s => s.DescendantPageDirectories)
            .HasForeignKey(d => d.AncestorPageDirectoryId);

        builder.HasOne(s => s.DescendantPageDirectory)
            .WithMany(s => s.AncestorPageDirectories)
            .HasForeignKey(d => d.DescendantPageDirectoryId);
    }
}
```

FILE: PageDirectoryLocale.cs
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale : ICreateAuditable
{
    public int PageDirectoryLocaleId { get; set; }

    public int PageDirectoryId { get; set; }

    public PageDirectory PageDirectory
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryLocale>(nameof(Creator));
        set;
    }

    public int LocaleId { get; set; }

    public Locale Locale
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryLocale>(nameof(Locale));
        set;
    }

    public string UrlPath { get; set; } = string.Empty;

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryLocale>(nameof(Creator));
        set;
    }
}
```

FILE: PageDirectoryLocaleMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageDirectoryLocaleMap : IEntityTypeConfiguration<PageDirectoryLocale>
{
    public void Configure(EntityTypeBuilder<PageDirectoryLocale> builder)
    {
        builder.ToTable("PageDirectoryLocale", DbConstants.CofoundrySchema);
        builder.HasKey(s => s.PageDirectoryLocaleId);

        builder.Property(s => s.UrlPath)
            .IsRequired()
            .HasMaxLength(64);

        builder.HasOne(s => s.Locale)
            .WithMany()
            .HasForeignKey(d => d.LocaleId);

        builder.HasOne(s => s.PageDirectory)
            .WithMany(s => s.PageDirectoryLocales)
            .HasForeignKey(d => d.PageDirectoryId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageDirectoryMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageDirectoryMap : IEntityTypeConfiguration<PageDirectory>
{
    public void Configure(EntityTypeBuilder<PageDirectory> builder)
    {
        builder.ToTable(nameof(PageDirectory), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.PageDirectory_CascadeDelete");
        });
        builder.HasKey(s => s.PageDirectoryId);

        builder.Property(s => s.Name)
            .HasMaxLength(200);

        builder.Property(s => s.UrlPath)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(s => s.ParentPageDirectory)
            .WithMany(d => d.ChildPageDirectories)
            .HasForeignKey(s => s.ParentPageDirectoryId);

        builder.HasOne(s => s.UserAreaForSignInRedirect)
            .WithMany()
            .HasForeignKey(s => s.UserAreaCodeForSignInRedirect);

        builder.HasOne(s => s.PageDirectoryPath)
            .WithOne(d => d.PageDirectory)
            .HasForeignKey<PageDirectoryPath>(s => s.PageDirectoryId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageDirectoryPath.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Information about the full directory path and it's position in the directory 
/// heirachy. This table is automatically updated whenever changes are made to the page 
/// directory heirarchy and should be treated as read-only.
/// </summary>
public class PageDirectoryPath
{
    /// <summary>
    /// Database primary key.
    /// </summary>
    public int PageDirectoryId { get; set; }

    /// <summary>
    /// The parent <see cref="PageDirectory"/>. This can only be null for the 
    /// root directory.
    /// </summary>
    public PageDirectory PageDirectory
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageDirectoryPath>(nameof(PageDirectory));
        set;
    }

    /// <summary>
    /// The zero-based depth of the directory in the heirarchy structure, where
    /// 0 is the depth of the singular root node.
    /// </summary>
    public int Depth { get; set; }

    /// <summary>
    /// The complete path of the directory in the heirarchy up to and including 
    /// this directory, without a leading or trailing slash e.g. "parent-directory/child-directory"
    /// </summary>
    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageDirectoryPathMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageDirectoryPathMap : IEntityTypeConfiguration<PageDirectoryPath>
{
    public void Configure(EntityTypeBuilder<PageDirectoryPath> builder)
    {
        builder.ToTable(nameof(PageDirectoryPath), DbConstants.CofoundrySchema);
        builder.HasKey(s => s.PageDirectoryId);

        builder.Property(s => s.FullUrlPath)
            .IsRequired()
            .IsNVarCharMaxType();
    }
}
```

FILE: PageGroup.cs
```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroup : ICreateAuditable
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentGroupId { get; set; }

    public PageGroup? ParentPageGroup { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageGroup>(nameof(Creator));
        set;
    }

    public ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public ICollection<PageGroup> ChildPageGroups { get; set; } = new List<PageGroup>();
}
```

FILE: PageGroupItem.cs
```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroupItem : ICreateAuditable
{
    public int PageId { get; set; }

    public Page Page
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageGroupItem>(nameof(Page));
        set;
    }

    public int PageGroupId { get; set; }

    public PageGroup PageGroup
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageGroupItem>(nameof(PageGroup));
        set;
    }

    public int Ordering { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageGroupItem>(nameof(Creator));
        set;
    }
}
```

FILE: PageGroupItemMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroupItemMap : IEntityTypeConfiguration<PageGroupItem>
{
    public void Configure(EntityTypeBuilder<PageGroupItem> builder)
    {
        builder.ToTable(nameof(PageGroupItem), DbConstants.CofoundrySchema);
        builder.HasKey(s => new { s.PageId, s.PageGroupId });

        builder.Property(s => s.PageId)
            .ValueGeneratedNever();

        builder.Property(s => s.PageGroupId)
            .ValueGeneratedNever();

        builder.HasOne(s => s.PageGroup)
            .WithMany(s => s.PageGroupItems)
            .HasForeignKey(d => d.PageGroupId);

        builder.HasOne(s => s.Page)
            .WithMany(s => s.PageGroupItems)
            .HasForeignKey(d => d.PageId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageGroupMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroupMap : IEntityTypeConfiguration<PageGroup>
{
    public void Configure(EntityTypeBuilder<PageGroup> builder)
    {
        builder.ToTable(nameof(PageGroup), DbConstants.CofoundrySchema);

        builder.Property(s => s.GroupName)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(s => s.ParentGroupId).HasColumnName("ParentPageGroupId");

        builder.HasOne(s => s.ParentPageGroup)
            .WithMany(s => s.ChildPageGroups)
            .HasForeignKey(d => d.ParentGroupId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageMap : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> builder)
    {
        builder.ToTable(nameof(Page), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.Page_CascadeDelete");
        });

        builder.Property(s => s.UrlPath)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.CustomEntityDefinitionCode)
            .HasMaxLength(6)
            .IsUnicode(false);

        builder.Property(s => s.PublishStatusCode)
            .HasMaxLength(1)
            .IsUnicode(false);

        builder.HasOne(s => s.Locale)
            .WithMany()
            .HasForeignKey(d => d.LocaleId);


        builder.HasOne(s => s.PageDirectory)
            .WithMany(s => s.Pages)
            .HasForeignKey(d => d.PageDirectoryId);

        builder.HasOne(s => s.UserAreaForSignInRedirect)
            .WithMany()
            .HasForeignKey(s => s.UserAreaCodeForSignInRedirect);

        builder.Property(s => s.PublishDate).IsUtc();
        builder.Property(s => s.LastPublishDate).IsUtc();

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PagePublishStatusQuery.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Lookup cache used for quickly finding the correct version for a
/// specific publish status query e.g. 'Latest', 'Published', 
/// 'PreferPublished'. These records are generated when pages
/// are published or unpublished.
/// </summary>
public class PagePublishStatusQuery
{
    /// <summary>
    /// Id of the page this record represents. Forms a key
    /// with the PublishStatusQueryId.
    /// </summary>
    public int PageId { get; set; }

    /// <summary>
    /// Numeric representation of the domain PublishStatusQuery enum.
    /// </summary>
    public short PublishStatusQueryId { get; set; }

    /// <summary>
    /// The id of the version of the page that should be displayed
    /// for the corresponding PublishStatusQueryId.
    /// </summary>
    public int PageVersionId { get; set; }

    /// <summary>
    /// Page that this record represents.
    /// </summary>
    public Page Page
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PagePublishStatusQuery>(nameof(Page));
        set;
    }

    /// <summary>
    /// The version of the page that should be displayed
    /// for the corresponding PublishStatusQueryId.
    /// </summary>
    public PageVersion PageVersion
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PagePublishStatusQuery>(nameof(PageVersion));
        set;
    }

}
```

FILE: PagePublishStatusQueryMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PagePublishStatusQueryMap : IEntityTypeConfiguration<PagePublishStatusQuery>
{
    public void Configure(EntityTypeBuilder<PagePublishStatusQuery> builder)
    {
        builder.ToTable(nameof(PagePublishStatusQuery), DbConstants.CofoundrySchema);
        builder.HasKey(s => new { s.PageId, s.PublishStatusQueryId });

        builder.HasOne(s => s.Page)
            .WithMany(s => s.PagePublishStatusQueries)
            .HasForeignKey(d => d.PageId);

        builder.HasOne(s => s.PageVersion)
            .WithMany(s => s.PagePublishStatusQueries)
            .HasForeignKey(d => d.PageVersionId);
    }
}
```

FILE: PageTag.cs
```csharp
namespace Cofoundry.Domain.Data;

public class PageTag : IEntityTag, ICreateAuditable
{
    public int PageId { get; set; }

    public Page Page
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageTag>(nameof(Page));
        set;
    }

    public int TagId { get; set; }

    public Tag Tag
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageTag>(nameof(Tag));
        set;
    }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageTag>(nameof(Creator));
        set;
    }
}
```

FILE: PageTagMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageTagMap : IEntityTypeConfiguration<PageTag>
{
    public void Configure(EntityTypeBuilder<PageTag> builder)
    {
        builder.ToTable(nameof(PageTag), DbConstants.CofoundrySchema);
        builder.HasKey(s => new { s.PageId, s.TagId });

        builder.Property(s => s.PageId).ValueGeneratedNever();
        builder.Property(s => s.TagId).ValueGeneratedNever();

        builder.HasOne(s => s.Page)
            .WithMany(s => s.PageTags)
            .HasForeignKey(d => d.PageId);

        builder.HasOne(s => s.Tag)
            .WithMany()
            .HasForeignKey(d => d.TagId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageTemplate.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A Page Template represents a physical view template file and is used
/// by a Page to render out content. 
/// </summary>
public class PageTemplate
{
    /// <summary>
    /// The database id of the template
    /// </summary>
    public int PageTemplateId { get; set; }

    /// <summary>
    /// Pages can be one of several types represented in the domain by 
    /// the PageType enum which will either be PageType.Generic or
    /// one of the special page function like PageType.CustomEntityDetails
    /// or PageType.NotFound
    /// </summary>
    public int PageTypeId { get; set; }

    /// <summary>
    /// File name excluding extension and any leading underscores
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Full virtual path to the view file including the filename. This must
    /// be unique
    /// </summary>
    public string FullPath { get; set; } = string.Empty;

    /// <summary>
    /// Human readable display name. This must be unique to avoid 
    /// confusion when selecting a template from a list
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Long description, nullable and can be empty
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// If this template is of type <see cref="PageType.CustomEntityDetails"/> then 
    /// it will represent the details page of a specific custom entity
    /// definition.
    /// </summary>
    public string? CustomEntityDefinitionCode { get; set; }


    /// <summary>
    /// If this template is of type <see cref="PageType.CustomEntityDetails"/>, this will
    /// be the type of the custom entity model used in the template e.g.
    /// if the template model is CustomEntityPageViewModel&lt;BlogPostDetailsDisplayModel&gt;
    /// this property would be BlogPostDetailsDisplayModel.
    /// </summary>
    public string? CustomEntityModelType { get; set; }

    /// <summary>
    /// Indicates if the template has been archived and is no longer available 
    /// to be used in new Pages. An archived template may still be used in an 
    /// active page to support scenarios where you need to transition between
    /// an old template to a new template.
    /// </summary>
    public bool IsArchived { get; set; }

    /// <summary>
    /// The date the template was created
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// The date the template was last updated
    /// </summary>
    public DateTime UpdateDate { get; set; }

    /// <summary>
    /// Each template can have zero or more regions which are defined in the 
    /// template file using the CofoundryTemplate helper, 
    /// e.g. @Cofoundry.Template.Region("MyRegionName"). These regions represent
    /// areas where page blocks can be placed (i.e. insert content).
    /// </summary>
    public ICollection<PageTemplateRegion> PageTemplateRegions { get; set; } = new List<PageTemplateRegion>();

    /// <summary>
    /// Each page template can be attached to a page via a page version. This is so that 
    /// the template can be changed without having to re-create the page.
    /// </summary>
    public ICollection<PageVersion> PageVersions { get; set; } = new List<PageVersion>();

    /// <summary>
    /// Indicates whether the template supports custom entities. At
    /// the time of writing this means a PageType.CustomEntityDetails 
    /// template but technically we could support other custom entity
    /// templates types in the future so this is just a short hand for
    /// checking the CustomEntityDefinitionCode exists
    /// </summary>
    public bool IsCustomEntityTemplate()
    {
        return !string.IsNullOrWhiteSpace(CustomEntityDefinitionCode);
    }
}
```

FILE: PageTemplateMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageTemplateMap : IEntityTypeConfiguration<PageTemplate>
{
    public void Configure(EntityTypeBuilder<PageTemplate> builder)
    {
        builder.ToTable(nameof(PageTemplate), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.PageTemplate_CascadeDelete");
        });

        builder.Property(s => s.FileName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.FullPath)
            .HasMaxLength(400)
            .IsRequired();

        builder.Property(s => s.CustomEntityDefinitionCode).HasMaxLength(6);
        builder.Property(s => s.CustomEntityModelType).HasMaxLength(400);
        builder.Property(s => s.Description).IsNVarCharMaxType();

        builder.Property(s => s.CreateDate).IsUtc();
        builder.Property(s => s.UpdateDate).IsUtc();

    }
}
```

FILE: PageTemplateRegion.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Each PageTemplate can have zero or more regions which are defined in the 
/// template file using the CofoundryTemplate helper, 
/// e.g. @Cofoundry.Template.Region("MyRegionName"). These regions represent
/// areas where page blocks can be placed (i.e. insert content).
/// </summary>
public class PageTemplateRegion
{
    /// <summary>
    /// The database id of the region.
    /// </summary>
    public int PageTemplateRegionId { get; set; }

    /// <summary>
    /// The id of the page template this region is parented to.
    /// </summary>
    public int PageTemplateId { get; set; }

    /// <summary>
    /// The page tmeplate this region is parented to
    /// </summary>
    public PageTemplate PageTemplate
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageTemplateRegion>(nameof(PageTemplate));
        set;
    }

    /// <summary>
    /// Region names can be any text string but will likely be 
    /// alpha-numerical human readable names like 'Heading' or 'Main Content'.
    /// Region names should be unique (non-case sensitive) irrespective of
    /// whether they are custom entity regions or not.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether this region should apply to the Page (false) or
    /// to a CustomEntity (true). This is only relevant for Templates with 
    /// a type of PageType.CustomEntityDetails
    /// </summary>
    public bool IsCustomEntityRegion { get; set; }

    /// <summary>
    /// The date the template was created
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// The date the template was last updated
    /// </summary>
    public DateTime UpdateDate { get; set; }

    /// <summary>
    /// In each page implementation a region can have zero or more page 
    /// blocks, these contain the dynamic content that gets rendered into
    /// the template.
    /// </summary>
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
}
```

FILE: PageTemplateRegionMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageTemplateRegionMap : IEntityTypeConfiguration<PageTemplateRegion>
{
    public void Configure(EntityTypeBuilder<PageTemplateRegion> builder)
    {
        builder.ToTable(nameof(PageTemplateRegion), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.PageTemplateRegion_CascadeDelete");
        });

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.CreateDate).IsUtc();
        builder.Property(s => s.UpdateDate).IsUtc();

        builder.HasOne(s => s.PageTemplate)
            .WithMany(s => s.PageTemplateRegions)
            .HasForeignKey(d => d.PageTemplateId);
    }
}
```

FILE: PageVersion.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Pages are a versioned entity and therefore have many page version
/// records. At one time a page may only have one draft version, but
/// can have many published versions; the latest published version is
/// the one that is rendered when the page is published. 
/// </summary>
public class PageVersion : ICreateAuditable, IEntityVersion
{
    /// <summary>
    /// Auto-incrementing primary key of the page version record 
    /// in the database.
    /// </summary>
    public int PageVersionId { get; set; }

    /// <summary>
    /// Id of the page this version is parented to.
    /// </summary>
    public int PageId { get; set; }

    /// <summary>
    /// The page this version is parented to.
    /// </summary>
    public Page Page
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageVersion>(nameof(Page));
        set;
    }

    /// <summary>
    /// Id of the template used to render this version.
    /// </summary>
    public int PageTemplateId { get; set; }

    /// <summary>
    /// The template used to render this version.
    /// </summary>
    public PageTemplate PageTemplate
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageVersion>(nameof(PageTemplate));
        set;
    }

    /// <summary>
    /// A display-friendly version number that indicates
    /// it's position in the hisotry of all verions of a specific
    /// page. E.g. the first version for a page is version 1 and 
    /// the 2nd is version 2. The display version is unique per
    /// page.
    /// </summary>
    public int DisplayVersion { get; set; }

    /// <summary>
    /// The descriptive human-readable title of the page that is often 
    /// used in the html page title meta tag. Does not have to be
    /// unique.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The description of the content of the page. This is intended to
    /// be used in the description html meta tag.
    /// </summary>
    public string? MetaDescription { get; set; }

    /// <inheritdoc/>
    public int WorkFlowStatusId { get; set; }

    /// <summary>
    /// Indicates whether the page should show in the auto-generated site map
    /// that gets presented to search engine robots.
    /// </summary>
    public bool ExcludeFromSitemap { get; set; }

    /// <summary>
    /// A title that can be used to share on social media via open 
    /// graph meta tags.
    /// </summary>
    public string? OpenGraphTitle { get; set; }

    /// <summary>
    /// A description that can be used to share on social media via open 
    /// graph meta tags.
    /// </summary>
    public string? OpenGraphDescription { get; set; }

    /// <summary>
    /// An image that can be used to share on social media via open 
    /// graph meta tags.
    /// </summary>
    public int? OpenGraphImageId { get; set; }

    /// <summary>
    /// An image that can be used to share on social media via open 
    /// graph meta tags.
    /// </summary>
    public ImageAsset? OpenGraphImageAsset { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageVersion>(nameof(Creator));
        set;
    }

    /// <summary>
    /// Lookup cache used for quickly finding the correct version for a
    /// specific publish status query e.g. 'Latest', 'Published', 
    /// 'PreferPublished'.
    /// </summary>
    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    /// <summary>
    /// Page content data to be rendered in the page template.
    /// </summary>
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
}
```

FILE: PageVersionBlock.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Page block data for a specific page version. Each page block appears 
/// in a template region. The data and rendering of each block is controlled 
/// by the page block type assigned to it.
/// </summary>
public class PageVersionBlock : ICreateAuditable, IEntityVersionPageBlock
{
    /// <summary>
    /// Auto-incrementing primary key of the record in the database.
    /// </summary>
    public int PageVersionBlockId { get; set; }

    /// <summary>
    /// Id of the page version that this instance is
    /// parented to.
    /// </summary>
    public int PageVersionId { get; set; }

    /// <summary>
    /// The page version that this instance is
    /// parented to.
    /// </summary>
    public PageVersion PageVersion
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageVersionBlock>(nameof(PageVersion));
        set;
    }

    /// <inheritdoc/>
    public int PageTemplateRegionId { get; set; }

    /// <inheritdoc/>
    public PageTemplateRegion PageTemplateRegion
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageVersionBlock>(nameof(PageTemplateRegion));
        set;
    }

    /// <inheritdoc/>
    public int PageBlockTypeId { get; set; }

    /// <inheritdoc/>
    public PageBlockType PageBlockType
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageVersionBlock>(nameof(PageBlockType));
        set;
    }

    /// <inheritdoc/>
    public string SerializedData { get; set; } = string.Empty;

    /// <summary>
    /// In regions that support multiple block types this indicates
    /// the ordering of modules in the region.
    /// </summary>
    public int Ordering { get; set; }

    /// <inheritdoc/>
    public int? PageBlockTypeTemplateId { get; set; }

    /// <inheritdoc/>
    public PageBlockTypeTemplate? PageBlockTypeTemplate { get; set; }

    /// <inheritdoc/>
    public DateTime CreateDate { get; set; }

    /// <inheritdoc/>
    public int CreatorId { get; set; }

    /// <inheritdoc/>
    public User Creator
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<PageVersionBlock>(nameof(Creator));
        set;
    }

    /// <summary>
    /// Date that the block was last updated.
    /// </summary>
    public DateTime UpdateDate { get; set; }

    /// <inheritdoc/>
    public int GetVersionBlockId()
    {
        return PageVersionBlockId;
    }
}
```

FILE: PageVersionBlockMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageVersionBlockMap : IEntityTypeConfiguration<PageVersionBlock>
{
    public void Configure(EntityTypeBuilder<PageVersionBlock> builder)
    {
        builder.ToTable(nameof(PageVersionBlock), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.PageVersionBlock_CascadeDelete");
        });

        builder.Property(s => s.SerializedData)
            .IsRequired()
            .IsNVarCharMaxType();

        builder.HasOne(s => s.PageTemplateRegion)
            .WithMany(s => s.PageVersionBlocks)
            .HasForeignKey(d => d.PageTemplateRegionId);

        builder.HasOne(s => s.PageBlockType)
            .WithMany(s => s.PageVersionBlocks)
            .HasForeignKey(d => d.PageBlockTypeId);

        builder.HasOne(s => s.PageVersion)
            .WithMany(s => s.PageVersionBlocks)
            .HasForeignKey(d => d.PageVersionId);

        builder.HasOne(s => s.PageBlockTypeTemplate)
            .WithMany()
            .HasForeignKey(s => s.PageBlockTypeTemplateId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: PageVersionMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PageVersionMap : IEntityTypeConfiguration<PageVersion>
{
    public void Configure(EntityTypeBuilder<PageVersion> builder)
    {
        builder.ToTable(nameof(PageVersion), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.PageVersion_CascadeDelete");
        });

        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(s => s.MetaDescription)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(s => s.OpenGraphTitle)
            .HasMaxLength(300);

        builder.HasOne(s => s.OpenGraphImageAsset)
            .WithMany()
            .HasForeignKey(d => d.OpenGraphImageId);

        builder.HasOne(s => s.PageTemplate)
            .WithMany(s => s.PageVersions)
            .HasForeignKey(d => d.PageTemplateId);

        builder.HasOne(s => s.Page)
            .WithMany(s => s.PageVersions)
            .HasForeignKey(d => d.PageId);

        CreateAuditableMappingHelper.Map(builder);
    }
}
```

FILE: Permission.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A permission represents an type action a user can
/// be permitted to perform. Typically this is associated
/// with a specified entity type, but doesn't have to be e.g.
/// "read pages", "access dashboard", "delete images".
/// The combination of EntityDefinitionCode and PermissionCode
/// must be unique
/// </summary>
public class Permission
{
    /// <summary>
    /// Database id of the permission.
    /// </summary>
    public int PermissionId { get; set; }

    /// <summary>
    /// Optional code of the entity this permission relates to.
    /// </summary>
    public string? EntityDefinitionCode { get; set; }


    /// <summary>
    /// A three letter code representing the action that is being permitted. The 
    /// combination of EntityDefinitionCode and PermissionCode must be unique 
    /// so some common permission codes can be used to reprsent common actions 
    /// such as "read", "create" or "delete" when used in
    /// combination with a specific entity type.
    /// </summary>
    public string PermissionCode { get; set; } = string.Empty;

    /// <summary>
    /// A permission can be assigned to many roles.
    /// </summary>
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    /// <summary>
    /// Creates a unique code that represents this permission by combining the
    /// entity definition code and the permission code. This logic is replicated for
    /// IPermissions in <see cref="IPermissionExtensions.GetUniqueIdentifier"/>.
    /// </summary>
    /// <returns>A string code that uniquely identifies this permission</returns>
    public string? GetUniqueCode()
    {
        var code = EntityDefinitionCode + PermissionCode;
        if (code == null)
        {
            return null;
        }

        return code.ToUpperInvariant();
    }

    /// <summary>
    /// Creates a unique code that represents this permission by combining the
    /// entity definition code and the permission code. This logic is replicated for
    /// IPermissions in <see cref="IPermissionExtensions.GetUniqueIdentifier"/>.
    /// </summary>
    /// <returns>A string code that uniquely identifies this permission</returns>
    public string GetRequiredUniqueCode()
    {
        var code = GetUniqueCode();

        if (string.IsNullOrEmpty(code))
        {
            throw new InvalidOperationException($"Unique code for permission with id {PermissionId} is expected to have a value");
        }

        return code;
    }
}
```

FILE: PermissionMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class PermissionMap : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable(nameof(Permission), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.Permission_CascadeDelete");
        });

        builder.Property(s => s.PermissionCode)
            .IsRequired()
            .IsCharType(6);

        builder.Property(s => s.EntityDefinitionCode)
            .IsCharType(6);

    }
}
```

FILE: Role.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Roles are an assignable collection of permissions. Every user has to be assigned 
/// to one role.
/// </summary>
public class Role
{
    /// <summary>
    /// Database id of the role.
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// The role title is used to identify the role and select it in the admin 
    /// UI and therefore must be unique. Max 50 characters.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The role code is a unique three letter code that can be used to reference the role 
    /// programatically. The code must be unique and convention is to use upper case, although 
    /// code matching is case insensitive. This is only used by roles defined in code using 
    /// <see cref="IRoleDefinition"/>.
    /// </summary>
    public string? RoleCode { get; set; }

    /// <summary>
    /// A role must be assigned to a user area e.g. CofoundryAdminUserArea.
    /// </summary>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// A role must be assigned to a user area e.g. CofoundryAdminUserArea.
    /// </summary>
    public UserArea UserArea
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<Role>(nameof(UserArea));
        set;
    }

    /// <summary>
    /// Collection of permissions that describe the actions this role is 
    /// permitted to perform.
    /// </summary>
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    /// <summary>
    /// Dynamic website routes can optionally be restircted to specific roles. This
    /// collection references zero or more access rules at the <see cref="Page"/> level.
    /// </summary>
    public ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    /// <summary>
    /// Dynamic website routes can optionally be restircted to specific roles. This
    /// collection references zero or more access rules at the <see cref="PageDirectory"/> level.
    /// </summary>
    public ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();

    /// <summary>
    /// <see langword="true"/> if this role is the special <see cref="AnonymousRole"/>.
    /// </summary>
    public bool IsAnonymousRole()
    {
        return RoleCode == AnonymousRole.Code && UserAreaCode == CofoundryAdminUserArea.Code;
    }

    /// <summary>
    /// <see langword="true"/> if this role is the special Cofoundry <see cref="SuperAdminRole"/>.
    /// </summary>
    public bool IsSuperAdminRole()
    {
        return RoleCode == SuperAdminRole.Code && UserAreaCode == CofoundryAdminUserArea.Code;
    }
}
```

FILE: RoleMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class RoleMap : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable(nameof(Role), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.Role_CascadeDelete");
        });

        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.RoleCode)
            .IsCharType(3);

        builder.Property(s => s.UserAreaCode)
            .IsCharType(3);

        builder.HasOne(s => s.UserArea)
            .WithMany()
            .HasForeignKey(s => s.UserAreaCode);
    }
}
```

FILE: RolePermission.cs
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }

    public Role Role
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<RolePermission>(nameof(Role));
        set;
    }

    public int PermissionId { get; set; }

    public Permission Permission
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<RolePermission>(nameof(Permission));
        set;
    }
}
```

FILE: RolePermissionMap.cs
```csharp
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class RolePermissionMap : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable(nameof(RolePermission), DbConstants.CofoundrySchema);
        builder.HasKey(s => new { s.RoleId, s.PermissionId });

        builder.Property(s => s.RoleId).ValueGeneratedNever();
        builder.Property(s => s.PermissionId).ValueGeneratedNever();

        builder.HasOne(s => s.Role)
            .WithMany(d => d.RolePermissions)
            .HasForeignKey(s => s.RoleId);

        builder.HasOne(s => s.Permission)
            .WithMany(d => d.RolePermissions)
            .HasForeignKey(s => s.PermissionId);
    }
}
```

FILE: Tag.cs
```csharp
namespace Cofoundry.Domain.Data;

public class Tag
{
    public int TagId { get; set; }

    public string TagText { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
}
```

FILE: TagMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class TagMap : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable(nameof(Tag), DbConstants.CofoundrySchema);

        builder.Property(s => s.TagText)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(s => s.CreateDate).IsUtc();
    }
}
```

FILE: User.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents a user in the Cofoundry custom identity system. Users can be partitioned into
/// different 'User Areas', which enables the identity system used by the Cofoundry administration area 
/// to be reused for other purposes, but this isn't a common scenario and often there will only be the 
/// Cofoundry user area.
/// </summary>
public class User
{
    /// <summary>
    /// Database id of the <see cref="User"/>.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// The first name is not required.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// The last name is not required.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// An optional display-friendly name. This is capped at 150 characters to
    /// match the <see cref="Username"/>, which may be used as the username in 
    /// some cases. If <see cref="UsernameOptions.UseAsDisplayName"/> is set to
    /// <see langword="true"/> then this field will be a copy of the <see cref="Username"/>
    /// field.
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// The users primary email address whcih can be used to comminicate with the user.
    /// This can be optional depending on the user area settings, if 
    /// <see cref="IUserAreaDefinition.UseEmailAsUsername"/> is set to <see langword="true"/>
    /// then this field is required and is used in the <see cref="Username"/> field. 
    /// The formatting of this version should not be altered so that any privacy protections
    /// are left in place e.g. tricks like "plus addressing" should not be removed.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// A copy of <see cref="Email"/> that is used for uniqueness checks, which
    /// can differ to prevent duplicates from legitimate variants that resolve 
    /// to the same email inbox e.g. "plus addressing" or interchangeable domains.
    /// </summary>
    public string? UniqueEmail { get; set; }

    /// <summary>
    /// The username that is used as the user identifier e.g. "JArnold" or "jarnold@example.com". 
    /// It is always required and depending on the user area settings this might be a normalized 
    /// copy of the email address. Although this version of the username does go through a normalization 
    /// process it is generally unaltered, whereas the <see cref="UniqueUsername"/> field is formatted by a
    /// "uniquification" process which can be more involved, because that field used for 
    /// comparisons when signing in.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// A copy of <see cref="Username"/> that is formatted to standardize casing and any other
    /// required formatting irregularities e.g. "jarnold" or "jarnold@example.com". This field 
    /// is used for uniqueness checks and user lookups.
    /// </summary>
    public string UniqueUsername { get; set; } = string.Empty;

    /// <summary>
    /// The domain name associated with the users <see cref="UniqueEmail"/> if one is supplied.
    /// Note that the email domain may not be a direct mapping to the value in <see cref="Email"/> 
    /// e.g. the user's mail provider maps multiple domains to the same host e.g. "googlemail.com"
    /// and "gmail.com" may be consolidated depending on configuration.
    /// </summary>
    public int? EmailDomainId { get; set; }

    /// <summary>
    /// The domain name associated with the users <see cref="UniqueEmail"/> if one is supplied.
    /// Note that the email domain may not be a direct mapping to the value in <see cref="Email"/> 
    /// e.g. the user's mail provider maps multiple domains to the same host e.g. "googlemail.com"
    /// and "gmail.com" may be consolidated depending on configuration.
    /// </summary>
    public EmailDomain? EmailDomain { get; set; }

    /// <summary>
    /// The users hashed password value.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Cofoundry supports upgradable password hashing and this integer value
    /// maps to the <see cref="Domain.PasswordHashVersion"/> enum to 
    /// tell us which hash function type to use. An integer outside of the 
    /// <see cref="Domain.PasswordHashVersion"/> enum range
    /// can be used to set up a completed custom hash provider.
    /// </summary>
    public int? PasswordHashVersion { get; set; }

    /// <summary>
    /// <para>
    /// A random string that gets updated when key user identity fields are changed, such 
    /// as a password or username. During user session validation this field is checked to
    /// detect any changes and invalidate any out of date sessions. For example, if I am signed in 
    /// into the admin panel on a Latop and a PC, and change my password on the Laptop session, then
    /// I would be signed out of the session on the PC.
    /// </para>
    /// <para>
    /// This field is synonymous with the SecurityStamp field in ASP.NET Identity.
    /// </para>
    /// </summary>
    public string SecurityStamp { get; set; } = string.Empty;

    /// <summary>
    /// Used for soft deletes so we can maintain old relations and
    /// archive data. Deleted accounts are anonymized and are therefore
    /// not recoverable.
    /// </summary>
    public DateTime? DeletedDate { get; set; }

    /// <summary>
    /// Setting <see cref="DeactivatedDate"/> deactivates a user account, 
    /// preventing them from logging in or taking any actions, but does
    /// not remove any data or prevent them from being queried.
    /// </summary>
    public DateTime? DeactivatedDate { get; set; }

    /// <summary>
    /// The date and time the password was last changed or the that the password
    /// was first set (account create date)
    /// </summary>
    public DateTime LastPasswordChangeDate { get; set; }

    /// <summary>
    /// The date and time the user last signed in, if ever.
    /// </summary>
    public DateTime? LastSignInDate { get; set; }

    /// <summary>
    /// The date and time the user signed-in in before the <see cref="LastSignInDate"/>.
    /// </summary>
    /// <remarks>
    /// We can consider dropping this now we have a sign in auditing table, I don't think it's
    /// used for anything else
    /// </remarks>
    public DateTime? PreviousSignInDate { get; set; }

    /// <summary>
    /// True if a password change is required, this is set to true when an account is
    /// first created.
    /// </summary>
    public bool RequirePasswordChange { get; set; }

    /// <summary>
    /// The <see cref="Role"/> that this user is assigned to. The role is required
    /// and determines the permissions available to the user
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// The <see cref="Role"/> that this user is assigned to. The role is 
    /// required and determines the permissions available to the user
    /// </summary>
    public Role Role
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<User>(nameof(Role));
        set;
    }

    /// <summary>
    /// The Cofoundry user system can be partitioned into user areas. Each
    /// user area has a 3 letter code, e.g. The Cofoundry admin area code is
    /// 'COF'.
    /// </summary>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// The Cofoundry user system can be partitioned into user areas. This enables
    /// reuse of user functionality to create custom sign in areas in your application.
    /// </summary>
    public UserArea UserArea
    {
        get => field ?? throw NavigationPropertyNotInitializedException.Create<User>(nameof(UserArea));
        set;
    }

    /// <summary>
    /// There can be only one (system account). This is an account that
    /// can be impersonated and used to import data or in special
    /// cases used to elevate privileges
    /// </summary>
    public bool IsSystemAccount { get; set; }

    /// <summary>
    /// A generic verification date that can be used to mark an account as verified
    /// or activated. One common way of verification is via an email sign-up notification.
    /// Given that account verification is not tied to any specified data, it is not automatically
    /// cleared when for example an email address is updated. The management of this property
    /// is left to the implementor.
    /// </summary>
    public DateTime? AccountVerifiedDate { get; set; }

    /// <summary>
    /// The date and time the user was created
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// The id of the user that created this user. Nullable
    /// to allow the first user to be created.
    /// </summary>
    public int? CreatorId { get; set; }

    /// <summary>
    /// The user that created this user. Nullable
    /// to allow the first user to be created.
    /// </summary>
    public User? Creator { get; set; }

    /// <summary>
    /// <see langword="true"/> if the user is active and not deleted. The system 
    /// user account will return <see langword="true"/>, to exlude it use <see cref="CanSignIn"/>
    /// instead.
    /// </summary>
    public bool IsEnabled()
    {
        return !DeletedDate.HasValue && !DeactivatedDate.HasValue;
    }

    /// <summary>
    /// <see langword="true"/> if the user is allowed to be signed in i.e. is active, not
    /// deleted and not the system user.
    /// </summary>
    public bool CanSignIn()
    {
        return !IsSystemAccount && !DeletedDate.HasValue && !DeactivatedDate.HasValue;
    }
}
```

FILE: UserArea.cs
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Users can be partitioned into different 'User Areas' that enabled the identity system use by the Cofoundry administration area 
/// to be reused for other purposes, but this isn't a common scenario and often there will only be the Cofoundry UserArea. UserAreas
/// are defined in code by defining an <see cref="IUserAreaDefinition"/>.
/// </summary>
public class UserArea
{
    /// <summary>
    /// 3 character code and primary key.
    /// </summary>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// A human readable name used to describe the user area.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Users attached to this user area. A User can only be attached to one user area.
    /// </summary>
    public ICollection<User> Users { get; set; } = new List<User>();

    /// <summary>
    /// Dynamic website routes can optionally be restircted to specific user areas. This
    /// collection references zero or more access rules at the <see cref="Page"/> level.
    /// </summary>
    public ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    /// <summary>
    /// Dynamic website routes can optionally be restircted to specific user areas. This
    /// collection references zero or more access rules at the <see cref="PageDirectory"/> level.
    /// </summary>
    public ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
}
```

FILE: UserAreaMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class UserAreaMap : IEntityTypeConfiguration<UserArea>
{
    public void Configure(EntityTypeBuilder<UserArea> builder)
    {
        builder.ToTable(nameof(UserArea), DbConstants.CofoundrySchema);

        builder.HasKey(s => s.UserAreaCode);

        builder.Property(s => s.UserAreaCode)
            .IsRequired()
            .IsCharType(3);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(20);
    }
}
```

FILE: UserMap.cs
```csharp
using Cofoundry.Core.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cofoundry.Domain.Data;

public class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(nameof(User), DbConstants.CofoundrySchema, t =>
        {
            t.HasTrigger("Cofoundry.User_CascadeDelete");
        });

        builder.Property(s => s.FirstName)
            .HasMaxLength(32);

        builder.Property(s => s.LastName)
            .HasMaxLength(32);

        builder.Property(s => s.DisplayName)
            .HasMaxLength(150);

        builder.Property(s => s.Email)
            .HasMaxLength(150);

        builder.Property(s => s.UniqueEmail)
            .HasMaxLength(150);

        builder.Property(s => s.Username)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.UniqueUsername)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Password)
            .IsNVarCharMaxType();

        builder.Property(s => s.UserAreaCode)
            .IsRequired()
            .IsCharType(3);

        builder.Property(s => s.SecurityStamp)
            .IsRequired()
            .IsNVarCharMaxType();

        builder.Property(s => s.LastSignInDate).IsUtc();
        builder.Property(s => s.LastPasswordChangeDate).IsUtc();
        builder.Property(s => s.PreviousSignInDate).IsUtc();
        builder.Property(s => s.CreateDate).IsUtc();
        builder.Property(s => s.DeactivatedDate).IsUtc();
        builder.Property(s => s.DeletedDate).IsUtc();

        builder.HasOne(s => s.EmailDomain)
            .WithMany(d => d.Users)
            .HasForeignKey(d => d.EmailDomainId);

        builder.HasOne(s => s.Role)
            .WithMany()
            .HasForeignKey(d => d.RoleId);

        builder.HasOne(s => s.Creator)
            .WithMany()
            .HasForeignKey(d => d.CreatorId);

        builder.HasOne(s => s.UserArea)
            .WithMany(d => d.Users)
            .HasForeignKey(d => d.UserAreaCode);
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs
```csharp
using Cofoundry.Core.ExecutionDurationRandomizer;
using Cofoundry.Domain.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Validates user credentials. If the authentication was successful then user information 
/// pertinent to sign in is returned, otherwise error information is returned detailing
/// why the authentication failed.
/// </summary>
/// <remakrs>
/// This query breaks CQS principle somewhat as it does has some security related side-effects i.e.
/// password rehashing and attempt logging, however this is necessary to encapsulate
/// the security features without pushing the implementation onto the API consumer.
/// </remakrs>
public class AuthenticateUserCredentialsQueryHandler
    : IQueryHandler<AuthenticateUserCredentialsQuery, UserCredentialsAuthenticationResult>
    , IIgnorePermissionCheckHandler
{
    private readonly UserAuthenticationHelper _userAuthenticationHelper;
    private readonly ILogger<AuthenticateUserCredentialsQueryHandler> _logger;
    private readonly CofoundryDbContext _dbContext;
    private readonly IDomainRepository _domainRepository;
    private readonly IUserAreaDefinitionRepository _userAreaDefinitionRepository;
    private readonly IUserDataFormatter _userDataFormatter;
    private readonly IExecutionDurationRandomizerScopeManager _executionDurationRandomizerScopeManager;

    public AuthenticateUserCredentialsQueryHandler(
        ILogger<AuthenticateUserCredentialsQueryHandler> logger,
        CofoundryDbContext dbContext,
        IDomainRepository domainRepository,
        IUserAreaDefinitionRepository userAreaDefinitionRepository,
        UserAuthenticationHelper userAuthenticationHelper,
        IUserDataFormatter userDataFormatter,
        IExecutionDurationRandomizerScopeManager executionDurationRandomizerScopeManager
        )
    {
        _userAuthenticationHelper = userAuthenticationHelper;
        _logger = logger;
        _dbContext = dbContext;
        _domainRepository = domainRepository;
        _userAreaDefinitionRepository = userAreaDefinitionRepository;
        _userDataFormatter = userDataFormatter;
        _executionDurationRandomizerScopeManager = executionDurationRandomizerScopeManager;
    }

    public async Task<UserCredentialsAuthenticationResult> ExecuteAsync(AuthenticateUserCredentialsQuery query, IExecutionContext executionContext)
    {
        var options = _userAreaDefinitionRepository.GetOptionsByCode(query.UserAreaCode).Authentication;
        await using (_executionDurationRandomizerScopeManager.Create(options.ExecutionDuration))
        {
            return await ExecuteInternalAsync(query, executionContext);
        }
    }

    private async Task<UserCredentialsAuthenticationResult> ExecuteInternalAsync(AuthenticateUserCredentialsQuery query, IExecutionContext executionContext)
    {
        var uniqueUsername = _userDataFormatter.UniquifyUsername(query.UserAreaCode, query.Username);
        if (string.IsNullOrWhiteSpace(uniqueUsername) || string.IsNullOrWhiteSpace(query.Password))
        {
            return GetAuthenticationFailedForUnknownUserResult(query);
        }

        var maxAttemptsValidationResult = await ValidateMaxAuthenticationAttemptsAsync(query, uniqueUsername, executionContext);
        if (maxAttemptsValidationResult != null)
        {
            return maxAttemptsValidationResult;
        }

        var dbUser = await GetUserAsync(query.UserAreaCode, uniqueUsername);
        if (dbUser == null)
        {
            var failedResult = GetAuthenticationFailedForUnknownUserResult(query);
            await LogResultAsync(failedResult, query, uniqueUsername, executionContext);

            return GetAuthenticationFailedForUnknownUserResult(query);
        }

        var passwordVerificationResult = VerifyPassword(query, dbUser);

        var user = MapUser(passwordVerificationResult, dbUser);
        var result = MapResult(user, query);
        await LogResultAsync(result, query, uniqueUsername, executionContext);

        return result;
    }

    private UserCredentialsAuthenticationResult GetAuthenticationFailedForUnknownUserResult(AuthenticateUserCredentialsQuery query)
    {
        _logger.LogDebug("Authentication failed for unknown user in user area {UserAreaCode}", query.UserAreaCode);

        var result = new UserCredentialsAuthenticationResult
        {
            Error = UserValidationErrors.Authentication.InvalidCredentials.Create(query.PropertyToValidate)
        };

        return result;
    }

    private async Task<UserCredentialsAuthenticationResult?> ValidateMaxAuthenticationAttemptsAsync(AuthenticateUserCredentialsQuery query, string uniqueUsername, IExecutionContext executionContext)
    {
        ;
        var hasExceededMaxAuthenticationAttempts = await _domainRepository
            .WithContext(executionContext)
            .ExecuteQueryAsync(new HasExceededMaxAuthenticationAttemptsQuery()
            {
                UserAreaCode = query.UserAreaCode,
                Username = uniqueUsername
            });

        if (!hasExceededMaxAuthenticationAttempts)
        {
            return null;
        }

        _logger.LogDebug("Authentication failed due to too many failed attempts {UserAreaCode}", query.UserAreaCode);

        return new UserCredentialsAuthenticationResult()
        {
            Error = UserValidationErrors.Authentication.TooManyFailedAttempts.Create(query.PropertyToValidate)
        };
    }

    private async Task<User?> GetUserAsync(string userAreaCode, string uniqueUsername)
    {
        var user = await _dbContext
            .Users
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UniqueUsername == uniqueUsername)
            .FirstOrDefaultAsync();

        return user;
    }

    private static UserSignInInfo? MapUser(PasswordVerificationResult passwordVerificationResult, User dbUser)
    {
        ArgumentNullException.ThrowIfNull(dbUser);

        if (passwordVerificationResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var userSignInInfo = new UserSignInInfo()
        {
            RequirePasswordChange = dbUser.RequirePasswordChange,
            UserAreaCode = dbUser.UserAreaCode,
            UserId = dbUser.UserId,
            IsAccountVerified = dbUser.AccountVerifiedDate.HasValue
        };

        return userSignInInfo;
    }

    private PasswordVerificationResult VerifyPassword(AuthenticateUserCredentialsQuery query, User dbUser)
    {
        ArgumentNullException.ThrowIfNull(dbUser);
        var verificationResult = _userAuthenticationHelper.VerifyPassword(dbUser, query.Password);

        switch (verificationResult)
        {
            case PasswordVerificationResult.Failed:
                _logger.LogDebug("Authentication failed for user {UserId}", dbUser.UserId);
                break;
            case PasswordVerificationResult.SuccessRehashNeeded:
                _logger.LogDebug("Authentication success for user {UserId} (rehash needed)", dbUser.UserId);
                break;
            case PasswordVerificationResult.Success:
                _logger.LogDebug("Authentication success for user {UserId}", dbUser.UserId);
                break;
            default:
                throw new InvalidOperationException("Unrecognised PasswordVerificationResult: " + verificationResult);
        }

        return verificationResult;
    }


    /// <summary>
    /// The user has been mapped, so complete the mapping of the outer result.
    /// </summary>
    private static UserCredentialsAuthenticationResult MapResult(
        UserSignInInfo? user,
        AuthenticateUserCredentialsQuery query
        )
    {
        var result = new UserCredentialsAuthenticationResult();

        if (user == null)
        {
            result.Error = UserValidationErrors.Authentication.InvalidCredentials.Create(query.PropertyToValidate);
            return result;
        }

        if (result.Error != null)
        {
            throw new InvalidOperationException($"Unexpected error state for a successful request: {result.Error.ErrorCode}");
        }

        result.User = user;
        result.IsSuccess = true;

        return result;
    }

    private async Task LogResultAsync(
        UserCredentialsAuthenticationResult result,
        AuthenticateUserCredentialsQuery query,
        string uniqueUsername,
        IExecutionContext executionContext
        )
    {
        ICommand command;

        if (result.IsSuccess)
        {
            command = new LogSuccessfulAuthenticationCommand() { UserId = result.User.UserId };
        }
        else
        {
            command = new LogFailedAuthenticationAttemptCommand(query.UserAreaCode, uniqueUsername);
        }

        await _domainRepository
            .WithContext(executionContext)
            .ExecuteCommandAsync(command);
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetAllActiveLocalesQueryHandler
    : IQueryHandler<GetAllActiveLocalesQuery, IReadOnlyCollection<ActiveLocale>>
    , IIgnorePermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;
    private readonly ILocaleCache _cache;
    private readonly IActiveLocaleMapper _activeLocaleMapper;

    public GetAllActiveLocalesQueryHandler(
        CofoundryDbContext dbContext,
        ILocaleCache cache,
        IActiveLocaleMapper activeLocaleMapper
        )
    {
        _dbContext = dbContext;
        _cache = cache;
        _activeLocaleMapper = activeLocaleMapper;
    }

    public async Task<IReadOnlyCollection<ActiveLocale>> ExecuteAsync(GetAllActiveLocalesQuery query, IExecutionContext executionContext)
    {
        var results = await _cache.GetOrAddAsync(new Func<Task<IReadOnlyCollection<ActiveLocale>>>(async () =>
        {
            var dbResults = await GetAllLocales().ToListAsync();
            var mappedResults = dbResults
                .Select(_activeLocaleMapper.Map)
                .WhereNotNull()
                .ToArray();

            return mappedResults;
        }));

        return results;
    }

    private IQueryable<Locale> GetAllLocales()
    {
        return _dbContext
            .Locales
            .AsNoTracking()
            .Where(l => l.IsActive)
            .OrderBy(l => l.LocaleName);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetAllPageBlockTypeSummariesQueryHandler
    : IQueryHandler<GetAllPageBlockTypeSummariesQuery, IReadOnlyCollection<PageBlockTypeSummary>>
    , IPermissionRestrictedQueryHandler<GetAllPageBlockTypeSummariesQuery, IReadOnlyCollection<PageBlockTypeSummary>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageBlockTypeCache _pageBlockTypeCache;
    private readonly IPageBlockTypeSummaryMapper _pageBlockTypeSummaryMapper;

    public GetAllPageBlockTypeSummariesQueryHandler(
        CofoundryDbContext dbContext,
        IPageBlockTypeCache pageBlockTypeCache,
        IPageBlockTypeSummaryMapper pageBlockTypeSummaryMapper
        )
    {
        _dbContext = dbContext;
        _pageBlockTypeCache = pageBlockTypeCache;
        _pageBlockTypeSummaryMapper = pageBlockTypeSummaryMapper;
    }

    public async Task<IReadOnlyCollection<PageBlockTypeSummary>> ExecuteAsync(GetAllPageBlockTypeSummariesQuery query, IExecutionContext executionContext)
    {
        return await _pageBlockTypeCache.GetOrAddAsync(async () =>
        {
            var dbResults = await Query().ToArrayAsync();
            var results = dbResults
                .Select(_pageBlockTypeSummaryMapper.Map)
                .ToArray();

            return results;
        });
    }

    private IQueryable<PageBlockType> Query()
    {
        var results = _dbContext
            .PageBlockTypes
            .AsNoTracking()
            .Include(t => t.PageBlockTemplates)
            .Where(p => !p.IsArchived)
            .OrderBy(m => m.Name);

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetAllPageBlockTypeSummariesQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Returns all page directories as PageDirectoryRoute objects. The results of this 
/// query are cached.
/// </summary>
public class GetAllPageDirectoryRoutesQueryHandler
    : IQueryHandler<GetAllPageDirectoryRoutesQuery, IReadOnlyCollection<PageDirectoryRoute>>
    , IPermissionRestrictedQueryHandler<GetAllPageDirectoryRoutesQuery, IReadOnlyCollection<PageDirectoryRoute>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageDirectoryRouteMapper _pageDirectoryRouteMapper;

    public GetAllPageDirectoryRoutesQueryHandler(
        CofoundryDbContext dbContext,
        IPageDirectoryRouteMapper pageDirectoryRouteMapper
        )
    {
        _dbContext = dbContext;
        _pageDirectoryRouteMapper = pageDirectoryRouteMapper;
    }

    public async Task<IReadOnlyCollection<PageDirectoryRoute>> ExecuteAsync(GetAllPageDirectoryRoutesQuery query, IExecutionContext executionContext)
    {
        var dbPageDirectories = await _dbContext
            .PageDirectories
            .AsNoTracking()
            .Include(d => d.AccessRules)
            .Include(d => d.PageDirectoryLocales)
            .ToArrayAsync();

        var activeWebRoutes = _pageDirectoryRouteMapper.Map(dbPageDirectories);

        return activeWebRoutes;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetAllPageDirectoryRoutesQuery query)
    {
        yield return new PageDirectoryReadPermission();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class GetAllPageGroupMicroSummariesQueryHandler
    : IQueryHandler<GetAllPageGroupMicroSummariesQuery, IReadOnlyCollection<PageGroupMicroSummary>>
    , IPermissionRestrictedQueryHandler<GetAllPageGroupMicroSummariesQuery, IReadOnlyCollection<PageGroupMicroSummary>>
{
    private readonly CofoundryDbContext _dbContext;

    public GetAllPageGroupMicroSummariesQueryHandler(
        CofoundryDbContext dbContext
        )
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<PageGroupMicroSummary>> ExecuteAsync(GetAllPageGroupMicroSummariesQuery query, IExecutionContext executionContext)
    {
        var results = await _dbContext
            .PageGroups
            .AsNoTracking()
            .OrderBy(m => m.GroupName)
            .Select(g => new PageGroupMicroSummary()
            {
                Name = g.GroupName,
                PageGroupId = g.PageGroupId,
                ParentGroupId = g.ParentGroupId
            })
            .ToArrayAsync();

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetAllPageGroupMicroSummariesQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;
using Cofoundry.Domain.QueryModels;

namespace Cofoundry.Domain.Internal;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class GetAllPageGroupSummariesQueryHandler
    : IQueryHandler<GetAllPageGroupSummariesQuery, IReadOnlyCollection<PageGroupSummary>>
    , IPermissionRestrictedQueryHandler<GetAllPageGroupSummariesQuery, IReadOnlyCollection<PageGroupSummary>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageGroupSummaryMapper _pageGroupSummaryMapper;

    public GetAllPageGroupSummariesQueryHandler(
        CofoundryDbContext dbContext,
        IPageGroupSummaryMapper pageGroupSummaryMapper
        )
    {
        _dbContext = dbContext;
        _pageGroupSummaryMapper = pageGroupSummaryMapper;
    }

    public async Task<IReadOnlyCollection<PageGroupSummary>> ExecuteAsync(GetAllPageGroupSummariesQuery query, IExecutionContext executionContext)
    {
        var dbResults = await _dbContext
            .PageGroups
            .AsNoTracking()
            .OrderBy(m => m.GroupName)
            .Select(g => new PageGroupSummaryQueryModel()
            {
                PageGroup = g,
                Creator = g.Creator,
                NumPages = g
                    .PageGroupItems
                    .Count()
            })
            .ToArrayAsync();

        var results = dbResults
            .Select(_pageGroupSummaryMapper.Map)
            .WhereNotNull()
            .ToArray();

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetAllPageGroupSummariesQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetAllPageTemplateMicroSummariesQueryHandler
    : IQueryHandler<GetAllPageTemplateMicroSummariesQuery, IReadOnlyCollection<PageTemplateMicroSummary>>
    , IPermissionRestrictedQueryHandler<GetAllPageTemplateMicroSummariesQuery, IReadOnlyCollection<PageTemplateMicroSummary>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageTemplateMicroSummaryMapper _pageTemplateMapper;

    public GetAllPageTemplateMicroSummariesQueryHandler(
        CofoundryDbContext dbContext,
        IPageTemplateMicroSummaryMapper pageTemplateMapper
        )
    {
        _dbContext = dbContext;
        _pageTemplateMapper = pageTemplateMapper;
    }

    public async Task<IReadOnlyCollection<PageTemplateMicroSummary>> ExecuteAsync(GetAllPageTemplateMicroSummariesQuery query, IExecutionContext executionContext)
    {
        var dbResults = await _dbContext
            .PageTemplates
            .AsNoTracking()
            .Where(p => !p.IsArchived)
            .OrderBy(l => l.FileName)
            .ToArrayAsync();

        var results = dbResults
            .Select(_pageTemplateMapper.Map)
            .ToArray();

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetAllPageTemplateMicroSummariesQuery query)
    {
        yield return new PageTemplateReadPermission();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;
using Cofoundry.Domain.Internal;

namespace Cofoundry.Domain;

/// <summary>
/// Query that returns detailed information about access restrictions
/// configured for a page, including all access rules as well as those 
/// inherited from parent directories.
/// </summary>
public class GetPageAccessRuleSetDetailsByPageIdQueryHandler
    : IQueryHandler<GetPageAccessRuleSetDetailsByPageIdQuery, PageAccessRuleSetDetails?>
    , IPermissionRestrictedQueryHandler<GetPageAccessRuleSetDetailsByPageIdQuery, PageAccessRuleSetDetails?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IEntityAccessRuleSetDetailsMapper _entityAccessDetailsMapper;
    private readonly IPageDirectoryMicroSummaryMapper _pageDirectoryMicroSummaryMapper;

    public GetPageAccessRuleSetDetailsByPageIdQueryHandler(
        CofoundryDbContext dbContext,
        IEntityAccessRuleSetDetailsMapper entityAccessDetailsMapper,
        IPageDirectoryMicroSummaryMapper pageDirectoryMicroSummaryMapper
        )
    {
        _dbContext = dbContext;
        _entityAccessDetailsMapper = entityAccessDetailsMapper;
        _pageDirectoryMicroSummaryMapper = pageDirectoryMicroSummaryMapper;
    }

    public async Task<PageAccessRuleSetDetails?> ExecuteAsync(GetPageAccessRuleSetDetailsByPageIdQuery query, IExecutionContext executionContext)
    {
        var dbPage = await _dbContext
            .Pages
            .AsNoTracking()
            .Include(p => p.AccessRules)
            .Where(i => i.PageId == query.PageId)
            .SingleOrDefaultAsync();

        if (dbPage == null)
        {
            return null;
        }

        var result = new PageAccessRuleSetDetails();
        await _entityAccessDetailsMapper.MapAsync(dbPage, result, executionContext, (dbRule, rule) =>
        {
            rule.PageId = dbRule.PageId;
            rule.PageAccessRuleId = dbRule.PageAccessRuleId;
        });

        result.PageId = dbPage.PageId;
        await MapInheritedRules(dbPage, result, executionContext);

        return result;
    }

    private async Task MapInheritedRules(Page dbPage, PageAccessRuleSetDetails result, IExecutionContext executionContext)
    {
            // .PageDirectoryClosures
            // .AsNoTracking()
            // .Include(d => d.AncestorPageDirectory)
            // .ThenInclude(d => d.AccessRules)
            // .Include(d => d.AncestorPageDirectory)
            // .ThenInclude(d => d.PageDirectoryPath)
            // .FilterByDescendantId(dbPage.PageDirectoryId)
            // .Where(d => d.DescendantPageDirectoryId == dbPage.PageDirectoryId && d.AncestorPageDirectory.AccessRules.Count != 0)
            // .OrderByDescending(d => d.Distance)
            // .ToArrayAsync();
        var dbInheritedRules = await _dbContext
            .PageDirectoryClosures
            .AsNoTracking()
            .Include(d => d.AncestorPageDirectory)
            .ThenInclude(d => d.AccessRules)
            .Include(d => d.AncestorPageDirectory)
            .ThenInclude(d => d.PageDirectoryPath)
            .Where(i => i.DescendantPageDirectoryId == dbPage.PageDirectoryId)
            .Where(d => d.DescendantPageDirectoryId == dbPage.PageDirectoryId && _dbContext.PageDirectoryAccessRules.Any(r => r.PageDirectoryId == d.AncestorPageDirectoryId))
            .OrderByDescending(d => d.Distance)
            .ToArrayAsync();

        var inheritedAccessRules = new List<InheritedPageDirectoryAccessDetails>();

        foreach (var dbInheritedRule in dbInheritedRules)
        {
            var inheritedDirectory = new InheritedPageDirectoryAccessDetails();
            inheritedDirectory.PageDirectory = _pageDirectoryMicroSummaryMapper.Map(dbInheritedRule.AncestorPageDirectory);
            await _entityAccessDetailsMapper.MapAsync(dbInheritedRule.AncestorPageDirectory, inheritedDirectory, executionContext, (dbRule, rule) =>
            {
                rule.PageDirectoryId = dbRule.PageDirectoryId;
                rule.PageDirectoryAccessRuleId = dbRule.PageDirectoryAccessRuleId;
            });

            inheritedAccessRules.Add(inheritedDirectory);
        }

        result.InheritedAccessRules = inheritedAccessRules;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageAccessRuleSetDetailsByPageIdQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Returns detailed information on a page and it's latest version. This 
/// query is primarily used in the admin area because it is not version-specific
/// and the PageDetails projection includes audit data and other additional 
/// information that should normally be hidden from a customer facing app.
/// </summary>
public class GetPageDetailsByIdQueryHandler
    : IQueryHandler<GetPageDetailsByIdQuery, PageDetails?>
    , IPermissionRestrictedQueryHandler<GetPageDetailsByIdQuery, PageDetails?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageTemplateMicroSummaryMapper _pageTemplateMapper;
    private readonly IAuditDataMapper _auditDataMapper;
    private readonly IOpenGraphDataMapper _openGraphDataMapper;

    public GetPageDetailsByIdQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageTemplateMicroSummaryMapper pageTemplateMapper,
        IAuditDataMapper auditDataMapper,
        IOpenGraphDataMapper openGraphDataMapper
        )
    {
        _dbContext = dbContext;
        _queryExecutor = queryExecutor;
        _pageTemplateMapper = pageTemplateMapper;
        _auditDataMapper = auditDataMapper;
        _openGraphDataMapper = openGraphDataMapper;
    }

    public async Task<PageDetails?> ExecuteAsync(GetPageDetailsByIdQuery query, IExecutionContext executionContext)
    {
        var dbPageVersion = await GetPageVersionByIdAsync(query.PageId);
        if (dbPageVersion == null)
        {
            return null;
        }

        var pageRouteQuery = new GetPageRouteByIdQuery(query.PageId);
        var pageRoute = await _queryExecutor.ExecuteAsync(pageRouteQuery, executionContext);
        EntityNotFoundException.ThrowIfNull(pageRoute, query.PageId);

        var regionsQuery = new GetPageRegionDetailsByPageVersionIdQuery(dbPageVersion.PageVersionId);
        var regions = await _queryExecutor.ExecuteAsync(regionsQuery, executionContext);

        return Map(dbPageVersion, regions, pageRoute);
    }

    private PageDetails Map(
        PageVersion dbPageVersion,
        IReadOnlyCollection<PageRegionDetails> regions,
        PageRoute pageRoute
        )
    {
        var page = new PageDetails();
        page.PageId = dbPageVersion.PageId;
        page.PageRoute = pageRoute;
        page.AuditData = _auditDataMapper.MapCreateAuditData(dbPageVersion.Page);
        page.Tags = dbPageVersion
            .Page
            .PageTags
            .Select(t => t.Tag.TagText)
            .OrderBy(t => t)
            .ToArray();

        page.LatestVersion = new()
        {
            MetaDescription = dbPageVersion.MetaDescription,
            PageVersionId = dbPageVersion.PageVersionId,
            ShowInSiteMap = !dbPageVersion.ExcludeFromSitemap,
            DisplayVersion = dbPageVersion.DisplayVersion,
            Title = dbPageVersion.Title,
            WorkFlowStatus = (WorkFlowStatus)dbPageVersion.WorkFlowStatusId
        };

        page.LatestVersion.AuditData = _auditDataMapper.MapCreateAuditData(dbPageVersion);
        page.LatestVersion.OpenGraph = _openGraphDataMapper.Map(dbPageVersion);
        page.LatestVersion.Template = _pageTemplateMapper.Map(dbPageVersion.PageTemplate);
        page.LatestVersion.Regions = regions;

        return page;
    }

    private async Task<PageVersion?> GetPageVersionByIdAsync(int id)
    {
        var result = await _dbContext
            .PageVersions
            .Include(v => v.Creator)
            .Include(v => v.PageTemplate)
            .Include(v => v.Page)
            .ThenInclude(p => p.Creator)
            .Include(v => v.Page)
            .ThenInclude(p => p.PageTags)
            .ThenInclude(t => t.Tag)
            .Include(v => v.OpenGraphImageAsset)
            .ThenInclude(v => v!.Creator)
            .AsNoTracking()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == id)
            .OrderByDescending(g => g.WorkFlowStatusId == (int)WorkFlowStatus.Draft)
            .ThenByDescending(g => g.WorkFlowStatusId == (int)WorkFlowStatus.Published)
            .ThenByDescending(g => g.CreateDate)
            .FirstOrDefaultAsync();

        return result;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageDetailsByIdQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;
using Cofoundry.Domain.Internal;

namespace Cofoundry.Domain;

/// <summary>
/// Returns all access rules associated with a specific page using a default
/// ordering of specificity i.e. with user area rules before role-based rules.
/// </summary>
public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
    : IQueryHandler<GetPageDirectoryAccessDetailsByPageDirectoryIdQuery, PageDirectoryAccessRuleSetDetails?>
    , IPermissionRestrictedQueryHandler<GetPageDirectoryAccessDetailsByPageDirectoryIdQuery, PageDirectoryAccessRuleSetDetails?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IEntityAccessRuleSetDetailsMapper _entityAccessDetailsMapper;
    private readonly IPageDirectoryMicroSummaryMapper _pageDirectoryMicroSummaryMapper;

    public GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler(
        CofoundryDbContext dbContext,
        IEntityAccessRuleSetDetailsMapper entityAccessDetailsMapper,
        IPageDirectoryMicroSummaryMapper pageDirectoryMicroSummaryMapper
        )
    {
        _dbContext = dbContext;
        _entityAccessDetailsMapper = entityAccessDetailsMapper;
        _pageDirectoryMicroSummaryMapper = pageDirectoryMicroSummaryMapper;
    }

    public async Task<PageDirectoryAccessRuleSetDetails?> ExecuteAsync(GetPageDirectoryAccessDetailsByPageDirectoryIdQuery query, IExecutionContext executionContext)
    {
        var dbDirectory = await _dbContext
            .PageDirectories
            .AsNoTracking()
            .Include(d => d.AccessRules)
            .Where(i => i.PageDirectoryId == query.PageDirectoryId)
            .SingleOrDefaultAsync();

        if (dbDirectory == null)
        {
            return null;
        }

        var result = new PageDirectoryAccessRuleSetDetails();
        await _entityAccessDetailsMapper.MapAsync(dbDirectory, result, executionContext, (dbRule, rule) =>
        {
            rule.PageDirectoryId = dbRule.PageDirectoryId;
            rule.PageDirectoryAccessRuleId = dbRule.PageDirectoryAccessRuleId;
        });

        result.PageDirectoryId = dbDirectory.PageDirectoryId;
        await MapInheritedRules(dbDirectory, result, executionContext);

        return result;
    }

    private async Task MapInheritedRules(PageDirectory dbPageDirectory, PageDirectoryAccessRuleSetDetails result, IExecutionContext executionContext)
    {
            // .PageDirectoryClosures
            // .AsNoTracking()
            // .Include(d => d.AncestorPageDirectory)
            // .ThenInclude(d => d.AccessRules)
            // .Include(d => d.AncestorPageDirectory)
            // .ThenInclude(d => d.PageDirectoryPath)
            // .FilterByDescendantId(dbPageDirectory.PageDirectoryId)
            // .FilterNotSelfReferencing()
            // .Where(d => d.DescendantPageDirectoryId == dbPageDirectory.PageDirectoryId && d.AncestorPageDirectory.AccessRules.Count != 0)
            // .OrderByDescending(d => d.Distance)
            // .ToArrayAsync();
        var dbInheritedRules = await _dbContext
            .PageDirectoryClosures
            .AsNoTracking()
            .Include(d => d.AncestorPageDirectory)
            .ThenInclude(d => d.AccessRules)
            .Include(d => d.AncestorPageDirectory)
            .ThenInclude(d => d.PageDirectoryPath)
            .Where(i => i.DescendantPageDirectoryId == dbPageDirectory.PageDirectoryId)
            .Where(i => i.AncestorPageDirectoryId != i.DescendantPageDirectoryId)
            .Where(d => d.DescendantPageDirectoryId == dbPageDirectory.PageDirectoryId && _dbContext.PageDirectoryAccessRules.Any(r => r.PageDirectoryId == d.AncestorPageDirectoryId))
            .OrderByDescending(d => d.Distance)
            .ToArrayAsync();

        var inheritedAccessRules = new List<InheritedPageDirectoryAccessDetails>();

        foreach (var dbInheritedRule in dbInheritedRules)
        {
            var inheritedDirectory = new InheritedPageDirectoryAccessDetails();
            inheritedDirectory.PageDirectory = _pageDirectoryMicroSummaryMapper.Map(dbInheritedRule.AncestorPageDirectory);
            await _entityAccessDetailsMapper.MapAsync(dbInheritedRule.AncestorPageDirectory, inheritedDirectory, executionContext, (dbRule, rule) =>
            {
                rule.PageDirectoryId = dbRule.PageDirectoryId;
                rule.PageDirectoryAccessRuleId = dbRule.PageDirectoryAccessRuleId;
            });

            inheritedAccessRules.Add(inheritedDirectory);
        }

        result.InheritedAccessRules = inheritedAccessRules;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageDirectoryAccessDetailsByPageDirectoryIdQuery query)
    {
        yield return new PageDirectoryReadPermission();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
    : IQueryHandler<GetPageDirectoryEntityMicroSummariesByIdRangeQuery, IReadOnlyDictionary<int, RootEntityMicroSummary>>
    , IPermissionRestrictedQueryHandler<GetPageDirectoryEntityMicroSummariesByIdRangeQuery, IReadOnlyDictionary<int, RootEntityMicroSummary>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IEntityDefinitionRepository _entityDefinitionRepository;

    public GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler(
        CofoundryDbContext dbContext,
        IEntityDefinitionRepository entityDefinitionRepository
        )
    {
        _dbContext = dbContext;
        _entityDefinitionRepository = entityDefinitionRepository;
    }

    public async Task<IReadOnlyDictionary<int, RootEntityMicroSummary>> ExecuteAsync(GetPageDirectoryEntityMicroSummariesByIdRangeQuery query, IExecutionContext executionContext)
    {
        var definition = _entityDefinitionRepository.GetRequiredByCode(PageDirectoryEntityDefinition.DefinitionCode);

        var results = await _dbContext
            .PageDirectories
            .AsNoTracking()
            .Where(d => query.PageDirectoryIds.Contains(d.PageDirectoryId))
            .Select(d => new RootEntityMicroSummary()
            {
                RootEntityId = d.PageDirectoryId,
                RootEntityTitle = d.Name ?? d.UrlPath,
                EntityDefinitionName = definition.Name,
                EntityDefinitionCode = definition.EntityDefinitionCode
            })
            .ToDictionaryAsync(e => e.RootEntityId);

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageDirectoryEntityMicroSummariesByIdRangeQuery query)
    {
        yield return new PageDirectoryReadPermission();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Returns a complete tree of page directory nodes, starting
/// with the root directory as a single node.
/// </summary>
public class GetPageDirectoryTreeQueryHandler
    : IQueryHandler<GetPageDirectoryTreeQuery, PageDirectoryNode>
    , IPermissionRestrictedQueryHandler<GetPageDirectoryTreeQuery, PageDirectoryNode>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageDirectoryTreeMapper _pageDirectoryTreeMapper;

    public GetPageDirectoryTreeQueryHandler(
        CofoundryDbContext dbContext,
        IPageDirectoryTreeMapper pageDirectoryTreeMapper
        )
    {
        _dbContext = dbContext;
        _pageDirectoryTreeMapper = pageDirectoryTreeMapper;
    }

    public async Task<PageDirectoryNode> ExecuteAsync(GetPageDirectoryTreeQuery query, IExecutionContext executionContext)
    {
        var dbResults = await _dbContext
               .PageDirectories
               .AsNoTracking()
               .Include(w => w.Creator)
               .Select(d => new PageDirectoryTreeNodeQueryModel()
               {
                   Creator = d.Creator,
                   PageDirectory = d,
                   NumPages = d.Pages.Count()
               })
               .ToArrayAsync();

        var result = _pageDirectoryTreeMapper.Map(dbResults);

        return result;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageDirectoryTreeQuery query)
    {
        yield return new PageDirectoryReadPermission();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;
using Microsoft.Extensions.Logging;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Returns a collection of content managed regions with
/// block data for a specific version of a page.
/// </summary>
public class GetPageRegionDetailsByPageVersionIdQueryHandler
    : IQueryHandler<GetPageRegionDetailsByPageVersionIdQuery, IReadOnlyCollection<PageRegionDetails>>
    , IPermissionRestrictedQueryHandler<GetPageRegionDetailsByPageVersionIdQuery, IReadOnlyCollection<PageRegionDetails>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageVersionBlockModelMapper _pageVersionBlockModelMapper;
    private readonly IEntityVersionPageBlockMapper _entityVersionPageBlockMapper;
    private readonly ILogger<GetPageRegionDetailsByPageVersionIdQueryHandler> _logger;

    public GetPageRegionDetailsByPageVersionIdQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageVersionBlockModelMapper pageVersionBlockModelMapper,
        IEntityVersionPageBlockMapper entityVersionPageBlockMapper,
        ILogger<GetPageRegionDetailsByPageVersionIdQueryHandler> logger
        )
    {
        _dbContext = dbContext;
        _queryExecutor = queryExecutor;
        _pageVersionBlockModelMapper = pageVersionBlockModelMapper;
        _entityVersionPageBlockMapper = entityVersionPageBlockMapper;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<PageRegionDetails>> ExecuteAsync(GetPageRegionDetailsByPageVersionIdQuery query, IExecutionContext executionContext)
    {
        var regions = await GetRegionsAsync(query);
        var dbPageBlocks = await GetPageVersionBlocksAsync(query);
        var allBlockTypes = await _queryExecutor.ExecuteAsync(new GetAllPageBlockTypeSummariesQuery(), executionContext);

        MapRegions(regions, dbPageBlocks, allBlockTypes);

        return regions;
    }

    private void MapRegions(
        IReadOnlyCollection<PageRegionDetails> regions,
        IReadOnlyCollection<PageVersionBlock> dbPageBlocks,
        IReadOnlyCollection<PageBlockTypeSummary> allBlockTypes
        )
    {
        foreach (var region in regions)
        {
            var regionMappedBlocks = dbPageBlocks
                .Where(m => m.PageTemplateRegionId == region.PageTemplateRegionId)
                .OrderBy(m => m.Ordering)
                .Select(m => MapPageBlock(m, allBlockTypes));

            region.Blocks = regionMappedBlocks.ToArray();
        }
    }

    private async Task<IReadOnlyCollection<PageVersionBlock>> GetPageVersionBlocksAsync(GetPageRegionDetailsByPageVersionIdQuery query)
    {
        var dbPageVersionBlocks = await _dbContext
            .PageVersionBlocks
            .AsNoTracking()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => m.PageVersionId == query.PageVersionId)
            .ToArrayAsync();

        return dbPageVersionBlocks;
    }

    private PageVersionBlockDetails MapPageBlock(PageVersionBlock dbBlock, IReadOnlyCollection<PageBlockTypeSummary> allBlockTypes)
    {
        var blockType = allBlockTypes.SingleOrDefault(t => t.PageBlockTypeId == dbBlock.PageBlockTypeId);
        EntityNotFoundException.ThrowIfNull(blockType, dbBlock.PageBlockTypeId);

        var block = new PageVersionBlockDetails();
        block.BlockType = blockType;
        block.DataModel = _pageVersionBlockModelMapper.MapDataModel(blockType.FileName, dbBlock);
        block.PageVersionBlockId = dbBlock.PageVersionBlockId;
        block.Template = _entityVersionPageBlockMapper.GetCustomTemplate(dbBlock, blockType);

        return block;
    }

    private async Task<IReadOnlyCollection<PageRegionDetails>> GetRegionsAsync(GetPageRegionDetailsByPageVersionIdQuery query)
    {
            // .PageVersions
            // .AsNoTracking()
            // .FilterActive()
            // .FilterByPageVersionId(query.PageVersionId)
            // .SelectMany(v => v.PageTemplate.PageTemplateRegions)
            // .Where(s => !s.IsCustomEntityRegion)
            // .OrderBy(s => s.UpdateDate)
            // .Select(s => new PageRegionDetails()
            // {
                // PageTemplateRegionId = s.PageTemplateRegionId,
                // Name = s.Name
            // })
            // .ToArrayAsync();

        return dbRegions;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageRegionDetailsByPageVersionIdQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Gets a projection of a page that contains the data required to render a page, including template 
/// data for all the content-editable regions.
/// </summary>
public class GetPageRenderDetailsByIdQueryHandler
    : IQueryHandler<GetPageRenderDetailsByIdQuery, PageRenderDetails?>
    , IPermissionRestrictedQueryHandler<GetPageRenderDetailsByIdQuery, PageRenderDetails?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageRenderDetailsMapper _pageRenderDetailsMapper;
    private readonly IEntityVersionPageBlockMapper _entityVersionPageBlockMapper;

    public GetPageRenderDetailsByIdQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageRenderDetailsMapper pageMapper,
        IEntityVersionPageBlockMapper entityVersionPageBlockMapper
        )
    {
        _dbContext = dbContext;
        _queryExecutor = queryExecutor;
        _pageRenderDetailsMapper = pageMapper;
        _entityVersionPageBlockMapper = entityVersionPageBlockMapper;
    }

    public async Task<PageRenderDetails?> ExecuteAsync(GetPageRenderDetailsByIdQuery query, IExecutionContext executionContext)
    {
        var dbPage = await QueryPageAsync(query, executionContext);
        if (dbPage == null)
        {
            return null;
        }

        var pageRouteQuery = new GetPageRouteByIdQuery(dbPage.PageId);
        var pageRoute = await _queryExecutor.ExecuteAsync(pageRouteQuery, executionContext);
        if (pageRoute == null)
        {
            return null;
        }

        var page = _pageRenderDetailsMapper.Map(dbPage, pageRoute);

        var dbPageBlocks = await GetPageBlocksAsync(page);
        var allBlockTypes = await _queryExecutor.ExecuteAsync(new GetAllPageBlockTypeSummariesQuery(), executionContext);

        await _entityVersionPageBlockMapper.MapRegionsAsync(
            dbPageBlocks,
            page.Regions,
            allBlockTypes,
            query.PublishStatus,
            executionContext
            );

        return page;
    }

    private async Task<PageVersion?> QueryPageAsync(GetPageRenderDetailsByIdQuery query, IExecutionContext executionContext)
    {
        PageVersion? result;

        if (query.PublishStatus == PublishStatusQuery.SpecificVersion)
        {
            if (!query.PageVersionId.HasValue)
            {
                throw new Exception("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
            }

                // .PageVersions
                // .AsNoTracking()
                // .Include(v => v.Page)
                // .Include(v => v.OpenGraphImageAsset)
                // .Include(v => v.PageTemplate)
                // .ThenInclude(t => t.PageTemplateRegions)
                // .FilterActive()
                // .FilterByPageId(query.PageId)
                // .FilterByPageVersionId(query.PageVersionId.Value)
                // .FirstOrDefaultAsync();
            var pageVersionId = query.PageVersionId.Value;
            result = await _dbContext
                .PageVersions
                .AsNoTracking()
                .Include(v => v.Page)
                .Include(v => v.OpenGraphImageAsset)
                .Include(v => v.PageTemplate)
                .ThenInclude(t => t.PageTemplateRegions)
                .Where(v => !v.PageTemplate.IsArchived)
                .Where(v => v.PageId == query.PageId)
                .Where(v => v.PageVersionId == pageVersionId)
                .FirstOrDefaultAsync();
        }
        else
        {
                // .PagePublishStatusQueries
                // .AsNoTracking()
                // .Include(q => q.PageVersion)
                // .ThenInclude(v => v.Page)
                // .Include(q => q.PageVersion)
                // .ThenInclude(v => v.OpenGraphImageAsset)
                // .Include(q => q.PageVersion)
                // .ThenInclude(v => v.PageTemplate)
                // .ThenInclude(t => t.PageTemplateRegions)
                // .FilterActive()
                // .FilterByStatus(query.PublishStatus, executionContext.ExecutionDate)
                // .FilterByPageId(query.PageId)
                // .FirstOrDefaultAsync();

            result = queryResult?.PageVersion;
        }

        return result;
    }

    private async Task<IReadOnlyCollection<PageVersionBlock>> GetPageBlocksAsync(PageRenderDetails page)
    {
        var dbBlocks = await _dbContext
            .PageVersionBlocks
            .Where(p => !p.PageBlockType.IsArchived)
            .AsNoTracking()
            .Where(m => m.PageVersionId == page.PageVersionId)
            .ToArrayAsync();

        return dbBlocks;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageRenderDetailsByIdQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Gets a range of pages by their ids projected as PageRenderDetails models. A PageRenderDetails contains 
/// the data required to render a page, including template data for all the content-editable regions.
/// </summary>
public class GetPageRenderDetailsByIdRangeQueryHandler
    : IQueryHandler<GetPageRenderDetailsByIdRangeQuery, IReadOnlyDictionary<int, PageRenderDetails>>
    , IPermissionRestrictedQueryHandler<GetPageRenderDetailsByIdRangeQuery, IReadOnlyDictionary<int, PageRenderDetails>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageRenderDetailsMapper _pageMapper;
    private readonly IEntityVersionPageBlockMapper _entityVersionPageBlockMapper;

    public GetPageRenderDetailsByIdRangeQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageRenderDetailsMapper pageMapper,
        IEntityVersionPageBlockMapper entityVersionPageBlockMapper
        )
    {
        _dbContext = dbContext;
        _queryExecutor = queryExecutor;
        _pageMapper = pageMapper;
        _entityVersionPageBlockMapper = entityVersionPageBlockMapper;
    }

    public async Task<IReadOnlyDictionary<int, PageRenderDetails>> ExecuteAsync(GetPageRenderDetailsByIdRangeQuery query, IExecutionContext executionContext)
    {
        var dbPages = await GetPagesAsync(query, executionContext);
        var pageRoutes = await GetPageRoutesAsync(dbPages, executionContext);

        var pages = dbPages
            .Select(p => _pageMapper.Map(p, pageRoutes))
            .ToArray();

        var dbPageBlocks = await GetPageBlocksAsync(pages);
        var allBlockTypes = await _queryExecutor.ExecuteAsync(new GetAllPageBlockTypeSummariesQuery(), executionContext);

        await _entityVersionPageBlockMapper.MapRegionsAsync(
            dbPageBlocks,
            pages.SelectMany(p => p.Regions),
            allBlockTypes,
            query.PublishStatus,
            executionContext
            );

        return pages.ToImmutableDictionary(d => d.PageId);
    }

    private async Task<IReadOnlyDictionary<int, PageRoute>> GetPageRoutesAsync(IEnumerable<PageVersion> dbPages, IExecutionContext executionContext)
    {
        var pageIds = dbPages.Select(p => p.PageId);
        var pageRoutesQuery = new GetPageRoutesByIdRangeQuery(pageIds);
        var pageRoutes = await _queryExecutor.ExecuteAsync(pageRoutesQuery, executionContext);

        return pageRoutes;
    }

    private async Task<IEnumerable<PageVersion>> GetPagesAsync(GetPageRenderDetailsByIdRangeQuery query, IExecutionContext executionContext)
    {
        if (query.PublishStatus == PublishStatusQuery.SpecificVersion)
        {
            throw new InvalidOperationException($"{nameof(PublishStatusQuery)}.{nameof(PublishStatusQuery.SpecificVersion)} not supported in {nameof(GetPageRenderDetailsByIdRangeQuery)}");
        }

            // .PagePublishStatusQueries
            // .AsNoTracking()
            // .Include(v => v.PageVersion)
            // .ThenInclude(v => v.Page)
            // .Include(v => v.PageVersion)
            // .ThenInclude(v => v.OpenGraphImageAsset)
            // .Include(v => v.PageVersion)
            // .ThenInclude(v => v.PageTemplate)
            // .ThenInclude(t => t.PageTemplateRegions)
            // .FilterActive()
            // .FilterByStatus(query.PublishStatus, executionContext.ExecutionDate)
            // .Where(v => query.PageIds.Contains(v.PageId))
            // .ToArrayAsync();

        return dbResults
            .Select(r => r.PageVersion);
    }

    private async Task<IReadOnlyCollection<PageVersionBlock>> GetPageBlocksAsync(IReadOnlyCollection<PageRenderDetails> pages)
    {
        var versionIds = pages.Select(p => p.PageVersionId);

        return await _dbContext
            .PageVersionBlocks
            .AsNoTracking()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => versionIds.Contains(m.PageVersionId))
            .ToArrayAsync();
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageRenderDetailsByIdRangeQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Query to get a page by an id, projected as a PageRenderSummary which is
/// a lighter weight projection designed for rendering to a site when the 
/// templates, region and block data is not required. The result is 
/// version-sensitive and defaults to returning published versions only, but
/// this behavior can be controlled by the publishStatus query property.
/// </summary>
public class GetPageRenderSummaryByIdQueryHandler
    : IQueryHandler<GetPageRenderSummaryByIdQuery, PageRenderSummary?>
    , IPermissionRestrictedQueryHandler<GetPageRenderSummaryByIdQuery, PageRenderSummary?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageRenderSummaryMapper _pageRenderSummaryMapper;

    public GetPageRenderSummaryByIdQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageRenderSummaryMapper pageRenderSummaryMapper
        )
    {
        _dbContext = dbContext;
        _queryExecutor = queryExecutor;
        _pageRenderSummaryMapper = pageRenderSummaryMapper;
    }

    public async Task<PageRenderSummary?> ExecuteAsync(GetPageRenderSummaryByIdQuery query, IExecutionContext executionContext)
    {
        var pageRouteQuery = new GetPageRouteByIdQuery(query.PageId);
        var pageRoute = await _queryExecutor.ExecuteAsync(pageRouteQuery, executionContext);
        if (pageRoute == null)
        {
            return null;
        }

        var dbPage = await QueryPageAsync(query, executionContext);
        if (dbPage == null)
        {
            return null;
        }

        var page = _pageRenderSummaryMapper.Map(dbPage, pageRoute);

        return page;
    }

    private async Task<PageVersion?> QueryPageAsync(GetPageRenderSummaryByIdQuery query, IExecutionContext executionContext)
    {
        PageVersion? result;

        if (query.PublishStatus == PublishStatusQuery.SpecificVersion)
        {
            if (!query.PageVersionId.HasValue)
            {
                throw new Exception("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
            }

                // .PageVersions
                // .AsNoTracking()
                // .Include(v => v.OpenGraphImageAsset)
                // .FilterActive()
                // .FilterByPageId(query.PageId)
                // .FilterByPageVersionId(query.PageVersionId.Value)
                // .FirstOrDefaultAsync();
            var pageVersionId = query.PageVersionId.Value;
            result = await _dbContext
                .PageVersions
                .AsNoTracking()
                .Include(v => v.OpenGraphImageAsset)
                .Where(v => !v.PageTemplate.IsArchived)
                .Where(v => v.PageId == query.PageId)
                .Where(v => v.PageVersionId == pageVersionId)
                .FirstOrDefaultAsync();
        }
        else
        {
                // .PagePublishStatusQueries
                // .AsNoTracking()
                // .Include(v => v.PageVersion)
                // .ThenInclude(v => v.OpenGraphImageAsset)
                // .FilterActive()
                // .FilterByStatus(query.PublishStatus, executionContext.ExecutionDate)
                // .FilterByPageId(query.PageId)
                // .Select(p => p.PageVersion)
                // .FirstOrDefaultAsync();
        }

        return result;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageRenderSummaryByIdQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Returns a dictionary lookup of page routing data for all pages. The 
/// PageRoute projection is a small page object focused on providing 
/// routing data only. Data returned from this query is cached by 
/// default as it's core to routing and often incorporated in more detailed
/// page projections.
/// </summary>
public class GetPageRouteLookupQueryHandler
    : IQueryHandler<GetPageRouteLookupQuery, IReadOnlyDictionary<int, PageRoute>>
    , IPermissionRestrictedQueryHandler<GetPageRouteLookupQuery, IReadOnlyDictionary<int, PageRoute>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageCache _pageCache;
    private readonly IEntityAccessRuleSetMapper _routeAccessRuleMapper;

    public GetPageRouteLookupQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageCache pageCache,
        IEntityAccessRuleSetMapper routeAccessRuleMapper
        )
    {
        _dbContext = dbContext;
        _queryExecutor = queryExecutor;
        _pageCache = pageCache;
        _routeAccessRuleMapper = routeAccessRuleMapper;
    }

    public async Task<IReadOnlyDictionary<int, PageRoute>> ExecuteAsync(GetPageRouteLookupQuery query, IExecutionContext executionContext)
    {
        return await _pageCache.GetOrAddAsync(() =>
        {
            return GetAllPageRoutesAsync(executionContext);
        });
    }

    private async Task<IReadOnlyDictionary<int, PageRoute>> GetAllPageRoutesAsync(IExecutionContext executionContext)
    {
        var dbPages = await GetPagesAsync();
        var dbPageVersionLookup = await GetPageVersionsAsync();
        var pageDirectories = await _queryExecutor.ExecuteAsync(new GetAllPageDirectoryRoutesQuery(), executionContext);
        var pageDirectoryLookup = pageDirectories.ToDictionary(d => d.PageDirectoryId);
        var templates = await GetPageTemplatesAsync();
        var dbPageAccessRulesLookup = await GetAccessRulesAsync();
        var allLocales = await _queryExecutor.ExecuteAsync(new GetAllActiveLocalesQuery(), executionContext);

        var routes = Map(
            dbPages,
            dbPageVersionLookup,
            pageDirectoryLookup,
            templates,
            dbPageAccessRulesLookup,
            allLocales
            );

        return routes;
    }

    private async Task<IReadOnlyCollection<Page>> GetPagesAsync()
    {
        return await _dbContext
            .Pages
            .AsNoTracking()
            .Include(p => p.AccessRules)
            .ToArrayAsync();
    }

    private async Task<Dictionary<int, IOrderedEnumerable<PageVersionQueryResult>>> GetPageVersionsAsync()
    {
        var result = await _dbContext
            .PageVersions
            .AsNoTracking()
            .Where(v => !v.PageTemplate.IsArchived)
            .Select(v => new PageVersionQueryResult()
            {
                PageId = v.PageId,
                PageVersionId = v.PageVersionId,
                Title = v.Title,
                WorkFlowStatusId = v.WorkFlowStatusId,
                CreateDate = v.CreateDate,
                ExcludeFromSitemap = v.ExcludeFromSitemap,
                PageTemplateId = v.PageTemplateId,
            })
            .ToArrayAsync();

        return result
            .GroupBy(k => k.PageId)
            .ToDictionary(k => k.Key, v => v.OrderByLatest());
    }

    private Task<Dictionary<int, PageTemplateQueryResult>> GetPageTemplatesAsync()
    {
        return _dbContext
            .PageTemplates
            .AsNoTracking()
            .Where(p => !p.IsArchived)
            .Select(t => new PageTemplateQueryResult()
            {
                PageTemplateId = t.PageTemplateId,
                HasPageRegions = t.PageTemplateRegions.Any(s => !s.IsCustomEntityRegion),
                HasCustomEntityRegions = t.PageTemplateRegions.Any(s => s.IsCustomEntityRegion)
            })
            .ToDictionaryAsync(t => t.PageTemplateId);
    }

    private async Task<Dictionary<int, IEnumerable<PageAccessRule>>> GetAccessRulesAsync()
    {
        var result = await _dbContext
            .PageAccessRules
            .AsNoTracking()
            .OrderBy(r => r.UserAreaCode).ThenBy(r => r.RoleId)
            .ToArrayAsync();

        return result
            .GroupBy(r => r.PageId)
            .ToDictionary(k => k.Key, v => v.AsEnumerable());
    }

    private Dictionary<int, PageRoute> Map(
        IReadOnlyCollection<Page> dbPages,
        Dictionary<int, IOrderedEnumerable<PageVersionQueryResult>> dbPageVersionLookup,
        Dictionary<int, PageDirectoryRoute> pageDirectories,
        Dictionary<int, PageTemplateQueryResult> templates,
        Dictionary<int, IEnumerable<PageAccessRule>> accessRuleLookup,
        IReadOnlyCollection<ActiveLocale> activeLocales
        )
    {
        var routes = new Dictionary<int, PageRoute>();

        foreach (var dbPage in dbPages)
        {
            var pageRoute = new PageRoute()
            {
                PageId = dbPage.PageId,
                UrlPath = dbPage.UrlPath,
                PageType = (PageType)dbPage.PageTypeId,
                CustomEntityDefinitionCode = dbPage.CustomEntityDefinitionCode,
                PublishDate = dbPage.PublishDate,
                LastPublishDate = dbPage.LastPublishDate,
                PublishStatus = PublishStatusMapper.FromCode(dbPage.PublishStatusCode)
            };

            var directory = pageDirectories.GetValueOrDefault(dbPage.PageDirectoryId);
            if (directory == null)
            {
                // Page directory will be null if it is inactive or has an inactive parent.
                continue;
            }
            pageRoute.PageDirectory = directory;

            // Configure Version Info
            SetPageVersions(pageRoute, dbPageVersionLookup, templates);
            if (pageRoute.Versions.Count == 0)
            {
                continue;
            }

            var accessRules = accessRuleLookup.GetValueOrDefault(pageRoute.PageId);
            pageRoute.AccessRuleSet = _routeAccessRuleMapper.Map(dbPage);

            // Configure Locale
            string? directoryPath = null;
            if (dbPage.LocaleId.HasValue)
            {
                pageRoute.Locale = activeLocales.FirstOrDefault(l => l.LocaleId == dbPage.LocaleId.Value);
                EntityNotFoundException.ThrowIfNull(pageRoute.Locale, dbPage.LocaleId);

                directoryPath = pageRoute
                    .PageDirectory
                    .LocaleVariations
                    .Where(v => v.LocaleId == pageRoute.Locale.LocaleId)
                    .Select(v => v.FullUrlPath)
                    .FirstOrDefault();
            }

            directoryPath ??= pageRoute.PageDirectory.FullUrlPath;

            // Set Full Path
            pageRoute.FullUrlPath = CreateFullPath(directoryPath, pageRoute.UrlPath, pageRoute.Locale);
            routes.Add(pageRoute.PageId, pageRoute);
        }
        return routes;
    }

    private static void SetPageVersions(
        PageRoute pageRoute,
        Dictionary<int, IOrderedEnumerable<PageVersionQueryResult>> dbPageVersionLookup,
        Dictionary<int, PageTemplateQueryResult> templates
        )
    {
        var hasLatestPublishVersion = false;

        var orderedDbVersions = dbPageVersionLookup.GetValueOrDefault(pageRoute.PageId);

        var versions = new List<PageVersionRoute>();
        foreach (var dbVersion in EnumerableHelper.Enumerate(orderedDbVersions))
        {
            var mappedVersion = MapVersion(dbVersion, templates);
            if (!hasLatestPublishVersion && mappedVersion.WorkFlowStatus == WorkFlowStatus.Published)
            {
                mappedVersion.IsLatestPublishedVersion = true;
                hasLatestPublishVersion = true;
            }

            versions.Add(mappedVersion);
        }
        pageRoute.Versions = versions;

        var latestVersion = orderedDbVersions?.FirstOrDefault();

        // There should always be a latest version - but technically it is possible that one doesn't exist.
        if (latestVersion != null)
        {
            pageRoute.Title = latestVersion.Title;
            pageRoute.ShowInSiteMap = !latestVersion.ExcludeFromSitemap;
        }
        else
        {
            // Invalid route, remove the versions collection
            pageRoute.Versions = Array.Empty<PageVersionRoute>();
        }

    }

    private static PageVersionRoute MapVersion(
        PageVersionQueryResult version,
        Dictionary<int, PageTemplateQueryResult> templates
        )
    {
        var versionRouting = new PageVersionRoute
        {
            WorkFlowStatus = (WorkFlowStatus)version.WorkFlowStatusId,
            Title = version.Title,
            CreateDate = version.CreateDate,
            VersionId = version.PageVersionId
        };

        var template = templates.GetValueOrDefault(version.PageTemplateId);
        if (template != null)
        {
            versionRouting.PageTemplateId = version.PageTemplateId;
            versionRouting.HasCustomEntityRegions = template.HasCustomEntityRegions;
            versionRouting.HasPageRegions = template.HasPageRegions;
        }

        return versionRouting;
    }

    private static string CreateFullPath(string path1, string path2, ActiveLocale? locale)
    {
        string fullPath;

        if (string.IsNullOrWhiteSpace(path2))
        {
            fullPath = path1;
        }
        else if (path1.EndsWith('/'))
        {
            fullPath = path1 + path2;
        }
        else
        {
            fullPath = path1 + "/" + path2;
        }

        if (locale == null)
        {
            return fullPath;
        }

        var localePath = "/" + locale.IETFLanguageTag.ToLowerInvariant();
        if (fullPath == "/")
        {
            return localePath;
        }

        fullPath = localePath + fullPath;

        return fullPath;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageRouteLookupQuery query)
    {
        yield return new PageReadPermission();
    }

}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Finds pages with the specified page ids and returns them as PageSummary 
/// objects. Note that this query does not account for WorkFlowStatus and so
/// pages will be returned irrecpective of whether they aree published or not.
/// </summary>
public class GetPageSummariesByIdRangeQueryHandler
    : IQueryHandler<GetPageSummariesByIdRangeQuery, IReadOnlyDictionary<int, PageSummary>>
    , IIgnorePermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageSummaryMapper _pageSummaryMapper;

    public GetPageSummariesByIdRangeQueryHandler(
        CofoundryDbContext dbContext,
        IPageSummaryMapper pageSummaryMapper
        )
    {
        _dbContext = dbContext;
        _pageSummaryMapper = pageSummaryMapper;
    }

    public async Task<IReadOnlyDictionary<int, PageSummary>> ExecuteAsync(GetPageSummariesByIdRangeQuery query, IExecutionContext executionContext)
    {
        var dbResult = await QueryPages(query, executionContext);

        var mappedResult = await _pageSummaryMapper.MapAsync(dbResult, executionContext);
        var dictionary = mappedResult.ToImmutableDictionary(d => d.PageId);

        return dictionary;
    }

    private async Task<IReadOnlyCollection<Page>> QueryPages(GetPageSummariesByIdRangeQuery query, IExecutionContext executionContext)
    {
            // .PagePublishStatusQueries
            // .AsNoTracking()
            // .Include(p => p.Page)
            // .ThenInclude(p => p.Creator)
            // .FilterByStatus(PublishStatusQuery.Latest, executionContext.ExecutionDate)
            // .FilterActive()
            // .Where(p => query.PageIds.Contains(p.PageId))
            // .Select(p => p.Page)
            // .ToArrayAsync();
        var publishStatusQueryId = (short)PublishStatusQuery.Latest;
        var results = await _dbContext
            .PagePublishStatusQueries
            .AsNoTracking()
            .Include(p => p.Page)
            .ThenInclude(p => p.Creator)
            .Where(p => p.PublishStatusQueryId == publishStatusQueryId)
            .Where(p => !p.PageVersion.PageTemplate.IsArchived)
            .Where(p => query.PageIds.Contains(p.PageId))
            .Select(p => p.Page)
            .ToArrayAsync();

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(SearchPageSummariesQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;
using Cofoundry.Domain.QueryModels;

namespace Cofoundry.Domain.Internal;

public class GetPageTemplateDetailsByIdQueryHandler
    : IQueryHandler<GetPageTemplateDetailsByIdQuery, PageTemplateDetails?>
    , IPermissionRestrictedQueryHandler<GetPageTemplateDetailsByIdQuery, PageTemplateDetails?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageTemplateDetailsMapper _pageTemplateDetailsMapper;

    public GetPageTemplateDetailsByIdQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageTemplateDetailsMapper pageTemplateDetailsMapper
        )
    {
        _queryExecutor = queryExecutor;
        _dbContext = dbContext;
        _pageTemplateDetailsMapper = pageTemplateDetailsMapper;
    }

    public async Task<PageTemplateDetails?> ExecuteAsync(GetPageTemplateDetailsByIdQuery query, IExecutionContext executionContext)
    {
        var dbTemplate = await _dbContext
            .PageTemplates
            .AsNoTracking()
            .Include(t => t.PageTemplateRegions)
            .Where(l => l.PageTemplateId == query.PageTemplateId)
            .SingleOrDefaultAsync();

        if (dbTemplate == null)
        {
            return null;
        }

        var queryModel = new PageTemplateDetailsQueryModel()
        {
            PageTemplate = dbTemplate
        };

        if (!string.IsNullOrEmpty(queryModel.PageTemplate.CustomEntityDefinitionCode))
        {
            var definitionQuery = new GetCustomEntityDefinitionMicroSummaryByCodeQuery(queryModel.PageTemplate.CustomEntityDefinitionCode);
            queryModel.CustomEntityDefinition = await _queryExecutor.ExecuteAsync(definitionQuery, executionContext);
        }

            // .PageVersions
            // .AsNoTracking()
            // .Where(v => v.PageTemplateId == query.PageTemplateId)
            // .Select(v => v.Page)
            // .Distinct()
            // .CountAsync();

        var template = _pageTemplateDetailsMapper.Map(queryModel);

        return template;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageTemplateDetailsByIdQuery query)
    {
        yield return new PageTemplateReadPermission();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
    : IQueryHandler<GetPageVersionBlockEntityMicroSummariesByIdRangeQuery, IReadOnlyDictionary<int, RootEntityMicroSummary>>
    , IPermissionRestrictedQueryHandler<GetPageVersionBlockEntityMicroSummariesByIdRangeQuery, IReadOnlyDictionary<int, RootEntityMicroSummary>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IEntityDefinitionRepository _entityDefinitionRepository;

    public GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler(
        CofoundryDbContext dbContext,
        IEntityDefinitionRepository entityDefinitionRepository
        )
    {
        _dbContext = dbContext;
        _entityDefinitionRepository = entityDefinitionRepository;
    }

    public async Task<IReadOnlyDictionary<int, RootEntityMicroSummary>> ExecuteAsync(GetPageVersionBlockEntityMicroSummariesByIdRangeQuery query, IExecutionContext executionContext)
    {
        var definition = _entityDefinitionRepository.GetRequiredByCode(PageEntityDefinition.DefinitionCode);
        var results = await _dbContext
            .PageVersionBlocks
            .AsNoTracking()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => query.PageVersionBlockIds.Contains(m.PageVersionBlockId))
            .Select(m => new ChildEntityMicroSummary()
            {
                ChildEntityId = m.PageVersionBlockId,
                RootEntityId = m.PageVersion.PageId,
                RootEntityTitle = m.PageVersion.Title,
                EntityDefinitionCode = definition.EntityDefinitionCode,
                EntityDefinitionName = definition.Name,
                IsPreviousVersion = m.PageVersion.PagePublishStatusQueries.Count == 0
            })
            .ToDictionaryAsync(e => e.ChildEntityId, e => (RootEntityMicroSummary)e);

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageVersionBlockEntityMicroSummariesByIdRangeQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;
using Microsoft.Extensions.Logging;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Returns data for a specific block in a page version by it's id. Because
/// the mapped display model may contain other versioned entities, you can 
/// optionally pass down a PublishStatusQuery to use in the mapping process.
/// </summary>
public class GetPageVersionBlockRenderDetailsByIdQueryHandler
    : IQueryHandler<GetPageVersionBlockRenderDetailsByIdQuery, PageVersionBlockRenderDetails?>
    , IPermissionRestrictedQueryHandler<GetPageVersionBlockRenderDetailsByIdQuery, PageVersionBlockRenderDetails?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IQueryExecutor _queryExecutor;
    private readonly IPageVersionBlockModelMapper _pageVersionBlockModelMapper;
    private readonly ILogger<GetPageVersionBlockRenderDetailsByIdQueryHandler> _logger;

    public GetPageVersionBlockRenderDetailsByIdQueryHandler(
        CofoundryDbContext dbContext,
        IQueryExecutor queryExecutor,
        IPageVersionBlockModelMapper pageVersionBlockModelMapper,
        ILogger<GetPageVersionBlockRenderDetailsByIdQueryHandler> logger
        )
    {
        _dbContext = dbContext;
        _queryExecutor = queryExecutor;
        _pageVersionBlockModelMapper = pageVersionBlockModelMapper;
        _logger = logger;
    }

    public async Task<PageVersionBlockRenderDetails?> ExecuteAsync(GetPageVersionBlockRenderDetailsByIdQuery query, IExecutionContext executionContext)
    {
        var dbResult = await QueryBlock(query.PageVersionBlockId)
            .Select(b => new
            {
                PageBlock = b,
                BlockTypeFileName = b.PageBlockType.FileName
            })
            .SingleOrDefaultAsync();

        if (dbResult == null)
        {
            return null;
        }

        var result = await MapAsync(
            dbResult.PageBlock,
            dbResult.BlockTypeFileName,
            query.PublishStatus,
            executionContext
            );

        if (result == null)
        {
            return null;
        }

        // Add any list context information.
        var displayData = result.DisplayModel as IListablePageBlockTypeDisplayModel;

        if (displayData != null)
        {
            var blocks = await GetOrderedBlockIds(dbResult.PageBlock).ToListAsync();

            displayData.ListContext = new ListablePageBlockRenderContext()
            {
                Index = blocks.IndexOf(result.PageVersionBlockId),
                NumBlocks = blocks.Count
            };
        }

        return result;
    }

    private IQueryable<int> GetOrderedBlockIds(PageVersionBlock pageVersionBlock)
    {
        return _dbContext
            .PageVersionBlocks
            .AsNoTracking()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => m.PageVersionId == pageVersionBlock.PageVersionId && m.PageTemplateRegionId == pageVersionBlock.PageTemplateRegionId)
            .OrderBy(m => m.Ordering)
            .Select(m => m.PageVersionBlockId);
    }

    private async Task<PageVersionBlockRenderDetails?> MapAsync(
        PageVersionBlock pageVersionBlock,
        string blockTypeFileName,
        PublishStatusQuery publishStatus,
        IExecutionContext executionContext
        )
    {
        var blockTypeQuery = new GetPageBlockTypeSummaryByIdQuery(pageVersionBlock.PageBlockTypeId);
        var blockType = await _queryExecutor.ExecuteAsync(blockTypeQuery, executionContext);
        EntityNotFoundException.ThrowIfNull(blockType, pageVersionBlock.PageBlockTypeId);

        var displayModel = await _pageVersionBlockModelMapper.MapDisplayModelAsync(
            blockTypeFileName,
            pageVersionBlock,
            publishStatus,
            executionContext
            );

        if (displayModel == null)
        {
            return null;
        }

        var result = new PageVersionBlockRenderDetails
        {
            PageVersionBlockId = pageVersionBlock.PageVersionBlockId,
            BlockType = blockType,
            DisplayModel = displayModel
        };

        result.Template = GetCustomTemplate(pageVersionBlock, blockType);

        return result;
    }

    private IQueryable<PageVersionBlock> QueryBlock(int pageVersionBlockId)
    {
        return _dbContext
            .PageVersionBlocks
            .AsNoTracking()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => m.PageVersionBlockId == pageVersionBlockId);
    }

    private PageBlockTypeTemplateSummary? GetCustomTemplate(PageVersionBlock versionBlock, PageBlockTypeSummary blockType)
    {
        if (!versionBlock.PageBlockTypeTemplateId.HasValue)
        {
            return null;
        }

            // .Templates
            // .FirstOrDefault(t => t.PageBlockTypeTemplateId == versionBlock.PageBlockTypeTemplateId);
        PageBlockTypeTemplateSummary? template = null;

        if (template == null)
        {
            _logger.LogWarning("The page block type template with id {PageBlockTypeTemplateId} could not be found for page version block {PageVersionBlockId}", versionBlock.PageBlockTypeTemplateId, versionBlock.PageVersionBlockId);
        }

        return template;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageVersionBlockRenderDetailsByIdQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
    : IQueryHandler<GetPageVersionEntityMicroSummariesByIdRangeQuery, IReadOnlyDictionary<int, RootEntityMicroSummary>>
    , IPermissionRestrictedQueryHandler<GetPageVersionEntityMicroSummariesByIdRangeQuery, IReadOnlyDictionary<int, RootEntityMicroSummary>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IEntityDefinitionRepository _entityDefinitionRepository;

    public GetPageVersionEntityMicroSummariesByIdRangeQueryHandler(
        CofoundryDbContext dbContext,
        IEntityDefinitionRepository entityDefinitionRepository
        )
    {
        _dbContext = dbContext;
        _entityDefinitionRepository = entityDefinitionRepository;
    }

    public async Task<IReadOnlyDictionary<int, RootEntityMicroSummary>> ExecuteAsync(GetPageVersionEntityMicroSummariesByIdRangeQuery query, IExecutionContext executionContext)
    {
        var definition = _entityDefinitionRepository.GetRequiredByCode(PageEntityDefinition.DefinitionCode);
        var results = await _dbContext
            .PageVersions
            .AsNoTracking()
            .Where(v => query.PageVersionIds.Contains(v.PageVersionId))
            .Select(v => new ChildEntityMicroSummary()
            {
                ChildEntityId = v.PageVersionId,
                RootEntityId = v.PageId,
                RootEntityTitle = v.Title,
                EntityDefinitionCode = definition.EntityDefinitionCode,
                EntityDefinitionName = definition.Name,
                IsPreviousVersion = v.PagePublishStatusQueries.Count == 0 // not draft or latest published version
            })
            .ToDictionaryAsync(e => e.ChildEntityId, e => (RootEntityMicroSummary)e);

        return results;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageVersionEntityMicroSummariesByIdRangeQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Returns a paged collection of versions of a specific page, ordered 
/// historically with the latest/draft version first.
/// </summary>
public class GetPageVersionSummariesByPageIdQueryHandler
    : IQueryHandler<GetPageVersionSummariesByPageIdQuery, PagedQueryResult<PageVersionSummary>>
    , IPermissionRestrictedQueryHandler<GetPageVersionSummariesByPageIdQuery, PagedQueryResult<PageVersionSummary>>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageVersionSummaryMapper _pageVersionSummaryMapper;

    public GetPageVersionSummariesByPageIdQueryHandler(
        CofoundryDbContext dbContext,
        IPageVersionSummaryMapper pageVersionSummaryMapper
        )
    {
        _dbContext = dbContext;
        _pageVersionSummaryMapper = pageVersionSummaryMapper;
    }

    public async Task<PagedQueryResult<PageVersionSummary>> ExecuteAsync(GetPageVersionSummariesByPageIdQuery query, IExecutionContext executionContext)
    {
        var dbVersions = await Query(query.PageId).ToPagedResultAsync(query);
        var versions = _pageVersionSummaryMapper.MapVersions(query.PageId, dbVersions);

        return versions;
    }

    private IQueryable<PageVersion> Query(int id)
    {
        return _dbContext
            .PageVersions
            .AsNoTracking()
            .Include(v => v.Creator)
            .Include(v => v.PageTemplate)
            .Include(v => v.OpenGraphImageAsset)
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == id)
            .OrderByDescending(v => v.WorkFlowStatusId == (int)WorkFlowStatus.Draft).ThenByDescending(v => v.CreateDate);
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPageVersionSummariesByPageIdQuery query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs
```csharp
using System.Collections.ObjectModel;
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Find a role with the specified role code, returning a <see cref="RoleDetails"/> 
/// projection if one is found, otherwise <see langword="null"/>. Roles only
/// have a RoleCode if they have been generated from code rather than the GUI. 
/// For GUI generated roles use <see cref="GetRoleDetailsByIdQuery"/>.
/// </summary>
public class GetRoleDetailsByRoleCodeQueryHandler
    : IQueryHandler<GetRoleDetailsByRoleCodeQuery, RoleDetails?>
    , IPermissionRestrictedQueryHandler<GetRoleDetailsByRoleCodeQuery, RoleDetails?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IInternalRoleRepository _internalRoleRepository;
    private readonly IRoleCache _roleCache;

    public GetRoleDetailsByRoleCodeQueryHandler(
        CofoundryDbContext dbContext,
        IInternalRoleRepository internalRoleRepository,
        IRoleCache roleCache
        )
    {
        _dbContext = dbContext;
        _internalRoleRepository = internalRoleRepository;
        _roleCache = roleCache;
    }

    public async Task<RoleDetails?> ExecuteAsync(GetRoleDetailsByRoleCodeQuery query, IExecutionContext executionContext)
    {
        var roleCodeLookup = await _roleCache.GetOrAddRoleCodeLookupAsync(async () =>
        {
            var roleCodes = await GetRoleCodesAsync();

            return new ReadOnlyDictionary<string, int>(roleCodes);
        });

        var id = roleCodeLookup.GetValueOrDefault(query.RoleCode);
        if (id <= 0)
        {
            return null;
        }

        return await _internalRoleRepository.GetByIdAsync(id);
    }

    private Task<Dictionary<string, int>> GetRoleCodesAsync()
    {
        return _dbContext
            .Roles
            .AsNoTracking()
            .Where(r => r.RoleCode != null)
            .ToDictionaryAsync(r => r.RoleCode!, r => r.RoleId);
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetRoleDetailsByRoleCodeQuery query)
    {
        yield return new RoleReadPermission();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdateCurrentUserCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandQuery<UpdateCurrentUserCommand>, UpdateCurrentUserCommand?>
    , IIgnorePermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;

    public GetUpdateCurrentUserCommandByIdQueryHandler(
        CofoundryDbContext dbContext
        )
    {
        _dbContext = dbContext;
    }

    public async Task<UpdateCurrentUserCommand?> ExecuteAsync(GetPatchableCommandQuery<UpdateCurrentUserCommand> query, IExecutionContext executionContext)
    {
        if (!executionContext.UserContext.UserId.HasValue)
        {
            return null;
        }

            // .Users
            // .AsNoTracking()
            // .FilterCanSignIn()
            // .FilterById(executionContext.UserContext.UserId.Value)
        var userId = executionContext.UserContext.UserId.Value;
        var user = await _dbContext
            .Users
            .AsNoTracking()
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UserId == userId)
            .Select(u => new UpdateCurrentUserCommand()
            {
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName
            })
            .SingleOrDefaultAsync();

        return user;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandByIdQuery<UpdatePageAccessRuleSetCommand>, UpdatePageAccessRuleSetCommand?>
    , IPermissionRestrictedQueryHandler<GetPatchableCommandByIdQuery<UpdatePageAccessRuleSetCommand>, UpdatePageAccessRuleSetCommand?>
{
    private readonly CofoundryDbContext _dbContext;

    public GetUpdatePageAccessRuleSetCommandByIdQueryHandler(
        CofoundryDbContext dbContext
        )
    {
        _dbContext = dbContext;
    }

    public async Task<UpdatePageAccessRuleSetCommand?> ExecuteAsync(GetPatchableCommandByIdQuery<UpdatePageAccessRuleSetCommand> query, IExecutionContext executionContext)
    {
        var dbPage = await _dbContext
            .Pages
            .AsNoTracking()
            .Include(r => r.AccessRules)
            .Where(i => i.PageId == query.Id)
            .SingleOrDefaultAsync();

        if (dbPage == null)
        {
            return null;
        }

        var violationAction = EnumParser.ParseOrNull<AccessRuleViolationAction>(dbPage.AccessRuleViolationActionId);
        if (!violationAction.HasValue)
        {
            throw new InvalidOperationException($"{nameof(AccessRuleViolationAction)} of value {dbPage.AccessRuleViolationActionId} could not be parsed on a page with an id of {dbPage.PageId}.");
        }

        var command = new UpdatePageAccessRuleSetCommand()
        {
            PageId = dbPage.PageId,
            UserAreaCodeForSignInRedirect = dbPage.UserAreaCodeForSignInRedirect,
            ViolationAction = violationAction.Value
        };

        command.AccessRules = dbPage
            .AccessRules
            .Select(r => new UpdatePageAccessRuleSetCommand.AddOrUpdatePageAccessRuleCommand()
            {
                PageAccessRuleId = r.PageAccessRuleId,
                UserAreaCode = r.UserAreaCode,
                RoleId = r.RoleId
            })
            .ToArray();

        return command;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPatchableCommandByIdQuery<UpdatePageAccessRuleSetCommand> query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdatePageCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandByIdQuery<UpdatePageCommand>, UpdatePageCommand?>
    , IPermissionRestrictedQueryHandler<GetPatchableCommandByIdQuery<UpdatePageCommand>, UpdatePageCommand?>
{
    private readonly CofoundryDbContext _dbContext;

    public GetUpdatePageCommandByIdQueryHandler(
        CofoundryDbContext dbContext
        )
    {
        _dbContext = dbContext;
    }

    public async Task<UpdatePageCommand?> ExecuteAsync(GetPatchableCommandByIdQuery<UpdatePageCommand> query, IExecutionContext executionContext)
    {
        var dbResult = await _dbContext
            .Pages
            .AsNoTracking()
            .Include(p => p.PageTags)
            .ThenInclude(t => t.Tag)
            .Where(i => i.PageId == query.Id)
            .SingleOrDefaultAsync();

        if (dbResult == null)
        {
            return null;
        }

        var command = new UpdatePageCommand()
        {
            PageId = dbResult.PageId,
            Tags = dbResult
                .PageTags
                .Select(t => t.Tag.TagText)
                .OrderBy(t => t)
                .ToArray()
        };

        return command;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPatchableCommandByIdQuery<UpdatePageCommand> query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandByIdQuery<UpdatePageDirectoryAccessRuleSetCommand>, UpdatePageDirectoryAccessRuleSetCommand?>
    , IPermissionRestrictedQueryHandler<GetPatchableCommandByIdQuery<UpdatePageDirectoryAccessRuleSetCommand>, UpdatePageDirectoryAccessRuleSetCommand?>
{
    private readonly CofoundryDbContext _dbContext;

    public GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler(
        CofoundryDbContext dbContext
        )
    {
        _dbContext = dbContext;
    }

    public async Task<UpdatePageDirectoryAccessRuleSetCommand?> ExecuteAsync(GetPatchableCommandByIdQuery<UpdatePageDirectoryAccessRuleSetCommand> query, IExecutionContext executionContext)
    {
        var dbPageDirectory = await _dbContext
            .PageDirectories
            .AsNoTracking()
            .Include(r => r.AccessRules)
            .Where(i => i.PageDirectoryId == query.Id)
            .SingleOrDefaultAsync();

        if (dbPageDirectory == null)
        {
            return null;
        }

        var violationAction = EnumParser.ParseOrNull<AccessRuleViolationAction>(dbPageDirectory.AccessRuleViolationActionId);
        if (!violationAction.HasValue)
        {
            throw new InvalidOperationException($"{nameof(AccessRuleViolationAction)} of value {dbPageDirectory.AccessRuleViolationActionId} could not be parsed on a page directory with an id of {dbPageDirectory.PageDirectoryId}.");
        }

        var command = new UpdatePageDirectoryAccessRuleSetCommand()
        {
            PageDirectoryId = dbPageDirectory.PageDirectoryId,
            UserAreaCodeForSignInRedirect = dbPageDirectory.UserAreaCodeForSignInRedirect,
            ViolationAction = violationAction.Value
        };

        command.AccessRules = dbPageDirectory
            .AccessRules
            .Select(r => new UpdatePageDirectoryAccessRuleSetCommand.AddOrUpdatePageDirectoryAccessRuleCommand()
            {
                PageDirectoryAccessRuleId = r.PageDirectoryAccessRuleId,
                UserAreaCode = r.UserAreaCode,
                RoleId = r.RoleId
            })
            .ToArray();

        return command;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPatchableCommandByIdQuery<UpdatePageDirectoryAccessRuleSetCommand> query)
    {
        yield return new PageDirectoryReadPermission();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdatePageDirectoryCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandByIdQuery<UpdatePageDirectoryCommand>, UpdatePageDirectoryCommand?>
    , IPermissionRestrictedQueryHandler<GetPatchableCommandByIdQuery<UpdatePageDirectoryCommand>, UpdatePageDirectoryCommand?>
{
    private readonly CofoundryDbContext _dbContext;

    public GetUpdatePageDirectoryCommandByIdQueryHandler(
        CofoundryDbContext dbContext
        )
    {
        _dbContext = dbContext;
    }

    public async Task<UpdatePageDirectoryCommand?> ExecuteAsync(GetPatchableCommandByIdQuery<UpdatePageDirectoryCommand> query, IExecutionContext executionContext)
    {
        var dbResult = await _dbContext
            .PageDirectories
            .AsNoTracking()
            .Where(i => i.PageDirectoryId == query.Id)
            .SingleOrDefaultAsync();

        EntityNotFoundException.ThrowIfNull(dbResult, query.Id);

        if (!dbResult.ParentPageDirectoryId.HasValue)
        {
            throw new NotPermittedException("The root directory cannot be updated.");
        }

        var command = new UpdatePageDirectoryCommand()
        {
            Name = dbResult.Name,
            PageDirectoryId = dbResult.PageDirectoryId
        };

        return command;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPatchableCommandByIdQuery<UpdatePageDirectoryCommand> query)
    {
        yield return new PageDirectoryReadPermission();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandByIdQuery<UpdatePageDraftVersionCommand>, UpdatePageDraftVersionCommand?>
    , IPermissionRestrictedQueryHandler<GetPatchableCommandByIdQuery<UpdatePageDraftVersionCommand>, UpdatePageDraftVersionCommand?>
{
    private readonly CofoundryDbContext _dbContext;

    public GetUpdatePageDraftVersionCommandByIdQueryHandler(
        CofoundryDbContext dbContext
        )
    {
        _dbContext = dbContext;
    }

    public async Task<UpdatePageDraftVersionCommand?> ExecuteAsync(GetPatchableCommandByIdQuery<UpdatePageDraftVersionCommand> query, IExecutionContext executionContext)
    {
        var draft = (int)WorkFlowStatus.Draft;
        var command = await _dbContext
            .PageVersions
            .AsNoTracking()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == query.Id)
            .Where(p => p.WorkFlowStatusId == draft)
            .Select(v => new UpdatePageDraftVersionCommand
            {
                MetaDescription = v.MetaDescription,
                OpenGraphDescription = v.OpenGraphDescription,
                OpenGraphImageId = v.OpenGraphImageId,
                OpenGraphTitle = v.OpenGraphTitle,
                PageId = v.PageId,
                ShowInSiteMap = !v.ExcludeFromSitemap,
                Title = v.Title
            })
            .SingleOrDefaultAsync();

        return command;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPatchableCommandByIdQuery<UpdatePageDraftVersionCommand> query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandByIdQuery<UpdatePageVersionBlockCommand>, UpdatePageVersionBlockCommand?>
    , IPermissionRestrictedQueryHandler<GetPatchableCommandByIdQuery<UpdatePageVersionBlockCommand>, UpdatePageVersionBlockCommand?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPageVersionBlockModelMapper _pageVersionBlockModelMapper;

    public GetUpdatePageVersionBlockCommandByIdQueryHandler(
        CofoundryDbContext dbContext,
        IPageVersionBlockModelMapper pageVersionBlockModelMapper
        )
    {
        _dbContext = dbContext;
        _pageVersionBlockModelMapper = pageVersionBlockModelMapper;
    }

    public async Task<UpdatePageVersionBlockCommand?> ExecuteAsync(GetPatchableCommandByIdQuery<UpdatePageVersionBlockCommand> query, IExecutionContext executionContext)
    {
        var dbResult = await _dbContext
            .PageVersionBlocks
            .AsNoTracking()
            .Where(b => b.PageVersionBlockId == query.Id)
            .Select(b => new
            {
                PageBlock = b,
                BlockTypeFileName = b.PageBlockType.FileName
            })
            .SingleOrDefaultAsync();

        if (dbResult == null)
        {
            return null;
        }

        var result = Map(dbResult.PageBlock, dbResult.BlockTypeFileName);
        return result;
    }

    private UpdatePageVersionBlockCommand Map(PageVersionBlock pageVersionBlock, string blockTypeFileName)
    {
        var result = new UpdatePageVersionBlockCommand()
        {
            PageBlockTypeId = pageVersionBlock.PageBlockTypeId,
            PageBlockTypeTemplateId = pageVersionBlock.PageBlockTypeTemplateId,
            PageVersionBlockId = pageVersionBlock.PageVersionBlockId
        };

        result.DataModel = _pageVersionBlockModelMapper.MapDataModel(blockTypeFileName, pageVersionBlock);

        return result;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetPatchableCommandByIdQuery<UpdatePageVersionBlockCommand> query)
    {
        yield return new PageReadPermission();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

public class GetUpdateUserCommandByIdQueryHandler
    : IQueryHandler<GetPatchableCommandByIdQuery<UpdateUserCommand>, UpdateUserCommand?>
    , ISignedInPermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPermissionValidationService _permissionValidationService;
    private readonly IUserAreaDefinitionRepository _userAreaDefinitionRepository;

    public GetUpdateUserCommandByIdQueryHandler(
        CofoundryDbContext dbContext,
        IPermissionValidationService permissionValidationService,
        IUserAreaDefinitionRepository userAreaDefinitionRepository
        )
    {
        _dbContext = dbContext;
        _permissionValidationService = permissionValidationService;
        _userAreaDefinitionRepository = userAreaDefinitionRepository;
    }

    public async Task<UpdateUserCommand?> ExecuteAsync(GetPatchableCommandByIdQuery<UpdateUserCommand> query, IExecutionContext executionContext)
    {
        var dbUser = await _dbContext
            .Users
            .AsNoTracking()
            .Where(u => u.DeletedDate == null)
            .Where(u => !u.IsSystemAccount)
            .Where(u => u.UserId == query.Id)
            .SingleOrDefaultAsync();

        if (dbUser == null)
        {
            return null;
        }

        if (dbUser.UserAreaCode == CofoundryAdminUserArea.Code)
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<CofoundryUserReadPermission>(query.Id, executionContext.UserContext);
        }
        else
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<NonCofoundryUserReadPermission>(query.Id, executionContext.UserContext);
        }

        var userArea = _userAreaDefinitionRepository.GetRequiredByCode(dbUser.UserAreaCode);

        var user = new UpdateUserCommand()
        {
            Email = dbUser.Email,
            FirstName = dbUser.FirstName,
            LastName = dbUser.LastName,
            RequirePasswordChange = dbUser.RequirePasswordChange,
            RoleId = dbUser.RoleId,
            UserId = dbUser.UserId,
            IsAccountVerified = dbUser.AccountVerifiedDate.HasValue,
            IsActive = !dbUser.DeactivatedDate.HasValue
        };

        if (!userArea.UseEmailAsUsername)
        {
            user.Username = dbUser.Username;
        }

        return user;
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Finds a user by a database id returning a UserDetails object if it 
/// is found, otherwise null.
/// </summary>
public class GetUserDetailsByIdQueryHandler
    : IQueryHandler<GetUserDetailsByIdQuery, UserDetails?>
    , IIgnorePermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPermissionValidationService _permissionValidationService;
    private readonly IUserDetailsMapper _userDetailsMapper;

    public GetUserDetailsByIdQueryHandler(
        CofoundryDbContext dbContext,
        IPermissionValidationService permissionValidationService,
        IUserDetailsMapper userDetailsMapper
        )
    {
        _dbContext = dbContext;
        _permissionValidationService = permissionValidationService;
        _userDetailsMapper = userDetailsMapper;
    }

    public async Task<UserDetails?> ExecuteAsync(GetUserDetailsByIdQuery query, IExecutionContext executionContext)
    {
        var dbUser = await _dbContext
            .Users
            .AsNoTracking()
            .Include(u => u.Creator)
            .Include(u => u.Role)
            .Where(u => u.UserId == query.UserId)
            .SingleOrDefaultAsync();

        var user = _userDetailsMapper.Map(dbUser);

        if (user != null && user.UserArea.UserAreaCode == CofoundryAdminUserArea.Code)
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<CofoundryUserReadPermission>(query.UserId, executionContext.UserContext);
        }
        else if (user != null)
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<NonCofoundryUserReadPermission>(query.UserId, executionContext.UserContext);
        }

        return user;
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Finds a user with a specific email address returning <see langword="null"/> 
/// if the user could not be found. Note that if the user area does not use email 
/// addresses as the username then the email field is optional and may be empty.
/// </summary>
public class GetUserMicroSummaryByEmailQueryHandler
    : IQueryHandler<GetUserMicroSummaryByEmailQuery, UserMicroSummary?>
    , IPermissionRestrictedQueryHandler<GetUserMicroSummaryByEmailQuery, UserMicroSummary?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IUserMicroSummaryMapper _userMicroSummaryMapper;
    private readonly IUserDataFormatter _userDataFormatter;

    public GetUserMicroSummaryByEmailQueryHandler(
        CofoundryDbContext dbContext,
        IUserMicroSummaryMapper userMicroSummaryMapper,
        IUserDataFormatter userDataFormatter
        )
    {
        _dbContext = dbContext;
        _userMicroSummaryMapper = userMicroSummaryMapper;
        _userDataFormatter = userDataFormatter;
    }

    public async Task<UserMicroSummary?> ExecuteAsync(GetUserMicroSummaryByEmailQuery query, IExecutionContext executionContext)
    {
        if (string.IsNullOrWhiteSpace(query.Email))
        {
            return null;
        }

        var email = _userDataFormatter.NormalizeEmail(query.UserAreaCode, query.Email);
        if (email == null)
        {
            return null;
        }

        var dbResult = await _dbContext
            .Users
            .AsNoTracking()
            .Where(u => u.UserAreaCode == query.UserAreaCode)
            .Where(u => u.Email == email)
            .SingleOrDefaultAsync();

        var user = _userMicroSummaryMapper.Map(dbResult);

        return user;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetUserMicroSummaryByEmailQuery query)
    {
        if (query.UserAreaCode == CofoundryAdminUserArea.Code)
        {
            yield return new CofoundryUserReadPermission();
        }
        else
        {
            yield return new NonCofoundryUserReadPermission();
        }
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Finds a user by a database id returning a UserMicroSummary object if it 
/// is found, otherwise null.
/// </summary>
public class GetUserMicroSummaryByIdQueryHandler
    : IQueryHandler<GetUserMicroSummaryByIdQuery, UserMicroSummary?>
    , IIgnorePermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPermissionValidationService _permissionValidationService;
    private readonly IUserMicroSummaryMapper _userMicroSummaryMapper;

    public GetUserMicroSummaryByIdQueryHandler(
        CofoundryDbContext dbContext,
        IPermissionValidationService permissionValidationService,
        IUserMicroSummaryMapper userMicroSummaryMapper
        )
    {
        _dbContext = dbContext;
        _permissionValidationService = permissionValidationService;
        _userMicroSummaryMapper = userMicroSummaryMapper;
    }

    public async Task<UserMicroSummary?> ExecuteAsync(GetUserMicroSummaryByIdQuery query, IExecutionContext executionContext)
    {
        var dbResult = await Query(query).SingleOrDefaultAsync();
        var user = _userMicroSummaryMapper.Map(dbResult);

        ValidatePermission(query, executionContext, user);

        return user;
    }

    private IQueryable<User> Query(GetUserMicroSummaryByIdQuery query)
    {
        return _dbContext
            .Users
            .AsNoTracking()
            .Where(u => u.UserId == query.UserId);
    }

    private void ValidatePermission(GetUserMicroSummaryByIdQuery query, IExecutionContext executionContext, UserMicroSummary? user)
    {
        if (user == null)
        {
            return;
        }

        if (user.UserArea.UserAreaCode == CofoundryAdminUserArea.Code)
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<CofoundryUserReadPermission>(query.UserId, executionContext.UserContext);
        }
        else
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<NonCofoundryUserReadPermission>(query.UserId, executionContext.UserContext);
        }
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Finds a user with a specific username, returning <see langword="null"/> if the 
/// user could not be found. A user always has a username, however it may just
/// be a copy of the email address if the <see cref="IUserAreaDefinition.UseEmailAsUsername"/>
/// setting is set to true.
/// </summary>
public class GetUserMicroSummaryByUsernameQueryHandler
    : IQueryHandler<GetUserMicroSummaryByUsernameQuery, UserMicroSummary?>
    , IPermissionRestrictedQueryHandler<GetUserMicroSummaryByUsernameQuery, UserMicroSummary?>
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IUserMicroSummaryMapper _userMicroSummaryMapper;
    private readonly IUserDataFormatter _userDataFormatter;

    public GetUserMicroSummaryByUsernameQueryHandler(
        CofoundryDbContext dbContext,
        IUserMicroSummaryMapper userMicroSummaryMapper,
        IUserDataFormatter userDataFormatter
        )
    {
        _dbContext = dbContext;
        _userMicroSummaryMapper = userMicroSummaryMapper;
        _userDataFormatter = userDataFormatter;
    }

    public async Task<UserMicroSummary?> ExecuteAsync(GetUserMicroSummaryByUsernameQuery query, IExecutionContext executionContext)
    {
        if (string.IsNullOrWhiteSpace(query.Username))
        {
            return null;
        }

        var uniqueUsername = _userDataFormatter.UniquifyUsername(query.UserAreaCode, query.Username);
        if (uniqueUsername == null)
        {
            return null;
        }

        var dbResult = await _dbContext
            .Users
            .AsNoTracking()
            .Where(u => u.UserAreaCode == query.UserAreaCode)
            .Where(u => u.UniqueUsername == uniqueUsername)
            .SingleOrDefaultAsync();

        var user = _userMicroSummaryMapper.Map(dbResult);

        return user;
    }

    public IEnumerable<IPermissionApplication> GetPermissions(GetUserMicroSummaryByUsernameQuery query)
    {
        if (query.UserAreaCode == CofoundryAdminUserArea.Code)
        {
            yield return new CofoundryUserReadPermission();
        }
        else
        {
            yield return new NonCofoundryUserReadPermission();
        }
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Finds a user by a database id returning a <see cref="UserSummary"/> projection 
/// if it is found, otherwise <see langword="null"/>.
/// </summary>
public class GetUserSummaryByIdQueryHandler
    : IQueryHandler<GetUserSummaryByIdQuery, UserSummary?>
    , IIgnorePermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IPermissionValidationService _permissionValidationService;
    private readonly IUserSummaryMapper _userSummaryMapper;

    public GetUserSummaryByIdQueryHandler(
        CofoundryDbContext dbContext,
        IPermissionValidationService permissionValidationService,
        IUserSummaryMapper userSummaryMapper
        )
    {
        _dbContext = dbContext;
        _permissionValidationService = permissionValidationService;
        _userSummaryMapper = userSummaryMapper;
    }

    public async Task<UserSummary?> ExecuteAsync(GetUserSummaryByIdQuery query, IExecutionContext executionContext)
    {
        var dbResult = await _dbContext
            .Users
            .AsNoTracking()
            .Include(u => u.Role).Include(u => u.Creator)
            .Where(u => u.UserId == query.UserId)
            .SingleOrDefaultAsync();
        var user = _userSummaryMapper.Map(dbResult);

        ValidatePermission(query, executionContext, user);

        return user;
    }

    private void ValidatePermission(GetUserSummaryByIdQuery query, IExecutionContext executionContext, UserSummary? user)
    {
        if (user == null)
        {
            return;
        }

        if (user.UserArea.UserAreaCode == CofoundryAdminUserArea.Code)
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<CofoundryUserReadPermission>(query.UserId, executionContext.UserContext);
        }
        else
        {
            _permissionValidationService.EnforceCurrentUserOrHasPermission<NonCofoundryUserReadPermission>(query.UserId, executionContext.UserContext);
        }
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs
```csharp
using Cofoundry.Domain.Data;

namespace Cofoundry.Domain.Internal;

/// <summary>
/// Determines if an email-based account recovery request is valid. The result is returned as a 
/// <see cref="ValidationQueryResult"/> which describes any errors that have occurred.
/// </summary>
public class ValidateUserAccountVerificationByEmailQueryHandler
    : IQueryHandler<ValidateUserAccountVerificationByEmailQuery, AuthorizedTaskTokenValidationResult>
    , IIgnorePermissionCheckHandler
{
    private readonly CofoundryDbContext _dbContext;
    private readonly IDomainRepository _domainRepository;
    private readonly IUserAreaDefinitionRepository _userAreaDefinitionRepository;

    public ValidateUserAccountVerificationByEmailQueryHandler(
        CofoundryDbContext dbContext,
        IDomainRepository domainRepository,
        IUserAreaDefinitionRepository userAreaDefinitionRepository
        )
    {
        _dbContext = dbContext;
        _domainRepository = domainRepository;
        _userAreaDefinitionRepository = userAreaDefinitionRepository;
    }

    public async Task<AuthorizedTaskTokenValidationResult> ExecuteAsync(ValidateUserAccountVerificationByEmailQuery query, IExecutionContext executionContext)
    {
        var tokenResult = await _domainRepository
            .WithContext(executionContext)
            .ExecuteQueryAsync(new ValidateAuthorizedTaskTokenQuery()
            {
                AuthorizedTaskTypeCode = UserAccountVerificationAuthorizedTaskType.Code,
                Token = query.Token,
            });

        await RunAdditionalValidationAsync(query, tokenResult);

        var result = MapResult(tokenResult);

        return result;
    }

    private async Task RunAdditionalValidationAsync(ValidateUserAccountVerificationByEmailQuery query, AuthorizedTaskTokenValidationResult? tokenResult)
    {
        if (tokenResult == null)
        {
            throw new InvalidUserAccountVerificationRequestException(query, $"{nameof(ValidateAuthorizedTaskTokenQuery)} should never return null.");
        }

        if (!tokenResult.IsSuccess)
        {
            return;
        }

        if (tokenResult.Data.UserAreaCode != query.UserAreaCode)
        {
            throw new InvalidUserAccountVerificationRequestException(query, "Request received through an invalid route (incorrect user area)");
        }

            // .Users
            // .AsNoTracking()
            // .FilterById(tokenResult.Data.UserId)
            // .Select(u => u.Email)
            // .SingleOrDefaultAsync();
        var userId = tokenResult.Data.UserId;
        var email = await _dbContext
            .Users
            .AsNoTracking()
            .Where(u => u.UserId == userId)
            .Select(u => u.Email)
            .SingleOrDefaultAsync();

        if (email != tokenResult.Data.TaskData)
        {
            tokenResult.UpdateError(UserValidationErrors.AccountVerification.RequestValidation.EmailMismatch.Create());
        }
    }

    private static AuthorizedTaskTokenValidationResult MapResult(AuthorizedTaskTokenValidationResult tokenResult)
    {
        if (tokenResult.IsSuccess)
        {
            return tokenResult;
        }

        // Map the generic errors to more specific account verification errors
        var mappedError = UserValidationErrors.AccountVerification.RequestValidation.Map(tokenResult);
        if (mappedError == null)
        {
            throw new InvalidOperationException($"{nameof(mappedError)} should not be null.");
        }

        return new AuthorizedTaskTokenValidationResult(mappedError);
    }
}
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `JavaEntity`, `JavaQuery`, `JpqlQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.
````

## The answer that was given

````markdown
FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(RolePermissionKey.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id
    private int RoleId;
    @Id
    private int PermissionId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @ManyToOne @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class RolePermissionKey implements java.io.Serializable {
    public int RoleId;
    public int PermissionId;

    public RolePermissionKey() { }
    public RolePermissionKey(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }

    @Override
    public boolean equals(Object o) { return o instanceof RolePermissionKey k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(RoleId, PermissionId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;
    private Integer ParentLocaleId;
    @ManyToOne @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName;
    private int WidthInPixels;
    private int HeightInPixels;
    private String FileExtension;
    private long FileSizeInBytes;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private String Title;
    private LocalDateTime FileUpdateDate;
    private String FileNameOnDisk;
    private String VerificationToken;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemKey.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int ImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class ImageAssetGroupItemKey implements java.io.Serializable {
    public int ImageAssetId;
    public int ImageAssetGroupId;

    public ImageAssetGroupItemKey() { }
    public ImageAssetGroupItemKey(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override
    public boolean equals(Object o) { return o instanceof ImageAssetGroupItemKey k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetTagKey.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int TagId;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class ImageAssetTagKey implements java.io.Serializable {
    public int ImageAssetId;
    public int TagId;

    public ImageAssetTagKey() { }
    public ImageAssetTagKey(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }

    @Override
    public boolean equals(Object o) { return o instanceof ImageAssetTagKey k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(ImageAssetId, TagId); }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageId;
    private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    @ManyToOne @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(PageDirectoryClosureKey.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;
    @Id
    private int DescendantPageDirectoryId;
    @ManyToOne @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageDirectoryClosureKey implements java.io.Serializable {
    public int AncestorPageDirectoryId;
    public int DescendantPageDirectoryId;

    public PageDirectoryClosureKey() { }
    public PageDirectoryClosureKey(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) { return o instanceof PageDirectoryClosureKey k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int PageDirectoryId;
    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int Depth;
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;
    private String GroupName;
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    @ManyToOne @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemKey.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int PageGroupId;
    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageGroupItemKey implements java.io.Serializable {
    public int PageId;
    public int PageGroupId;

    public PageGroupItemKey() { }
    public PageGroupItemKey(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }

    @Override
    public boolean equals(Object o) { return o instanceof PageGroupItemKey k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(PageId, PageGroupId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageTagKey.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int TagId;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageTagKey implements java.io.Serializable {
    public int PageId;
    public int TagId;

    public PageTagKey() { }
    public PageTagKey(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }

    @Override
    public boolean equals(Object o) { return o instanceof PageTagKey k && k.PageId == PageId && k.TagId == TagId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(PageId, TagId); }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateId;
    private int PageTypeId;
    private String FileName;
    private String FullPath;
    private String Name;
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    @ManyToOne @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionBlockId;
    private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    private int PageTemplateRegionId;
    @ManyToOne @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;
    private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String SerializedData;
    private int Ordering;
    private Integer PageBlockTypeTemplateId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(PagePublishStatusQueryKey.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PagePublishStatusQueryKey implements java.io.Serializable {
    public int PageId;
    public short PublishStatusQueryId;

    public PagePublishStatusQueryKey() { }
    public PagePublishStatusQueryKey(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override
    public boolean equals(Object o) { return o instanceof PagePublishStatusQueryKey k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
    @Override
    public int hashCode() { return java.util.Objects.hash(PageId, PublishStatusQueryId); }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username;
    private String UniqueUsername;
    private Integer EmailDomainId;
    @ManyToOne @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;
    private String Password;
    private Integer PasswordHashVersion;
    private String SecurityStamp;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime LastSignInDate;
    private LocalDateTime PreviousSignInDate;
    private boolean RequirePasswordChange;
    private int RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUsername() { return Username; }
    public void setUsername(String Username) { this.Username = Username; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
    public String getPassword() { return Password; }
    public void setPassword(String Password) { this.Password = Password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: FindActiveUserByUniqueUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindActiveUserByUniqueUsername {
    public static TypedQuery<User> findActiveUserByUniqueUsername(EntityManager em, String UserAreaCode, String UniqueUsername) {
        return em.createQuery("""
                SELECT u FROM User u
                WHERE u.UserAreaCode = :UserAreaCode
                AND u.IsSystemAccount = FALSE
                AND u.DeletedDate IS NULL
                AND u.DeactivatedDate IS NULL
                AND u.UniqueUsername = :UniqueUsername
                """, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("UniqueUsername", UniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: FindActiveUserByUniqueUsername.jpql | JpqlQuery
```text
SELECT u FROM User u
WHERE u.UserAreaCode = :UserAreaCode
AND u.IsSystemAccount = FALSE
AND u.DeletedDate IS NULL
AND u.DeactivatedDate IS NULL
AND u.UniqueUsername = :UniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("""
                SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
                """, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT b FROM PageBlockType b
                LEFT JOIN FETCH b.PageBlockTemplates
                WHERE b.IsArchived = FALSE
                ORDER BY b.Name
                """, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
SELECT DISTINCT b FROM PageBlockType b
LEFT JOIN FETCH b.PageBlockTemplates
WHERE b.IsArchived = FALSE
ORDER BY b.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d
                LEFT JOIN FETCH d.AccessRules
                LEFT JOIN FETCH d.PageDirectoryLocales
                """, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT g.GroupName, g.PageGroupId, g.ParentGroupId
                FROM PageGroup g
                ORDER BY g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId
FROM PageGroup g
ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g)
                FROM PageGroup g
                ORDER BY g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g)
FROM PageGroup g
ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT t FROM PageTemplate t
                WHERE t.IsArchived = FALSE
                ORDER BY t.FileName
                """, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
SELECT t FROM PageTemplate t
WHERE t.IsArchived = FALSE
ORDER BY t.FileName
```

FILE: GetPageWithAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithAccessRules {
    public static TypedQuery<Page> getPageWithAccessRules(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p
                LEFT JOIN FETCH p.AccessRules
                WHERE p.PageId = :PageId
                """, Page.class)
            .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageWithAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :PageId
```

FILE: GetPageInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> getPageInheritedAccessRules(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT DISTINCT c FROM PageDirectoryClosure c
                LEFT JOIN FETCH c.AncestorPageDirectory a
                LEFT JOIN FETCH a.AccessRules
                LEFT JOIN FETCH a.PageDirectoryPath
                WHERE c.DescendantPageDirectoryId = (SELECT p.PageDirectoryId FROM Page p WHERE p.PageId = :PageId)
                AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
                ORDER BY c.Distance DESC
                """, PageDirectoryClosure.class)
            .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT c FROM PageDirectoryClosure c
LEFT JOIN FETCH c.AncestorPageDirectory a
LEFT JOIN FETCH a.AccessRules
LEFT JOIN FETCH a.PageDirectoryPath
WHERE c.DescendantPageDirectoryId = (SELECT p.PageDirectoryId FROM Page p WHERE p.PageId = :PageId)
AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC
```

FILE: GetLatestPageVersionByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLatestPageVersionByPageId {
    public static TypedQuery<PageVersion> getLatestPageVersionByPageId(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.Creator
                LEFT JOIN FETCH v.PageTemplate
                LEFT JOIN FETCH v.Page p
                LEFT JOIN FETCH p.Creator
                LEFT JOIN FETCH v.OpenGraphImageAsset oga
                LEFT JOIN FETCH oga.Creator
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                         v.CreateDate DESC
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setMaxResults(1);
    }
}
```

FILE: GetLatestPageVersionByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.Creator
LEFT JOIN FETCH v.PageTemplate
LEFT JOIN FETCH v.Page p
LEFT JOIN FETCH p.Creator
LEFT JOIN FETCH v.OpenGraphImageAsset oga
LEFT JOIN FETCH oga.Creator
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetPageDirectoryWithAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryWithAccessRules {
    public static TypedQuery<PageDirectory> getPageDirectoryWithAccessRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d
                LEFT JOIN FETCH d.AccessRules
                WHERE d.PageDirectoryId = :PageDirectoryId
                """, PageDirectory.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryWithAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryInheritedAccessRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("""
                SELECT DISTINCT c FROM PageDirectoryClosure c
                LEFT JOIN FETCH c.AncestorPageDirectory a
                LEFT JOIN FETCH a.AccessRules
                LEFT JOIN FETCH a.PageDirectoryPath
                WHERE c.DescendantPageDirectoryId = :PageDirectoryId
                AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
                AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
                ORDER BY c.Distance DESC
                """, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT c FROM PageDirectoryClosure c
LEFT JOIN FETCH c.AncestorPageDirectory a
LEFT JOIN FETCH a.AccessRules
LEFT JOIN FETCH a.PageDirectoryPath
WHERE c.DescendantPageDirectoryId = :PageDirectoryId
AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryNameRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryNameRange {
    public static Query getPageDirectoryNameRange(EntityManager em, Collection<Integer> PageDirectoryIds) {
        return em.createQuery("""
                SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath)
                FROM PageDirectory d
                WHERE d.PageDirectoryId IN :PageDirectoryIds
                """)
            .setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryNameRange.jpql | JpqlQuery
```text
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath)
FROM PageDirectory d
WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery("""
                SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d)
                FROM PageDirectory d
                """);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```text
SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d)
FROM PageDirectory d
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery("""
                SELECT b FROM PageVersionBlock b
                WHERE b.PageBlockType.IsArchived = FALSE
                AND b.PageVersionId = :PageVersionId
                """, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE
AND b.PageVersionId = :PageVersionId
```

FILE: GetPageVersionSpecificPageRender.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSpecificPageRender {
    public static TypedQuery<PageVersion> getPageVersionSpecificPageRender(EntityManager em, int PageId, Integer PageVersionId) {
        if (PageVersionId == null) {
            throw new IllegalArgumentException("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.Page
                LEFT JOIN FETCH v.OpenGraphImageAsset
                LEFT JOIN FETCH v.PageTemplate
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                AND v.PageVersionId = :PageVersionId
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PageVersionId", PageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageVersionSpecificPageRender.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
LEFT JOIN FETCH v.PageTemplate
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
AND v.PageVersionId = :PageVersionId
```

FILE: GetPageVersionSpecificSummary.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSpecificSummary {
    public static TypedQuery<PageVersion> getPageVersionSpecificSummary(EntityManager em, int PageId, Integer PageVersionId) {
        if (PageVersionId == null) {
            throw new IllegalArgumentException("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.OpenGraphImageAsset
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                AND v.PageVersionId = :PageVersionId
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PageVersionId", PageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageVersionSpecificSummary.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p
                LEFT JOIN FETCH p.AccessRules
                """, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupVersions {
    public static Query getPageRouteLookupVersions(EntityManager em) {
        return em.createQuery("""
                SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
                FROM PageVersion v
                WHERE v.PageTemplate.IsArchived = FALSE
                """);
    }
}
```

FILE: GetPageRouteLookupVersions.jpql | JpqlQuery
```text
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
FROM PageVersion v
WHERE v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageRouteLookupTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupTemplates {
    public static Query getPageRouteLookupTemplates(EntityManager em) {
        return em.createQuery("""
                SELECT t.PageTemplateId,
                CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END,
                CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END
                FROM PageTemplate t
                WHERE t.IsArchived = FALSE
                """);
    }
}
```

FILE: GetPageRouteLookupTemplates.jpql | JpqlQuery
```text
SELECT t.PageTemplateId,
CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END,
CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END
FROM PageTemplate t
WHERE t.IsArchived = FALSE
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery("""
                SELECT r FROM PageAccessRule r
                ORDER BY r.UserAreaCode, r.RoleId
                """, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```text
SELECT r FROM PageAccessRule r
ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetLatestPagesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetLatestPagesByIdRange {
    public static TypedQuery<Page> getLatestPagesByIdRange(EntityManager em, Collection<Integer> PageIds) {
        return em.createQuery("""
                SELECT p FROM PagePublishStatusQuery q
                JOIN q.Page p
                LEFT JOIN FETCH p.Creator
                WHERE q.PublishStatusQueryId = 1
                AND q.PageVersion.PageTemplate.IsArchived = FALSE
                AND q.PageId IN :PageIds
                """, Page.class)
            .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetLatestPagesByIdRange.jpql | JpqlQuery
```text
SELECT p FROM PagePublishStatusQuery q
JOIN q.Page p
LEFT JOIN FETCH p.Creator
WHERE q.PublishStatusQueryId = 1
AND q.PageVersion.PageTemplate.IsArchived = FALSE
AND q.PageId IN :PageIds
```

FILE: GetPageTemplateWithRegions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateWithRegions {
    public static TypedQuery<PageTemplate> getPageTemplateWithRegions(EntityManager em, int PageTemplateId) {
        return em.createQuery("""
                SELECT DISTINCT t FROM PageTemplate t
                LEFT JOIN FETCH t.PageTemplateRegions
                WHERE t.PageTemplateId = :PageTemplateId
                """, PageTemplate.class)
            .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateWithRegions.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockMicroSummariesByIdRange {
    public static Query getPageVersionBlockMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        return em.createQuery("""
                SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title,
                CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = m.PageVersion) THEN TRUE ELSE FALSE END
                FROM PageVersionBlock m
                WHERE m.PageBlockType.IsArchived = FALSE
                AND m.PageVersionBlockId IN :PageVersionBlockIds
                """)
            .setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title,
CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = m.PageVersion) THEN TRUE ELSE FALSE END
FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = FALSE
AND m.PageVersionBlockId IN :PageVersionBlockIds
```

FILE: GetPageVersionBlockWithFileName.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockWithFileName {
    public static Query getPageVersionBlockWithFileName(EntityManager em, int PageVersionBlockId) {
        return em.createQuery("""
                SELECT b, b.PageBlockType.FileName
                FROM PageVersionBlock b
                WHERE b.PageBlockType.IsArchived = FALSE
                AND b.PageVersionBlockId = :PageVersionBlockId
                """)
            .setParameter("PageVersionBlockId", PageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockWithFileName.jpql | JpqlQuery
```text
SELECT b, b.PageBlockType.FileName
FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE
AND b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIds {
    public static TypedQuery<Integer> getOrderedPageVersionBlockIds(EntityManager em, int PageVersionBlockId) {
        return em.createQuery("""
                SELECT m.PageVersionBlockId FROM PageVersionBlock m
                WHERE m.PageBlockType.IsArchived = FALSE
                AND m.PageVersionId = (SELECT b.PageVersionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
                AND m.PageTemplateRegionId = (SELECT b.PageTemplateRegionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
                ORDER BY m.Ordering
                """, Integer.class)
            .setParameter("PageVersionBlockId", PageVersionBlockId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
SELECT m.PageVersionBlockId FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = FALSE
AND m.PageVersionId = (SELECT b.PageVersionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
AND m.PageTemplateRegionId = (SELECT b.PageTemplateRegionId FROM PageVersionBlock b WHERE b.PageVersionBlockId = :PageVersionBlockId)
ORDER BY m.Ordering
```

FILE: GetPageVersionMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionMicroSummariesByIdRange {
    public static Query getPageVersionMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery("""
                SELECT v.PageVersionId, v.PageId, v.Title,
                CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = v) THEN TRUE ELSE FALSE END
                FROM PageVersion v
                WHERE v.PageVersionId IN :PageVersionIds
                """)
            .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT v.PageVersionId, v.PageId, v.Title,
CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.PageVersion = v) THEN TRUE ELSE FALSE END
FROM PageVersion v
WHERE v.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionsByPageId {
    public static TypedQuery<PageVersion> getPageVersionsByPageId(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT v FROM PageVersion v
                LEFT JOIN FETCH v.Creator
                LEFT JOIN FETCH v.PageTemplate
                LEFT JOIN FETCH v.OpenGraphImageAsset
                WHERE v.PageTemplate.IsArchived = FALSE
                AND v.PageId = :PageId
                ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
                """, PageVersion.class)
            .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageVersionsByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.Creator
LEFT JOIN FETCH v.PageTemplate
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE
AND v.PageId = :PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodeLookup.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodeLookup {
    public static Query getRoleCodeLookup(EntityManager em) {
        return em.createQuery("""
                SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
                """);
    }
}
```

FILE: GetRoleCodeLookup.jpql | JpqlQuery
```text
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetCurrentUserCommandData.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetCurrentUserCommandData {
    public static Query getCurrentUserCommandData(EntityManager em, int UserId) {
        return em.createQuery("""
                SELECT u.Email, u.FirstName, u.LastName FROM User u
                WHERE u.IsSystemAccount = FALSE
                AND u.DeletedDate IS NULL
                AND u.DeactivatedDate IS NULL
                AND u.UserId = :UserId
                """)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetCurrentUserCommandData.jpql | JpqlQuery
```text
SELECT u.Email, u.FirstName, u.LastName FROM User u
WHERE u.IsSystemAccount = FALSE
AND u.DeletedDate IS NULL
AND u.DeactivatedDate IS NULL
AND u.UserId = :UserId
```

FILE: GetPageTagsForUpdate.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTagsForUpdate {
    public static TypedQuery<Page> getPageTagsForUpdate(EntityManager em, int PageId) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p
                LEFT JO
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `unreadable` and reached level 0 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- GetPageTagsForUpdate.java(8,31): error: unclosed text block
- GetPageTagsForUpdate.java(10,24): error: reached end of file while parsing

Queries: none is run for this task; the check ends when the framework accepts the mapping.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
