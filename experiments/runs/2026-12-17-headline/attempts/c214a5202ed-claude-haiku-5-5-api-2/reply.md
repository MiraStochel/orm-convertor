FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    [Key]
    [Column("ID")]
    [MaxLength(ID_MAX_LENGTH)]
    public string id { get; set; } = null!;

    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("CLIENT_ID")] public string? clientId { get; set; }
    [Column("ENABLED")] public bool enabled { get; set; }
    [Column("ALWAYS_DISPLAY_IN_CONSOLE")] public bool alwaysDisplayInConsole { get; set; }
    [Column("SECRET")] public string? secret { get; set; }
    [Column("REGISTRATION_TOKEN")] public string? registrationToken { get; set; }
    [Column("CLIENT_AUTHENTICATOR_TYPE")] public string? clientAuthenticatorType { get; set; }
    [Column("NOT_BEFORE")] public int notBefore { get; set; }
    [Column("PUBLIC_CLIENT")] public bool publicClient { get; set; }
    [Column("PROTOCOL")] public string? protocol { get; set; }
    [Column("FRONTCHANNEL_LOGOUT")] public bool frontchannelLogout { get; set; }
    [Column("FULL_SCOPE_ALLOWED")] public bool fullScopeAllowed { get; set; }
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [Column("SURROGATE_AUTH_REQUIRED")] public bool surrogateAuthRequired { get; set; }
    [Column("ROOT_URL")] public string? rootUrl { get; set; }
    [Column("BASE_URL")] public string? baseUrl { get; set; }
    [Column("MANAGEMENT_URL")] public string? managementUrl { get; set; }
    [Column("BEARER_ONLY")] public bool bearerOnly { get; set; }
    [Column("CONSENT_REQUIRED")] public bool consentRequired { get; set; }
    [Column("STANDARD_FLOW_ENABLED")] public bool standardFlowEnabled { get; set; }
    [Column("IMPLICIT_FLOW_ENABLED")] public bool implicitFlowEnabled { get; set; }
    [Column("DIRECT_ACCESS_GRANTS_ENABLED")] public bool directAccessGrantsEnabled { get; set; }
    [Column("SERVICE_ACCOUNTS_ENABLED")] public bool serviceAccountsEnabled { get; set; }
    [Column("NODE_REREG_TIMEOUT")] public int nodeReRegistrationTimeout { get; set; }

    [InverseProperty("client")]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty("client")]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
}
```

FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("CLIENT_ID", "name")]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")] public string CLIENT_ID { get; set; } = null!;
    [ForeignKey("CLIENT_ID")] public ClientEntity client { get; set; } = null!;
    [Column("NAME")] public string name { get; set; } = null!;
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("SCOPE_ID", "name")]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")] public string SCOPE_ID { get; set; } = null!;
    [ForeignKey("SCOPE_ID")] public ClientScopeEntity clientScope { get; set; } = null!;
    [Column("NAME")] public string name { get; set; } = null!;
    [Column("VALUE")][MaxLength(2048)] public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey("clientScopeId", "clientId")]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")] public string clientScopeId { get; set; } = null!;
    [Column("CLIENT_ID")] public string clientId { get; set; } = null!;
    [Column("DEFAULT_SCOPE")] public bool defaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
public class ClientScopeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("PROTOCOL")] public string? protocol { get; set; }

    [InverseProperty("clientScope")]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty("clientScope")]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("SCOPE_ID", "ROLE_ID")]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")] public string SCOPE_ID { get; set; } = null!;
    [ForeignKey("SCOPE_ID")] public ClientScopeEntity clientScope { get; set; } = null!;
    [Column("ROLE_ID")] public string ROLE_ID { get; set; } = null!;
    [ForeignKey("ROLE_ID")] public RoleEntity role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey("COMPOSITE", "CHILD_ROLE")]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")] public string COMPOSITE { get; set; } = null!;
    [ForeignKey("COMPOSITE")] public RoleEntity parentRole { get; set; } = null!;
    [Column("CHILD_ROLE")] public string CHILD_ROLE { get; set; } = null!;
    [ForeignKey("CHILD_ROLE")] public RoleEntity childRole { get; set; } = null!;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("CREDENTIAL", Schema = "{{schema}}")]
public class CredentialEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("TYPE")] public string? type { get; set; }
    [Column("USER_LABEL")] public string? userLabel { get; set; }
    [Column("CREATED_DATE")] public long? createdDate { get; set; }
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey("USER_ID")] public UserEntity? user { get; set; }
    [Column("SECRET_DATA")] public string? secretData { get; set; }
    [Column("CREDENTIAL_DATA")] public string? credentialData { get; set; }
    [Column("PRIORITY")] public int priority { get; set; }
    [Column("SALT")] public byte[]? salt { get; set; }

    [Column("VERSION")]
    [ConcurrencyCheck]
    public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey("USER_ID", "identityProvider")]
public class FederatedIdentityEntity
{
    [Column("USER_ID")] public string USER_ID { get; set; } = null!;
    [ForeignKey("USER_ID")] public UserEntity user { get; set; } = null!;
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("IDENTITY_PROVIDER")] public string identityProvider { get; set; } = null!;
    [Column("FEDERATED_USER_ID")] public string? userId { get; set; }
    [Column("FEDERATED_USERNAME")] public string? userName { get; set; }
    [Column("TOKEN")] public string? token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("GROUP_ATTRIBUTE", Schema = "{{schema}}")]
public class GroupAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("GROUP_ID")] public string? GROUP_ID { get; set; }
    [ForeignKey("GROUP_ID")] public GroupEntity? group { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("PARENT_GROUP")] public string? parentId { get; set; }
    [Column("REALM_ID")] public string? realm { get; set; }
    [Column("TYPE")] public int type { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }

    // The project's association "organization" (OrganizationEntity) is outside the excerpt and is read as its column.
    [Column("ORG_ID")] public string? organizationId { get; set; }

    [InverseProperty("group")]
    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("GROUP_ID", "roleId")]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")] public string GROUP_ID { get; set; } = null!;
    [ForeignKey("GROUP_ID")] public GroupEntity group { get; set; } = null!;
    [Column("ROLE_ID")] public string roleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("PROTOCOL_MAPPER", Schema = "{{schema}}")]
public class ProtocolMapperEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")] public string? name { get; set; }
    [Column("PROTOCOL")] public string? protocol { get; set; }
    [Column("PROTOCOL_MAPPER_NAME")] public string? protocolMapper { get; set; }

    [Column("CLIENT_ID")] public string? CLIENT_ID { get; set; }
    [ForeignKey("CLIENT_ID")] public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID")] public string? CLIENT_SCOPE_ID { get; set; }
    [ForeignKey("CLIENT_SCOPE_ID")] public ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ROLE_ATTRIBUTE", Schema = "{{schema}}")]
public class RoleAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("ROLE_ID")] public string? ROLE_ID { get; set; }
    [ForeignKey("ROLE_ID")] public RoleEntity? role { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
public class RoleEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("CLIENT_ROLE")] public bool clientRole { get; set; }
    [Column("CLIENT")] public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
    public string? clientRealmConstraint { get; set; }

    [InverseProperty("role")]
    public List<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("USER_ATTRIBUTE", Schema = "{{schema}}")]
public class UserAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey("USER_ID")] public UserEntity? user { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("VALUE")] public string? value { get; set; }
    [Column("LONG_VALUE_HASH")] public byte[]? longValueHash { get; set; }
    [Column("LONG_VALUE_HASH_LOWER_CASE")] public byte[]? longValueHashLowerCase { get; set; }
    [Column("LONG_VALUE")] public string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey("USER_CONSENT_ID", "scopeId", "parameter")]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")] public string USER_CONSENT_ID { get; set; } = null!;
    [ForeignKey("USER_CONSENT_ID")] public UserConsentEntity userConsent { get; set; } = null!;
    [Column("SCOPE_ID")] public string scopeId { get; set; } = null!;
    [Column("PARAMETER")] public string parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("USER_CONSENT", Schema = "{{schema}}")]
public class UserConsentEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey("USER_ID")] public UserEntity? user { get; set; }
    [Column("CLIENT_ID")] public string? clientId { get; set; }
    [Column("CLIENT_STORAGE_PROVIDER")] public string? clientStorageProvider { get; set; }
    [Column("EXTERNAL_CLIENT_ID")] public string? externalClientId { get; set; }

    [InverseProperty("userConsent")]
    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")] public long? createdDate { get; set; }
    [Column("LAST_UPDATED_DATE")] public long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("USER_ENTITY", Schema = "{{schema}}")]
public class UserEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("USERNAME")] public string? username { get; set; }
    [Column("FIRST_NAME")] public string? firstName { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [Column("LAST_NAME")] public string? lastName { get; set; }
    [Column("EMAIL")] public string? email { get; set; }
    [Column("ENABLED")] public bool enabled { get; set; }
    [Column("EMAIL_VERIFIED")] public bool emailVerified { get; set; }
    [Column("EMAIL_CONSTRAINT")] public string? emailConstraint { get; set; }
    [Column("REALM_ID")] public string? realmId { get; set; }

    [InverseProperty("user")]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty("user")]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty("user")]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty("user")]
    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK")] public string? federationLink { get; set; }
    [Column("SERVICE_ACCOUNT_CLIENT_LINK")] public string? serviceAccountClientLink { get; set; }
    [Column("NOT_BEFORE")] public int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey("USER_ID", "groupId")]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")] public string USER_ID { get; set; } = null!;
    [ForeignKey("USER_ID")] public UserEntity user { get; set; } = null!;
    [Column("GROUP_ID")] public string groupId { get; set; } = null!;
    [Column("MEMBERSHIP_TYPE")] public string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey("USER_ID", "action")]
public class UserRequiredActionEntity
{
    [Column("USER_ID")] public string USER_ID { get; set; } = null!;
    [ForeignKey("USER_ID")] public UserEntity user { get; set; } = null!;
    [Column("REQUIRED_ACTION")] public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("USER_ID", "roleId")]
public class UserRoleMappingEntity
{
    [Column("USER_ID")] public string USER_ID { get; set; } = null!;
    [ForeignKey("USER_ID")] public UserEntity user { get; set; } = null!;
    [Column("ROLE_ID")] public string roleId { get; set; } = null!;
}
```

FILE: ClientEntity.getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientEntity_getClientById
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.id == id && client.realmId == realm);
}
```

FILE: ClientEntity.getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientEntity_getAlwaysDisplayInConsoleClients
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole == true && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
}
```

FILE: ClientEntity.findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientEntity_findClientIdByClientId
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
}
```

FILE: ClientEntity.findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientEntity_findClientByClientId
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.clientId == clientId && client.realmId == realm);
}
```

FILE: ClientScopeClientMappingEntity.clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: ClientScopeEntity.getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientScopeEntity_getClientScopeIds
{
    public static IQueryable getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm)
            .Select(scope => scope.id);
}
```

FILE: ClientScopeEntity.getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ClientScopeEntity_getClientScopesByProtocol
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>().Where(S => S.realmId == realm && S.protocol == protocol);
}
```

FILE: CredentialEntity.credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class CredentialEntity_credentialByUser
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        var users = ctx.Set<UserEntity>();
        return ctx.Set<CredentialEntity>()
            .Where(cred => users.Any(u => cred.user == u && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FederatedIdentityEntity_findFederatedIdentityByUser
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>().Where(link => link.USER_ID == userId);
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FederatedIdentityEntity_findFederatedIdentityByUserAndProvider
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
```

FILE: FederatedIdentityEntity.findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FederatedIdentityEntity_findUserByFederatedIdentityAndRealm
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
    {
        var links = ctx.Set<FederatedIdentityEntity>();
        return ctx.Set<UserEntity>()
            .Where(u => links.Any(link => link.USER_ID == u.id
                && link.realmId == realmId
                && link.identityProvider == identityProvider
                && link.userId == userId));
    }
}
```

FILE: GroupAttributeEntity.getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupAttributeEntity_getGroupAttributesByNameAndValue
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>().Where(attr => attr.name == name && attr.value == value);
}
```

FILE: GroupEntity.getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupEntity_getGroupIdsByParent
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
}
```

FILE: GroupEntity.getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupEntity_getChildGroupIdsByParentIds
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
}
```

FILE: GroupRoleMappingEntity.groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupRoleMappingEntity_groupHasRole
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
```

FILE: GroupRoleMappingEntity.groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupRoleMappingEntity_groupRoleMappings
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId);
}
```

FILE: GroupRoleMappingEntity.groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GroupRoleMappingEntity_groupRoleMappingIds
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
}
```

FILE: RoleEntity.getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getClientRoles
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .OrderBy(role => role.name);
}
```

FILE: RoleEntity.getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getClientRoleIds
{
    public static IQueryable getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .Select(role => role.id);
}
```

FILE: RoleEntity.getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getClientRoleByName
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client);
}
```

FILE: RoleEntity.getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getClientRoleIdByName
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client)
            .Select(role => role.id);
}
```

FILE: RoleEntity.searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_searchForClientRoles
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client
                && (EF.Functions.Like(role.name.ToLower(), search)
                    || EF.Functions.Like(role.description.ToLower(), search)))
            .OrderBy(role => role.name);
}
```

FILE: RoleEntity.getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getRealmRoles
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
            .OrderBy(role => role.name);
}
```

FILE: RoleEntity.getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getRealmRoleIds
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: RoleEntity.getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getRealmRoleByName
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
}
```

FILE: RoleEntity.getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getRealmRoleIdByName
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: RoleEntity.searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_searchForRealmRoles
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm
                && (EF.Functions.Like(role.name.ToLower(), search)
                    || EF.Functions.Like(role.description.ToLower(), search)))
            .OrderBy(role => role.name);
}
```

FILE: RoleEntity.getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getRoleIdsFromIdList
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```

FILE: RoleEntity.getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getRoleIdsByNameContainingFromIdList
{
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        // lower(concat('%', :search, '%')) of the source, computed on the client
        string pattern = $"%{search}%".ToLowerInvariant();
        return ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm
                && EF.Functions.Like(role.name.ToLower(), pattern)
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: RoleEntity.getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getChildRoles
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
        => from r in ctx.Set<RoleEntity>()
           join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
           where c.parentRole.id == parentRoleId
           select r;
}
```

FILE: RoleEntity.getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class RoleEntity_getChildRolesFromParentIds
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => (from r in ctx.Set<RoleEntity>()
            join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
            where parentRoleIds.Contains(c.parentRole.id)
            select r).Distinct();
}
```

FILE: UserEntity.getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserEntity_getRealmUserByUsername
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.username == username && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserEntity_getRealmUserByEmail
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.email == email && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserEntity_getRealmUserByLastName
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.lastName == lastName && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserEntity_getRealmUserByFirstLastName
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserEntity_getRealmUserByServiceAccount
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserEntity_getRealmUsersByAttributeNameAndValue
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where u.realmId == realmId && attr.name == name && attr.value == value
           select u;
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserEntity_getRealmUsersByAttributeNameAndLongValue
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where u.realmId == realmId && attr.name == name && attr.longValueHash == longValueHash
           select u;
}
```

FILE: UserConsentEntity.userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserConsentEntity_userConsentByUserAndClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.user!.id == userId && consent.clientId == clientId);
}
```

FILE: UserConsentEntity.userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserConsentEntity_userConsentByUserAndExternalClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.user!.id == userId
                && consent.clientStorageProvider == clientStorageProvider
                && consent.externalClientId == externalClientId);
}
```

FILE: UserConsentEntity.userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserConsentEntity_userConsentsByUser
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.user!.id == userId);
}
```

FILE: UserGroupMembershipEntity.userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserGroupMembershipEntity_userMemberOf
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId && m.groupId == groupId);
}
```

FILE: UserGroupMembershipEntity.userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserGroupMembershipEntity_userGroupMembership
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId);
}
```

FILE: UserGroupMembershipEntity.userCountInGroups.cs | CSharpQuery
```csharp
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserGroupMembershipEntity_userCountInGroups
{
    // Count of the rewritten query, as SQL: a LINQ count would run at once, so the count is a raw query
    // whose group list is passed as a JSON array to OPENJSON.
    public static IQueryable userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
        => ctx.Database.SqlQueryRaw<int>(
            """
            SELECT COUNT(m.[USER_ID]) AS [Value]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
            WHERE u.[REALM_ID] = {0} AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON({1}) AS j)
            """,
            realmId, JsonSerializer.Serialize(groupIds));
}
```

FILE: UserGroupMembershipEntity.userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = {0} AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON({1}) AS j)
```

FILE: UserRoleMappingEntity.userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserRoleMappingEntity_userHasRole
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId && m.roleId == roleId);
}
```

FILE: UserRoleMappingEntity.userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserRoleMappingEntity_userRoleMappings
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId);
}
```

FILE: UserRoleMappingEntity.userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class UserRoleMappingEntity_userRoleMappingIds
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId)
            .Select(m => m.roleId);
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names keep the Java field names in camelCase (e.g. realmId, clientRole), as the rule asks; class names and query names and parameter names are kept as written.",
    "Getters, setters, equals/hashCode, the Key classes of @IdClass, Hibernate-only annotations (@Nationalized, @Access, @Fetch, @BatchSize, @DynamicInsert) and unique constraints are not translated; EF Core keys composite primary keys with [PrimaryKey] on the scalar key properties.",
    "Lifecycle callbacks (@PrePersist/@PreUpdate updateTimestampsOnCreate/updateLastModifiedTimestamp in ClientEntity), the Optional getter of UserConsentClientScopeEntity, the value/longValue logic of UserAttributeEntity and the membership type conversion of UserGroupMembershipEntity are not translated; the mapped columns are kept as properties.",
    "Initializer KeycloakModelUtils.generateId() of UserEntity.emailConstraint is not translated.",
    "Each many-to-one association is mapped with a scalar foreign-key property named after its join column (e.g. USER_ID, GROUP_ID, CLIENT_ID), with the navigation marked [ForeignKey]. The rewritten queries of the input already compare these key columns (USER_ID, GROUP_ID), so they are kept.",
    "Element collections (@ElementCollection Set<String>: webOrigins and redirectUris of ClientEntity, scopeMappingIds of ClientEntity and ClientScopeEntity) are not mapped: attributes alone cannot map a primitive collection to a separate table, and no query reads them. Their tables WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING and the element collection of CLIENT_SCOPE_ROLE_MAPPING for ClientScopeEntity are therefore not mapped by this translation; CLIENT_SCOPE_ROLE_MAPPING itself is mapped by ClientScopeRoleMappingEntity.",
    "Query getAllRedirectUrisOfEnabledClients, which the input's note says is left out, is not translated; the bulk statements the input notes as left out are not translated either.",
    "Nullability: primary-key and key-foreign-key columns are non-null; all other reference-type columns are nullable; primitive Java types map to non-nullable C# types. The actual column nullability was not visible and is assumed.",
    "Lengths: [MaxLength] is set where the Java code gives a length (36 for ids, 2048 for ClientScopeAttributeEntity.value, 36 for clientRealmConstraint); @Nationalized is not expressed as a column type.",
    "CredentialEntity.version (@Version) is mapped with [ConcurrencyCheck] only; EF Core does not increment it.",
    "Collections are mapped as ICollection (RoleEntity.attributes as List) with the inverse navigation given by [InverseProperty] matching the mappedBy of the input.",
    "The rewritten queries keep their input text, expressed in LINQ with the key columns; the navigation comparison cred.user == u in credentialByUser relies on EF Core entity-reference equality translation.",
    "Projections (select of a single id or roleId) return the non-generic IQueryable; the Java parameter order is the order of first appearance in each query.",
    "In getRoleIdsByNameContainingFromIdList the pattern lower(concat('%',:search,'%')) is built on the client with ToLowerInvariant; in searchForClientRoles and searchForRealmRoles the search value is used as the pattern, as the input does.",
    "userCountInGroups cannot be a lazy LINQ count, so it is a raw SQL query (SqlQueryRaw<int>) with the group list passed as a JSON array consumed by OPENJSON (SQL Server 2016 or later); the SQL is given as a SqlQuery file with its text repeated in the C# file. Its COUNT(m.USER_ID) follows the rewritten text of the input.",
    "The class name of each query file is {EntityName}_{queryName}; the file name is {EntityName}.{queryName}.cs (or .sql). Each file is named so that it is unique.",
    "Table names all carry the schema placeholder {{schema}}; table and column names are taken from the input's @Table, @Column and @JoinColumn annotations.",
    "The files were not compiled or run; nullable warnings on navigation paths in query expressions may appear."
  ]
}
```