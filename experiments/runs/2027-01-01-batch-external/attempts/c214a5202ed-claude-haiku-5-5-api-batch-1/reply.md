FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")] public string? CLIENT_ID { get; set; }
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity? client { get; set; }
    [Column("NAME")] public string? name { get; set; }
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

    [Key, Column("ID"), MaxLength(ID_MAX_LENGTH)] public string? id { get; set; }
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
    [InverseProperty(nameof(WebOriginEntity.client))] public ICollection<WebOriginEntity> webOrigins { get; set; } = new List<WebOriginEntity>();
    [InverseProperty(nameof(RedirectUriEntity.client))] public ICollection<RedirectUriEntity> redirectUris { get; set; } = new List<RedirectUriEntity>();
    [InverseProperty(nameof(ClientAttributeEntity.client))] public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    [InverseProperty(nameof(ProtocolMapperEntity.client))] public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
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
    [InverseProperty(nameof(ScopeMappingEntity.client))] public ICollection<ScopeMappingEntity> scopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")] public string? SCOPE_ID { get; set; }
    [ForeignKey(nameof(SCOPE_ID))] public ClientScopeEntity? clientScope { get; set; }
    [Column("NAME")] public string? name { get; set; }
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
    [Column("SCOPE_ID")] public string? clientScopeId { get; set; }
    [Column("CLIENT_ID")] public string? clientId { get; set; }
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))] public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("PROTOCOL")] public string? protocol { get; set; }
    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))] public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    [InverseProperty(nameof(ClientScopeRoleMappingEntity.clientScope))] public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")] public string? SCOPE_ID { get; set; }
    [ForeignKey(nameof(SCOPE_ID))] public ClientScopeEntity? clientScope { get; set; }
    [Column("ROLE_ID")] public string? ROLE_ID { get; set; }
    [ForeignKey(nameof(ROLE_ID))] public RoleEntity? role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(COMPOSITE), nameof(CHILD_ROLE))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")] public string? COMPOSITE { get; set; }
    [ForeignKey(nameof(COMPOSITE))] public RoleEntity? parentRole { get; set; }
    [Column("CHILD_ROLE")] public string? CHILD_ROLE { get; set; }
    [ForeignKey(nameof(CHILD_ROLE))] public RoleEntity? childRole { get; set; }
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("TYPE")] public string? type { get; set; }
    [Column("USER_LABEL")] public string? userLabel { get; set; }
    [Column("CREATED_DATE")] public long? createdDate { get; set; }
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
    [Column("SECRET_DATA")] public string? secretData { get; set; }
    [Column("CREDENTIAL_DATA")] public string? credentialData { get; set; }
    [Column("PRIORITY")] public int priority { get; set; }
    [Column("SALT")] public byte[]? salt { get; set; }
    [Column("VERSION"), ConcurrencyCheck] public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("IDENTITY_PROVIDER")] public string? identityProvider { get; set; }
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("GROUP_ID")] public string? GROUP_ID { get; set; }
    [ForeignKey(nameof(GROUP_ID))] public GroupEntity? group { get; set; }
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
    public static string TOP_PARENT_ID = " ";

    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("PARENT_GROUP")] public string? parentId { get; set; }
    [Column("REALM_ID")] public string? realm { get; set; }
    [Column("TYPE")] public int type { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [Column("ORG_ID")] public string? organizationId { get; set; }
    [InverseProperty(nameof(GroupAttributeEntity.group))] public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GROUP_ID), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")] public string? GROUP_ID { get; set; }
    [ForeignKey(nameof(GROUP_ID))] public GroupEntity? group { get; set; }
    [Column("ROLE_ID")] public string? roleId { get; set; }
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("PROTOCOL")] public string? protocol { get; set; }
    [Column("PROTOCOL_MAPPER_NAME")] public string? protocolMapper { get; set; }
    [Column("CLIENT_ID")] public string? CLIENT_ID { get; set; }
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity? client { get; set; }
    [Column("CLIENT_SCOPE_ID")] public string? CLIENT_SCOPE_ID { get; set; }
    [ForeignKey(nameof(CLIENT_SCOPE_ID))] public ClientScopeEntity? clientScope { get; set; }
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("ROLE_ID")] public string? ROLE_ID { get; set; }
    [ForeignKey(nameof(ROLE_ID))] public RoleEntity? role { get; set; }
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCRIPTION")] public string? description { get; set; }
    [Column("REALM_ID")] public string? realmId { get; set; }
    [Column("CLIENT_ROLE")] public bool clientRole { get; set; }
    [Column("CLIENT")] public string? clientId { get; set; }
    [Column("CLIENT_REALM_CONSTRAINT"), MaxLength(36)] public string? clientRealmConstraint { get; set; }
    [InverseProperty(nameof(RoleAttributeEntity.role))] public List<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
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
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")] public string? USER_CONSENT_ID { get; set; }
    [ForeignKey(nameof(USER_CONSENT_ID))] public UserConsentEntity? userConsent { get; set; }
    [Column("SCOPE_ID")] public string? scopeId { get; set; }
    [Column("PARAMETER")] public string? parameter { get; set; }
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
    [Column("CLIENT_ID")] public string? clientId { get; set; }
    [Column("CLIENT_STORAGE_PROVIDER")] public string? clientStorageProvider { get; set; }
    [Column("EXTERNAL_CLIENT_ID")] public string? externalClientId { get; set; }
    [InverseProperty(nameof(UserConsentClientScopeEntity.userConsent))] public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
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
    [Key, Column("ID"), MaxLength(36)] public string? id { get; set; }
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
    [InverseProperty(nameof(UserAttributeEntity.user))] public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    [InverseProperty(nameof(UserRequiredActionEntity.user))] public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    [InverseProperty(nameof(CredentialEntity.user))] public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    [InverseProperty(nameof(FederatedIdentityEntity.user))] public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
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
[PrimaryKey(nameof(USER_ID), nameof(groupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
    [Column("GROUP_ID")] public string? groupId { get; set; }
    [Column("MEMBERSHIP_TYPE")] public string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
    [Column("REQUIRED_ACTION")] public string? action { get; set; }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(roleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
    [Column("ROLE_ID")] public string? roleId { get; set; }
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID")] public string? CLIENT_ID { get; set; }
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity? client { get; set; }
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID")] public string? CLIENT_ID { get; set; }
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity? client { get; set; }
    [Column("VALUE")] public string? value { get; set; }
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(ROLE_ID))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID")] public string? CLIENT_ID { get; set; }
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity? client { get; set; }
    [Column("ROLE_ID")] public string? ROLE_ID { get; set; }
}
```

FILE: ClientEntity.getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_getClientById
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(c => c.id == id && c.realmId == realm);
}
```

FILE: ClientEntity.getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_getAlwaysDisplayInConsoleClients
{
    public static IQueryable<string?> getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(c => c.alwaysDisplayInConsole == true && c.realmId == realm)
            .OrderBy(c => c.clientId)
            .Select(c => c.id);
}
```

FILE: ClientEntity.findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_findClientIdByClientId
{
    public static IQueryable<string?> findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(c => c.clientId == clientId && c.realmId == realm)
            .Select(c => c.id);
}
```

FILE: ClientEntity.findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_findClientByClientId
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>().Where(c => c.clientId == clientId && c.realmId == realm);
}
```

FILE: ClientScopeClientMappingEntity.clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient
{
    public static IQueryable<string?> clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: ClientScopeEntity.getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeEntity_getClientScopeIds
{
    public static IQueryable<string?> getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(s => s.realmId == realm)
            .Select(s => s.id);
}
```

FILE: ClientScopeEntity.getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeEntity_getClientScopesByProtocol
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>()
            .Where(s => s.realmId == realm && s.protocol == protocol);
}
```

FILE: CredentialEntity.credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialEntity_credentialByUser
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        var users = ctx.Set<UserEntity>();
        return ctx.Set<CredentialEntity>()
            .Where(c => users.Any(u => u.id == c.USER_ID && u.id == userId))
            .OrderBy(c => c.priority);
    }
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findFederatedIdentityByUser
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>().Where(l => l.USER_ID == userId);
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findFederatedIdentityByUserAndProvider
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(l => l.USER_ID == userId && l.identityProvider == identityProvider);
}
```

FILE: FederatedIdentityEntity.findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findUserByFederatedIdentityAndRealm
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
    {
        var links = ctx.Set<FederatedIdentityEntity>();
        return ctx.Set<UserEntity>()
            .Where(u => links.Any(l => l.USER_ID == u.id && l.realmId == realmId && l.identityProvider == identityProvider && l.userId == userId));
    }
}
```

FILE: GroupAttributeEntity.getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupAttributeEntity_getGroupAttributesByNameAndValue
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>().Where(a => a.name == name && a.value == value);
}
```

FILE: GroupEntity.getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupEntity_getGroupIdsByParent
{
    public static IQueryable<string?> getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && g.parentId == parent)
            .OrderBy(g => g.name)
            .Select(g => g.id);
}
```

FILE: GroupEntity.getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupEntity_getChildGroupIdsByParentIds
{
    public static IQueryable<string?> getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
}
```

FILE: GroupRoleMappingEntity.groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupHasRole
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
```

FILE: GroupRoleMappingEntity.groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupRoleMappings
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId);
}
```

FILE: GroupRoleMappingEntity.groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupRoleMappingIds
{
    public static IQueryable<string?> groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
}
```

FILE: RoleEntity.getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoles
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientId == client)
            .OrderBy(r => r.name);
}
```

FILE: RoleEntity.getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleIds
{
    public static IQueryable<string?> getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientId == client)
            .Select(r => r.id);
}
```

FILE: RoleEntity.getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleByName
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.name == name && r.clientId == client);
}
```

FILE: RoleEntity.getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleIdByName
{
    public static IQueryable<string?> getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.name == name && r.clientId == client)
            .Select(r => r.id);
}
```

FILE: RoleEntity.searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_searchForClientRoles
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientId == client
                && (EF.Functions.Like(r.name!.ToLower(), search) || EF.Functions.Like(r.description!.ToLower(), search)))
            .OrderBy(r => r.name);
}
```

FILE: RoleEntity.getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoles
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientRole == false && r.realmId == realm)
            .OrderBy(r => r.name);
}
```

FILE: RoleEntity.getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleIds
{
    public static IQueryable<string?> getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientRole == false && r.realmId == realm)
            .Select(r => r.id);
}
```

FILE: RoleEntity.getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleByName
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientRole == false && r.name == name && r.realmId == realm);
}
```

FILE: RoleEntity.getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleIdByName
{
    public static IQueryable<string?> getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientRole == false && r.name == name && r.realmId == realm)
            .Select(r => r.id);
}
```

FILE: RoleEntity.searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_searchForRealmRoles
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientRole == false && r.realmId == realm
                && (EF.Functions.Like(r.name!.ToLower(), search) || EF.Functions.Like(r.description!.ToLower(), search)))
            .OrderBy(r => r.name);
}
```

FILE: RoleEntity.getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRoleIdsFromIdList
{
    public static IQueryable<string?> getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(r => r.realmId == realm && ids.Contains(r.id))
            .OrderBy(r => r.name)
            .Select(r => r.id);
}
```

FILE: RoleEntity.getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRoleIdsByNameContainingFromIdList
{
    public static IQueryable<string?> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(r => r.realmId == realm
                && EF.Functions.Like(r.name!.ToLower(), string.Concat("%", search, "%").ToLower())
                && ids.Contains(r.id))
            .OrderBy(r => r.name)
            .Select(r => r.id);
}
```

FILE: RoleEntity.getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getChildRoles
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
        => from r in ctx.Set<RoleEntity>()
           join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.CHILD_ROLE
           where c.COMPOSITE == parentRoleId
           select r;
}
```

FILE: RoleEntity.getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getChildRolesFromParentIds
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => (from r in ctx.Set<RoleEntity>()
            join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.CHILD_ROLE
            where parentRoleIds.Contains(c.COMPOSITE)
            select r).Distinct();
}
```

FILE: UserEntity.getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByUsername
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.username == username && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByEmail
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.email == email && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByLastName
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.lastName == lastName && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByFirstLastName
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByServiceAccount
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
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

FILE: UserEntity.getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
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

FILE: UserConsentEntity.userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentByUserAndClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>().Where(c => c.USER_ID == userId && c.clientId == clientId);
}
```

FILE: UserConsentEntity.userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentByUserAndExternalClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
        => ctx.Set<UserConsentEntity>()
            .Where(c => c.USER_ID == userId && c.clientStorageProvider == clientStorageProvider && c.externalClientId == externalClientId);
}
```

FILE: UserConsentEntity.userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentsByUser
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>().Where(c => c.USER_ID == userId);
}
```

FILE: UserGroupMembershipEntity.userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userMemberOf
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId && m.groupId == groupId);
}
```

FILE: UserGroupMembershipEntity.userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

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

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userCountInGroups
{
    public static IQueryable<int> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
        => ctx.Database.SqlQueryRaw<int>(
            "SELECT COUNT(m.[USER_ID]) AS [Value] FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID] WHERE u.[REALM_ID] = {0} AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON({1}))",
            realmId,
            JsonSerializer.Serialize(groupIds));
}
```

FILE: UserGroupMembershipEntity.userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = {0} AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON({1}))
```

FILE: UserRoleMappingEntity.userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userHasRole
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId && m.roleId == roleId);
}
```

FILE: UserRoleMappingEntity.userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userRoleMappings
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId);
}
```

FILE: UserRoleMappingEntity.userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userRoleMappingIds
{
    public static IQueryable<string?> userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId)
            .Select(m => m.roleId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is org.keycloak.models.jpa.entities, the Java package of the input, used as a dotted file-scoped namespace in every entity and query file.",
    "Java field names are kept as C# member names (camelCase, as in the input). Getters, setters, equals and hashCode are not translated; the properties are the accessors.",
    "Business logic is not translated: the JPA callbacks (@PrePersist/@PreUpdate timestamps in ClientEntity), the value/longValue split and hash computation in UserAttributeEntity, the Optional parameter accessor in UserConsentClientScopeEntity, and the UserEntity and generateId defaults except emailConstraint, which is initialised with Guid.NewGuid.",
    "Nested Key classes of the @IdClass types are dropped, because composite keys are declared with the PrimaryKey attribute and a nested Key class would be registered as an entity type with no key.",
    "Composite keys use PrimaryKey on the class, with scalar properties for every key column. Associations that are part of a key, or that the HQL uses by column name, also get a scalar property named after the FK column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID). The navigation carries a ForeignKey attribute that points to it.",
    "The HQL paths link.USER_ID, m.USER_ID, m.GROUP_ID and c.USER_ID name no field in the Java entities, so Hibernate would reject these named queries at startup. They are translated to the FK column they clearly mean.",
    "The Java Set<String> element collections (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING) are mapped to three new entity classes WebOriginEntity, RedirectUriEntity and ScopeMappingEntity on the same tables, because EF Core cannot map primitive collections to tables. Their keys are (CLIENT_ID, VALUE), (CLIENT_ID, VALUE) and (CLIENT_ID, ROLE_ID).",
    "ClientScopeEntity.scopeMappingIds maps CLIENT_SCOPE_ROLE_MAPPING through the existing ClientScopeRoleMappingEntity, since the Java element collection uses the same table and columns.",
    "The @Version int of CredentialEntity is mapped with ConcurrencyCheck. The version is not incremented by EF Core as Hibernate does.",
    "Not mapped, as they are DDL or provider-side attributes that the caller does not use: @Nationalized, @UniqueConstraint, @Fetch, @BatchSize, @Access, @Deprecated, and the column types and lengths except where Java gives a length (MaxLength). No column type names are set, so the database types are used as they are.",
    "ClientEntity.id etc. string keys are not set to DatabaseGenerated, since EF Core does not generate string keys.",
    "Every string property is nullable and every collection navigation is initialised with an empty List, so the nullable-reference warnings stay limited to the identifiers used in queries.",
    "Query classes are named EntityName_queryName and the method is named as the Java named query. Each query file is named EntityName.queryName.cs.",
    "Query parameters keep the names of the HQL parameters and are ordered by their first appearance in the query.",
    "The 'in :list' parameters are IEnumerable<string>, used with Contains, which EF Core translates to a parameterised list.",
    "lower(x) is translated to ToLower(), which EF Core translates to LOWER(). 'lower(concat(...))' is evaluated on the client through string.Concat and ToLower on the parameter, which gives the same pattern for non-null input.",
    "The HQL 'join u.attributes attr' (getRealmUsersByAttributeNameAndValue and ...AndLongValue) is translated to a from-clause over the collection navigation, which keeps the duplicate rows that the HQL join gives.",
    "The query userCountInGroups returns a scalar count, which an IQueryable of entities cannot express. It is written as SqlQueryRaw<int> with the count SQL, and the IN list is passed as a JSON array read with OPENJSON. The method therefore takes IEnumerable<string> groupIds and serialises it with System.Text.Json. The same SQL is in the .sql file, where {0} and {1} are the positional parameters realmId and the JSON array.",
    "The byte[] equality in getRealmUsersByAttributeNameAndLongValue is assumed to be translated by EF Core to SQL equality on the varbinary column.",
    "The getChildRoles and getChildRolesFromParentIds joins are written as LINQ joins on the FK scalars CHILD_ROLE and COMPOSITE, which are the same columns as the HQL paths c.childRole.id and c.parentRole.id.",
    "The credentialByUser subquery uses a captured DbSet from the context, which EF Core translates to EXISTS.",
    "Nothing has been compiled or executed. The translation is not validated against the database."
  ]
}
```