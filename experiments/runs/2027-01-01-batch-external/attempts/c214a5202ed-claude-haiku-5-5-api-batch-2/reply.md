FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")] public string clientId { get; set; } = null!;
    [ForeignKey(nameof(clientId))] public ClientEntity client { get; set; } = null!;
    [Column("NAME")] public string name { get; set; } = null!;
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    [Key, Column("ID"), MaxLength(ID_MAX_LENGTH)] public string id { get; set; } = null!;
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

    [InverseProperty(nameof(WebOriginEntity.client))]
    public ICollection<WebOriginEntity> webOrigins { get; set; } = new List<WebOriginEntity>();

    [InverseProperty(nameof(RedirectUriEntity.client))]
    public ICollection<RedirectUriEntity> redirectUris { get; set; } = new List<RedirectUriEntity>();

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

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

    [InverseProperty(nameof(ScopeMappingEntity.client))]
    public ICollection<ScopeMappingEntity> scopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")] public string clientScopeId { get; set; } = null!;
    [ForeignKey(nameof(clientScopeId))] public ClientScopeEntity clientScope { get; set; } = null!;
    [Column("NAME")] public string name { get; set; } = null!;
    [Column("VALUE"), MaxLength(2048)] public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(clientId))]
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

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
public class ClientScopeEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("PROTOCOL")] public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    [InverseProperty(nameof(ClientScopeRoleMappingEntity.clientScope))]
    public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(roleId))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")] public string clientScopeId { get; set; } = null!;
    [ForeignKey(nameof(clientScopeId))] public ClientScopeEntity clientScope { get; set; } = null!;
    [Column("ROLE_ID")] public string roleId { get; set; } = null!;
    [ForeignKey(nameof(roleId))] public RoleEntity role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(parentRoleId), nameof(childRoleId))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")] public string parentRoleId { get; set; } = null!;
    [ForeignKey(nameof(parentRoleId))] public RoleEntity parentRole { get; set; } = null!;
    [Column("CHILD_ROLE")] public string childRoleId { get; set; } = null!;
    [ForeignKey(nameof(childRoleId))] public RoleEntity childRole { get; set; } = null!;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CREDENTIAL", Schema = "{{schema}}")]
public class CredentialEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("TYPE")] public string? type { get; set; }
    [Column("USER_LABEL")] public string? userLabel { get; set; }
    [Column("CREATED_DATE")] public long? createdDate { get; set; }
    [Column("USER_ID")] public string? userId { get; set; }
    [ForeignKey(nameof(userId))] public UserEntity? user { get; set; }
    [Column("SECRET_DATA")] public string? secretData { get; set; }
    [Column("CREDENTIAL_DATA")] public string? credentialData { get; set; }
    [Column("PRIORITY")] public int priority { get; set; }
    [Column("SALT")] public byte[]? salt { get; set; }
    [ConcurrencyCheck, Column("VERSION")] public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(userEntityId), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")] public string userEntityId { get; set; } = null!;
    [ForeignKey(nameof(userEntityId))] public UserEntity user { get; set; } = null!;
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

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ATTRIBUTE", Schema = "{{schema}}")]
public class GroupAttributeEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("GROUP_ID")] public string? groupId { get; set; }
    [ForeignKey(nameof(groupId))] public GroupEntity? group { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
public class GroupEntity
{
    /// ID set in the PARENT column to mark the group as top level.
    public static string TOP_PARENT_ID = " ";

    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("PARENT_GROUP")] public string? parentId { get; set; }
    [Column("REALM_ID")] public string? realm { get; set; }
    [Column("TYPE")] public int type { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [Column("ORG_ID")] public string? organizationId { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.group))]
    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")] public string groupId { get; set; } = null!;
    [ForeignKey(nameof(groupId))] public GroupEntity group { get; set; } = null!;
    [Column("ROLE_ID")] public string roleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("PROTOCOL_MAPPER", Schema = "{{schema}}")]
public class ProtocolMapperEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("NAME")] public string? name { get; set; }
    [Column("PROTOCOL")] public string? protocol { get; set; }
    [Column("PROTOCOL_MAPPER_NAME")] public string? protocolMapper { get; set; }
    [Column("CLIENT_ID")] public string? clientId { get; set; }
    [ForeignKey(nameof(clientId))] public ClientEntity? client { get; set; }
    [Column("CLIENT_SCOPE_ID")] public string? clientScopeId { get; set; }
    [ForeignKey(nameof(clientScopeId))] public ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("ROLE_ATTRIBUTE", Schema = "{{schema}}")]
public class RoleAttributeEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("ROLE_ID")] public string? roleId { get; set; }
    [ForeignKey(nameof(roleId))] public RoleEntity? role { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
public class RoleEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("CLIENT_ROLE")] public bool clientRole { get; set; }
    [Column("CLIENT")] public string? clientId { get; set; }
    [Column("CLIENT_REALM_CONSTRAINT"), MaxLength(36)] public string? clientRealmConstraint { get; set; }

    [InverseProperty(nameof(RoleAttributeEntity.role))]
    public List<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ATTRIBUTE", Schema = "{{schema}}")]
public class UserAttributeEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("USER_ID")] public string? userId { get; set; }
    [ForeignKey(nameof(userId))] public UserEntity? user { get; set; }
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

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(userConsentId), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")] public string userConsentId { get; set; } = null!;
    [ForeignKey(nameof(userConsentId))] public UserConsentEntity userConsent { get; set; } = null!;
    [Column("SCOPE_ID")] public string scopeId { get; set; } = null!;
    [Column("PARAMETER")] public string parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT", Schema = "{{schema}}")]
public class UserConsentEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("USER_ID")] public string? userId { get; set; }
    [ForeignKey(nameof(userId))] public UserEntity? user { get; set; }
    [Column("CLIENT_ID")] public string? clientId { get; set; }
    [Column("CLIENT_STORAGE_PROVIDER")] public string? clientStorageProvider { get; set; }
    [Column("EXTERNAL_CLIENT_ID")] public string? externalClientId { get; set; }

    [InverseProperty(nameof(UserConsentClientScopeEntity.userConsent))]
    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")] public long? createdDate { get; set; }
    [Column("LAST_UPDATED_DATE")] public long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ENTITY", Schema = "{{schema}}")]
public class UserEntity
{
    [Key, Column("ID"), MaxLength(36)] public string id { get; set; } = null!;
    [Column("USERNAME")] public string? username { get; set; }
    [Column("FIRST_NAME")] public string? firstName { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [Column("LAST_NAME")] public string? lastName { get; set; }
    [Column("EMAIL")] public string? email { get; set; }
    [Column("ENABLED")] public bool enabled { get; set; }
    [Column("EMAIL_VERIFIED")] public bool emailVerified { get; set; }
    [Column("EMAIL_CONSTRAINT")] public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();
    [Column("REALM_ID")] public string? realmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.user))]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.user))]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.user))]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.user))]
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

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(userId), nameof(groupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")] public string userId { get; set; } = null!;
    [ForeignKey(nameof(userId))] public UserEntity user { get; set; } = null!;
    [Column("GROUP_ID")] public string groupId { get; set; } = null!;
    [Column("MEMBERSHIP_TYPE")] public string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(userId), nameof(action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")] public string userId { get; set; } = null!;
    [ForeignKey(nameof(userId))] public UserEntity user { get; set; } = null!;
    [Column("REQUIRED_ACTION")] public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(userId), nameof(roleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")] public string userId { get; set; } = null!;
    [ForeignKey(nameof(userId))] public UserEntity user { get; set; } = null!;
    [Column("ROLE_ID")] public string roleId { get; set; } = null!;
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

/// Element table of ClientEntity.webOrigins.
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID")] public string clientId { get; set; } = null!;
    [ForeignKey(nameof(clientId))] public ClientEntity client { get; set; } = null!;
    [Column("VALUE")] public string value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

/// Element table of ClientEntity.redirectUris.
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID")] public string clientId { get; set; } = null!;
    [ForeignKey(nameof(clientId))] public ClientEntity client { get; set; } = null!;
    [Column("VALUE")] public string value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

/// Element table of ClientEntity.scopeMappingIds.
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(roleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID")] public string clientId { get; set; } = null!;
    [ForeignKey(nameof(clientId))] public ClientEntity client { get; set; } = null!;
    [Column("ROLE_ID")] public string roleId { get; set; } = null!;
}
```

FILE: ClientEntity_getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_getClientById
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.id == id && client.realmId == realm);
}
```

FILE: ClientEntity_getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_getAlwaysDisplayInConsoleClients
{
    public static IQueryable<string> getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole == true && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
}
```

FILE: ClientEntity_findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_findClientIdByClientId
{
    public static IQueryable<string> findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
}
```

FILE: ClientEntity_findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_findClientByClientId
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm);
}
```

FILE: ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient
{
    public static IQueryable<string> clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: ClientScopeEntity_getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeEntity_getClientScopeIds
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm)
            .Select(scope => scope.id);
}
```

FILE: ClientScopeEntity_getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeEntity_getClientScopesByProtocol
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>()
            .Where(S => S.realmId == realm && S.protocol == protocol);
}
```

FILE: CredentialEntity_credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialEntity_credentialByUser
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
        => ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>().Any(u => cred.user == u && u.id == userId))
            .OrderBy(cred => cred.priority);
}
```

FILE: FederatedIdentityEntity_findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findFederatedIdentityByUser
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.user.id == userId);
}
```

FILE: FederatedIdentityEntity_findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findFederatedIdentityByUserAndProvider
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.user.id == userId && link.identityProvider == identityProvider);
}
```

FILE: FederatedIdentityEntity_findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findUserByFederatedIdentityAndRealm
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
        => ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.user.id == u.id
                && link.realmId == realmId
                && link.identityProvider == identityProvider
                && link.userId == userId));
}
```

FILE: GroupAttributeEntity_getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupAttributeEntity_getGroupAttributesByNameAndValue
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.name == name && attr.value == value);
}
```

FILE: GroupEntity_getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupEntity_getGroupIdsByParent
{
    public static IQueryable<string> getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
}
```

FILE: GroupEntity_getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupEntity_getChildGroupIdsByParentIds
{
    public static IQueryable<string> getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
}
```

FILE: GroupRoleMappingEntity_groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupHasRole
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.group.id == groupId && m.roleId == roleId);
}
```

FILE: GroupRoleMappingEntity_groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupRoleMappings
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.group.id == groupId);
}
```

FILE: GroupRoleMappingEntity_groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupRoleMappingIds
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.group.id == groupId)
            .Select(m => m.roleId);
}
```

FILE: RoleEntity_getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoles
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .OrderBy(role => role.name);
}
```

FILE: RoleEntity_getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleIds
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .Select(role => role.id);
}
```

FILE: RoleEntity_getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleByName
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client);
}
```

FILE: RoleEntity_getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleIdByName
{
    public static IQueryable<string> getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client)
            .Select(role => role.id);
}
```

FILE: RoleEntity_searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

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

FILE: RoleEntity_getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoles
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
            .OrderBy(role => role.name);
}
```

FILE: RoleEntity_getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleIds
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: RoleEntity_getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleByName
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
}
```

FILE: RoleEntity_getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleIdByName
{
    public static IQueryable<string> getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: RoleEntity_searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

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

FILE: RoleEntity_getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRoleIdsFromIdList
{
    public static IQueryable<string> getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```

FILE: RoleEntity_getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRoleIdsByNameContainingFromIdList
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm
                && EF.Functions.Like(role.name.ToLower(), ("%" + search + "%").ToLower())
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```

FILE: RoleEntity_getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getChildRoles
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
        => from r in ctx.Set<RoleEntity>()
           join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
           where c.parentRole.id == parentRoleId
           select r;
}
```

FILE: RoleEntity_getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getChildRolesFromParentIds
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => (from r in ctx.Set<RoleEntity>()
            join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
            where parentRoleIds.Contains(c.parentRole.id)
            select r).Distinct();
}
```

FILE: UserEntity_getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByUsername
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.username == username && u.realmId == realmId);
}
```

FILE: UserEntity_getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByEmail
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.email == email && u.realmId == realmId);
}
```

FILE: UserEntity_getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByLastName
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.lastName == lastName && u.realmId == realmId);
}
```

FILE: UserEntity_getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByFirstLastName
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
```

FILE: UserEntity_getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByServiceAccount
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
```

FILE: UserEntity_getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUsersByAttributeNameAndValue
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where u.realmId == realmId && attr.name == name && attr.value == value
           select u;
}
```

FILE: UserEntity_getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUsersByAttributeNameAndLongValue
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where u.realmId == realmId && attr.name == name && attr.longValueHash == longValueHash
           select u;
}
```

FILE: UserConsentEntity_userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentByUserAndClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.user.id == userId && consent.clientId == clientId);
}
```

FILE: UserConsentEntity_userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentByUserAndExternalClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.user.id == userId
                && consent.clientStorageProvider == clientStorageProvider
                && consent.externalClientId == externalClientId);
}
```

FILE: UserConsentEntity_userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentsByUser
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.user.id == userId);
}
```

FILE: UserGroupMembershipEntity_userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userMemberOf
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.user.id == userId && m.groupId == groupId);
}
```

FILE: UserGroupMembershipEntity_userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userGroupMembership
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.user.id == userId);
}
```

FILE: UserGroupMembershipEntity_userCountInGroups.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userCountInGroups
{
    public static IQueryable<long> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
        => ctx.Database.SqlQueryRaw<long>(
            "SELECT CAST(COUNT(m.USER_ID) AS bigint) AS [Value] FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN (SELECT value FROM STRING_SPLIT(@groupIds, ','))",
            new SqlParameter("@realmId", realmId),
            new SqlParameter("@groupIds", string.Join(",", groupIds)));
}
```

FILE: UserGroupMembershipEntity_userCountInGroups.sql | SqlQuery
```sql
SELECT CAST(COUNT(m.USER_ID) AS bigint) AS [Value]
FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
WHERE u.REALM_ID = @realmId
  AND m.GROUP_ID IN (SELECT value FROM STRING_SPLIT(@groupIds, ','))
```

FILE: UserRoleMappingEntity_userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userHasRole
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.user.id == userId && m.roleId == roleId);
}
```

FILE: UserRoleMappingEntity_userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userRoleMappings
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.user.id == userId);
}
```

FILE: UserRoleMappingEntity_userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userRoleMappingIds
{
    public static IQueryable<string> userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.user.id == userId)
            .Select(m => m.roleId);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as org.keycloak.models.jpa.entities; class names, query names, parameter names and Java camelCase property names kept as the input spells them (rule 5).",
    "Every entity class gets [Table(..., Schema = \"{{schema}}\")]. Single keys use [Key]; composite keys use [PrimaryKey] with the key property names.",
    "The nested IdClass Key classes are not translated: EF Core keys the entities through [PrimaryKey], and public nested classes would otherwise be registered as entity types.",
    "Relationships that are part of a key, or that need a column, get an explicit foreign-key property next to the navigation (e.g. clientId for client, userId for user, userEntityId in FederatedIdentityEntity where userId already names FEDERATED_USER_ID, parentRoleId/childRoleId, clientScopeId, roleId, groupId, userConsentId). Nullable navigations are optional; key navigations are required.",
    "JPQL references m.USER_ID, m.GROUP_ID, link.USER_ID name no attribute of their entity (Hibernate would reject them at startup). They are read as the association: m.user.id, m.group.id, link.user.id.",
    "Element collections of strings (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING) cannot be mapped with attributes alone, so they are mapped by the new entity classes WebOriginEntity, RedirectUriEntity and ScopeMappingEntity. ClientScopeEntity.scopeMappingIds maps CLIENT_SCOPE_ROLE_MAPPING through ClientScopeRoleMappingEntity, so its type changes from Set<string> to a collection of entities. No query reads these collections.",
    "Java join queries (join u.attributes attr) are written as 'from attr in u.attributes', which keeps Hibernate's row-per-match duplicates instead of an EXISTS.",
    "userCountInGroups returns a scalar count, which LINQ cannot express as IQueryable. It is written as Database.SqlQueryRaw<long> with a SQL statement file. The group id list is passed as one comma-joined string and split with STRING_SPLIT, so group ids must not contain commas. The query returns one row (0 if nothing matches), as the Hibernate single-result query does.",
    "Query translations: lower() becomes ToLower(), like becomes EF.Functions.Like, concat becomes string +, IN lists become Contains, clientRole = false becomes == false, order by is applied before projection to the id.",
    "Equality on byte[] (longValueHash) is assumed to be translated by EF Core to a SQL comparison.",
    "Java behaviour is not translated: equals/hashCode, setter and getter logic (setValue hashing, setRealmId/setClientId constraint sync, getParameter Optional with the '#N A#' sentinel, which stays a plain string), lifecycle callbacks (@PrePersist/@PreUpdate timestamps), and the Keycloak id generator (UserEntity.emailConstraint uses Guid.NewGuid().ToString() as initializer).",
    "@Version int is mapped with [ConcurrencyCheck]; EF Core does not increment it automatically.",
    "Unique constraints, @Nationalized and String length attributes are not mapped except where the input gives an explicit length (MaxLength 36 for ids, 2048 for CLIENT_SCOPE_ATTRIBUTES.VALUE, 36 for CLIENT_REALM_CONSTRAINT); they do not change which rows a read returns.",
    "Nullability: primitives are non-nullable; String columns that are not keys are nullable; Long columns are long?; keys are non-nullable. The database column types are unknown, so no TypeName is given: strings are bound as nvarchar, as EF Core does by default. Hibernate may bind non-nationalized strings as varchar, which can change the index use but not the rows for ordinary data.",
    "Relational null semantics are off (rule of the environment), so == against a null parameter matches nothing, as in the HQL.",
    "Not compiled or run: no tool was used to check the translation."
  ]
}
```