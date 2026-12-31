FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string clientId { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    public string? value { get; set; }

    [ForeignKey(nameof(clientId))]
    public ClientEntity client { get; set; } = null!;
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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

    [NotMapped]
    public HashSet<string> webOrigins { get; set; } = new();

    [NotMapped]
    public HashSet<string> redirectUris { get; set; } = new();

    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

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

    [NotMapped]
    public HashSet<string> scopeMappingIds { get; set; } = new();
}

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(value))]
public class ClientWebOriginEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string clientId { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string value { get; set; } = null!;
}

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(value))]
public class ClientRedirectUriEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string clientId { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string value { get; set; } = null!;
}

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(roleId))]
public class ClientScopeMappingEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string clientId { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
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
[PrimaryKey(nameof(clientScopeId), nameof(name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string clientScopeId { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? value { get; set; }

    [ForeignKey(nameof(clientScopeId))]
    public ClientScopeEntity clientScope { get; set; } = null!;
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(clientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(36)]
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

    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    [NotMapped]
    public HashSet<string> scopeMappingIds { get; set; } = new();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(roleId))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string clientScopeId { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string roleId { get; set; } = null!;

    [ForeignKey(nameof(clientScopeId))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [ForeignKey(nameof(roleId))]
    public RoleEntity role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(parentRoleId), nameof(childRoleId))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")]
    [MaxLength(36)]
    public string parentRoleId { get; set; } = null!;

    [Column("CHILD_ROLE")]
    [MaxLength(36)]
    public string childRoleId { get; set; } = null!;

    [ForeignKey(nameof(parentRoleId))]
    public RoleEntity parentRole { get; set; } = null!;

    [ForeignKey(nameof(childRoleId))]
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
    [MaxLength(36)]
    public string? userId { get; set; }

    [ForeignKey(nameof(userId))]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int priority { get; set; }

    [Column("SALT")]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(userEntityId), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string userEntityId { get; set; } = null!;

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    [MaxLength(255)]
    public string identityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME")]
    public string? userName { get; set; }

    [Column("TOKEN")]
    public string? token { get; set; }

    [ForeignKey(nameof(userEntityId))]
    public UserEntity user { get; set; } = null!;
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
    [MaxLength(36)]
    public string? groupId { get; set; }

    [ForeignKey(nameof(groupId))]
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

    [Column("ORG_ID")]
    public string? organizationId { get; set; }

    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string groupId { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string roleId { get; set; } = null!;

    [ForeignKey(nameof(groupId))]
    public GroupEntity group { get; set; } = null!;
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
    [MaxLength(36)]
    public string? clientId { get; set; }

    [ForeignKey(nameof(clientId))]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    [MaxLength(36)]
    public string? clientScopeId { get; set; }

    [ForeignKey(nameof(clientScopeId))]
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
    [MaxLength(36)]
    public string? roleId { get; set; }

    [ForeignKey(nameof(roleId))]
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
    [MaxLength(36)]
    public string? userId { get; set; }

    [ForeignKey(nameof(userId))]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(userConsentId), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")]
    [MaxLength(36)]
    public string userConsentId { get; set; } = null!;

    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER")]
    [MaxLength(255)]
    public string parameter { get; set; } = null!;

    [ForeignKey(nameof(userConsentId))]
    public UserConsentEntity userConsent { get; set; } = null!;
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
    [MaxLength(36)]
    public string? userId { get; set; }

    [ForeignKey(nameof(userId))]
    public UserEntity? user { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    public string? externalClientId { get; set; }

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

    [Column("EMAIL_CONSTRAINT")]
    public string emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(userId), nameof(groupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string userId { get; set; } = null!;

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    public string? membershipType { get; set; }

    [ForeignKey(nameof(userId))]
    public UserEntity user { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(userId), nameof(action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string userId { get; set; } = null!;

    [Column("REQUIRED_ACTION")]
    [MaxLength(255)]
    public string action { get; set; } = null!;

    [ForeignKey(nameof(userId))]
    public UserEntity user { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(userId), nameof(roleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string userId { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string roleId { get; set; } = null!;

    [ForeignKey(nameof(userId))]
    public UserEntity user { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string? id, string? realm)
    {
        if (id == null || realm == null)
            return ctx.Set<ClientEntity>().Where(_ => false);

        return ctx.Set<ClientEntity>()
            .Where(client => client.id == id && client.realmId == realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable<string> getAlwaysDisplayInConsoleClients(DbContext ctx, string? realm)
    {
        if (realm == null)
            return ctx.Set<ClientEntity>().Where(_ => false).Select(client => client.id);

        return ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQueryable<string> findClientIdByClientId(DbContext ctx, string? clientId, string? realm)
    {
        if (clientId == null || realm == null)
            return ctx.Set<ClientEntity>().Where(_ => false).Select(client => client.id);

        return ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string? clientId, string? realm)
    {
        if (clientId == null || realm == null)
            return ctx.Set<ClientEntity>().Where(_ => false);

        return ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable<string> clientScopeClientMappingIdsByClient(DbContext ctx, string? clientId, bool defaultScope)
    {
        if (clientId == null)
            return ctx.Set<ClientScopeClientMappingEntity>().Where(_ => false).Select(m => m.clientScopeId);

        return ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string? realm)
    {
        if (realm == null)
            return ctx.Set<ClientScopeEntity>().Where(_ => false).Select(scope => scope.id);

        return ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm)
            .Select(scope => scope.id);
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string? realm, string? protocol)
    {
        if (realm == null || protocol == null)
            return ctx.Set<ClientScopeEntity>().Where(_ => false);

        return ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm && scope.protocol == protocol);
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string? userId)
    {
        if (userId == null)
            return ctx.Set<CredentialEntity>().Where(_ => false);

        return ctx.Set<CredentialEntity>()
            .Where(credential => credential.userId == userId)
            .OrderBy(credential => credential.priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string? userId)
    {
        if (userId == null)
            return ctx.Set<FederatedIdentityEntity>().Where(_ => false);

        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.userEntityId == userId);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(
        DbContext ctx,
        string? userId,
        string? identityProvider)
    {
        if (userId == null || identityProvider == null)
            return ctx.Set<FederatedIdentityEntity>().Where(_ => false);

        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.userEntityId == userId && link.identityProvider == identityProvider);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(
        DbContext ctx,
        string? realmId,
        string? identityProvider,
        string? userId)
    {
        if (realmId == null || identityProvider == null || userId == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        var links = ctx.Set<FederatedIdentityEntity>();

        return ctx.Set<UserEntity>()
            .Where(u => links.Any(link =>
                link.userEntityId == u.id &&
                link.realmId == realmId &&
                link.identityProvider == identityProvider &&
                link.userId == userId));
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(
        DbContext ctx,
        string? name,
        string? value)
    {
        if (name == null || value == null)
            return ctx.Set<GroupAttributeEntity>().Where(_ => false);

        return ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.name == name && attr.value == value);
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable<string> getGroupIdsByParent(DbContext ctx, string? realm, string? parent)
    {
        if (realm == null || parent == null)
            return ctx.Set<GroupEntity>().Where(_ => false).Select(group => group.id);

        return ctx.Set<GroupEntity>()
            .Where(group => group.realm == realm && group.type == 0 && group.parentId == parent)
            .OrderBy(group => group.name)
            .Select(group => group.id);
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQueryable<string> getChildGroupIdsByParentIds(
        DbContext ctx,
        string? realm,
        IEnumerable<string>? parentIds)
    {
        if (realm == null || parentIds == null)
            return ctx.Set<GroupEntity>().Where(_ => false).Select(group => group.id);

        return ctx.Set<GroupEntity>()
            .Where(group =>
                group.realm == realm &&
                group.type == 0 &&
                group.parentId != null &&
                parentIds.Contains(group.parentId))
            .Select(group => group.id);
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(
        DbContext ctx,
        string? groupId,
        string? roleId)
    {
        if (groupId == null || roleId == null)
            return ctx.Set<GroupRoleMappingEntity>().Where(_ => false);

        return ctx.Set<GroupRoleMappingEntity>()
            .Where(mapping => mapping.groupId == groupId && mapping.roleId == roleId);
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string? groupId)
    {
        if (groupId == null)
            return ctx.Set<GroupRoleMappingEntity>().Where(_ => false);

        return ctx.Set<GroupRoleMappingEntity>()
            .Where(mapping => mapping.groupId == groupId);
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string? groupId)
    {
        if (groupId == null)
            return ctx.Set<GroupRoleMappingEntity>().Where(_ => false).Select(mapping => mapping.roleId);

        return ctx.Set<GroupRoleMappingEntity>()
            .Where(mapping => mapping.groupId == groupId)
            .Select(mapping => mapping.roleId);
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string? client)
    {
        if (client == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        return ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .OrderBy(role => role.name);
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string? client)
    {
        if (client == null)
            return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.id);

        return ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(
        DbContext ctx,
        string? name,
        string? client)
    {
        if (name == null || client == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        return ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client);
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQueryable<string> getClientRoleIdByName(
        DbContext ctx,
        string? name,
        string? client)
    {
        if (name == null || client == null)
            return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.id);

        return ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(
        DbContext ctx,
        string? client,
        string? search)
    {
        if (client == null || search == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        return ctx.Set<RoleEntity>()
            .Where(role =>
                role.clientId == client &&
                (EF.Functions.Like(role.name!.ToLower(), search) ||
                 EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string? realm)
    {
        if (realm == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && role.realmId == realm)
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string? realm)
    {
        if (realm == null)
            return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.id);

        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(
        DbContext ctx,
        string? name,
        string? realm)
    {
        if (name == null || realm == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && role.name == name && role.realmId == realm);
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable<string> getRealmRoleIdByName(
        DbContext ctx,
        string? name,
        string? realm)
    {
        if (name == null || realm == null)
            return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.id);

        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && role.name == name && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(
        DbContext ctx,
        string? realm,
        string? search)
    {
        if (realm == null || search == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        return ctx.Set<RoleEntity>()
            .Where(role =>
                !role.clientRole &&
                role.realmId == realm &&
                (EF.Functions.Like(role.name!.ToLower(), search) ||
                 EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQueryable<string> getRoleIdsFromIdList(
        DbContext ctx,
        string? realm,
        IEnumerable<string>? ids)
    {
        if (realm == null || ids == null)
            return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.id);

        return ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(
        DbContext ctx,
        string? realm,
        string? search,
        IEnumerable<string>? ids)
    {
        if (realm == null || ids == null)
            return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.id);

        var pattern = ("%" + (search ?? "") + "%").ToLower();

        return ctx.Set<RoleEntity>()
            .Where(role =>
                role.realmId == realm &&
                EF.Functions.Like(role.name!.ToLower(), pattern) &&
                ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string? parentRoleId)
    {
        if (parentRoleId == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        var composites = ctx.Set<CompositeRoleEntity>();

        return ctx.Set<RoleEntity>()
            .Where(role => composites.Any(composite =>
                composite.childRoleId == role.id &&
                composite.parentRoleId == parentRoleId));
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(
        DbContext ctx,
        IEnumerable<string>? parentRoleIds)
    {
        if (parentRoleIds == null)
            return ctx.Set<RoleEntity>().Where(_ => false);

        var composites = ctx.Set<CompositeRoleEntity>();

        return ctx.Set<RoleEntity>()
            .Where(role => composites.Any(composite =>
                composite.childRoleId == role.id &&
                parentRoleIds.Contains(composite.parentRoleId)));
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(
        DbContext ctx,
        string? userId,
        string? clientId)
    {
        if (userId == null || clientId == null)
            return ctx.Set<UserConsentEntity>().Where(_ => false);

        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.userId == userId && consent.clientId == clientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(
        DbContext ctx,
        string? userId,
        string? clientStorageProvider,
        string? externalClientId)
    {
        if (userId == null || clientStorageProvider == null || externalClientId == null)
            return ctx.Set<UserConsentEntity>().Where(_ => false);

        return ctx.Set<UserConsentEntity>()
            .Where(consent =>
                consent.userId == userId &&
                consent.clientStorageProvider == clientStorageProvider &&
                consent.externalClientId == externalClientId);
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string? userId)
    {
        if (userId == null)
            return ctx.Set<UserConsentEntity>().Where(_ => false);

        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.userId == userId);
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(
        DbContext ctx,
        string? username,
        string? realmId)
    {
        if (username == null || realmId == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        return ctx.Set<UserEntity>()
            .Where(user => user.username == username && user.realmId == realmId);
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(
        DbContext ctx,
        string? email,
        string? realmId)
    {
        if (email == null || realmId == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        return ctx.Set<UserEntity>()
            .Where(user => user.email == email && user.realmId == realmId);
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(
        DbContext ctx,
        string? lastName,
        string? realmId)
    {
        if (lastName == null || realmId == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        return ctx.Set<UserEntity>()
            .Where(user => user.lastName == lastName && user.realmId == realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(
        DbContext ctx,
        string? first,
        string? last,
        string? realmId)
    {
        if (first == null || last == null || realmId == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        return ctx.Set<UserEntity>()
            .Where(user =>
                user.firstName == first &&
                user.lastName == last &&
                user.realmId == realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(
        DbContext ctx,
        string? clientInternalId,
        string? realmId)
    {
        if (clientInternalId == null || realmId == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        return ctx.Set<UserEntity>()
            .Where(user =>
                user.serviceAccountClientLink == clientInternalId &&
                user.realmId == realmId);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(
        DbContext ctx,
        string? realmId,
        string? name,
        string? value)
    {
        if (realmId == null || name == null || value == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        var users = ctx.Set<UserEntity>();
        var attributes = ctx.Set<UserAttributeEntity>();

        return users
            .Join(
                attributes,
                user => user.id,
                attr => attr.userId!,
                (user, attr) => new { user, attr })
            .Where(x =>
                x.user.realmId == realmId &&
                x.attr.name == name &&
                x.attr.value == value)
            .Select(x => x.user);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(
        DbContext ctx,
        string? realmId,
        string? name,
        byte[]? longValueHash)
    {
        if (realmId == null || name == null || longValueHash == null)
            return ctx.Set<UserEntity>().Where(_ => false);

        var users = ctx.Set<UserEntity>();
        var attributes = ctx.Set<UserAttributeEntity>();

        return users
            .Join(
                attributes,
                user => user.id,
                attr => attr.userId!,
                (user, attr) => new { user, attr })
            .Where(x =>
                x.user.realmId == realmId &&
                x.attr.name == name &&
                x.attr.longValueHash != null &&
                x.attr.longValueHash.SequenceEqual(longValueHash))
            .Select(x => x.user);
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(
        DbContext ctx,
        string? userId,
        string? groupId)
    {
        if (userId == null || groupId == null)
            return ctx.Set<UserGroupMembershipEntity>().Where(_ => false);

        return ctx.Set<UserGroupMembershipEntity>()
            .Where(mapping => mapping.userId == userId && mapping.groupId == groupId);
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(
        DbContext ctx,
        string? userId)
    {
        if (userId == null)
            return ctx.Set<UserGroupMembershipEntity>().Where(_ => false);

        return ctx.Set<UserGroupMembershipEntity>()
            .Where(mapping => mapping.userId == userId);
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQueryable<int> userCountInGroups(
        DbContext ctx,
        string? realmId,
        IEnumerable<string>? groupIds)
    {
        var memberships = ctx.Set<UserGroupMembershipEntity>();

        if (realmId == null || groupIds == null)
        {
            return memberships
                .Where(_ => false)
                .GroupBy(_ => 1)
                .Select(group => group.Count());
        }

        var users = ctx.Set<UserEntity>();

        return memberships
            .Join(
                users,
                mapping => mapping.userId,
                user => user.id,
                (mapping, user) => new { mapping, user })
            .Where(x =>
                x.user.realmId == realmId &&
                groupIds.Contains(x.mapping.groupId))
            .GroupBy(_ => 1)
            .Select(group => group.Count());
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(
        DbContext ctx,
        string? userId,
        string? roleId)
    {
        if (userId == null || roleId == null)
            return ctx.Set<UserRoleMappingEntity>().Where(_ => false);

        return ctx.Set<UserRoleMappingEntity>()
            .Where(mapping => mapping.userId == userId && mapping.roleId == roleId);
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(
        DbContext ctx,
        string? userId)
    {
        if (userId == null)
            return ctx.Set<UserRoleMappingEntity>().Where(_ => false);

        return ctx.Set<UserRoleMappingEntity>()
            .Where(mapping => mapping.userId == userId);
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQueryable<string> userRoleMappingIds(
        DbContext ctx,
        string? userId)
    {
        if (userId == null)
            return ctx.Set<UserRoleMappingEntity>().Where(_ => false).Select(mapping => mapping.roleId);

        return ctx.Set<UserRoleMappingEntity>()
            .Where(mapping => mapping.userId == userId)
            .Select(mapping => mapping.roleId);
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package org.keycloak.models.jpa.entities is preserved as the C# namespace.",
    "JPA @Id ManyToOne members are represented by scalar foreign-key properties that form the EF Core composite key together with the other key properties, plus navigation properties.",
    "Element-collection tables WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING are mapped by additional public entity classes; the original primitive collection properties are marked [NotMapped] to avoid primitive-collection JSON mapping. CLIENT_SCOPE_ROLE_MAPPING is mapped by ClientScopeRoleMappingEntity, so ClientScopeEntity.scopeMappingIds is [NotMapped].",
    "All @NamedQuery declarations are translated into deferred LINQ query methods with the original query and parameter names.",
    "Null checks were added where equality with a null parameter would otherwise differ under EF Core's C# null semantics from SQL three-valued equality.",
    "Composite keys and key string lengths are mapped with [PrimaryKey] and [MaxLength] so the SQL Server provider accepts the model without schema generation or validation.",
    "Database-generated constraints, indexes, unique constraints, cascade-delete behavior, lifecycle callbacks and Java Key classes are not part of query row semantics and were not represented by attributes."
  ]
}
```