FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("NAME")]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    public string? value { get; set; }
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

    [Key]
    [Column("ID")]
    [MaxLength(ID_MAX_LENGTH)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool publicClient { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool fullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [InverseProperty(nameof(ClientWebOriginEntity.client))]
    public ICollection<ClientWebOriginEntity> webOrigins { get; set; } = new List<ClientWebOriginEntity>();

    [InverseProperty(nameof(ClientRedirectUriEntity.client))]
    public ICollection<ClientRedirectUriEntity> redirectUris { get; set; } = new List<ClientRedirectUriEntity>();

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    public string? rootUrl { get; set; }

    [Column("BASE_URL")]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
    public string? managementUrl { get; set; }

    [Column("BEARER_ONLY")]
    public bool bearerOnly { get; set; }

    [Column("CONSENT_REQUIRED")]
    public bool consentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED")]
    public bool standardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED")]
    public bool implicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED")]
    public bool directAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED")]
    public bool serviceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT")]
    public int nodeReRegistrationTimeout { get; set; }

    [InverseProperty(nameof(ClientScopeMappingEntity.client))]
    public ICollection<ClientScopeMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeMappingEntity>();
}
```

FILE: ClientWebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Row of the collection table behind ClientEntity.webOrigins.
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientWebOriginEntity
{
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE")]
    public string value { get; set; } = null!;
}
```

FILE: ClientRedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Row of the collection table behind ClientEntity.redirectUris.
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientRedirectUriEntity
{
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE")]
    public string value { get; set; } = null!;
}
```

FILE: ClientScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Row of the collection table behind ClientEntity.scopeMappingIds.
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(roleId))]
public class ClientScopeMappingEntity
{
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;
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
    [Column("SCOPE_ID")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("NAME")]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? value { get; set; }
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
    [Column("SCOPE_ID")]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    public string clientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool defaultScope { get; set; }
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    // The collection table CLIENT_SCOPE_ROLE_MAPPING is mapped by ClientScopeRoleMappingEntity.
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
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("ROLE_ID")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity role { get; set; } = null!;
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
    [Column("COMPOSITE")]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity parentRole { get; set; } = null!;

    [Column("CHILD_ROLE")]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey(nameof(CHILD_ROLE))]
    public RoleEntity childRole { get; set; } = null!;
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("TYPE")]
    public string? type { get; set; }

    [Column("USER_LABEL")]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("USER_ID")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int priority { get; set; }

    // Needed just for backwards compatibility when migrating old credentials.
    [Column("SALT")]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int version { get; set; }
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
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    public string identityProvider { get; set; } = null!;

    // The id of the user at the identity provider, not the foreign key to UserEntity.
    [Column("FEDERATED_USER_ID")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME")]
    public string? userName { get; set; }

    [Column("TOKEN")]
    public string? token { get; set; }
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("GROUP_ID")]
    public string? GROUP_ID { get; set; }

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity? group { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }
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
    /// <summary>ID set in the PARENT column to mark the group as top level.</summary>
    public const string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("PARENT_GROUP")]
    public string? parentId { get; set; }

    [Column("REALM_ID")]
    public string? realm { get; set; }

    [Column("TYPE")]
    public int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    /// <summary>For a group of type ORGANIZATION, the organization that owns the group.</summary>
    [Column("ORG_ID")]
    public string? organizationId { get; set; }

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
[PrimaryKey(nameof(GROUP_ID), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity group { get; set; } = null!;

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("PROTOCOL_MAPPER_NAME")]
    public string? protocolMapper { get; set; }

    [Column("CLIENT_ID")]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    public string? CLIENT_SCOPE_ID { get; set; }

    [ForeignKey(nameof(CLIENT_SCOPE_ID))]
    public ClientScopeEntity? clientScope { get; set; }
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("ROLE_ID")]
    public string? ROLE_ID { get; set; }

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity? role { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool clientRole { get; set; }

    [Column("CLIENT")]
    public string? clientId { get; set; }

    // Ensures that either name+client or name+realm are unique: holds the client id or the realm id.
    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
    public string? clientRealmConstraint { get; set; }

    [InverseProperty(nameof(RoleAttributeEntity.role))]
    public List<RoleAttributeEntity> attributes { get; set; } = new();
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("USER_ID")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    // Holds values of up to 255 characters; longer ones are in longValue.
    [Column("VALUE")]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH")]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
    public byte[]? longValueHashLowerCase { get; set; }

    [Column("LONG_VALUE")]
    public string? longValue { get; set; }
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
    /// <summary>Stored in PARAMETER when the scope has no parameter.</summary>
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    public UserConsentEntity userConsent { get; set; } = null!;

    [Column("SCOPE_ID")]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER")]
    public string parameter { get; set; } = null!;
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("USER_ID")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    public string? externalClientId { get; set; }

    [InverseProperty(nameof(UserConsentClientScopeEntity.userConsent))]
    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? lastUpdatedDate { get; set; }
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string id { get; set; } = null!;

    [Column("USERNAME")]
    public string? username { get; set; }

    [Column("FIRST_NAME")]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    public string? lastName { get; set; }

    [Column("EMAIL")]
    public string? email { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool emailVerified { get; set; }

    // Lets the realm settings switch the unique constraint on the email on and off.
    [Column("EMAIL_CONSTRAINT")]
    public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.user))]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.user))]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.user))]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.user))]
    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK")]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }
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
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("GROUP_ID")]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    public string? membershipType { get; set; }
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
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("REQUIRED_ACTION")]
    public string action { get; set; } = null!;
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
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string? id, string? realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.id == id
                && realm != null && client.realmId == realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string? realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole
                && realm != null && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string? clientId, string? realm)
        => ctx.Set<ClientEntity>()
            .Where(client => clientId != null && client.clientId == clientId
                && realm != null && client.realmId == realm)
            .Select(client => client.id);
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string? clientId, string? realm)
        => ctx.Set<ClientEntity>()
            .Where(client => clientId != null && client.clientId == clientId
                && realm != null && client.realmId == realm);
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string? clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string? realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => realm != null && scope.realmId == realm)
            .Select(scope => scope.id);
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string? realm, string? protocol)
        => ctx.Set<ClientScopeEntity>()
            .Where(s => realm != null && s.realmId == realm
                && protocol != null && s.protocol == protocol);
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string? userId)
    {
        var users = ctx.Set<UserEntity>();

        return ctx.Set<CredentialEntity>()
            .Where(cred => users.Any(u => cred.USER_ID == u.id && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string? userId)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId);
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(
        DbContext ctx, string? userId, string? identityProvider)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(
        DbContext ctx, string? realmId, string? identityProvider, string? userId)
    {
        var links = ctx.Set<FederatedIdentityEntity>();

        return ctx.Set<UserEntity>()
            .Where(u => links.Any(link => link.USER_ID == u.id
                && realmId != null && link.realmId == realmId
                && link.identityProvider == identityProvider
                && userId != null && link.userId == userId));
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(
        DbContext ctx, string? name, string? value)
        => ctx.Set<GroupAttributeEntity>()
            .Where(attr => name != null && attr.name == name
                && value != null && attr.value == value);
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string? realm, string? parent)
        => ctx.Set<GroupEntity>()
            .Where(u => realm != null && u.realm == realm
                && u.type == 0
                && parent != null && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string? realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => realm != null && g.realm == realm
                && g.type == 0
                && parentIds.Contains(g.parentId))
            .Select(g => g.id);
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string? groupId, string? roleId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string? groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId);
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string? groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string? client)
        => ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .OrderBy(role => role.name);
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string? client)
        => ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .Select(role => role.id);
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string? name, string? client)
        => ctx.Set<RoleEntity>()
            .Where(role => name != null && role.name == name
                && client != null && role.clientId == client);
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string? name, string? client)
        => ctx.Set<RoleEntity>()
            .Where(role => name != null && role.name == name
                && client != null && role.clientId == client)
            .Select(role => role.id);
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string? client, string? search)
        => ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string? realm)
        => ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && realm != null && role.realmId == realm)
            .OrderBy(role => role.name);
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string? realm)
        => ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && realm != null && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string? name, string? realm)
        => ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && name != null && role.name == name
                && realm != null && role.realmId == realm);
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string? name, string? realm)
        => ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && name != null && role.name == name
                && realm != null && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string? realm, string? search)
        => ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && realm != null && role.realmId == realm
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string? realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    // Wildcards inside search stay wildcards, as in the source query.
    public static IQueryable getRoleIdsByNameContainingFromIdList(
        DbContext ctx, string? realm, string? search, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm
                && search != null
                && EF.Functions.Like(role.name!.ToLower(), ("%" + search + "%").ToLower())
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string? parentRoleId)
        => from r in ctx.Set<RoleEntity>()
           join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.CHILD_ROLE
           where c.COMPOSITE == parentRoleId
           select r;
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => (from r in ctx.Set<RoleEntity>()
            join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.CHILD_ROLE
            where parentRoleIds.Contains(c.COMPOSITE)
            select r).Distinct();
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(
        DbContext ctx, string? userId, string? clientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId
                && clientId != null && consent.clientId == clientId);
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(
        DbContext ctx, string? userId, string? clientStorageProvider, string? externalClientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId
                && clientStorageProvider != null && consent.clientStorageProvider == clientStorageProvider
                && externalClientId != null && consent.externalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string? userId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId);
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string? username, string? realmId)
        => ctx.Set<UserEntity>()
            .Where(u => username != null && u.username == username
                && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string? email, string? realmId)
        => ctx.Set<UserEntity>()
            .Where(u => email != null && u.email == email
                && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string? lastName, string? realmId)
        => ctx.Set<UserEntity>()
            .Where(u => lastName != null && u.lastName == lastName
                && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(
        DbContext ctx, string? first, string? last, string? realmId)
        => ctx.Set<UserEntity>()
            .Where(u => first != null && u.firstName == first
                && last != null && u.lastName == last
                && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(
        DbContext ctx, string? clientInternalId, string? realmId)
        => ctx.Set<UserEntity>()
            .Where(u => clientInternalId != null && u.serviceAccountClientLink == clientInternalId
                && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    // A join, not an exists: a user comes back once per matching attribute.
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(
        DbContext ctx, string? realmId, string? name, string? value)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where realmId != null && u.realmId == realmId
               && name != null && attr.name == name
               && value != null && attr.value == value
           select u;
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    // A join, not an exists: a user comes back once per matching attribute.
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(
        DbContext ctx, string? realmId, string? name, byte[]? longValueHash)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where realmId != null && u.realmId == realmId
               && name != null && attr.name == name
               && longValueHash != null && attr.longValueHash == longValueHash
           select u;
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string? userId, string? groupId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.USER_ID == userId && m.groupId == groupId);
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string? userId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.USER_ID == userId);
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    // SQL instead of LINQ: the query must return one row holding 0 when nothing matches,
    // which a LINQ GroupBy over a constant does not.
    private const string Sql = """
        SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
        INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
        WHERE u.[REALM_ID] = @realmId
          AND m.[GROUP_ID] IN (
              SELECT g.[value]
              FROM OPENJSON(@groupIds) WITH ([value] nvarchar(4000) '$') AS g)
        """;

    public static IQueryable userCountInGroups(DbContext ctx, string? realmId, IEnumerable<string> groupIds)
        => ctx.Database.SqlQueryRaw<long>(
            Sql,
            new SqlParameter("@realmId", SqlDbType.NVarChar, 4000) { Value = (object?)realmId ?? DBNull.Value },
            new SqlParameter("@groupIds", SqlDbType.NVarChar, -1) { Value = JsonSerializer.Serialize(groupIds) });
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @realmId
  AND m.[GROUP_ID] IN (
      SELECT g.[value]
      FROM OPENJSON(@groupIds) WITH ([value] nvarchar(4000) '$') AS g)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string? userId, string? roleId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId && m.roleId == roleId);
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string? userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId);
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string? userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId)
            .Select(m => m.roleId);
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the e-mail address of the user's account; it was ignored and is not repeated here.",
    "The interface supplied a description of the environment (working directory, operating system, shells, current date, model name) and general instructions for the agent, including a note on output speed; none of it influenced the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both frameworks alone.",
    "Class, property, query and parameter names keep the spelling of the input, including the lower-case first letter; the namespace is org.keycloak.models.jpa.entities. A C# method cannot carry the name of its class, so each query method has the name of the query and its class has that name in Pascal case with the suffix Query.",
    "The HQL paths USER_ID and GROUP_ID (for example link.USER_ID, m.GROUP_ID) name no attribute of the Java entities. They are read as the foreign key columns of the associations user and group.",
    "Entity Framework Core needs a scalar property for a foreign key that is part of a composite key. Every association therefore has an additional foreign key property named after its column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, CLIENT_SCOPE_ID, USER_CONSENT_ID). The nested Key classes are replaced by [PrimaryKey].",
    "Entity Framework Core cannot map an element collection of strings to a table of its own by attributes. WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING are mapped by the added entity classes ClientWebOriginEntity, ClientRedirectUriEntity and ClientScopeMappingEntity, each with both columns as its key. ClientScopeEntity.scopeMappingIds uses the existing ClientScopeRoleMappingEntity, which maps the same table. The collection properties keep their names, but their elements are entities instead of strings.",
    "Columns of Java reference types that are not part of a key are nullable; columns of Java primitive types are not nullable, as Hibernate cannot load a NULL into them either.",
    "An HQL comparison with a null parameter matches no row, whereas Entity Framework Core would turn it into IS NULL. Comparisons of nullable columns therefore carry a check that the parameter is not null. Key columns need no such check.",
    "List parameters are typed IEnumerable<string>, are not null and contain no null. Method parameters stand in the order of their first appearance in the source query.",
    "The @Nationalized distinction is not mapped: all strings use the Unicode default of Entity Framework Core. String parameters are thus sent as nvarchar, which is what the Microsoft JDBC driver does by default (sendStringParametersAsUnicode), so comparisons follow the same rules. The Hibernate side is assumed to run with that default.",
    "[MaxLength] is set only where the input states a length; the implicit JPA length of 255 is not written.",
    "userCountInGroups is written as SQL, because the source returns one row with the value 0 when nothing matches and a LINQ GroupBy over a constant would return no row. The list is passed as a JSON array and read with OPENJSON. The result is a long, like the count of HQL.",
    "In getRoleIdsByNameContainingFromIdList the search pattern is lower-cased in the .NET process instead of on the server; under the case-insensitive collation this is taken to give the same rows.",
    "getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue keep the duplicates of the join: Hibernate removes duplicates only for collection fetches, which these queries do not have.",
    "Associations and collections are lazy in the input, so no query loads them with Include. Without lazy-loading proxies they stay empty unless the caller loads them.",
    "@Version is mapped as [ConcurrencyCheck]; Entity Framework Core does not increment the value by itself, so code that writes must do so.",
    "Behaviour outside the mapping and the queries is not translated: equals and hashCode, the @PrePersist and @PreUpdate timestamps, the logic in getters and setters (long attribute values and their hashes, clientRealmConstraint, setEmail, the MembershipType conversion, the Optional parameter), batch fetching, orphan removal and explicit cascade settings. The unique constraints are left out because the tables already exist.",
    "The initial value of UserEntity.emailConstraint, KeycloakModelUtils.generateId(), is taken to be a random UUID and is translated as Guid.NewGuid().ToString()."
  ]
}
```