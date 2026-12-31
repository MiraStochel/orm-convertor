FILE: ClientAttributeEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string clientId { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
    public string? value { get; set; }

    [ForeignKey(nameof(clientId))]
    public ClientEntity? client { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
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

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string clientScopeId { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(2048)")]
    public string? value { get; set; }

    [ForeignKey(nameof(clientScopeId))]
    public ClientScopeEntity? clientScope { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```cs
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
```cs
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

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    [InverseProperty(nameof(ClientScopeRoleMappingEntity.clientScope))]
    public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(roleId))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string clientScopeId { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;

    [ForeignKey(nameof(clientScopeId))]
    public ClientScopeEntity? clientScope { get; set; }

    [ForeignKey(nameof(roleId))]
    public RoleEntity? role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(parentRoleId), nameof(childRoleId))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE", TypeName = "varchar(36)")]
    public string parentRoleId { get; set; } = null!;

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
    public string childRoleId { get; set; } = null!;

    [ForeignKey(nameof(parentRoleId))]
    public RoleEntity? parentRole { get; set; }

    [ForeignKey(nameof(childRoleId))]
    public RoleEntity? childRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```cs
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
    public string? userId { get; set; }

    [ForeignKey(nameof(userId))]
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
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(identityProvider), nameof(userEntityId))]
public class FederatedIdentityEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string userEntityId { get; set; } = null!;

    [ForeignKey(nameof(userEntityId))]
    public UserEntity? user { get; set; }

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
```cs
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
    public string groupId { get; set; } = null!;

    [ForeignKey(nameof(groupId))]
    public GroupEntity? group { get; set; }

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
public class GroupEntity
{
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

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(roleId), nameof(groupId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string groupId { get; set; } = null!;

    [ForeignKey(nameof(groupId))]
    public GroupEntity? group { get; set; }

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```cs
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
    public string? clientId { get; set; }

    [ForeignKey(nameof(clientId))]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")]
    public string? clientScopeId { get; set; }

    [ForeignKey(nameof(clientScopeId))]
    public ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```cs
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
    public string roleId { get; set; } = null!;

    [ForeignKey(nameof(roleId))]
    public RoleEntity? role { get; set; }

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```cs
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
```cs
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
    public string userId { get; set; } = null!;

    [ForeignKey(nameof(userId))]
    public UserEntity? user { get; set; }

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
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(userConsentId), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string userConsentId { get; set; } = null!;

    [ForeignKey(nameof(userConsentId))]
    public UserConsentEntity? userConsent { get; set; }

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```cs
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
    public string userId { get; set; } = null!;

    [ForeignKey(nameof(userId))]
    public UserEntity? user { get; set; }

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
```cs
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
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(userId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string userId { get; set; } = null!;

    [ForeignKey(nameof(userId))]
    public UserEntity? user { get; set; }

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string membershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(action), nameof(userId))]
public class UserRequiredActionEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string userId { get; set; } = null!;

    [ForeignKey(nameof(userId))]
    public UserEntity? user { get; set; }

    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(roleId), nameof(userId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string userId { get; set; } = null!;

    [ForeignKey(nameof(userId))]
    public UserEntity? user { get; set; }

    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string roleId { get; set; } = null!;
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string clientId { get; set; } = null!;

    [ForeignKey(nameof(clientId))]
    public ClientEntity? client { get; set; }

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string clientId { get; set; } = null!;

    [ForeignKey(nameof(clientId))]
    public ClientEntity? client { get; set; }

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(roleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string clientId { get; set; } = null!;

    [ForeignKey(nameof(clientId))]
    public ClientEntity? client { get; set; }

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string? realm)
    {
        return ctx.Set<ClientEntity>().Where(client => client.id == id && client.realmId == realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string? clientId, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string? clientId, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```cs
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

FILE: getClientScopeIds.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm)
            .Select(scope => scope.id);
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string? realm, string? protocol)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm && scope.protocol == protocol);
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        return ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>().Any(u => u.id == cred.userId && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.userEntityId == userId);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(
        DbContext ctx,
        string userId,
        string identityProvider)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.userEntityId == userId && link.identityProvider == identityProvider);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(
        DbContext ctx,
        string? realmId,
        string identityProvider,
        string? userId)
    {
        return ctx.Set<UserEntity>().Where(u =>
            ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.userEntityId == u.id &&
                link.realmId == realmId &&
                link.identityProvider == identityProvider &&
                link.userId == userId));
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(
        DbContext ctx,
        string name,
        string? value)
    {
        return ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.name == name && attr.value == value);
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string? realm, string parent)
    {
        return ctx.Set<GroupEntity>()
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(
        DbContext ctx,
        string? realm,
        IEnumerable<string> parentIds)
    {
        return ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.groupId == groupId && m.roleId == roleId);
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.groupId == groupId);
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.groupId == groupId)
            .Select(m => m.roleId);
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .OrderBy(role => role.name);
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string? name, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client);
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string? name, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string? client, string search)
    {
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
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string? realm, string search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role =>
                role.clientRole == false &&
                role.realmId == realm &&
                (EF.Functions.Like(role.name!.ToLower(), search) ||
                 EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(
        DbContext ctx,
        string? realm,
        IEnumerable<string> ids)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable getRoleIdsByNameContainingFromIdList(
        DbContext ctx,
        string? realm,
        string search,
        IEnumerable<string> ids)
    {
        string pattern = ("%" + search + "%").ToLower();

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
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
    {
        return ctx.Set<RoleEntity>()
            .Join(
                ctx.Set<CompositeRoleEntity>(),
                r => r.id,
                c => c.childRoleId,
                (r, c) => new { r, c })
            .Where(x => x.c.parentRoleId == parentRoleId)
            .Select(x => x.r);
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(
        DbContext ctx,
        IEnumerable<string> parentRoleIds)
    {
        return ctx.Set<RoleEntity>()
            .Join(
                ctx.Set<CompositeRoleEntity>(),
                r => r.id,
                c => c.childRoleId,
                (r, c) => new { r, c })
            .Where(x => parentRoleIds.Contains(x.c.parentRoleId))
            .Select(x => x.r)
            .Distinct();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(
        DbContext ctx,
        string userId,
        string? clientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.userId == userId && consent.clientId == clientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(
        DbContext ctx,
        string userId,
        string? clientStorageProvider,
        string? externalClientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent =>
                consent.userId == userId &&
                consent.clientStorageProvider == clientStorageProvider &&
                consent.externalClientId == externalClientId);
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.userId == userId);
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(
        DbContext ctx,
        string? username,
        string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.username == username && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(
        DbContext ctx,
        string? email,
        string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.email == email && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(
        DbContext ctx,
        string? lastName,
        string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.lastName == lastName && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(
        DbContext ctx,
        string? first,
        string? last,
        string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(
        DbContext ctx,
        string? clientInternalId,
        string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(
        DbContext ctx,
        string? realmId,
        string name,
        string? value)
    {
        return from u in ctx.Set<UserEntity>()
               join attr in ctx.Set<UserAttributeEntity>()
                   on u.id equals attr.userId
               where u.realmId == realmId && attr.name == name && attr.value == value
               select u;
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(
        DbContext ctx,
        string? realmId,
        string name,
        byte[]? longValueHash)
    {
        return from u in ctx.Set<UserEntity>()
               join attr in ctx.Set<UserAttributeEntity>()
                   on u.id equals attr.userId
               where u.realmId == realmId &&
                     attr.name == name &&
                     attr.longValueHash == longValueHash
               select u;
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(
        DbContext ctx,
        string userId,
        string groupId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.userId == userId && m.groupId == groupId);
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(
        DbContext ctx,
        string userId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.userId == userId);
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```cs
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQueryable userCountInGroups(
        DbContext ctx,
        string? realmId,
        IEnumerable<string> groupIds)
    {
        var sql = """
            SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON m.[USER_ID] = u.[ID]
            WHERE u.[REALM_ID] = @realmId
              AND m.[GROUP_ID] IN (SELECT [value] FROM OPENJSON(@groupIds))
            """;

        var realmParameter = new SqlParameter("@realmId", System.Data.SqlDbType.VarChar, 255)
        {
            Value = (object?)realmId ?? DBNull.Value
        };

        var groupIdsParameter = new SqlParameter("@groupIds", System.Data.SqlDbType.NVarChar, -1)
        {
            Value = JsonSerializer.Serialize(groupIds)
        };

        return ctx.Database.SqlQueryRaw<long>(sql, realmParameter, groupIdsParameter);
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON m.[USER_ID] = u.[ID]
WHERE u.[REALM_ID] = @realmId
  AND m.[GROUP_ID] IN (SELECT [value] FROM OPENJSON(@groupIds))
```

FILE: userHasRole.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(
        DbContext ctx,
        string userId,
        string roleId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.userId == userId && m.roleId == roleId);
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(
        DbContext ctx,
        string userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.userId == userId);
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.userId == userId)
            .Select(m => m.roleId);
    }
}
```

REPORT:

```json
{
  "model": "ChatGPT (exact model version is not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA @NamedQuery declarations were translated into one query file per named query, preserving each query name and parameter name.",
    "The JPA element collections mapped to REDIRECT_URIS, WEB_ORIGINS, and SCOPE_MAPPING were represented by additional mapped entity types because EF Core attribute-only mapping cannot map primitive collections to those existing tables.",
    "The CLIENT_SCOPE_ROLE_MAPPING element collection on ClientScopeEntity was represented as a navigation to the existing ClientScopeRoleMappingEntity so the table is mapped only once.",
    "Scalar foreign-key properties were added where JPA used association-valued identifiers; existing input property names were retained and the added names do not replace them.",
    "Database column nullability was followed where it differs from Java primitive declarations, using nullable C# value types for nullable SQL columns.",
    "The count query userCountInGroups was implemented with SqlQueryRaw and COUNT_BIG so it remains an IQueryable without executing and preserves the JPQL count result as a 64-bit value; groupIds is passed as JSON and expanded with OPENJSON without duplicating rows.",
    "The schema placeholder {{schema}} is used in every table annotation and in raw SQL exactly as supplied."
  ]
}
```