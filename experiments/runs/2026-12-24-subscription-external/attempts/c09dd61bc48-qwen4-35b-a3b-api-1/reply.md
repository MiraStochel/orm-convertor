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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("USERNAME")]
    [MaxLength(255)]
    public string? Username { get; set; }

    [Column("FIRST_NAME")]
    [MaxLength(255)]
    public string? FirstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    [MaxLength(255)]
    public string? LastName { get; set; }

    [Column("EMAIL")]
    [MaxLength(255)]
    public string? Email { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool EmailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT")]
    [MaxLength(255)]
    public string? EmailConstraint { get; set; }

    [Column("REALM_ID")]
    [MaxLength(255)]
    public string? RealmId { get; set; }

    [Column("FEDERATION_LINK")]
    [MaxLength(255)]
    public string? FederationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    [MaxLength(255)]
    public string? ServiceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }

    public ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    public ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    public ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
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
    public string Id { get; set; } = null!;

    [Column("USER_ID")]
    [MaxLength(36)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? Value { get; set; }

    [Column("LONG_VALUE_HASH")]
    public byte[]? LongValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
    public byte[]? LongValueHashLowerCase { get; set; }

    [Column("LONG_VALUE")]
    public string? LongValue { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(Action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("REQUIRED_ACTION")]
    [MaxLength(255)]
    public string Action { get; set; } = null!;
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
    public string Id { get; set; } = null!;

    [Column("TYPE")]
    [MaxLength(255)]
    public string? Type { get; set; }

    [Column("USER_LABEL")]
    [MaxLength(255)]
    public string? UserLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("USER_ID")]
    [MaxLength(36)]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("SECRET_DATA")]
    public string? SecretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? CredentialData { get; set; }

    [Column("PRIORITY")]
    public int? Priority { get; set; }

    [Column("SALT")]
    public byte[]? Salt { get; set; }

    [Column("VERSION")]
    public int? Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(IdentityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("IDENTITY_PROVIDER")]
    [MaxLength(255)]
    public string IdentityProvider { get; set; } = null!;

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? RealmId { get; set; }

    [Column("FEDERATED_USER_ID")]
    [MaxLength(255)]
    public string? FederatedUserId { get; set; }

    [Column("FEDERATED_USERNAME")]
    [MaxLength(255)]
    public string? UserName { get; set; }

    [Column("TOKEN")]
    public string? Token { get; set; }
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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("USER_ID")]
    [MaxLength(36)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string? ClientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    [MaxLength(36)]
    public string? ClientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    [MaxLength(255)]
    public string? ExternalClientId { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? LastUpdatedDate { get; set; }

    public ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserConsentId), nameof(ScopeId), nameof(Parameter))]
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")]
    [MaxLength(36)]
    public string UserConsentId { get; set; } = null!;

    [ForeignKey(nameof(UserConsentId))]
    public UserConsentEntity UserConsent { get; set; } = null!;

    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string ScopeId { get; set; } = null!;

    [Column("PARAMETER")]
    [MaxLength(255)]
    public string Parameter { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(RoleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(255)]
    public string RoleId { get; set; } = null!;
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(GroupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GroupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    [MaxLength(255)]
    public string MembershipType { get; set; } = null!;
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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? Description { get; set; }

    [Column("REALM_ID")]
    [MaxLength(255)]
    public string? RealmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool ClientRole { get; set; }

    [Column("CLIENT")]
    [MaxLength(36)]
    public string? ClientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(255)]
    public string? ClientRealmConstraint { get; set; }

    public ICollection<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();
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
    public string Id { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity Role { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? Value { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(ParentRoleId), nameof(ChildRoleId))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")]
    [MaxLength(36)]
    public string ParentRoleId { get; set; } = null!;

    [ForeignKey(nameof(ParentRoleId))]
    public RoleEntity ParentRole { get; set; } = null!;

    [Column("CHILD_ROLE")]
    [MaxLength(36)]
    public string ChildRoleId { get; set; } = null!;

    [ForeignKey(nameof(ChildRoleId))]
    public RoleEntity ChildRole { get; set; } = null!;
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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? Description { get; set; }

    [Column("PARENT_GROUP")]
    [MaxLength(36)]
    public string ParentId { get; set; } = null!;

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? Realm { get; set; }

    [Column("TYPE")]
    public int Type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("ORG_ID")]
    [MaxLength(255)]
    public string? OrganizationId { get; set; }

    public ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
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
    public string Id { get; set; } = null!;

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity Group { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? Value { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(RoleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity Group { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string RoleId { get; set; } = null!;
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
    [Column("ID")]
    [MaxLength(ID_MAX_LENGTH)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? Description { get; set; }

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string? ClientId { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool AlwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    [MaxLength(255)]
    public string? Secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    [MaxLength(255)]
    public string? RegistrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    [MaxLength(255)]
    public string? ClientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int? NotBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool PublicClient { get; set; }

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string? Protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool FrontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool FullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? RealmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool SurrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    [MaxLength(255)]
    public string? RootUrl { get; set; }

    [Column("BASE_URL")]
    [MaxLength(255)]
    public string? BaseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
    [MaxLength(255)]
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
    public int? NodeReRegistrationTimeout { get; set; }

    public ICollection<WebOriginEntity> WebOrigins { get; set; } = new List<WebOriginEntity>();

    public ICollection<RedirectUriEntity> RedirectUris { get; set; } = new List<RedirectUriEntity>();

    public ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public ICollection<ScopeMappingEntity> ScopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: ClientAttributeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    public string? Value { get; set; }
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
    public string Id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string Protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME")]
    [MaxLength(255)]
    public string ProtocolMapper { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string? ClientId { get; set; }

    [ForeignKey(nameof(ClientId))]
    public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    [MaxLength(36)]
    public string? ClientScopeId { get; set; }

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity? ClientScope { get; set; }
}
```

FILE: WebOriginEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Element collection ClientEntity.webOrigins (Set<String>) of the JPA mapping.
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string Value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Element collection ClientEntity.redirectUris (Set<String>) of the JPA mapping.
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string Value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Element collection ClientEntity.scopeMappingIds (Set<String>) of the JPA mapping.
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(RoleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string RoleId { get; set; } = null!;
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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? Description { get; set; }

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? RealmId { get; set; }

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string? Protocol { get; set; }

    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    public ICollection<ClientScopeRoleMappingEntity> ScopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ScopeId), nameof(Name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string ScopeId { get; set; } = null!;

    [ForeignKey(nameof(ScopeId))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(ClientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(255)]
    public string ClientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string ClientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ScopeId), nameof(RoleId))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string ScopeId { get; set; } = null!;

    [ForeignKey(nameof(ScopeId))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity Role { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.Id == id && client.RealmId == realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable<string> getAlwaysDisplayInConsoleClients(DbContext ctx, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.AlwaysDisplayInConsole && client.RealmId == realm)
            .OrderBy(client => client.ClientId)
            .Select(client => client.Id);
}
```

FILE: findClientIdByClientId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQueryable<string> findClientIdByClientId(DbContext ctx, string clientId, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm)
            .Select(client => client.Id);
}
```

FILE: findClientByClientId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm);
}
```

FILE: getClientScopeIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string realm) =>
        ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.RealmId == realm)
            .Select(scope => scope.Id);
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol) =>
        ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.RealmId == realm && scope.Protocol == protocol);
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQueryable<string> clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope) =>
        ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.ClientId == clientId && m.DefaultScope == defaultScope)
            .Select(m => m.ClientScopeId);
}
```

FILE: credentialByUser.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId) =>
        ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>()
                .Any(u => u.Id == userId && u.Id == cred.UserId))
            .OrderBy(cred => cred.Priority);
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId) =>
        ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserId == userId);
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider) =>
        ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserId == userId && link.IdentityProvider == identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId) =>
        ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>()
                .Any(link => link.UserId == u.Id
                    && link.RealmId == realmId
                    && link.IdentityProvider == identityProvider
                    && link.FederatedUserId == userId));
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value) =>
        ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.Name == name && attr.Value == value);
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQueryable<string> getGroupIdsByParent(DbContext ctx, string realm, string parent) =>
        ctx.Set<GroupEntity>()
            .Where(u => u.Realm == realm && u.Type == 0 && u.ParentId == parent)
            .OrderBy(u => u.Name)
            .Select(u => u.Id);
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQueryable<string> getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds) =>
        ctx.Set<GroupEntity>()
            .Where(g => g.Realm == realm && g.Type == 0 && parentIds.Contains(g.ParentId))
            .Select(g => g.Id);
}
```

FILE: groupHasRole.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId && m.RoleId == roleId);
}
```

FILE: groupRoleMappings.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId);
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string groupId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId)
            .Select(m => m.RoleId);
}
```

FILE: getClientRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .OrderBy(role => role.Name);
}
```

FILE: getClientRoleIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .Select(role => role.Id);
}
```

FILE: getClientRoleByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client);
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQueryable<string> getClientRoleIdByName(DbContext ctx, string name, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client)
            .Select(role => role.Id);
}
```

FILE: searchForClientRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search) =>
        ctx.Set<RoleEntity>()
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

public static class GetRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.RealmId == realm)
            .OrderBy(role => role.Name);
}
```

FILE: getRealmRoleIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.RealmId == realm)
            .Select(role => role.Id);
}
```

FILE: getRealmRoleByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm);
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQueryable<string> getRealmRoleIdByName(DbContext ctx, string name, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm)
            .Select(role => role.Id);
}
```

FILE: searchForRealmRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search) =>
        ctx.Set<RoleEntity>()
            .Where(role => !role.ClientRole
                && role.RealmId == realm
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQueryable<string> getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids) =>
        ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm
                && EF.Functions.Like(role.Name!.ToLower(), search.ToLower())
                && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
}
```

FILE: getChildRoles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId) =>
        ctx.Set<RoleEntity>()
            .Where(r => ctx.Set<CompositeRoleEntity>()
                .Any(c => c.ChildRoleId == r.Id && c.ParentRoleId == parentRoleId));
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds) =>
        ctx.Set<RoleEntity>()
            .Where(r => ctx.Set<CompositeRoleEntity>()
                .Any(c => c.ChildRoleId == r.Id && parentRoleIds.Contains(c.ParentRoleId)))
            .Distinct();
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId && consent.ClientId == clientId);
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId
                && consent.ClientStorageProvider == clientStorageProvider
                && consent.ExternalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId);
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.Username == username && u.RealmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.Email == email && u.RealmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.LastName == lastName && u.RealmId == realmId);
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value) =>
        ctx.Set<UserEntity>()
            .Where(u => u.RealmId == realmId
                && ctx.Set<UserAttributeEntity>()
                    .Any(attr => attr.UserId == u.Id && attr.Name == name && attr.Value == value));
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash) =>
        ctx.Set<UserEntity>()
            .Where(u => u.RealmId == realmId
                && ctx.Set<UserAttributeEntity>()
                    .Any(attr => attr.UserId == u.Id && attr.Name == name && attr.LongValueHash == longValueHash));
}
```

FILE: userMemberOf.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.UserId == userId && m.GroupId == groupId);
}
```

FILE: userGroupMembership.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.UserId == userId);
}
```

FILE: userCountInGroups.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQueryable<long> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.User.RealmId == realmId && groupIds.Contains(m.GroupId))
            .GroupBy(m => m.User.RealmId)
            .Select(g => g.LongCount());
}
```

FILE: userHasRole.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId && m.RoleId == roleId);
}
```

FILE: userRoleMappings.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId);
}
```

FILE: userRoleMappingIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQueryable<string> userRoleMappingIds(DbContext ctx, string userId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId)
            .Select(m => m.RoleId);
}
```

REPORT:

```json
{
  "model": "claude-opus-4-1 (Claude Opus 4.1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.keycloak.models.jpa.entities was kept as the C# file-scoped namespace in every file, as the shape rules require the namespace of the input.",
    "Property names: Java camelCase fields were translated to C# PascalCase property names (Id, ClientId, RealmId, ...); every column name, including the schema {{schema}}, is fixed by a [Table]/[Column] annotation, so the mapped tables and columns are exactly those of the input. Query methods and their parameters keep the exact spelling of the JPA named queries and of their named parameters.",
    "Nullability follows the DDL, not the Java types: NOT NULL columns are non-nullable CLR properties (so EF treats them as required), NULL columns are nullable (string?, long?, int?, byte[]?). Consequently CREDENTIAL.PRIORITY, CREDENTIAL.VERSION, CLIENT.NOT_BEFORE and CLIENT.NODE_REREG_TIMEOUT are int? although Java used int.",
    "Store types: no TypeName was set, so EF Core maps every string as nvarchar and every byte[] as varbinary; the physical columns are varchar/binary/varbinary. The implicit SQL Server conversion does not change the rows returned; it may only affect index usage. [Nationalized] (nvarchar) columns are simply string properties, the rest are the same.",
    "Element collections (Set<String> webOrigins, redirectUris, scopeMappingIds of ClientEntity) have no EF Core equivalent, so three extra entity classes were added to map the same tables: WebOriginEntity (WEB_ORIGINS), RedirectUriEntity (REDIRECT_URIS) and ScopeMappingEntity (SCOPE_MAPPING), each with the composite key (CLIENT_ID, VALUE) / (CLIENT_ID, ROLE_ID) and a navigation to ClientEntity. The owning collections keep the Java property names (WebOrigins, RedirectUris, ScopeMappingIds) but hold those entities.",
    "CLIENT_SCOPE_ROLE_MAPPING is mapped once, by the input class ClientScopeRoleMappingEntity; ClientScopeEntity.scopeMappingIds reuses it as a navigation collection instead of mapping the table a second time.",
    "Composite @IdClass mappings became [PrimaryKey(...)] over scalar key properties plus a navigation with [ForeignKey]; the scalar key properties are named after the column (ParentRoleId for COMPOSITE, ChildRoleId for CHILD_ROLE, UserConsentId for USER_CONSENT_ID, UserId for USER_ID, ScopeId for SCOPE_ID). In FederatedIdentityEntity the Java field userId (column FEDERATED_USER_ID) had to be renamed FederatedUserId because the name UserId is taken by the USER_ID foreign key; userName keeps its name and maps to FEDERATED_USERNAME.",
    "Getter/setter logic of the input was not translated, because it would corrupt EF materialization: UserAttributeEntity.Value stays the plain VALUE column (no fallback to LONG_VALUE and no 255-character split with hash computation), UserConsentClientScopeEntity.Parameter is the plain PARAMETER column (no '#N A#' <-> null conversion, only the constant NOT_AVAILABLE_PARAM is kept), and UserGroupMembershipEntity.MembershipType is a plain string (no MembershipType enum conversion, since no value converter may be configured).",
    "Write-side annotations were dropped: @Version became a plain int column VERSION (no concurrency token), @PrePersist/@PreUpdate timestamp callbacks, cascade/orphan-removal settings, @BatchSize, @Fetch and the column DEFAULT values of the DDL are not modelled; they only affect saving, not the rows a query returns.",
    "KEYCLOAK_ROLE.REALM is not mapped because no property of the input entity maps it.",
    "HQL 'exists' and 'join' subqueries were translated as correlated EXISTS subqueries (ctx.Set<...>().Any(...)), which return the same rows: getChildRoles/getChildRolesFromParentIds join COMPOSITE_ROLE on its primary key so no duplicate rows can arise there; getChildRolesFromParentIds keeps the explicit .Distinct().",
    "lower(x) like :search became EF.Functions.Like(x.ToLower(), search) and lower(role.name) like lower(concat('%',:search,'%')) became EF.Functions.Like(role.Name.ToLower(), search.ToLower()); the wildcards are expected inside the :search parameter, as in the source query.",
    "userCountInGroups: 'select count(m.USER_ID)' has no row-valued IQueryable form, so the method returns IQueryable<long> built with a GroupBy on the realm of the membership (pinned by the WHERE clause, hence at most one group) and LongCount. It yields one row holding the count when at least one membership matches and no row when none matches, whereas Hibernate would return the single row [0]; this was the only way found to keep the required IQueryable<...> return shape without raw SQL.",
    "Every query method only builds and returns the IQueryable from ctx.Set<TEntity>(); nothing is executed, no AsNoTracking, no split query and no explicit schema other than the {{schema}} of the [Table] annotations.",
    "Parameters that were Java collections in the source query (:parentIds, :ids, :parentRoleIds) are IEnumerable<string> parameters."
  ]
}
```