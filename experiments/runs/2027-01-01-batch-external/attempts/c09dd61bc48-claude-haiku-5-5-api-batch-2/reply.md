FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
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

    [InverseProperty(nameof(ClientAttributeEntity.Client))]
    public ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.Client))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty(nameof(WebOriginEntity.Client))]
    public ICollection<WebOriginEntity> WebOrigins { get; set; } = new List<WebOriginEntity>();

    [InverseProperty(nameof(RedirectUriEntity.Client))]
    public ICollection<RedirectUriEntity> RedirectUris { get; set; } = new List<RedirectUriEntity>();

    [InverseProperty(nameof(ScopeMappingEntity.Client))]
    public ICollection<ScopeMappingEntity> ScopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ScopeId), nameof(Name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string ScopeId { get; set; } = null!;

    [ForeignKey(nameof(ScopeId))]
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

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(ClientScopeId))]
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
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
public class ClientScopeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? RealmId { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? Protocol { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.ClientScope))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty(nameof(ClientScopeAttributeEntity.ClientScope))]
    public ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    [InverseProperty(nameof(ClientScopeRoleMappingEntity.ClientScope))]
    public ICollection<ClientScopeRoleMappingEntity> ScopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ScopeId), nameof(RoleId))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string ScopeId { get; set; } = null!;

    [ForeignKey(nameof(ScopeId))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity Role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(ParentRoleId), nameof(ChildRoleId))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE", TypeName = "varchar(36)")]
    public string ParentRoleId { get; set; } = null!;

    [ForeignKey(nameof(ParentRoleId))]
    public RoleEntity ParentRole { get; set; } = null!;

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
    public string ChildRoleId { get; set; } = null!;

    [ForeignKey(nameof(ChildRoleId))]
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
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("TYPE", TypeName = "varchar(255)")]
    public string? Type { get; set; }

    [Column("USER_LABEL", TypeName = "varchar(255)")]
    public string? UserLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("SECRET_DATA", TypeName = "varchar(max)")]
    public string? SecretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")]
    public string? CredentialData { get; set; }

    [Column("PRIORITY")]
    public int Priority { get; set; }

    [Column("SALT", TypeName = "varbinary(16)")]
    public byte[]? Salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(IdentityProvider), nameof(UserEntityId))]
public class FederatedIdentityEntity
{
    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")]
    public string IdentityProvider { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserEntityId { get; set; } = null!;

    [ForeignKey(nameof(UserEntityId))]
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
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity Group { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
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

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("ORG_ID", TypeName = "varchar(255)")]
    public string? OrganizationId { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.Group))]
    public ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(RoleId), nameof(GroupId))]
public class GroupRoleMappingEntity
{
    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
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
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string Protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME", TypeName = "varchar(255)")]
    public string ProtocolMapper { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string? ClientId { get; set; }

    [ForeignKey(nameof(ClientId))]
    public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")]
    public string? ClientScopeId { get; set; }

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity? ClientScope { get; set; }
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string Value { get; set; } = null!;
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
    public string Id { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity Role { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
public class RoleEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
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

    [InverseProperty(nameof(RoleAttributeEntity.Role))]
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
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }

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

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserConsentId), nameof(ScopeId), nameof(Parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string UserConsentId { get; set; } = null!;

    [ForeignKey(nameof(UserConsentId))]
    public UserConsentEntity UserConsent { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string ScopeId { get; set; } = null!;

    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string Parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT", Schema = "{{schema}}")]
public class UserConsentEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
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

    [InverseProperty(nameof(UserConsentClientScopeEntity.UserConsent))]
    public ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ENTITY", Schema = "{{schema}}")]
public class UserEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID", TypeName = "varchar(36)")]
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

    [InverseProperty(nameof(UserAttributeEntity.User))]
    public ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.User))]
    public ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.User))]
    public ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.User))]
    public ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(UserId))]
public class UserGroupMembershipEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string MembershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(Action), nameof(UserId))]
public class UserRequiredActionEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(RoleId), nameof(UserId))]
public class UserRoleMappingEntity
{
    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string RoleId { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string Value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(RoleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;
}
```

FILE: ClientAttributeEntity.clientAttributesByName.cs | CSharpQuery
```csharp
```

FILE: ClientEntity.getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
    {
        if (id is null || realm is null) return ctx.Set<ClientEntity>().Where(_ => false);
        return ctx.Set<ClientEntity>().Where(client => client.Id == id && client.RealmId == realm);
    }
}
```

FILE: ClientEntity.getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
    {
        if (realm is null) return ctx.Set<ClientEntity>().Where(_ => false).Select(client => client.Id);
        return ctx.Set<ClientEntity>()
            .Where(client => client.AlwaysDisplayInConsole && client.RealmId == realm)
            .OrderBy(client => client.ClientId)
            .Select(client => client.Id);
    }
}
```

FILE: ClientEntity.findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string clientId, string realm)
    {
        if (clientId is null || realm is null) return ctx.Set<ClientEntity>().Where(_ => false).Select(client => client.Id);
        return ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm)
            .Select(client => client.Id);
    }
}
```

FILE: ClientEntity.findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
    {
        if (clientId is null || realm is null) return ctx.Set<ClientEntity>().Where(_ => false);
        return ctx.Set<ClientEntity>().Where(client => client.ClientId == clientId && client.RealmId == realm);
    }
}
```

FILE: ClientScopeClientMappingEntity.clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
    {
        if (clientId is null) return ctx.Set<ClientScopeClientMappingEntity>().Where(_ => false).Select(m => m.ClientScopeId);
        return ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.ClientId == clientId && m.DefaultScope == defaultScope)
            .Select(m => m.ClientScopeId);
    }
}
```

FILE: ClientScopeEntity.getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string realm)
    {
        if (realm is null) return ctx.Set<ClientScopeEntity>().Where(_ => false).Select(scope => scope.Id);
        return ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.RealmId == realm)
            .Select(scope => scope.Id);
    }
}
```

FILE: ClientScopeEntity.getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
    {
        if (realm is null || protocol is null) return ctx.Set<ClientScopeEntity>().Where(_ => false);
        return ctx.Set<ClientScopeEntity>().Where(s => s.RealmId == realm && s.Protocol == protocol);
    }
}
```

FILE: CredentialEntity.credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        if (userId is null) return ctx.Set<CredentialEntity>().Where(_ => false);
        var users = ctx.Set<UserEntity>();
        return ctx.Set<CredentialEntity>()
            .Where(cred => users.Any(u => cred.UserId == u.Id && u.Id == userId))
            .OrderBy(cred => cred.Priority);
    }
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
    {
        if (userId is null) return ctx.Set<FederatedIdentityEntity>().Where(_ => false);
        return ctx.Set<FederatedIdentityEntity>().Where(link => link.UserEntityId == userId);
    }
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
    {
        if (userId is null || identityProvider is null) return ctx.Set<FederatedIdentityEntity>().Where(_ => false);
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserEntityId == userId && link.IdentityProvider == identityProvider);
    }
}
```

FILE: FederatedIdentityEntity.findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
    {
        if (realmId is null || identityProvider is null || userId is null) return ctx.Set<UserEntity>().Where(_ => false);
        var links = ctx.Set<FederatedIdentityEntity>();
        return ctx.Set<UserEntity>()
            .Where(u => links.Any(link => link.UserEntityId == u.Id && link.RealmId == realmId
                                          && link.IdentityProvider == identityProvider && link.UserId == userId));
    }
}
```

FILE: GroupAttributeEntity.getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
    {
        if (name is null || value is null) return ctx.Set<GroupAttributeEntity>().Where(_ => false);
        return ctx.Set<GroupAttributeEntity>().Where(attr => attr.Name == name && attr.Value == value);
    }
}
```

FILE: GroupEntity.getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string realm, string parent)
    {
        if (realm is null || parent is null) return ctx.Set<GroupEntity>().Where(_ => false).Select(u => u.Id);
        return ctx.Set<GroupEntity>()
            .Where(u => u.Realm == realm && u.Type == 0 && u.ParentId == parent)
            .OrderBy(u => u.Name)
            .Select(u => u.Id);
    }
}
```

FILE: GroupEntity.getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
    {
        if (realm is null || parentIds is null) return ctx.Set<GroupEntity>().Where(_ => false).Select(g => g.Id);
        return ctx.Set<GroupEntity>()
            .Where(g => g.Realm == realm && g.Type == 0 && parentIds.Contains(g.ParentId))
            .Select(g => g.Id);
    }
}
```

FILE: GroupRoleMappingEntity.groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
    {
        if (groupId is null || roleId is null) return ctx.Set<GroupRoleMappingEntity>().Where(_ => false);
        return ctx.Set<GroupRoleMappingEntity>().Where(m => m.GroupId == groupId && m.RoleId == roleId);
    }
}
```

FILE: GroupRoleMappingEntity.groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
    {
        if (groupId is null) return ctx.Set<GroupRoleMappingEntity>().Where(_ => false);
        return ctx.Set<GroupRoleMappingEntity>().Where(m => m.GroupId == groupId);
    }
}
```

FILE: GroupRoleMappingEntity.groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
    {
        if (groupId is null) return ctx.Set<GroupRoleMappingEntity>().Where(_ => false).Select(m => m.RoleId);
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId)
            .Select(m => m.RoleId);
    }
}
```

FILE: RoleEntity.getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
    {
        if (client is null) return ctx.Set<RoleEntity>().Where(_ => false);
        return ctx.Set<RoleEntity>().Where(role => role.ClientId == client).OrderBy(role => role.Name);
    }
}
```

FILE: RoleEntity.getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string client)
    {
        if (client is null) return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.Id);
        return ctx.Set<RoleEntity>().Where(role => role.ClientId == client).Select(role => role.Id);
    }
}
```

FILE: RoleEntity.getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
    {
        if (name is null || client is null) return ctx.Set<RoleEntity>().Where(_ => false);
        return ctx.Set<RoleEntity>().Where(role => role.Name == name && role.ClientId == client);
    }
}
```

FILE: RoleEntity.getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string name, string client)
    {
        if (name is null || client is null) return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.Id);
        return ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client)
            .Select(role => role.Id);
    }
}
```

FILE: RoleEntity.searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
    {
        if (client is null || search is null) return ctx.Set<RoleEntity>().Where(_ => false);
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client
                           && (EF.Functions.Like(role.Name.ToLower(), search) || EF.Functions.Like(role.Description.ToLower(), search)))
            .OrderBy(role => role.Name);
    }
}
```

FILE: RoleEntity.getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
    {
        if (realm is null) return ctx.Set<RoleEntity>().Where(_ => false);
        return ctx.Set<RoleEntity>().Where(role => !role.ClientRole && role.RealmId == realm).OrderBy(role => role.Name);
    }
}
```

FILE: RoleEntity.getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string realm)
    {
        if (realm is null) return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.Id);
        return ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.RealmId == realm)
            .Select(role => role.Id);
    }
}
```

FILE: RoleEntity.getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
    {
        if (name is null || realm is null) return ctx.Set<RoleEntity>().Where(_ => false);
        return ctx.Set<RoleEntity>().Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm);
    }
}
```

FILE: RoleEntity.getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string name, string realm)
    {
        if (name is null || realm is null) return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.Id);
        return ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm)
            .Select(role => role.Id);
    }
}
```

FILE: RoleEntity.searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
    {
        if (realm is null || search is null) return ctx.Set<RoleEntity>().Where(_ => false);
        return ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.RealmId == realm
                           && (EF.Functions.Like(role.Name.ToLower(), search) || EF.Functions.Like(role.Description.ToLower(), search)))
            .OrderBy(role => role.Name);
    }
}
```

FILE: RoleEntity.getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
    {
        if (realm is null || ids is null) return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.Id);
        return ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
    }
}
```

FILE: RoleEntity.getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        if (realm is null || ids is null) return ctx.Set<RoleEntity>().Where(_ => false).Select(role => role.Id);
        var pattern = ("%" + search + "%").ToLower();
        return ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm && EF.Functions.Like(role.Name.ToLower(), pattern) && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
    }
}
```

FILE: RoleEntity.getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
    {
        if (parentRoleId is null) return ctx.Set<RoleEntity>().Where(_ => false);
        var roles = ctx.Set<RoleEntity>();
        var composites = ctx.Set<CompositeRoleEntity>();
        return from r in roles
               join c in composites on r.Id equals c.ChildRoleId
               where c.ParentRoleId == parentRoleId
               select r;
    }
}
```

FILE: RoleEntity.getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
    {
        if (parentRoleIds is null) return ctx.Set<RoleEntity>().Where(_ => false);
        var roles = ctx.Set<RoleEntity>();
        var composites = ctx.Set<CompositeRoleEntity>();
        return (from r in roles
                join c in composites on r.Id equals c.ChildRoleId
                where parentRoleIds.Contains(c.ParentRoleId)
                select r).Distinct();
    }
}
```

FILE: UserEntity.getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
    {
        if (username is null || realmId is null) return ctx.Set<UserEntity>().Where(_ => false);
        return ctx.Set<UserEntity>().Where(u => u.Username == username && u.RealmId == realmId);
    }
}
```

FILE: UserEntity.getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
    {
        if (email is null || realmId is null) return ctx.Set<UserEntity>().Where(_ => false);
        return ctx.Set<UserEntity>().Where(u => u.Email == email && u.RealmId == realmId);
    }
}
```

FILE: UserEntity.getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
    {
        if (lastName is null || realmId is null) return ctx.Set<UserEntity>().Where(_ => false);
        return ctx.Set<UserEntity>().Where(u => u.LastName == lastName && u.RealmId == realmId);
    }
}
```

FILE: UserEntity.getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
    {
        if (first is null || last is null || realmId is null) return ctx.Set<UserEntity>().Where(_ => false);
        return ctx.Set<UserEntity>().Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
    }
}
```

FILE: UserEntity.getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
    {
        if (clientInternalId is null || realmId is null) return ctx.Set<UserEntity>().Where(_ => false);
        return ctx.Set<UserEntity>().Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
    }
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
    {
        if (realmId is null || name is null || value is null) return ctx.Set<UserEntity>().Where(_ => false);
        var users = ctx.Set<UserEntity>();
        var attributes = ctx.Set<UserAttributeEntity>();
        return from u in users
               join attr in attributes on u.Id equals attr.UserId
               where u.RealmId == realmId && attr.Name == name && attr.Value == value
               select u;
    }
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
    {
        if (realmId is null || name is null || longValueHash is null) return ctx.Set<UserEntity>().Where(_ => false);
        var users = ctx.Set<UserEntity>();
        var attributes = ctx.Set<UserAttributeEntity>();
        return from u in users
               join attr in attributes on u.Id equals attr.UserId
               where u.RealmId == realmId && attr.Name == name && attr.LongValueHash == longValueHash
               select u;
    }
}
```

FILE: UserConsentEntity.userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
    {
        if (userId is null || clientId is null) return ctx.Set<UserConsentEntity>().Where(_ => false);
        return ctx.Set<UserConsentEntity>().Where(consent => consent.UserId == userId && consent.ClientId == clientId);
    }
}
```

FILE: UserConsentEntity.userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
    {
        if (userId is null || clientStorageProvider is null || externalClientId is null) return ctx.Set<UserConsentEntity>().Where(_ => false);
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId
                              && consent.ClientStorageProvider == clientStorageProvider
                              && consent.ExternalClientId == externalClientId);
    }
}
```

FILE: UserConsentEntity.userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
    {
        if (userId is null) return ctx.Set<UserConsentEntity>().Where(_ => false);
        return ctx.Set<UserConsentEntity>().Where(consent => consent.UserId == userId);
    }
}
```

FILE: UserGroupMembershipEntity.userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
    {
        if (userId is null || groupId is null) return ctx.Set<UserGroupMembershipEntity>().Where(_ => false);
        return ctx.Set<UserGroupMembershipEntity>().Where(m => m.UserId == userId && m.GroupId == groupId);
    }
}
```

FILE: UserGroupMembershipEntity.userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
    {
        if (userId is null) return ctx.Set<UserGroupMembershipEntity>().Where(_ => false);
        return ctx.Set<UserGroupMembershipEntity>().Where(m => m.UserId == userId);
    }
}
```

FILE: UserGroupMembershipEntity.userCountInGroups.cs | CSharpQuery
```csharp
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    private const string Sql = """
        SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
        INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
        WHERE u.[REALM_ID] = @realmId
          AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON(@groupIds) AS j)
        """;

    public static IQueryable userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
    {
        var groupIdsJson = groupIds is null ? "[]" : JsonSerializer.Serialize(groupIds);
        return ctx.Database.SqlQueryRaw<long>(Sql,
            new SqlParameter("realmId", realmId),
            new SqlParameter("groupIds", groupIdsJson));
    }
}
```

FILE: UserRoleMappingEntity.userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
    {
        if (userId is null || roleId is null) return ctx.Set<UserRoleMappingEntity>().Where(_ => false);
        return ctx.Set<UserRoleMappingEntity>().Where(m => m.UserId == userId && m.RoleId == roleId);
    }
}
```

FILE: UserRoleMappingEntity.userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
    {
        if (userId is null) return ctx.Set<UserRoleMappingEntity>().Where(_ => false);
        return ctx.Set<UserRoleMappingEntity>().Where(m => m.UserId == userId);
    }
}
```

FILE: UserRoleMappingEntity.userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId)
    {
        if (userId is null) return ctx.Set<UserRoleMappingEntity>().Where(_ => false).Select(m => m.RoleId);
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId)
            .Select(m => m.RoleId);
    }
}
```

FILE: UserGroupMembershipEntity.userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @realmId
  AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON(@groupIds) AS j)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace org.keycloak.models.jpa.entities taken from the Java package; all files use file-scoped namespaces.",
    "Property names are PascalCase spellings of the Java member names (username becomes Username); class names, query method names and parameter names are kept as in the input. Query classes are named <query>Query; files are named <Class>.<query>.cs.",
    "Each Java ManyToOne becomes a scalar foreign-key property plus a navigation marked with ForeignKey. The scalar is named <Navigation>Id, except in FederatedIdentityEntity where the scalar is UserEntityId because the Java userId field maps FEDERATED_USER_ID.",
    "Composite keys use PrimaryKey on the class; single keys use Key. Java IdClass and the nested Key classes are dropped, so no extra public class is registered as an entity.",
    "Java equals, hashCode, lazy-initialising getters, PrePersist and PreUpdate hooks, KeycloakModelUtils id generation, the UserAttributeEntity value-splitting setter, the Optional getter of UserConsentClientScopeEntity, and the MembershipType enum conversion are not translated; MEMBERSHIP_TYPE is a string property.",
    "Java element collections are mapped as entity classes: WebOriginEntity (WEB_ORIGINS), RedirectUriEntity (REDIRECT_URIS) and ScopeMappingEntity (SCOPE_MAPPING). ClientEntity.ScopeMappingIds therefore holds ScopeMappingEntity objects. ClientScopeEntity.ScopeMappingIds holds ClientScopeRoleMappingEntity objects because CLIENT_SCOPE_ROLE_MAPPING is already mapped by its own entity.",
    "Cascade and orphanRemoval settings, unique constraints and the Java @Index-like declarations are not mapped; they do not affect the queries.",
    "HQL references that do not exist in the Java entities (m.USER_ID, m.GROUP_ID, link.USER_ID) are read as the foreign-key scalars UserId, GroupId and UserEntityId.",
    "Relational null semantics are off, so a C# comparison with a null parameter would match NULL columns, while HQL never matches a null parameter. Each query therefore returns an empty query when a compared parameter is null. The count query passes null group ids as an empty JSON array.",
    "Projection queries return the non-generic IQueryable, as the form of the answer allows.",
    "userCountInGroups returns COUNT_BIG through SqlQueryRaw, as one row, because a count cannot be an IQueryable of entities without running. The m.user.realmId path is an inner join to USER_ENTITY, written in SQL. The group ids are passed as a JSON array read with OPENJSON, and the SQL text is repeated in its own SqlQuery file.",
    "The byte array equality in getRealmUsersByAttributeNameAndLongValue relies on EF Core translating byte[] equality to a SQL binary comparison; if the caller's EF Core does not, that query fails translation.",
    "Java @Version on CredentialEntity.Version is mapped as ConcurrencyCheck; EF Core does not increment the value on update.",
    "Java primitive int fields over nullable columns (NOT_BEFORE, NODE_REREG_TIMEOUT, PRIORITY) stay int, so a NULL row fails to materialise, as it does in Hibernate.",
    "String column types follow the DDL (varchar or nvarchar with the stated length) through TypeName, not the Java defaults; @Nationalized is reflected only where the DDL uses nvarchar.",
    "Lowercase comparisons use EF.Functions.Like with ToLower, which SQL Server translates to LOWER and LIKE; case sensitivity follows the CI collation of the database.",
    "Hibernate distinct becomes Distinct on the entity query; order by without a direction becomes OrderBy, which is ascending.",
    "Table names use the literal placeholder schema written as {{schema}} in every Table attribute and in the SQL text.",
    "RoleEntity.Attributes, GroupEntity.Attributes and the other Java collections are typed ICollection; RoleEntity.Attributes is typed ICollection rather than List."
  ]
}
```