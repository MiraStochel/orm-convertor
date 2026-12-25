FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.attributes))]
    public ClientEntity client { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET", TypeName = "varchar(255)")]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN", TypeName = "varchar(255)")]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE", TypeName = "varchar(255)")]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int? notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool publicClient { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool fullScopeAllowed { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [InverseProperty(nameof(WebOriginEntity.client))]
    public ICollection<WebOriginEntity> webOrigins { get; set; } = new List<WebOriginEntity>();

    [InverseProperty(nameof(RedirectUriEntity.client))]
    public ICollection<RedirectUriEntity> redirectUris { get; set; } = new List<RedirectUriEntity>();

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL", TypeName = "varchar(255)")]
    public string? rootUrl { get; set; }

    [Column("BASE_URL", TypeName = "varchar(255)")]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL", TypeName = "varchar(255)")]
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
    public int? nodeReRegistrationTimeout { get; set; }

    [InverseProperty(nameof(ScopeMappingEntity.client))]
    public ICollection<ScopeMappingEntity> scopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// One row of the element collection ClientEntity.webOrigins.
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.webOrigins))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// One row of the element collection ClientEntity.redirectUris.
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.redirectUris))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// One row of the element collection ClientEntity.scopeMappingIds.
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(roleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.scopeMappingIds))]
    public ClientEntity client { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    [InverseProperty(nameof(ClientScopeEntity.attributes))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(2048)")]
    public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(clientScopeId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(255)")]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    // Element collection over CLIENT_SCOPE_ROLE_MAPPING; its rows are the ones of ClientScopeRoleMappingEntity.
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
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    [InverseProperty(nameof(ClientScopeEntity.scopeMappingIds))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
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
    [Column("COMPOSITE", TypeName = "varchar(36)")]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity parentRole { get; set; } = null!;

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("TYPE", TypeName = "varchar(255)")]
    public string? type { get; set; }

    [Column("USER_LABEL", TypeName = "varchar(255)")]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.credentials))]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA", TypeName = "varchar(max)")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int? priority { get; set; }

    // Needed just for backwards compatibility when migrating old credentials
    [Column("SALT", TypeName = "varbinary(16)")]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int? version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(identityProvider), nameof(USER_ID))]
public class FederatedIdentityEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.federatedIdentities))]
    public UserEntity user { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")]
    public string identityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")]
    public string? userName { get; set; }

    [Column("TOKEN", TypeName = "varchar(max)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    [InverseProperty(nameof(GroupEntity.attributes))]
    public GroupEntity group { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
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
    // ID set in the PARENT column to mark the group as top level.
    public const string TOP_PARENT_ID = " ";

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("PARENT_GROUP", TypeName = "varchar(36)")]
    public string parentId { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realm { get; set; }

    [Column("TYPE")]
    public int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    // For a group of type ORGANIZATION this points to the organization that owns the group.
    [Column("ORG_ID", TypeName = "varchar(255)")]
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
[PrimaryKey(nameof(roleId), nameof(GROUP_ID))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity group { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME", TypeName = "varchar(255)")]
    public string protocolMapper { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.protocolMappers))]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")]
    public string? CLIENT_SCOPE_ID { get; set; }

    [ForeignKey(nameof(CLIENT_SCOPE_ID))]
    [InverseProperty(nameof(ClientScopeEntity.protocolMappers))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    [InverseProperty(nameof(RoleEntity.attributes))]
    public RoleEntity role { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool clientRole { get; set; }

    [Column("CLIENT", TypeName = "varchar(36)")]
    public string? clientId { get; set; }

    // Ensures that either name+client or name+realm are unique.
    [Column("CLIENT_REALM_CONSTRAINT", TypeName = "varchar(255)")]
    public string? clientRealmConstraint { get; set; }

    [InverseProperty(nameof(RoleAttributeEntity.role))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.attributes))]
    public UserEntity user { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH", TypeName = "binary(64)")]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE", TypeName = "binary(64)")]
    public byte[]? longValueHashLowerCase { get; set; }

    [Column("LONG_VALUE", TypeName = "nvarchar(max)")]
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
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    [InverseProperty(nameof(UserConsentEntity.grantedClientScopes))]
    public UserConsentEntity userConsent { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string scopeId { get; set; } = null!;

    // Holds the stored text; NOT_AVAILABLE_PARAM stands for "no parameter".
    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string parameter { get; set; } = NOT_AVAILABLE_PARAM;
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER", TypeName = "varchar(36)")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID", TypeName = "varchar(255)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USERNAME", TypeName = "nvarchar(255)")]
    public string? username { get; set; }

    [Column("FIRST_NAME", TypeName = "nvarchar(255)")]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME", TypeName = "nvarchar(255)")]
    public string? lastName { get; set; }

    [Column("EMAIL", TypeName = "varchar(255)")]
    public string? email { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool emailVerified { get; set; }

    // Allows unique email constraints to be switched on and off in the realm settings.
    [Column("EMAIL_CONSTRAINT", TypeName = "varchar(255)")]
    public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? realmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.user))]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.user))]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.user))]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.user))]
    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK", TypeName = "varchar(255)")]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName = "varchar(255)")]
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
[PrimaryKey(nameof(groupId), nameof(USER_ID))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string membershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(action), nameof(USER_ID))]
public class UserRequiredActionEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.requiredActions))]
    public UserEntity user { get; set; } = null!;

    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(roleId), nameof(USER_ID))]
public class UserRoleMappingEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string roleId { get; set; } = null!;
}
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.id == id && realm != null && client.realmId == realm);
    }
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole && realm != null && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
    }
}
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string? clientId, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => clientId != null && client.clientId == clientId
                && realm != null && client.realmId == realm)
            .Select(client => client.id);
    }
}
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string? clientId, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => clientId != null && client.clientId == clientId
                && realm != null && client.realmId == realm);
    }
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
    {
        return ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
    }
}
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(scope => realm != null && scope.realmId == realm)
            .Select(scope => scope.id);
    }
}
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string? realm, string? protocol)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(S => realm != null && S.realmId == realm
                && protocol != null && S.protocol == protocol);
    }
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        return ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>().Any(u => cred.USER_ID == u.id && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId);
    }
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
    }
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string? realmId, string identityProvider, string? userId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.USER_ID == u.id
                && realmId != null && link.realmId == realmId
                && link.identityProvider == identityProvider
                && userId != null && link.userId == userId));
    }
}
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string? value)
    {
        return ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.name == name && value != null && attr.value == value);
    }
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string? realm, string parent)
    {
        return ctx.Set<GroupEntity>()
            .Where(u => realm != null && u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
    }
}
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string? realm, IEnumerable<string> parentIds)
    {
        return ctx.Set<GroupEntity>()
            .Where(g => realm != null && g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
    }
}
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
    }
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId);
    }
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
    }
}
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .OrderBy(role => role.name);
    }
}
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string? name, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => name != null && role.name == name
                && client != null && role.clientId == client);
    }
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string? name, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => name != null && role.name == name
                && client != null && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string? client, string? search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && realm != null && role.realmId == realm)
            .OrderBy(role => role.name);
    }
}
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && realm != null && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && name != null && role.name == name
                && realm != null && role.realmId == realm);
    }
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && name != null && role.name == name
                && realm != null && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string? realm, string? search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole
                && realm != null && role.realmId == realm
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string? realm, IEnumerable<string> ids)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string? realm, string? search, IEnumerable<string> ids)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm
                && search != null
                && EF.Functions.Like(role.name!.ToLower(), ("%" + search + "%").ToLower())
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
    {
        return from r in ctx.Set<RoleEntity>()
               join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.CHILD_ROLE
               where c.COMPOSITE == parentRoleId
               select r;
    }
}
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
    {
        return (from r in ctx.Set<RoleEntity>()
                join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.CHILD_ROLE
                where parentRoleIds.Contains(c.COMPOSITE)
                select r).Distinct();
    }
}
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string? clientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.USER_ID == userId
                && clientId != null && consent.clientId == clientId);
    }
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string? clientStorageProvider, string? externalClientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.USER_ID == userId
                && clientStorageProvider != null && consent.clientStorageProvider == clientStorageProvider
                && externalClientId != null && consent.externalClientId == externalClientId);
    }
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.USER_ID == userId);
    }
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string? username, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => username != null && u.username == username
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string? email, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => email != null && u.email == email
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string? lastName, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => lastName != null && u.lastName == lastName
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string? first, string? last, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => first != null && u.firstName == first
                && last != null && u.lastName == last
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string? clientInternalId, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => clientInternalId != null && u.serviceAccountClientLink == clientInternalId
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    // Hibernate removes repeated entities from the result list of the join, so each user is returned once.
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string? realmId, string name, string? value)
    {
        return ctx.Set<UserEntity>()
            .Where(u => realmId != null && u.realmId == realmId
                && value != null
                && u.attributes.Any(attr => attr.name == name && attr.value == value));
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    // Hibernate removes repeated entities from the result list of the join, so each user is returned once.
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string? realmId, string name, byte[]? longValueHash)
    {
        return ctx.Set<UserEntity>()
            .Where(u => realmId != null && u.realmId == realmId
                && longValueHash != null
                && u.attributes.Any(attr => attr.name == name && attr.longValueHash == longValueHash));
    }
}
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.USER_ID == userId && m.groupId == groupId);
    }
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.USER_ID == userId);
    }
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    // Yields exactly one row, 0 when nothing matches, as the ungrouped count of the source does.
    public static IQueryable userCountInGroups(DbContext ctx, string? realmId, IEnumerable<string> groupIds)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => realmId != null && m.user.realmId == realmId && groupIds.Contains(m.groupId))
            .GroupBy(m => 1)
            .Select(g => (long?)g.LongCount())
            .DefaultIfEmpty()
            .Select(c => c ?? 0L);
    }
}
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId && m.roleId == roleId);
    }
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId);
    }
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId)
            .Select(m => m.roleId);
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored.",
    "The interface supplied a system prompt with general agent instructions and an environment description (working directory, operating system, shell, current date, model name); it was not used for the translation, only the model name was used for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both frameworks alone.",
    "The Java package name is used unchanged as the C# namespace, and the property names keep their camelCase spelling. Each query method has the exact name of its named query; its static class has the same name in PascalCase with the suffix Query, because a C# method cannot have the name of its class.",
    "The parameters of each method follow the order of their first appearance in the HQL text. Collection parameters are declared as IEnumerable<string>, so that an array, a list or a set can be passed.",
    "The HQL paths USER_ID and GROUP_ID, which are no declared attributes of the entities, are read as the foreign key columns of the associations user and group. The foreign key properties that EF Core needs beside the navigations are named after their columns (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID).",
    "In HQL a comparison with a null parameter is never true, whereas EF Core turns it into IS NULL. Comparisons with nullable columns therefore carry a guard 'parameter != null', so that a null parameter returns no row.",
    "getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue join a collection. It is assumed, from memory of Hibernate 6 and later, that the result list removes repeated entities of such a query, so a user with several matching attributes is returned once; this is written with Any instead of a join.",
    "userCountInGroups returns an IQueryable with exactly one row of type long, which is 0 when nothing matches. COUNT over the non-nullable USER_ID equals the count of the rows.",
    "LIKE is assumed to be sent by Hibernate to SQL Server without an ESCAPE clause and without rewriting the pattern, so EF.Functions.Like with the unchanged pattern is equivalent. In getRoleIdsByNameContainingFromIdList the pattern is concatenated and lower-cased in the client, which makes no difference under the case-insensitive collation apart from exotic characters.",
    "Column types, lengths and nullability follow the given DDL where the Java annotations differ or are silent. String parameters compared with varchar columns are therefore sent as varchar, while the JDBC driver sends nvarchar by default; a difference is possible only for characters outside code page 1252 or characters with special Unicode comparison rules.",
    "The columns CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY and CREDENTIAL.VERSION are nullable in the database but primitive int in Java; they are mapped as int? so that a NULL does not make the materialization fail.",
    "EF Core cannot map a collection of strings to a table of its own. The element collections webOrigins, redirectUris and scopeMappingIds of ClientEntity are navigations to the added entity classes WebOriginEntity, RedirectUriEntity and ScopeMappingEntity. ClientScopeEntity.scopeMappingIds is a navigation to ClientScopeRoleMappingEntity, which already maps the table CLIENT_SCOPE_ROLE_MAPPING.",
    "The @Version attribute of CredentialEntity is mapped with [ConcurrencyCheck]; EF Core does not increment the value by itself.",
    "Behaviour outside the mapping is not translated: equals and hashCode, the IdClass key classes, the PrePersist and PreUpdate callbacks, cascade and orphan removal settings, batch sizes, unique constraint declarations and accessor logic such as UserAttributeEntity.getValue/setValue, UserConsentClientScopeEntity.getParameter, UserGroupMembershipEntity.getMembershipType, UserEntity.setEmail and the RoleEntity setters. The properties hold the stored column values.",
    "KeycloakModelUtils.generateId, the initial value of UserEntity.emailConstraint, is assumed to produce a random UUID text and is replaced by Guid.NewGuid().ToString().",
    "All queries are written in LINQ, so there is no file of role SqlQuery."
  ]
}
```