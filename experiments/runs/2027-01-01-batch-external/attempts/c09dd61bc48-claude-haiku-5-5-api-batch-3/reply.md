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

    [InverseProperty("client")]
    public ICollection<ClientWebOrigin> webOrigins { get; set; } = new List<ClientWebOrigin>();

    [InverseProperty("client")]
    public ICollection<ClientRedirectUri> redirectUris { get; set; } = new List<ClientRedirectUri>();

    [InverseProperty("client")]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty("client")]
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

    [InverseProperty("client")]
    public ICollection<ClientScopeMapping> scopeMappingIds { get; set; } = new List<ClientScopeMapping>();
}
```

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

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
    public string? value { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;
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
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? protocol { get; set; }

    [InverseProperty("clientScope")]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty("clientScope")]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    [InverseProperty("clientScope")]
    public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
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

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(2048)")]
    public string? value { get; set; }

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity clientScope { get; set; } = null!;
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
    [Column("SCOPE_ID", TypeName = "varchar(255)")]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string clientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool defaultScope { get; set; }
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

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity clientScope { get; set; } = null!;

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

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity parentRole { get; set; } = null!;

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
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA", TypeName = "varchar(max)")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int? priority { get; set; }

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
[PrimaryKey(nameof(USER_ID), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")]
    public string identityProvider { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")]
    public string? userName { get; set; }

    [Column("TOKEN", TypeName = "varchar(max)")]
    public string? token { get; set; }

    [ForeignKey(nameof(USER_ID))]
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
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity group { get; set; } = null!;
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

    [Column("ORG_ID", TypeName = "varchar(255)")]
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
[PrimaryKey(nameof(GROUP_ID), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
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
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")]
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
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity role { get; set; } = null!;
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

    [Column("CLIENT_REALM_CONSTRAINT", TypeName = "varchar(255)")]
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
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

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

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;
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

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string parameter { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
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
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER", TypeName = "varchar(36)")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID", TypeName = "varchar(255)")]
    public string? externalClientId { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? lastUpdatedDate { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [InverseProperty("userConsent")]
    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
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

    [Column("EMAIL_CONSTRAINT", TypeName = "varchar(255)")]
    public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? realmId { get; set; }

    [InverseProperty("user")]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty("user")]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty("user")]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty("user")]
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
[PrimaryKey(nameof(USER_ID), nameof(groupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string membershipType { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;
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
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string action { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;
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
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string roleId { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;
}
```

FILE: ClientWebOrigin.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(ClientWebOrigin.value))]
public class ClientWebOrigin
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;
}
```

FILE: ClientRedirectUri.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(ClientRedirectUri.value))]
public class ClientRedirectUri
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;
}
```

FILE: ClientScopeMapping.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(ROLE_ID))]
public class ClientScopeMapping
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(client => id != null && realm != null && client.id == id && client.realmId == realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable<string> getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole && realm != null && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQueryable<string> findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => clientId != null && client.clientId == clientId && realm != null && client.realmId == realm)
            .Select(client => client.id);
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => clientId != null && client.clientId == clientId && realm != null && client.realmId == realm);
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable<string> clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => clientId != null && m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => realm != null && scope.realmId == realm)
            .Select(scope => scope.id);
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => realm != null && scope.realmId == realm && protocol != null && scope.protocol == protocol);
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        var users = ctx.Set<UserEntity>();
        return ctx.Set<CredentialEntity>()
            .Where(cred => users.Any(u => cred.user == u && userId != null && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => userId != null && link.USER_ID == userId);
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
            .Where(link => userId != null && link.USER_ID == userId && identityProvider != null && link.identityProvider == identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
    {
        var links = ctx.Set<FederatedIdentityEntity>();
        return ctx.Set<UserEntity>()
            .Where(u => links.Any(link => link.USER_ID == u.id
                && realmId != null && link.realmId == realmId
                && identityProvider != null && link.identityProvider == identityProvider
                && userId != null && link.userId == userId));
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>()
            .Where(attr => name != null && attr.name == name && value != null && attr.value == value);
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable<string> getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(u => realm != null && u.realm == realm && u.type == 0 && parent != null && u.parentId == parent)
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
    public static IQueryable<string> getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => realm != null && g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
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
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId && roleId != null && m.roleId == roleId);
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId);
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId)
            .Select(m => m.roleId);
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.user.id == userId && clientId != null && consent.clientId == clientId);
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
            .Where(consent => userId != null && consent.user.id == userId
                && clientStorageProvider != null && consent.clientStorageProvider == clientStorageProvider
                && externalClientId != null && consent.externalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.user.id == userId);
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
            .Where(role => client != null && role.clientId == client)
            .OrderBy(role => role.name);
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .Select(role => role.id);
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => name != null && role.name == name && client != null && role.clientId == client);
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQueryable<string> getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => name != null && role.name == name && client != null && role.clientId == client)
            .Select(role => role.id);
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
            .Where(role => client != null && role.clientId == client
                && (EF.Functions.Like(role.name.ToLower(), search) || EF.Functions.Like(role.description.ToLower(), search)))
            .OrderBy(role => role.name);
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
            .Where(role => realm != null && role.clientRole == false && role.realmId == realm)
            .OrderBy(role => role.name);
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.clientRole == false && role.realmId == realm)
            .Select(role => role.id);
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
            .Where(role => role.clientRole == false && name != null && role.name == name && realm != null && role.realmId == realm);
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable<string> getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && name != null && role.name == name && realm != null && role.realmId == realm)
            .Select(role => role.id);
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
            .Where(role => role.clientRole == false && realm != null && role.realmId == realm
                && (EF.Functions.Like(role.name.ToLower(), search) || EF.Functions.Like(role.description.ToLower(), search)))
            .OrderBy(role => role.name);
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQueryable<string> getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        var pattern = ("%" + search + "%").ToLower();
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm
                && EF.Functions.Like(role.name.ToLower(), pattern)
                && ids.Contains(role.id))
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
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
    {
        var composites = ctx.Set<CompositeRoleEntity>();
        return ctx.Set<RoleEntity>()
            .Join(composites, r => r.id, c => c.childRole.id, (r, c) => new { r, c })
            .Where(x => parentRoleId != null && x.c.parentRole.id == parentRoleId)
            .Select(x => x.r);
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
    {
        var composites = ctx.Set<CompositeRoleEntity>();
        return ctx.Set<RoleEntity>()
            .Join(composites, r => r.id, c => c.childRole.id, (r, c) => new { r, c })
            .Where(x => parentRoleIds.Contains(x.c.parentRole.id))
            .Select(x => x.r)
            .Distinct();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => username != null && u.username == username && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => email != null && u.email == email && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => lastName != null && u.lastName == lastName && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => first != null && u.firstName == first && last != null && u.lastName == last && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => clientInternalId != null && u.serviceAccountClientLink == clientInternalId && realmId != null && u.realmId == realmId);
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
        => ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && x.u.realmId == realmId
                && name != null && x.attr.name == name
                && value != null && x.attr.value == value)
            .Select(x => x.u);
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
        => ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && x.u.realmId == realmId
                && name != null && x.attr.name == name
                && longValueHash != null && x.attr.longValueHash == longValueHash)
            .Select(x => x.u);
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && m.USER_ID == userId && groupId != null && m.groupId == groupId);
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQueryable<long> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = "SELECT COUNT_BIG(m.[USER_ID]) FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID] WHERE u.[REALM_ID] = @realmId AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON(@groupIds))";
        return ctx.Database.SqlQueryRaw<long>(sql,
            new SqlParameter("realmId", (object?)realmId ?? DBNull.Value),
            new SqlParameter("groupIds", JsonSerializer.Serialize(groupIds ?? Array.Empty<string>())));
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID])
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @realmId
  AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON(@groupIds));
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId && roleId != null && m.roleId == roleId);
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQueryable<string> userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId)
            .Select(m => m.roleId);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace org.keycloak.models.jpa.entities taken from the Java package; all files use file-scoped namespaces. Query classes are named <queryName>Query because a class cannot share the name of its method.",
    "All 25 tables of the DDL are mapped: 22 entity classes from the Java files plus ClientWebOrigin (WEB_ORIGINS), ClientRedirectUri (REDIRECT_URIS) and ClientScopeMapping (SCOPE_MAPPING) for the element collections of ClientEntity. The element collection of ClientScopeEntity is mapped through ClientScopeRoleMappingEntity, the entity of the same table.",
    "KEYCLOAK_ROLE.REALM is not mapped, because the Java RoleEntity does not map it; the DISTINCT of getChildRolesFromParentIds therefore runs over the mapped columns, as in Hibernate.",
    "Composite keys use [PrimaryKey]; the Java IdClass Key classes are omitted because EF Core needs no key class. Java equals/hashCode, accessor logic (UserAttributeEntity.getValue, UserConsentClientScopeEntity.getParameter as Optional, MembershipType enum), lifecycle callbacks (@PrePersist/@PreUpdate), cascade and orphanRemoval settings, unique constraints, @Access and @Nationalized attributes are not translated; the types of the columns are stated with TypeName instead.",
    "Foreign keys: each relationship has a scalar property named after its FK column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID) and a navigation with [ForeignKey]. The HQL references m.USER_ID, m.GROUP_ID, link.USER_ID match no Java attribute of their entity; they are read as these FK columns, which is the only meaning that makes the queries resolvable.",
    "FederatedIdentityEntity.userId maps FEDERATED_USER_ID, and the scalar USER_ID maps the FK column; both are kept apart as in the Java entity.",
    "Nullable columns are nullable in C#; the Java primitive types of nullable columns (NOT_BEFORE and NODE_REREG_TIMEOUT of CLIENT, PRIORITY and VERSION of CREDENTIAL, TYPE of KEYCLOAK_GROUP is NOT NULL and stays int) become int?. The Java @Version of CREDENTIAL becomes [ConcurrencyCheck]; EF Core concurrency handling of the writes is not otherwise configured.",
    "Column types follow the DDL through TypeName (varchar, nvarchar, binary(64), varbinary(16), varchar(max), nvarchar(max)), so that EF Core types the parameters of comparisons like the columns do.",
    "UserEntity.emailConstraint keeps its Java default, translated to Guid.NewGuid().ToString(); the value is overwritten by the value read from the database.",
    "Null semantics: the caller runs EF Core with non-relational null semantics, where an equality with a captured null becomes IS NULL. Hibernate binds a null parameter in an equality as = NULL and returns no rows. Every nullable parameter in an equality is therefore guarded with 'parameter != null &&', so that a null argument returns no rows, as Hibernate does. This assumes Hibernate's behaviour for null parameters is as stated.",
    "Collection parameters (parentIds, parentRoleIds, ids, groupIds) are assumed not to be null; Contains is used for the HQL 'in' operator, and an empty collection gives no rows in both.",
    "LIKE: the column is lowered with ToLower() (SQL LOWER), the pattern is lowered on the client with the invariant culture, and EF.Functions.Like is used without an ESCAPE clause, as in HQL. The collation CI_AS makes the case handling equal in practice.",
    "getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue use SelectMany, so that the join of HQL 'join u.attributes attr' keeps one row per matching attribute, as Hibernate does without DISTINCT.",
    "getRealmUsersByAttributeNameAndLongValue compares byte[] with ==, which EF Core translates to a binary comparison against the binary(64) column. This translation was not verified against a running provider.",
    "userCountInGroups returns IQueryable<long> through ctx.Database.SqlQueryRaw<long>, because a count over entities cannot be an IQueryable with one row for an empty result. The SQL uses COUNT_BIG (bigint, as the HQL count is a long), an inner join to USER_ENTITY for the realm (the implicit join of m.user.realmId), and the group identifiers are passed as a JSON array through OPENJSON. The same statement is in userCountInGroups.sql; the C# code repeats it because the .sql file is not compiled.",
    "getChildRoles and getChildRolesFromParentIds use an inner join (HQL 'join'), with the join key r.id = c.childRole.id; getChildRolesFromParentIds adds Distinct for the HQL 'select distinct'.",
    "Ordering is kept where the HQL has order by; rows with equal sort keys have no defined order in either language.",
    "Method names and parameter names keep the spelling of the HQL query and parameters, including lower camel case, as the rules require; parameters are in the order of their first appearance in the query text.",
    "Entity properties keep the spelling of the Java fields and getters (for example id, realmId, clientId), not PascalCase, as the rules require.",
    "Element and helper entities, static constants (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM) are kept; EF Core ignores static members.",
    "The caller's context is used with ctx.Set<T>() only; no tracking or query-splitting options are set by the translation.",
    "The translation was not compiled or run; the assumptions above about EF Core and SQL Server behaviour are made from knowledge only."
  ]
}
```