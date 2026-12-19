FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("clientId", "name")]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")]
    public string clientId { get; set; } = null!;

    [ForeignKey("clientId")]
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

    // Element collections webOrigins (WEB_ORIGINS), redirectUris (REDIRECT_URIS) and
    // scopeMappingIds (SCOPE_MAPPING) and the maps authFlowBindings and registeredNodes are not mapped:
    // a collection table cannot be mapped with attributes alone.

    [InverseProperty("client")]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty("client")]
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
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("clientScopeId", "name")]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")]
    public string clientScopeId { get; set; } = null!;

    [ForeignKey("clientScopeId")]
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
[PrimaryKey("clientScopeId", "clientId")]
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

    [InverseProperty("clientScope")]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [InverseProperty("clientScope")]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    // Element collection scopeMappingIds (CLIENT_SCOPE_ROLE_MAPPING) is not mapped here:
    // a collection cannot be mapped with attributes alone. The table is mapped by ClientScopeRoleMappingEntity.
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("clientScopeId", "roleId")]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")]
    public string clientScopeId { get; set; } = null!;

    [ForeignKey("clientScopeId")]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;

    [ForeignKey("roleId")]
    public RoleEntity role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey("parentRoleId", "childRoleId")]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")]
    public string parentRoleId { get; set; } = null!;

    [ForeignKey("parentRoleId")]
    public RoleEntity parentRole { get; set; } = null!;

    [Column("CHILD_ROLE")]
    public string childRoleId { get; set; } = null!;

    [ForeignKey("childRoleId")]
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
    public string? userId { get; set; }

    [ForeignKey("userId")]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int priority { get; set; }

    [Column("SALT")]
    public byte[]? salt { get; set; }

    // Hibernate @Version: EF Core only checks the value on update and does not increment it.
    [Column("VERSION")]
    [ConcurrencyCheck]
    public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// The key column USER_ID is held by userEntityId, because userId is the federated user id (FEDERATED_USER_ID).
[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey("userEntityId", "identityProvider")]
public class FederatedIdentityEntity
{
    [Column("USER_ID")]
    public string userEntityId { get; set; } = null!;

    [ForeignKey("userEntityId")]
    public UserEntity user { get; set; } = null!;

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    public string identityProvider { get; set; } = null!;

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
    public string? groupId { get; set; }

    [ForeignKey("groupId")]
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
    public static string TOP_PARENT_ID = " ";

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

    // The association "organization" (OrganizationEntity is outside the excerpt) is read as the column it stands on.
    [Column("ORG_ID")]
    public string? organizationId { get; set; }

    [InverseProperty("group")]
    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("groupId", "roleId")]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    public string groupId { get; set; } = null!;

    [ForeignKey("groupId")]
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

    // The element collection config (PROTOCOL_MAPPER_CONFIG) is not mapped: a collection cannot be mapped with attributes alone.

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [ForeignKey("clientId")]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    public string? clientScopeId { get; set; }

    [ForeignKey("clientScopeId")]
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
    public string? roleId { get; set; }

    [ForeignKey("roleId")]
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

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
    public string? clientRealmConstraint { get; set; }

    [InverseProperty("role")]
    public ICollection<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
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
    public string? userId { get; set; }

    [ForeignKey("userId")]
    public UserEntity? user { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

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
[PrimaryKey("userConsentId", "scopeId", "parameter")]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")]
    public string userConsentId { get; set; } = null!;

    [ForeignKey("userConsentId")]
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
    public string? userId { get; set; }

    [ForeignKey("userId")]
    public UserEntity? user { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    public string? externalClientId { get; set; }

    [InverseProperty("userConsent")]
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

    // The Java default uses KeycloakModelUtils.generateId(), which is not part of the excerpt.
    [Column("EMAIL_CONSTRAINT")]
    public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [InverseProperty("user")]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty("user")]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty("user")]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty("user")]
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
[PrimaryKey("userId", "groupId")]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")]
    public string userId { get; set; } = null!;

    [ForeignKey("userId")]
    public UserEntity user { get; set; } = null!;

    [Column("GROUP_ID")]
    public string groupId { get; set; } = null!;

    // The Java enum conversion of the accessors is not translated; the column is read as the string it stores.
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
[PrimaryKey("userId", "action")]
public class UserRequiredActionEntity
{
    [Column("USER_ID")]
    public string userId { get; set; } = null!;

    [ForeignKey("userId")]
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
[PrimaryKey("userId", "roleId")]
public class UserRoleMappingEntity
{
    [Column("USER_ID")]
    public string userId { get; set; } = null!;

    [ForeignKey("userId")]
    public UserEntity user { get; set; } = null!;

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(c => c.id == id && c.realmId == realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(c => c.alwaysDisplayInConsole && c.realmId == realm)
            .OrderBy(c => c.clientId)
            .Select(c => c.id);
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(c => c.clientId == clientId && c.realmId == realm)
            .Select(c => c.id);
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>().Where(c => c.clientId == clientId && c.realmId == realm);
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(s => s.realmId == realm)
            .Select(s => s.id);
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>().Where(s => s.realmId == realm && s.protocol == protocol);
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the input as an exists over the user row; the key column USER_ID is compared directly, which selects the same rows.
public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
        => ctx.Set<CredentialEntity>()
            .Where(c => c.userId == userId)
            .OrderBy(c => c.priority);
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>().Where(l => l.userEntityId == userId);
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(l => l.userEntityId == userId && l.identityProvider == identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
        => ctx.Set<UserEntity>().Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
            link.userEntityId == u.id && link.realmId == realmId &&
            link.identityProvider == identityProvider && link.userId == userId));
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>().Where(a => a.name == name && a.value == value);
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.groupId == groupId && m.roleId == roleId);
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.groupId == groupId);
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.groupId == groupId)
            .Select(m => m.roleId);
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientId == client)
            .OrderBy(r => r.name);
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientId == client)
            .Select(r => r.id);
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>().Where(r => r.name == name && r.clientId == client);
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.name == name && r.clientId == client)
            .Select(r => r.id);
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
        => ctx.Set<RoleEntity>()
            .Where(r => r.clientId == client
                && (EF.Functions.Like(r.name.ToLower(), search) || EF.Functions.Like(r.description.ToLower(), search)))
            .OrderBy(r => r.name);
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.clientRole && r.realmId == realm)
            .OrderBy(r => r.name);
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.clientRole && r.realmId == realm)
            .Select(r => r.id);
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.clientRole && r.name == name && r.realmId == realm);
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.clientRole && r.name == name && r.realmId == realm)
            .Select(r => r.id);
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.clientRole && r.realmId == realm
                && (EF.Functions.Like(r.name.ToLower(), search) || EF.Functions.Like(r.description.ToLower(), search)))
            .OrderBy(r => r.name);
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(r => r.realmId == realm && ids.Contains(r.id))
            .OrderBy(r => r.name)
            .Select(r => r.id);
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        // lower(concat('%', :search, '%')) is computed on the client; the pattern is the same string.
        string pattern = ("%" + search + "%").ToLowerInvariant();
        return ctx.Set<RoleEntity>()
            .Where(r => r.realmId == realm && EF.Functions.Like(r.name.ToLower(), pattern) && ids.Contains(r.id))
            .OrderBy(r => r.name)
            .Select(r => r.id);
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
        => from r in ctx.Set<RoleEntity>()
           join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
           where c.parentRole.id == parentRoleId
           select r;
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => (from r in ctx.Set<RoleEntity>()
            join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
            where parentRoleIds.Contains(c.parentRole.id)
            select r).Distinct();
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.username == username && u.realmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.email == email && u.realmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.lastName == lastName && u.realmId == realmId);
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
        => from u in ctx.Set<UserEntity>()
           join attr in ctx.Set<UserAttributeEntity>() on u.id equals attr.userId
           where u.realmId == realmId && attr.name == name && attr.value == value
           select u;
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
        => from u in ctx.Set<UserEntity>()
           join attr in ctx.Set<UserAttributeEntity>() on u.id equals attr.userId
           where u.realmId == realmId && attr.name == name && attr.longValueHash == longValueHash
           select u;
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>().Where(c => c.userId == userId && c.clientId == clientId);
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
        => ctx.Set<UserConsentEntity>()
            .Where(c => c.userId == userId && c.clientStorageProvider == clientStorageProvider && c.externalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>().Where(c => c.userId == userId);
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.userId == userId && m.groupId == groupId);
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.userId == userId);
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Count over the membership rows whose user lies in the realm and whose group is in groupIds.
// Written as SQL because a count is a scalar, not a queryable; the IN list is passed as a JSON array read by OPENJSON.
public static class userCountInGroupsQuery
{
    public static IQueryable userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
        => ctx.Database.SqlQueryRaw<int>(
            """
            SELECT COUNT(m.USER_ID) AS [Value]
            FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
            INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
            WHERE u.REALM_ID = {0}
              AND m.GROUP_ID IN (SELECT value FROM OPENJSON({1}))
            """,
            realmId,
            JsonSerializer.Serialize(groupIds));
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.userId == userId && m.roleId == roleId);
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.userId == userId);
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.userId == userId)
            .Select(m => m.roleId);
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
-- userCountInGroups: {0} = realmId (string), {1} = JSON array of the groupIds (string)
SELECT COUNT(m.USER_ID) AS [Value]
FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
WHERE u.REALM_ID = {0}
  AND m.GROUP_ID IN (SELECT value FROM OPENJSON({1}))
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of the input (org.keycloak.models.jpa.entities) is kept for entities and queries.",
    "Java names are kept literally: properties in camelCase as the fields are named, query methods under their query names, parameters as in the input; query classes are named <query>Query because a class cannot carry the name of its own method.",
    "Relational keys (@Id on @ManyToOne) become scalar foreign-key properties with a navigation property ([ForeignKey]); composite keys use [PrimaryKey]; IdClass and the nested Key classes are dropped, so no public class other than the entities exists in the entity files.",
    "Element collections (ClientEntity.webOrigins, redirectUris, scopeMappingIds; ClientScopeEntity.scopeMappingIds) and maps (authFlowBindings, registeredNodes, ProtocolMapperEntity.config) are not mapped: attributes alone cannot map them to their collection tables (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_AUTH_FLOW_BINDINGS, CLIENT_NODE_REGISTRATIONS, PROTOCOL_MAPPER_CONFIG). CLIENT_SCOPE_ROLE_MAPPING is mapped by ClientScopeRoleMappingEntity.",
    "Named queries left out by the excerpt (bulk deletes, bulk inserts, bulk updates, and getAllRedirectUrisOfEnabledClients) are not translated, as the excerpt notes say.",
    "Rewritten queries are translated in their rewritten form, with the key column compared through the foreign-key property (for example credentialByUser, groupHasRole, userHasRole); the correlated exists of findUserByFederatedIdentityAndRealm stays an Any subquery.",
    "FederatedIdentityEntity names the foreign-key property userEntityId for column USER_ID, because userId is the federated user id (FEDERATED_USER_ID).",
    "Projections (select of one column) are returned as IQueryable, as the specification names; the element type is that of the projected property.",
    "The joins of getRealmUsersByAttributeNameAndValue, getRealmUsersByAttributeNameAndLongValue, getChildRoles and getChildRolesFromParentIds are query-syntax joins, which keep the row multiplicity of the JPQL join; getChildRolesFromParentIds applies Distinct as in the input.",
    "userCountInGroups returns IQueryable<int> from SqlQueryRaw, because a count is scalar; the IN list is passed as JSON and read with OPENJSON, which needs SQL Server compatibility level 130 or higher; an empty list gives 0, as the input count does.",
    "The implicit path in m.user.realmId of userCountInGroups becomes an inner join to USER_ENTITY, as the JPQL implicit join does.",
    "Lower-case comparisons (lower(...) like) are translated to EF.Functions.Like over ToLower(), which SQL Server renders as LOWER(); the pattern of getRoleIdsByNameContainingFromIdList is built on the client with the same text.",
    "Hibernate-specific and lifecycle parts are not translated: @Nationalized, @Access, @Fetch, @BatchSize, UniqueConstraint, @PrePersist/@PreUpdate timestamp callbacks, and the accessor logic of Optional, enum and value-splitting setters; the Hibernate @Version becomes [ConcurrencyCheck], which does not increment the value.",
    "UserEntity.emailConstraint is initialized with Guid.NewGuid() instead of KeycloakModelUtils.generateId(), which is not part of the excerpt; it only affects new instances, not the queries.",
    "Every table is written as {{schema}}.TABLE in table annotations and in the SQL text.",
    "Nullable reference types: foreign keys and optional values are nullable; key values and the non-nullable navigations use null-forgiving initializers. Some warnings from ToLower or Contains on nullable strings may remain, but no error is expected.",
    "No tool, search, file access or code execution was used; the translation was not compiled or run against the database."
  ]
}
```