FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("CLIENT_ID", "Name")]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity Client { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
    public string? Value { get; set; }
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

    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? ClientId { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool AlwaysDisplayInConsole { get; set; }

    [Column("SECRET", TypeName = "varchar(255)")]
    public string? Secret { get; set; }

    [Column("REGISTRATION_TOKEN", TypeName = "varchar(255)")]
    public string? RegistrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE", TypeName = "varchar(255)")]
    public string? ClientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool PublicClient { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? Protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool FrontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool FullScopeAllowed { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? RealmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool SurrogateAuthRequired { get; set; }

    [Column("ROOT_URL", TypeName = "varchar(255)")]
    public string? RootUrl { get; set; }

    [Column("BASE_URL", TypeName = "varchar(255)")]
    public string? BaseUrl { get; set; }

    [Column("MANAGEMENT_URL", TypeName = "varchar(255)")]
    public string? ManagementUrl { get; set; }

    [Column("BEARER_ONLY")]
    public bool BearerOnly { get; set; }

    [Column("CONSENT_REQUIRED")]
    public bool ConsentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED")]
    public bool StandardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED")]
    public bool ImplicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED")]
    public bool DirectAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED")]
    public bool ServiceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT")]
    public int NodeReRegistrationTimeout { get; set; }

    public ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.Client))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public ICollection<WebOriginEntity> WebOrigins { get; set; } = new List<WebOriginEntity>();

    public ICollection<RedirectUriEntity> RedirectUris { get; set; } = new List<RedirectUriEntity>();

    public ICollection<ScopeMappingEntity> ScopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("SCOPE_ID", "Name")]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(2048)")]
    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey("ClientId", "ClientScopeId")]
public class ClientScopeClientMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string ClientId { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(255)")]
    public string ClientScopeId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool DefaultScope { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string? Name { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? RealmId { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? Protocol { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.ClientScope))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    public ICollection<ClientScopeRoleMappingEntity> ScopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("SCOPE_ID", "ROLE_ID")]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity Role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey("COMPOSITE", "CHILD_ROLE")]
public class CompositeRoleEntity
{
    [Column("COMPOSITE", TypeName = "varchar(36)")]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity ParentRole { get; set; } = null!;

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey(nameof(CHILD_ROLE))]
    public RoleEntity ChildRole { get; set; } = null!;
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("SALT", TypeName = "varbinary(16)")]
    public byte[]? Salt { get; set; }

    [Column("TYPE", TypeName = "varchar(255)")]
    public string? Type { get; set; }

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? User { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("USER_LABEL", TypeName = "varchar(255)")]
    public string? UserLabel { get; set; }

    [Column("SECRET_DATA", TypeName = "varchar(max)")]
    public string? SecretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")]
    public string? CredentialData { get; set; }

    [Column("PRIORITY")]
    public int Priority { get; set; }

    [Column("VERSION"), ConcurrencyCheck]
    public int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey("IdentityProvider", "USER_ID")]
public class FederatedIdentityEntity
{
    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")]
    public string IdentityProvider { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? RealmId { get; set; }

    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")]
    public string? UserId { get; set; }

    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")]
    public string? UserName { get; set; }

    [Column("TOKEN", TypeName = "varchar(max)")]
    public string? Token { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity Group { get; set; } = null!;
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

    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("PARENT_GROUP", TypeName = "varchar(36)")]
    public string ParentId { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? Realm { get; set; }

    [Column("TYPE")]
    public int Type { get; set; }

    [Column("ORG_ID", TypeName = "varchar(255)")]
    public string? OrganizationId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    public ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("RoleId", "GROUP_ID")]
public class GroupRoleMappingEntity
{
    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity Group { get; set; } = null!;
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string Protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME", TypeName = "varchar(255)")]
    public string ProtocolMapper { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")]
    public string? CLIENT_SCOPE_ID { get; set; }

    [ForeignKey(nameof(CLIENT_SCOPE_ID))]
    public ClientScopeEntity? ClientScope { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity Role { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? RealmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool ClientRole { get; set; }

    [Column("CLIENT", TypeName = "varchar(36)")]
    public string? ClientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT", TypeName = "varchar(255)")]
    public string? ClientRealmConstraint { get; set; }

    public ICollection<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("LONG_VALUE_HASH", TypeName = "binary(64)")]
    public byte[]? LongValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE", TypeName = "binary(64)")]
    public byte[]? LongValueHashLowerCase { get; set; }

    [Column("LONG_VALUE", TypeName = "nvarchar(max)")]
    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey("USER_CONSENT_ID", "ScopeId", "Parameter")]
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    public UserConsentEntity UserConsent { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string ScopeId { get; set; } = null!;

    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string Parameter { get; set; } = null!;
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? ClientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER", TypeName = "varchar(36)")]
    public string? ClientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID", TypeName = "varchar(255)")]
    public string? ExternalClientId { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? LastUpdatedDate { get; set; }

    public ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("USERNAME", TypeName = "nvarchar(255)")]
    public string? Username { get; set; }

    [Column("FIRST_NAME", TypeName = "nvarchar(255)")]
    public string? FirstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("LAST_NAME", TypeName = "nvarchar(255)")]
    public string? LastName { get; set; }

    [Column("EMAIL", TypeName = "varchar(255)")]
    public string? Email { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool EmailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT", TypeName = "varchar(255)")]
    public string? EmailConstraint { get; set; }

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? RealmId { get; set; }

    [Column("FEDERATION_LINK", TypeName = "varchar(255)")]
    public string? FederationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName = "varchar(255)")]
    public string? ServiceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }

    public ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    public ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    public ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey("GroupId", "USER_ID")]
public class UserGroupMembershipEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string MembershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey("Action", "USER_ID")]
public class UserRequiredActionEntity
{
    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string Action { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("RoleId", "USER_ID")]
public class UserRoleMappingEntity
{
    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string RoleId { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey("CLIENT_ID", "Value")]
public class WebOriginEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string Value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey("CLIENT_ID", "Value")]
public class RedirectUriEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string Value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("CLIENT_ID", "RoleId")]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity Client { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.Id == id && client.RealmId == realm);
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
            .Where(client => client.AlwaysDisplayInConsole == true && client.RealmId == realm)
            .OrderBy(client => client.ClientId)
            .Select(client => client.Id);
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
            .Where(client => client.ClientId == clientId && client.RealmId == realm)
            .Select(client => client.Id);
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.ClientId == clientId && client.RealmId == realm);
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
            .Where(scope => scope.RealmId == realm)
            .Select(scope => scope.Id);
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>().Where(S => S.RealmId == realm && S.Protocol == protocol);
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
            .Where(m => m.ClientId == clientId && m.DefaultScope == defaultScope)
            .Select(m => m.ClientScopeId);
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
            .Where(cred => users.Any(u => cred.User == u && u.Id == userId))
            .OrderBy(cred => cred.Priority);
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
        => ctx.Set<FederatedIdentityEntity>().Where(link => link.USER_ID == userId);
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
            .Where(link => link.USER_ID == userId && link.IdentityProvider == identityProvider);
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
            .Where(u => links.Any(link => link.USER_ID == u.Id
                && link.RealmId == realmId
                && link.IdentityProvider == identityProvider
                && link.UserId == userId));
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
        => ctx.Set<GroupAttributeEntity>().Where(attr => attr.Name == name && attr.Value == value);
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
            .Where(u => u.Realm == realm && u.Type == 0 && u.ParentId == parent)
            .OrderBy(u => u.Name)
            .Select(u => u.Id);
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
            .Where(g => g.Realm == realm && g.Type == 0 && parentIds.Contains(g.ParentId))
            .Select(g => g.Id);
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId && m.RoleId == roleId);
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId);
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
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.RoleId);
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
            .Where(role => role.ClientId == client)
            .OrderBy(role => role.Name);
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
            .Where(role => role.ClientId == client)
            .Select(role => role.Id);
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>().Where(role => role.Name == name && role.ClientId == client);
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
            .Where(role => role.Name == name && role.ClientId == client)
            .Select(role => role.Id);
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
            .Where(role => role.ClientId == client
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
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
            .Where(role => role.ClientRole == false && role.RealmId == realm)
            .OrderBy(role => role.Name);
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
            .Where(role => role.ClientRole == false && role.RealmId == realm)
            .Select(role => role.Id);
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
            .Where(role => role.ClientRole == false && role.Name == name && role.RealmId == realm);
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
            .Where(role => role.ClientRole == false && role.Name == name && role.RealmId == realm)
            .Select(role => role.Id);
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
            .Where(role => role.ClientRole == false && role.RealmId == realm
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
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
            .Where(role => role.RealmId == realm && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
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
        string pattern = ("%" + search + "%").ToLower();
        return ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm
                && EF.Functions.Like(role.Name!.ToLower(), pattern)
                && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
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
           join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.ChildRole.Id
           where c.ParentRole.Id == parentRoleId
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
            join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.ChildRole.Id
            where parentRoleIds.Contains(c.ParentRole.Id)
            select r).Distinct();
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
            .Where(consent => consent.User.Id == userId && consent.ClientId == clientId);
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
            .Where(consent => consent.User.Id == userId
                && consent.ClientStorageProvider == clientStorageProvider
                && consent.ExternalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.User.Id == userId);
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.Username == username && u.RealmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.Email == email && u.RealmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.LastName == lastName && u.RealmId == realmId);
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
            .Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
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
            .Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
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
           from attr in u.Attributes
           where u.RealmId == realmId && attr.Name == name && attr.Value == value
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
           from attr in u.Attributes
           where u.RealmId == realmId && attr.Name == name && attr.LongValueHash == longValueHash
           select u;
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
            .Where(m => m.USER_ID == userId && m.GroupId == groupId);
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId);
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQueryable<long> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
    {
        string groupIdsJson = JsonSerializer.Serialize(groupIds);
        return ctx.Database.SqlQueryRaw<long>("""
            SELECT CAST(COUNT(m.[USER_ID]) AS bigint)
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
            WHERE u.[REALM_ID] = {0}
              AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON({1}) AS j)
            """, realmId, groupIdsJson);
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
-- Query userCountInGroups(realmId, groupIds). {0} = realmId (string); {1} = groupIds as a JSON array of strings.
SELECT CAST(COUNT(m.[USER_ID]) AS bigint)
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = {0}
  AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON({1}) AS j);
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of every file is the Java package org.keycloak.models.jpa.entities, written as a file-scoped namespace.",
    "Java class names are kept. Properties are the PascalCase spelling of the Java field names; column names are the DDL column names.",
    "Query names and parameter names are kept exactly. Each query is a static method in a class named <query>Query, because C# does not allow a member to have the name of its enclosing class.",
    "Each foreign-key scalar property carries the DDL column name (USER_ID, GROUP_ID, CLIENT_ID, and so on), because the rewritten queries in the input address them that way. Navigations keep the Java association names (User, Group, Client, and so on).",
    "Projection queries return IQueryable<T> with the projected type (string or the entity), not the non-generic IQueryable.",
    "The count query userCountInGroups cannot be a LINQ IQueryable with the same rows: a LINQ count over a grouping returns no row when nothing matches, while the HQL count returns one row. It is therefore written as SqlQueryRaw<long> with a companion .sql file. The groupIds list is passed as a JSON array and read with OPENJSON, because raw SQL does not expand collection parameters.",
    "The element collections of the Java entities are mapped by their own entity types: WebOriginEntity (WEB_ORIGINS), RedirectUriEntity (REDIRECT_URIS) and ScopeMappingEntity (SCOPE_MAPPING). ClientEntity exposes them as collections of those types, and the Java name ScopeMappingIds is kept with the entity type. ClientScopeEntity.ScopeMappingIds is a collection of ClientScopeRoleMappingEntity, which maps the table CLIENT_SCOPE_ROLE_MAPPING. The Java Set of strings is not kept in these shapes.",
    "The ClientScopeRoleMappingEntity.Role navigation has no foreign key in the database (the DDL has none to KEYCLOAK_ROLE). It exists only in the model; no query reads it.",
    "Java logic is not translated: the getter and setter logic of UserAttributeEntity (long-value split and JpaHashUtils hashes), the Optional getter of UserConsentClientScopeEntity, the enum conversion of membershipType, the equals and hashCode methods, the @PrePersist and @PreUpdate timestamp methods, the generated emailConstraint, the IdClass Key classes, @Access and @Nationalized. Static constants that have no mapping effect are kept.",
    "Java @Version on CredentialEntity is mapped as ConcurrencyCheck on VERSION. EF Core does not increment the value on update as Hibernate does.",
    "Java int primitives over nullable DDL columns (NOT_BEFORE, NODE_REREG_TIMEOUT, PRIORITY, VERSION) are kept as int, as in the Java entity. A NULL in those columns fails on read in both stacks.",
    "STANDARD_FLOW_ENABLED is mapped on ClientEntity, because the Java entity has it. The DDL column REALM of KEYCLOAK_ROLE, which the excerpt does not map, is not mapped.",
    "String columns carry their DDL types through TypeName (varchar or nvarchar, with max where the DDL has it), so that comparisons against the columns keep the DDL semantics. Primary keys of composite entities are declared with PrimaryKey in the DDL key order, as string literals of the property names.",
    "The Java queries left out by the excerpt (bulk statements and the query getAllRedirectUrisOfEnabledClients) are not translated, so no file exists for them.",
    "Parameters follow the order in which they appear in the source query. Collection parameters are IEnumerable<string>, and Contains is used for IN.",
    "For LIKE, lower() is applied with ToLower and EF.Functions.Like. The pattern of getRoleIdsByNameContainingFromIdList is built on the client with concat and lower, as the HQL does in SQL.",
    "A null argument differs from HQL. In HQL an equality with a null parameter matches nothing; EF Core's null-aware comparisons match NULL columns for a null argument. The difference exists only for null arguments.",
    "The join queries (getRealmUsersByAttributeNameAndValue, getRealmUsersByAttributeNameAndLongValue, getChildRoles) do not add distinct, as in the HQL, so a user can appear more than once when several attributes match. getChildRolesFromParentIds uses distinct, as in the HQL.",
    "In getGroupIdsByParent and getAlwaysDisplayInConsoleClients the ordering precedes the projection, so the ORDER BY stays in the SQL.",
    "The count query uses the JSON serialisation of System.Text.Json for groupIds; a null groupIds argument is not handled.",
    "No DbContext, configuration, connection string or query is executed. Only the entity files are registered by the caller, and the query files only build IQueryable values."
  ]
}
```