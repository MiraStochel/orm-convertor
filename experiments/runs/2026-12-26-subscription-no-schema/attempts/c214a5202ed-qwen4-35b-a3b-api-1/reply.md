FILE: ClientAttributeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
public class ClientAttributeEntity
{
    [Key]
    [Column("CLIENT_ID", Order = 0)]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity? Client { get; set; }

    [Key]
    [Column("NAME", Order = 1)]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("CLIENT_ID")]
    public string? ClientId { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool AlwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    public string? Secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    public string? RegistrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    public string? ClientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool PublicClient { get; set; }

    [Column("PROTOCOL")]
    public string? Protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool FrontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool FullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    // @ElementCollection on WEB_ORIGINS - see report
    [NotMapped]
    public ICollection<string>? WebOrigins { get; set; }

    // @ElementCollection on REDIRECT_URIS - see report
    [NotMapped]
    public ICollection<string>? RedirectUris { get; set; }

    public ICollection<ClientAttributeEntity>? Attributes { get; set; }

    public ICollection<ProtocolMapperEntity>? ProtocolMappers { get; set; }

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool SurrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    public string? RootUrl { get; set; }

    [Column("BASE_URL")]
    public string? BaseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
    public string? ManagementUrl { get; set; }

    [Column("BEARER_ONLY")]
    public bool BearerOnly { get; set; }

    [Column("CONSENT_REQUIRED")]
    public bool ConsentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED")]
    public bool StandardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED")]
    public bool ImplicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED")]
    public bool DirectAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED")]
    public bool ServiceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT")]
    public int NodeReRegistrationTimeout { get; set; }

    // @ElementCollection on SCOPE_MAPPING - see report
    [NotMapped]
    public ICollection<string>? ScopeMappingIds { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
public class ClientScopeAttributeEntity
{
    [Key]
    [Column("SCOPE_ID", Order = 0)]
    public string ClientScopeId { get; set; } = null!;

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity? ClientScope { get; set; }

    [Key]
    [Column("NAME", Order = 1)]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
public class ClientScopeClientMappingEntity
{
    [Key]
    [Column("SCOPE_ID", Order = 0)]
    public string ClientScopeId { get; set; } = null!;

    [Key]
    [Column("CLIENT_ID", Order = 1)]
    public string ClientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
public class ClientScopeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    public ICollection<ProtocolMapperEntity>? ProtocolMappers { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("PROTOCOL")]
    public string? Protocol { get; set; }

    public ICollection<ClientScopeAttributeEntity>? Attributes { get; set; }

    // @ElementCollection on CLIENT_SCOPE_ROLE_MAPPING - the table is mapped by ClientScopeRoleMappingEntity, see report
    [NotMapped]
    public ICollection<string>? ScopeMappingIds { get; set; }
}
```

FILE: ClientScopeClientMappingIdsByClient.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQueryable<string> clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope) =>
        ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.ClientId == clientId && m.DefaultScope == defaultScope)
            .Select(m => m.ClientScopeId);
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
public class ClientScopeRoleMappingEntity
{
    [Key]
    [Column("SCOPE_ID", Order = 0)]
    public string ClientScopeId { get; set; } = null!;

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity? ClientScope { get; set; }

    [Key]
    [Column("ROLE_ID", Order = 1)]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity? Role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        this.ParentRole = parentRole;
        this.ChildRole = childRole;
    }

    [Key]
    [Column("COMPOSITE", Order = 0)]
    public string ParentRoleId { get; set; } = null!;

    [ForeignKey(nameof(ParentRoleId))]
    public RoleEntity? ParentRole { get; set; }

    [Key]
    [Column("CHILD_ROLE", Order = 1)]
    public string ChildRoleId { get; set; } = null!;

    [ForeignKey(nameof(ChildRoleId))]
    public RoleEntity? ChildRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CREDENTIAL", Schema = "{{schema}}")]
public class CredentialEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("TYPE")]
    public string? Type { get; set; }

    [Column("USER_LABEL")]
    public string? UserLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("USER_ID")]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("SECRET_DATA")]
    public string? SecretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? CredentialData { get; set; }

    [Column("PRIORITY")]
    public int Priority { get; set; }

    [Column("SALT")]
    public byte[]? Salt { get; set; }

    [Column("VERSION")]
    public int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
public class FederatedIdentityEntity
{
    // scalar part of the composite key: USER_ID (the foreign key to USER_ENTITY.ID)
    [Key]
    [Column("USER_ID", Order = 0)]
    public string UserEntityId { get; set; } = null!;

    [ForeignKey(nameof(UserEntityId))]
    public UserEntity? User { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Key]
    [Column("IDENTITY_PROVIDER", Order = 1)]
    public string IdentityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID")]
    public string? UserId { get; set; }

    [Column("FEDERATED_USERNAME")]
    public string? UserName { get; set; }

    [Column("TOKEN")]
    public string? Token { get; set; }
}
```

FILE: FindFederatedIdentityByUser.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId) =>
        ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserEntityId == userId);
}
```

FILE: FindFederatedIdentityByUserAndProvider.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider) =>
        ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserEntityId == userId && link.IdentityProvider == identityProvider);
}
```

FILE: FindUserByFederatedIdentityAndRealm.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId) =>
        ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.UserEntityId == u.Id
                && link.RealmId == realmId
                && link.IdentityProvider == identityProvider
                && link.UserId == userId));
}
```

FILE: GetClientById.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.Id == id && client.RealmId == realm);
}
```

FILE: GetAlwaysDisplayInConsoleClients.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable<string> getAlwaysDisplayInConsoleClients(DbContext ctx, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.AlwaysDisplayInConsole && client.RealmId == realm)
            .OrderBy(client => client.ClientId)
            .Select(client => client.Id);
}
```

FILE: FindClientIdByClientId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientIdByClientIdQuery
{
    public static IQueryable<string> findClientIdByClientId(DbContext ctx, string clientId, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm)
            .Select(client => client.Id);
}
```

FILE: FindClientByClientId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm);
}
```

FILE: GetClientScopeIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetClientScopeIdsQuery
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string realm) =>
        ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.RealmId == realm)
            .Select(scope => scope.Id);
}
```

FILE: GetClientScopesByProtocol.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol) =>
        ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.RealmId == realm && scope.Protocol == protocol);
}
```

FILE: CredentialByUser.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class CredentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId) =>
        ctx.Set<CredentialEntity>()
            .Where(cred => cred.UserId == userId)
            .OrderBy(cred => cred.Priority);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("GROUP_ATTRIBUTE", Schema = "{{schema}}")]
public class GroupAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("GROUP_ID")]
    public string? GroupId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public GroupEntity? Group { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("VALUE")]
    public string? Value { get; set; }
}
```

FILE: GetGroupAttributesByNameAndValue.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value) =>
        ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.Name == name && attr.Value == value);
}
```

FILE: GroupEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
public class GroupEntity
{
    /// <summary>
    /// ID set in the PARENT column to mark the group as top level.
    /// </summary>
    public static string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("PARENT_GROUP")]
    public string? ParentId { get; set; }

    [Column("REALM_ID")]
    public string? Realm { get; set; }

    [Column("TYPE")]
    public int Type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("ORG_ID")]
    public string? OrganizationId { get; set; }

    public ICollection<GroupAttributeEntity>? Attributes { get; set; }
}
```

FILE: GetGroupIdsByParent.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetGroupIdsByParentQuery
{
    public static IQueryable<string> getGroupIdsByParent(DbContext ctx, string realm, string parent) =>
        ctx.Set<GroupEntity>()
            .Where(u => u.Realm == realm && u.Type == 0 && u.ParentId == parent)
            .OrderBy(u => u.Name)
            .Select(u => u.Id);
}
```

FILE: GetChildGroupIdsByParentIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQueryable<string> getChildGroupIdsByParentIds(DbContext ctx, string realm, ICollection<string> parentIds) =>
        ctx.Set<GroupEntity>()
            .Where(g => g.Realm == realm && g.Type == 0 && parentIds.Contains(g.ParentId))
            .Select(g => g.Id);
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
public class GroupRoleMappingEntity
{
    [Key]
    [Column("GROUP_ID", Order = 0)]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity? Group { get; set; }

    [Key]
    [Column("ROLE_ID", Order = 1)]
    public string RoleId { get; set; } = null!;
}
```

FILE: GroupHasRole.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId && m.RoleId == roleId);
}
```

FILE: GroupRoleMappings.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId);
}
```

FILE: GroupRoleMappingIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupRoleMappingIdsQuery
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string groupId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId)
            .Select(m => m.RoleId);
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("PROTOCOL_MAPPER", Schema = "{{schema}}")]
public class ProtocolMapperEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("PROTOCOL")]
    public string? Protocol { get; set; }

    [Column("PROTOCOL_MAPPER_NAME")]
    public string? ProtocolMapper { get; set; }

    [Column("CLIENT_ID")]
    public string? ClientId { get; set; }

    [ForeignKey(nameof(ClientId))]
    public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    public string? ClientScopeId { get; set; }

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity? ClientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ROLE_ATTRIBUTE", Schema = "{{schema}}")]
public class RoleAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("ROLE_ID")]
    public string? RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public RoleEntity? Role { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("VALUE")]
    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
public class RoleEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool ClientRole { get; set; }

    [Column("CLIENT")]
    public string? ClientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
    public string? ClientRealmConstraint { get; set; }

    public ICollection<RoleAttributeEntity>? Attributes { get; set; }
}
```

FILE: GetClientRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .OrderBy(role => role.Name);
}
```

FILE: GetClientRoleIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetClientRoleIdsQuery
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .Select(role => role.Id);
}
```

FILE: GetClientRoleByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client);
}
```

FILE: GetClientRoleIdByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetClientRoleIdByNameQuery
{
    public static IQueryable<string> getClientRoleIdByName(DbContext ctx, string name, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client)
            .Select(role => role.Id);
}
```

FILE: SearchForClientRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class SearchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
}
```

FILE: GetRealmRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.RealmId == realm)
            .OrderBy(role => role.Name);
}
```

FILE: GetRealmRoleIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmRoleIdsQuery
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.RealmId == realm)
            .Select(role => role.Id);
}
```

FILE: GetRealmRoleByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm);
}
```

FILE: GetRealmRoleIdByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmRoleIdByNameQuery
{
    public static IQueryable<string> getRealmRoleIdByName(DbContext ctx, string name, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm)
            .Select(role => role.Id);
}
```

FILE: SearchForRealmRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class SearchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.RealmId == realm
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
}
```

FILE: GetRoleIdsFromIdList.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRoleIdsFromIdListQuery
{
    public static IQueryable<string> getRoleIdsFromIdList(DbContext ctx, string realm, ICollection<string> ids) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
}
```

FILE: GetRoleIdsByNameContainingFromIdList.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, ICollection<string> ids)
    {
        var pattern = "%" + search.ToLowerInvariant() + "%";

        return ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm
                && EF.Functions.Like(role.Name!.ToLower(), pattern)
                && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
    }
}
```

FILE: GetChildRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId) =>
        (from r in ctx.Set<RoleEntity>()
         join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.ChildRoleId
         where c.ParentRoleId == parentRoleId
         select r);
}
```

FILE: GetChildRolesFromParentIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, ICollection<string> parentRoleIds) =>
        (from r in ctx.Set<RoleEntity>()
         join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.ChildRoleId
         where parentRoleIds.Contains(c.ParentRoleId)
         select r).Distinct();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_ATTRIBUTE", Schema = "{{schema}}")]
public class UserAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("USER_ID")]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("VALUE")]
    public string? Value { get; set; }

    [Column("LONG_VALUE_HASH")]
    public byte[]? LongValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
    public byte[]? LongValueHashLowerCase { get; set; }

    [Column("LONG_VALUE")]
    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Key]
    [Column("USER_CONSENT_ID", Order = 0)]
    public string UserConsentId { get; set; } = null!;

    [ForeignKey(nameof(UserConsentId))]
    public UserConsentEntity? UserConsent { get; set; }

    [Key]
    [Column("SCOPE_ID", Order = 1)]
    public string ScopeId { get; set; } = null!;

    [Key]
    [Column("PARAMETER", Order = 2)]
    public string Parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_CONSENT", Schema = "{{schema}}")]
public class UserConsentEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("USER_ID")]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("CLIENT_ID")]
    public string? ClientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? ClientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    public string? ExternalClientId { get; set; }

    public ICollection<UserConsentClientScopeEntity>? GrantedClientScopes { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? LastUpdatedDate { get; set; }
}
```

FILE: UserConsentByUserAndClient.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId && consent.ClientId == clientId);
}
```

FILE: UserConsentByUserAndExternalClient.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId
                && consent.ClientStorageProvider == clientStorageProvider
                && consent.ExternalClientId == externalClientId);
}
```

FILE: UserConsentsByUser.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId);
}
```

FILE: UserEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_ENTITY", Schema = "{{schema}}")]
public class UserEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("USERNAME")]
    public string? Username { get; set; }

    [Column("FIRST_NAME")]
    public string? FirstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    public string? LastName { get; set; }

    [Column("EMAIL")]
    public string? Email { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool EmailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT")]
    public string? EmailConstraint { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    public ICollection<UserAttributeEntity>? Attributes { get; set; }

    public ICollection<UserRequiredActionEntity>? RequiredActions { get; set; }

    public ICollection<CredentialEntity>? Credentials { get; set; }

    public ICollection<FederatedIdentityEntity>? FederatedIdentities { get; set; }

    [Column("FEDERATION_LINK")]
    public string? FederationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    public string? ServiceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }
}
```

FILE: GetRealmUserByUsername.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.Username == username && u.RealmId == realmId);
}
```

FILE: GetRealmUserByEmail.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.Email == email && u.RealmId == realmId);
}
```

FILE: GetRealmUserByLastName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.LastName == lastName && u.RealmId == realmId);
}
```

FILE: GetRealmUserByFirstLastName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
}
```

FILE: GetRealmUserByServiceAccount.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
}
```

FILE: GetRealmUsersByAttributeNameAndValue.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value) =>
        (from u in ctx.Set<UserEntity>()
         join attr in ctx.Set<UserAttributeEntity>() on u.Id equals attr.UserId
         where u.RealmId == realmId && attr.Name == name && attr.Value == value
         select u);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash) =>
        (from u in ctx.Set<UserEntity>()
         join attr in ctx.Set<UserAttributeEntity>() on u.Id equals attr.UserId
         where u.RealmId == realmId && attr.Name == name && attr.LongValueHash == longValueHash
         select u);
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
public class UserGroupMembershipEntity
{
    [Key]
    [Column("USER_ID", Order = 0)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Key]
    [Column("GROUP_ID", Order = 1)]
    public string GroupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    public string? MembershipType { get; set; }
}
```

FILE: UserMemberOf.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.UserId == userId && m.GroupId == groupId);
}
```

FILE: UserGroupMembership.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.UserId == userId);
}
```

FILE: UserCountInGroups.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserCountInGroupsQuery
{
    public static IQueryable<int> userCountInGroups(DbContext ctx, string realmId, ICollection<string> groupIds)
    {
        var groupIdsParameter = string.Join(",", groupIds ?? Array.Empty<string>());

        return ctx.Set<UserGroupMembershipEntity>().SqlQueryRaw<int>(
            "SELECT COUNT(m.USER_ID) AS [Value] FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m INNER JOIN {{schema}}.USER_ENTITY AS u ON m.USER_ID = u.ID WHERE u.REALM_ID = {0} AND m.GROUP_ID IN (SELECT value FROM STRING_SPLIT({1}, ','))",
            realmId,
            groupIdsParameter);
    }
}
```

FILE: userCountInGroups.sql | SqlQuery

```sql
SELECT COUNT(m.USER_ID) AS [Value]
FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
INNER JOIN {{schema}}.USER_ENTITY AS u ON m.USER_ID = u.ID
WHERE u.REALM_ID = {0}
  AND m.GROUP_ID IN (SELECT value FROM STRING_SPLIT({1}, ','))
```

FILE: UserRequiredActionEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
public class UserRequiredActionEntity
{
    [Key]
    [Column("USER_ID", Order = 0)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Key]
    [Column("REQUIRED_ACTION", Order = 1)]
    public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
public class UserRoleMappingEntity
{
    [Key]
    [Column("USER_ID", Order = 0)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Key]
    [Column("ROLE_ID", Order = 1)]
    public string RoleId { get; set; } = null!;
}
```

FILE: UserHasRole.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId && m.RoleId == roleId);
}
```

FILE: UserRoleMappings.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId);
}
```

FILE: UserRoleMappingIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserRoleMappingIdsQuery
{
    public static IQueryable<string> userRoleMappingIds(DbContext ctx, string userId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId)
            .Select(m => m.RoleId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - as delivered through this assistant interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: every file uses the file-scoped namespace 'Shop', as the example in the instructions; the Java package 'org.keycloak.models.jpa.entities' was not carried over into a C# namespace.",
    "Composite keys: I used [Key] on every key property (documented for composite keys in all EF Core versions) plus [Column(..., Order = n)] to keep the key column order of the JPA @IdClass, instead of [PrimaryKey], whose availability I could not confirm; [Key] on several properties is guaranteed to compile.",
    "The nested @IdClass 'Key' classes were dropped: EF Core expresses composite keys directly on the entity, so the classes are redundant (equals/hashCode were dropped for the same reason).",
    "Relationship-mapped composite keys: EF Core needs a scalar property to name the foreign-key column with attributes only, so each @Id @ManyToOne became a scalar key property (ClientId, ClientScopeId, GroupId, UserId, RoleId, ParentRoleId, ChildRoleId, UserConsentId) with [ForeignKey] on the navigation property that keeps its Java name (Client, ClientScope, Group, User, Role, ParentRole, ChildRole, UserConsent). In FederatedIdentityEntity the federated user id keeps the name UserId (column FEDERATED_USER_ID) and the USER_ID key/FK scalar is named UserEntityId, because 'UserId' was already taken.",
    "@ElementCollection mappings (ClientEntity.webOrigins on WEB_ORIGINS, ClientEntity.redirectUris on REDIRECT_URIS, ClientEntity.scopeMappingIds on SCOPE_MAPPING, ClientScopeEntity.scopeMappingIds on CLIENT_SCOPE_ROLE_MAPPING) are marked [NotMapped]: EF Core 10 has no attribute-only primitive-collection mapping to a separate collection table, and no query of the input reads them. CLIENT_SCOPE_ROLE_MAPPING is still mapped, through ClientScopeRoleMappingEntity.",
    "@Nationalized was dropped: EF Core maps string to nvarchar on SQL Server by default.",
    "Column lengths were taken only where the input states one (36 for ids, 2048 for CLIENT_SCOPE_ATTRIBUTES.VALUE); other strings are mapped without [MaxLength], which affects only writes, not the rows a query returns.",
    "The @UniqueConstraint declarations and the Hibernate @BatchSize/@Fetch hints were not translated: they have no effect on the rows a query returns and there is no schema generation in the caller.",
    "Java getter/setter logic was not translated: @PrePersist/@PreUpdate timestamp handling on ClientEntity, the value/longValue switching in UserAttributeEntity, the '#N A#' sentinel handling in UserConsentClientScopeEntity (only the constant NOT_AVAILABLE_PARAM is kept), the clientRealmConstraint side effects in RoleEntity and the emailConstraint default in UserEntity (the property is mapped, left uninitialised), and the MembershipType enum conversion in UserGroupMembershipEntity (MEMBERSHIP_TYPE is mapped as a plain string, the MembershipType type of the input does not exist here). equals/hashCode and ClientEntity.ID_MAX_LENGTH / GroupEntity.TOP_PARENT_ID were kept as plain (static/const) members, which EF Core ignores.",
    "CredentialEntity.version (@Version, int) is mapped as an ordinary int column VERSION; no concurrency token or rowversion was configured, since the caller adds no configuration and the translated code only reads.",
    "credentialByUser's 'exists (select u from UserEntity u where cred.user = u and u.id = :userId)' was translated to the foreign-key comparison CREDENTIAL.USER_ID = @userId, which excludes the same rows as the inner-join subquery.",
    "getRealmUsersByAttributeNameAndValue / getRealmUsersByAttributeNameAndLongValue keep the HQL 'join' as an inner join over USER_ATTRIBUTE (compared on the VALUE column, resp. LONG_VALUE_HASH), so the row multiplicity of the HQL is preserved; getChildRoles and getChildRolesFromParentIds keep the HQL inner join on COMPOSITE_ROLE (the second with DISTINCT).",
    "userCountInGroups is a top-level aggregate: returning it lazily as an IQueryable is impossible with a LINQ aggregate (Count()/Sum() materialise), so it is written with SqlQueryRaw<int> and a companion .sql file. It returns exactly one row, as the HQL does, also when the count is 0. The group-id list is passed as a comma-joined string parameter read with STRING_SPLIT (group ids are UUIDs in this model, so they contain no comma); this assumes the caller passes the ids in that one parameter.",
    "getRoleIdsByNameContainingFromIdList computes the '%search%' pattern on the client with ToLowerInvariant() (the process runs the invariant culture, the Java side used en_US) so that the pattern is a single parameter of LIKE, matching lower(concat('%',:search,'%')).",
    "Collection parameters (':parentIds', ':ids', ':parentRoleIds', ':groupIds') are typed as ICollection<string>, which EF Core translates to an IN list.",
    "I did not use any tool, did not open any link or repository, did not run code, and used no context beyond this message; every table name is written with the schema '{{schema}}'."
  ]
}
```