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

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty(nameof(ClientWebOriginEntity.client))]
    public ICollection<ClientWebOriginEntity> webOrigins { get; set; } = new List<ClientWebOriginEntity>();

    [InverseProperty(nameof(ClientRedirectUriEntity.client))]
    public ICollection<ClientRedirectUriEntity> redirectUris { get; set; } = new List<ClientRedirectUriEntity>();

    [InverseProperty(nameof(ScopeMappingEntity.client))]
    public ICollection<ScopeMappingEntity> scopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientAttributeEntity.CLIENT_ID), nameof(ClientAttributeEntity.name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
    public string? value { get; set; }
}
```

FILE: ClientWebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientWebOriginEntity.CLIENT_ID), nameof(ClientWebOriginEntity.value))]
public class ClientWebOriginEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;
}
```

FILE: ClientRedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientRedirectUriEntity.CLIENT_ID), nameof(ClientRedirectUriEntity.value))]
public class ClientRedirectUriEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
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

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ScopeMappingEntity.CLIENT_ID), nameof(ScopeMappingEntity.ROLE_ID))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;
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

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeAttributeEntity.SCOPE_ID), nameof(ClientScopeAttributeEntity.name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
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
[PrimaryKey(nameof(ClientScopeClientMappingEntity.clientId), nameof(ClientScopeClientMappingEntity.clientScopeId))]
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
[PrimaryKey(nameof(ClientScopeRoleMappingEntity.SCOPE_ID), nameof(ClientScopeRoleMappingEntity.ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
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
[PrimaryKey(nameof(CompositeRoleEntity.COMPOSITE), nameof(CompositeRoleEntity.CHILD_ROLE))]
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
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("SALT", TypeName = "varbinary(16)")]
    public byte[]? salt { get; set; }

    [Column("TYPE", TypeName = "varchar(255)")]
    public string? type { get; set; }

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("USER_LABEL", TypeName = "varchar(255)")]
    public string? userLabel { get; set; }

    [Column("SECRET_DATA", TypeName = "varchar(max)")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int? priority { get; set; }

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
[PrimaryKey(nameof(FederatedIdentityEntity.identityProvider), nameof(FederatedIdentityEntity.USER_ID))]
public class FederatedIdentityEntity
{
    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")]
    public string identityProvider { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")]
    public string? userName { get; set; }

    [Column("TOKEN", TypeName = "varchar(max)")]
    public string? token { get; set; }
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

    [InverseProperty(nameof(GroupAttributeEntity.group))]
    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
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

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity group { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupRoleMappingEntity.roleId), nameof(GroupRoleMappingEntity.GROUP_ID))]
public class GroupRoleMappingEntity
{
    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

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

    [ForeignKey(nameof(ROLE_ID))]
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
    [Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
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
    public string? emailConstraint { get; set; }

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? realmId { get; set; }

    [Column("FEDERATION_LINK", TypeName = "varchar(255)")]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName = "varchar(255)")]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.user))]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.user))]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.user))]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.user))]
    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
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

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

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

    [InverseProperty(nameof(UserConsentClientScopeEntity.userConsent))]
    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserConsentClientScopeEntity.USER_CONSENT_ID), nameof(UserConsentClientScopeEntity.scopeId), nameof(UserConsentClientScopeEntity.parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    public UserConsentEntity userConsent { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string parameter { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserRequiredActionEntity.REQUIRED_ACTION), nameof(UserRequiredActionEntity.USER_ID))]
public class UserRequiredActionEntity
{
    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string action { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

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
[PrimaryKey(nameof(UserRoleMappingEntity.roleId), nameof(UserRoleMappingEntity.USER_ID))]
public class UserRoleMappingEntity
{
    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string roleId { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserGroupMembershipEntity.groupId), nameof(UserGroupMembershipEntity.USER_ID))]
public class UserGroupMembershipEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string groupId { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string membershipType { get; set; } = null!;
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
    public static IQueryable userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT CAST(COUNT(m.[USER_ID]) AS bigint) AS [Value]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
            WHERE u.[REALM_ID] = @realmId
              AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON(@groupIdsJson))
            """;
        string groupIdsJson = JsonSerializer.Serialize(groupIds);
        return ctx.Database.SqlQueryRaw<long>(
            sql,
            new SqlParameter("@realmId", realmId),
            new SqlParameter("@groupIdsJson", groupIdsJson));
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT CAST(COUNT(m.[USER_ID]) AS bigint) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @realmId
  AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON(@groupIdsJson))
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
    {
        return ctx.Set<ClientEntity>().Where(c => c.id == id && c.realmId == realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(c => c.alwaysDisplayInConsole == true && c.realmId == realm)
            .OrderBy(c => c.clientId)
            .Select(c => c.id);
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string clientId, string realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(c => c.clientId == clientId && c.realmId == realm)
            .Select(c => c.id);
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
    {
        return ctx.Set<ClientEntity>().Where(c => c.clientId == clientId && c.realmId == realm);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
    {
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
    public static IQueryable getClientScopeIds(DbContext ctx, string realm)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(s => s.realmId == realm)
            .Select(s => s.id);
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
    {
        return ctx.Set<ClientScopeEntity>().Where(s => s.realmId == realm && s.protocol == protocol);
    }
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
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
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

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
    {
        return ctx.Set<FederatedIdentityEntity>().Where(link => link.USER_ID == userId);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
    }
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
        IQueryable<FederatedIdentityEntity> links = ctx.Set<FederatedIdentityEntity>();
        return ctx.Set<UserEntity>()
            .Where(u => links.Any(link => link.USER_ID == u.id
                && link.realmId == realmId
                && link.identityProvider == identityProvider
                && link.userId == userId));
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
    {
        return ctx.Set<GroupAttributeEntity>().Where(attr => attr.name == name && attr.value == value);
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string realm, string parent)
    {
        return ctx.Set<GroupEntity>()
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
    {
        return ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId);
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
    {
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
    public static IQueryable getClientRoleIds(DbContext ctx, string client)
    {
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
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
    {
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
    public static IQueryable getClientRoleIdByName(DbContext ctx, string name, string client)
    {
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
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client
                && (EF.Functions.Like(role.name.ToLower(), search)
                    || EF.Functions.Like(role.description.ToLower(), search)))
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
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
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
    public static IQueryable getRealmRoleIds(DbContext ctx, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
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
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string name, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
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
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm
                && (EF.Functions.Like(role.name.ToLower(), search)
                    || EF.Functions.Like(role.description.ToLower(), search)))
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
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
    {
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
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        string pattern = ("%" + search + "%").ToLower();
        return ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm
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
        IQueryable<CompositeRoleEntity> composites = ctx.Set<CompositeRoleEntity>();
        return from r in ctx.Set<RoleEntity>()
               join c in composites on r.id equals c.CHILD_ROLE
               where c.COMPOSITE == parentRoleId
               select r;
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
        IQueryable<CompositeRoleEntity> composites = ctx.Set<CompositeRoleEntity>();
        return (from r in ctx.Set<RoleEntity>()
                join c in composites on r.id equals c.CHILD_ROLE
                where parentRoleIds.Contains(c.COMPOSITE)
                select r).Distinct();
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
    {
        return ctx.Set<UserEntity>().Where(u => u.username == username && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
    {
        return ctx.Set<UserEntity>().Where(u => u.email == email && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
    {
        return ctx.Set<UserEntity>().Where(u => u.lastName == lastName && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
    {
        return from u in ctx.Set<UserEntity>()
               from attr in u.attributes
               where u.realmId == realmId && attr.name == name && attr.value == value
               select u;
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
    {
        return from u in ctx.Set<UserEntity>()
               from attr in u.attributes
               where u.realmId == realmId && attr.name == name && attr.longValueHash == longValueHash
               select u;
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.user.id == userId && consent.clientId == clientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.user.id == userId
                && consent.clientStorageProvider == clientStorageProvider
                && consent.externalClientId == externalClientId);
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
    {
        return ctx.Set<UserConsentEntity>().Where(consent => consent.user.id == userId);
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.USER_ID == userId && m.groupId == groupId);
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
    {
        return ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId);
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId && m.roleId == roleId);
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
    {
        return ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId);
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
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
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace is org.keycloak.models.jpa.entities, the Java package of the input, and it is used for all entity and query files.",
    "Java property names are kept as C# property names (camelCase), as the naming rule asks; the composite-key and FK properties use the column names (CLIENT_ID, USER_ID, GROUP_ID, ROLE_ID, SCOPE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, SCOPE_ID) as additional scalar properties beside the navigations.",
    "The HQL in the input refers to USER_ID and GROUP_ID as properties (for example link.USER_ID, m.USER_ID, m.GROUP_ID), but the Java entities define no such fields; I read these references as the user and group foreign keys and mapped them as scalar properties named USER_ID and GROUP_ID, so the query bodies keep the HQL spelling and meaning.",
    "Element collections WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING were mapped as three added entity classes (ClientWebOriginEntity, ClientRedirectUriEntity, ScopeMappingEntity) with ClientEntity inverse collections, so that every table of the input is mapped.",
    "The element collection of ClientScopeEntity on CLIENT_SCOPE_ROLE_MAPPING was not translated, because ClientScopeRoleMappingEntity already maps that table.",
    "Nested Key classes and @IdClass were dropped; composite keys are declared with [PrimaryKey] on the entity, because a nested public class would be registered as an entity type.",
    "Columns that are nullable in the database are mapped as nullable C# types, including CLIENT.NOT_BEFORE and NODE_REREG_TIMEOUT and CREDENTIAL.PRIORITY and VERSION, although the Java fields are primitive int.",
    "The @Version field of CredentialEntity is mapped as a plain column VERSION; no concurrency token is configured, because the caller performs no updates and the Java behaviour is not needed for queries.",
    "KEYCLOAK_ROLE.REALM is not mapped, because the Java RoleEntity does not map it.",
    "Java lifecycle callbacks (@PrePersist, @PreUpdate), equals and hashCode, Optional and enum conversions, column default values, and unique constraints were not translated; they are behaviour or schema, not query mapping.",
    "The Java static fields TOP_PARENT_ID, NOT_AVAILABLE_PARAM and ID_MAX_LENGTH are kept as static or constant members; EF Core does not map them.",
    "Queries returning a projection use the non-generic IQueryable return type, as the shape rule prescribes; the element type is string or the entity-specific value shown in the LINQ.",
    "The HQL LIKE patterns are passed unchanged as LIKE patterns (the caller includes the % wildcards for the search parameters), lower() maps to ToLower() and LIKE maps to EF.Functions.Like.",
    "The query userCountInGroups, which is an aggregate with an IN list, is written as SQL through SqlQueryRaw<long> with the group ids passed as a JSON array and read with OPENJSON, so that it returns exactly one row with the count, as the HQL does; the same statement is in userCountInGroups.sql.",
    "The parameter order of the queries follows the first appearance of each parameter in the HQL.",
    "The queries were not run or compiled; nullable-reference warnings may appear for lower-casing of nullable name and description columns."
  ]
}
```