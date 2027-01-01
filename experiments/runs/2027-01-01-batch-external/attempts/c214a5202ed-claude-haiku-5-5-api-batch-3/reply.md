FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("NAME")]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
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

    [Key]
    [Column("ID")]
    [MaxLength(ID_MAX_LENGTH)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("CLIENT_ID")]
    public string? ClientId { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool AlwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    public string? Secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    public string? RegistrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    public string? ClientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool PublicClient { get; set; }

    [Column("PROTOCOL")]
    public string? Protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool FrontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool FullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool SurrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    public string? RootUrl { get; set; }

    [Column("BASE_URL")]
    public string? BaseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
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

    [InverseProperty(nameof(WebOriginEntity.Client))]
    public ICollection<WebOriginEntity> WebOrigins { get; set; } = new List<WebOriginEntity>();

    [InverseProperty(nameof(RedirectUriEntity.Client))]
    public ICollection<RedirectUriEntity> RedirectUris { get; set; } = new List<RedirectUriEntity>();

    [InverseProperty(nameof(ScopeMappingEntity.Client))]
    public ICollection<ScopeMappingEntity> ScopeMappingIds { get; set; } = new List<ScopeMappingEntity>();

    [InverseProperty(nameof(ClientAttributeEntity.Client))]
    public ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.Client))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    // Called by the caller where the JPA @PrePersist callback would have run.
    public void updateTimestampsOnCreate()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        CreatedTimestamp ??= now;
        LastModifiedTimestamp ??= CreatedTimestamp;
    }

    // Called by the caller where the JPA @PreUpdate callback would have run.
    public void updateLastModifiedTimestamp()
    {
        LastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(Name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")]
    public string ClientScopeId { get; set; } = null!;

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("NAME")]
    public string Name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(ClientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    public string ClientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    public string ClientId { get; set; } = null!;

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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("PROTOCOL")]
    public string? Protocol { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.ClientScope))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty(nameof(ClientScopeAttributeEntity.ClientScope))]
    public ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    // Element collection of CLIENT_SCOPE_ROLE_MAPPING, mapped by the entity of that table.
    [InverseProperty(nameof(ClientScopeRoleMappingEntity.ClientScope))]
    public ICollection<ClientScopeRoleMappingEntity> ScopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(RoleId))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")]
    public string ClientScopeId { get; set; } = null!;

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("ROLE_ID")]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity Role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(ParentRoleId), nameof(ChildRoleId))]
public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        ParentRole = parentRole;
        ParentRoleId = parentRole.Id;
        ChildRole = childRole;
        ChildRoleId = childRole.Id;
    }

    [Column("COMPOSITE")]
    public string ParentRoleId { get; set; } = null!;

    [ForeignKey(nameof(ParentRoleId))]
    public RoleEntity ParentRole { get; set; } = null!;

    [Column("CHILD_ROLE")]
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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("TYPE")]
    public string? Type { get; set; }

    [Column("USER_LABEL")]
    public string? UserLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("USER_ID")]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("SECRET_DATA")]
    public string? SecretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? CredentialData { get; set; }

    [Column("PRIORITY")]
    public int Priority { get; set; }

    // Kept for backwards compatibility when migrating old credentials.
    [Column("SALT")]
    public byte[]? Salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserEntityId), nameof(IdentityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")]
    public string UserEntityId { get; set; } = null!;

    [ForeignKey(nameof(UserEntityId))]
    public UserEntity User { get; set; } = null!;

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    public string IdentityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID")]
    public string? UserId { get; set; }

    [Column("FEDERATED_USERNAME")]
    public string? UserName { get; set; }

    [Column("TOKEN")]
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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("GROUP_ID")]
    public string? GroupId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public GroupEntity? Group { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("VALUE")]
    public string? Value { get; set; }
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
    public static string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("PARENT_GROUP")]
    public string? ParentId { get; set; }

    [Column("REALM_ID")]
    public string? Realm { get; set; }

    [Column("TYPE")]
    public int Type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    // Owning Organization when Type is ORGANIZATION.
    [Column("ORG_ID")]
    public string? OrganizationId { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.Group))]
    public ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(RoleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity Group { get; set; } = null!;

    [Column("ROLE_ID")]
    public string RoleId { get; set; } = null!;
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
    public string? Name { get; set; }

    [Column("PROTOCOL")]
    public string? Protocol { get; set; }

    [Column("PROTOCOL_MAPPER_NAME")]
    public string? ProtocolMapper { get; set; }

    [Column("CLIENT_ID")]
    public string? ClientId { get; set; }

    [ForeignKey(nameof(ClientId))]
    public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    public string? ClientScopeId { get; set; }

    [ForeignKey(nameof(ClientScopeId))]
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("ROLE_ID")]
    public string? RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public RoleEntity? Role { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("VALUE")]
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool ClientRole { get; set; }

    [Column("CLIENT")]
    public string? ClientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
    public string? ClientRealmConstraint { get; set; }

    [InverseProperty(nameof(RoleAttributeEntity.Role))]
    public List<RoleAttributeEntity> Attributes { get; set; } = new();

    // Keep CLIENT_REALM_CONSTRAINT in sync, as the Java setters did.
    public void setRealmId(string? realmId)
    {
        RealmId = realmId;
        ClientRealmConstraint = realmId;
    }

    public void setClientId(string? clientId)
    {
        ClientId = clientId;
        ClientRealmConstraint = clientId;
    }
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
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("VALUE")]
    public string? Value { get; set; }

    [Column("LONG_VALUE_HASH")]
    public byte[]? LongValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
    public byte[]? LongValueHashLowerCase { get; set; }

    [Column("LONG_VALUE")]
    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserConsentId), nameof(ScopeId), nameof(Parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")]
    public string UserConsentId { get; set; } = null!;

    [ForeignKey(nameof(UserConsentId))]
    public UserConsentEntity UserConsent { get; set; } = null!;

    [Column("SCOPE_ID")]
    public string ScopeId { get; set; } = null!;

    [Column("PARAMETER")]
    public string Parameter { get; set; } = null!;

    // Null parameters are stored as NOT_AVAILABLE_PARAM.
    [NotMapped]
    public string? OptionalParameter
    {
        get => NOT_AVAILABLE_PARAM.Equals(Parameter) ? null : Parameter;
        set => Parameter = value ?? NOT_AVAILABLE_PARAM;
    }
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
    public string Id { get; set; } = null!;

    [Column("USER_ID")]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("CLIENT_ID")]
    public string? ClientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? ClientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    public string? ExternalClientId { get; set; }

    [InverseProperty(nameof(UserConsentClientScopeEntity.UserConsent))]
    public ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? LastUpdatedDate { get; set; }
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
    public string Id { get; set; } = null!;

    [Column("USERNAME")]
    public string? Username { get; set; }

    [Column("FIRST_NAME")]
    public string? FirstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    public string? LastName { get; set; }

    [Column("EMAIL")]
    public string? Email { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool EmailVerified { get; set; }

    // Allows switching the unique email constraint on and off in the realm settings.
    [Column("EMAIL_CONSTRAINT")]
    public string? EmailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.User))]
    public ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.User))]
    public ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.User))]
    public ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.User))]
    public ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK")]
    public string? FederationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    public string? ServiceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }

    public void setEmail(string? email, bool allowDuplicate)
    {
        Email = email;
        EmailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(GroupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("GROUP_ID")]
    public string GroupId { get; set; } = null!;

    // Holds the name of the MembershipType value.
    [Column("MEMBERSHIP_TYPE")]
    public string? MembershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(Action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("REQUIRED_ACTION")]
    public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(RoleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("ROLE_ID")]
    public string RoleId { get; set; } = null!;
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Element collection ClientEntity.webOrigins.
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE")]
    public string Value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Element collection ClientEntity.redirectUris.
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("VALUE")]
    public string Value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Element collection ClientEntity.scopeMappingIds.
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(RoleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

    [Column("ROLE_ID")]
    public string RoleId { get; set; } = null!;
}
```

FILE: ClientEntity.getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_getClientById
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.Id == id && client.RealmId == realm);
}
```

FILE: ClientEntity.getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_getAlwaysDisplayInConsoleClients
{
    public static IQueryable<string> getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.AlwaysDisplayInConsole == true && client.RealmId == realm)
            .OrderBy(client => client.ClientId)
            .Select(client => client.Id);
}
```

FILE: ClientEntity.findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_findClientIdByClientId
{
    public static IQueryable<string> findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm)
            .Select(client => client.Id);
}
```

FILE: ClientEntity.findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientEntity_findClientByClientId
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm);
}
```

FILE: ClientScopeClientMappingEntity.clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient
{
    public static IQueryable<string> clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.ClientId == clientId && m.DefaultScope == defaultScope)
            .Select(m => m.ClientScopeId);
}
```

FILE: ClientScopeEntity.getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeEntity_getClientScopeIds
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.RealmId == realm)
            .Select(scope => scope.Id);
}
```

FILE: ClientScopeEntity.getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeEntity_getClientScopesByProtocol
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>()
            .Where(s => s.RealmId == realm && s.Protocol == protocol);
}
```

FILE: CredentialEntity.credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialEntity_credentialByUser
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
        => ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>().Any(u => u.Id == cred.UserId && u.Id == userId))
            .OrderBy(cred => cred.Priority);
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findFederatedIdentityByUser
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserEntityId == userId);
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findFederatedIdentityByUserAndProvider
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserEntityId == userId && link.IdentityProvider == identityProvider);
}
```

FILE: FederatedIdentityEntity.findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FederatedIdentityEntity_findUserByFederatedIdentityAndRealm
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
        => ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.UserEntityId == u.Id
                && link.RealmId == realmId
                && link.IdentityProvider == identityProvider
                && link.UserId == userId));
}
```

FILE: GroupAttributeEntity.getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupAttributeEntity_getGroupAttributesByNameAndValue
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.Name == name && attr.Value == value);
}
```

FILE: GroupEntity.getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupEntity_getGroupIdsByParent
{
    public static IQueryable<string> getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(u => u.Realm == realm && u.Type == 0 && u.ParentId == parent)
            .OrderBy(u => u.Name)
            .Select(u => u.Id);
}
```

FILE: GroupEntity.getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupEntity_getChildGroupIdsByParentIds
{
    public static IQueryable<string> getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string?> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => g.Realm == realm && g.Type == 0 && parentIds.Contains(g.ParentId))
            .Select(g => g.Id);
}
```

FILE: GroupRoleMappingEntity.groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupHasRole
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId && m.RoleId == roleId);
}
```

FILE: GroupRoleMappingEntity.groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupRoleMappings
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId);
}
```

FILE: GroupRoleMappingEntity.groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingEntity_groupRoleMappingIds
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GroupId == groupId)
            .Select(m => m.RoleId);
}
```

FILE: RoleEntity.getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoles
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .OrderBy(role => role.Name);
}
```

FILE: RoleEntity.getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleIds
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .Select(role => role.Id);
}
```

FILE: RoleEntity.getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleByName
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client);
}
```

FILE: RoleEntity.getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getClientRoleIdByName
{
    public static IQueryable<string> getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client)
            .Select(role => role.Id);
}
```

FILE: RoleEntity.searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_searchForClientRoles
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
}
```

FILE: RoleEntity.getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoles
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.RealmId == realm)
            .OrderBy(role => role.Name);
}
```

FILE: RoleEntity.getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleIds
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.RealmId == realm)
            .Select(role => role.Id);
}
```

FILE: RoleEntity.getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleByName
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.Name == name && role.RealmId == realm);
}
```

FILE: RoleEntity.getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRealmRoleIdByName
{
    public static IQueryable<string> getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.Name == name && role.RealmId == realm)
            .Select(role => role.Id);
}
```

FILE: RoleEntity.searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_searchForRealmRoles
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
        => ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.RealmId == realm
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
}
```

FILE: RoleEntity.getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRoleIdsFromIdList
{
    public static IQueryable<string> getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
}
```

FILE: RoleEntity.getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getRoleIdsByNameContainingFromIdList
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        // lower(concat('%', :search, '%')) evaluated once on the client.
        var pattern = ("%" + search + "%").ToLowerInvariant();
        return ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm
                && EF.Functions.Like(role.Name!.ToLower(), pattern)
                && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
    }
}
```

FILE: RoleEntity.getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getChildRoles
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
        => from r in ctx.Set<RoleEntity>()
           join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.ChildRoleId
           where c.ParentRoleId == parentRoleId
           select r;
}
```

FILE: RoleEntity.getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class RoleEntity_getChildRolesFromParentIds
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => (from r in ctx.Set<RoleEntity>()
            join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.ChildRoleId
            where parentRoleIds.Contains(c.ParentRoleId)
            select r).Distinct();
}
```

FILE: UserEntity.getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByUsername
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.Username == username && u.RealmId == realmId);
}
```

FILE: UserEntity.getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByEmail
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.Email == email && u.RealmId == realmId);
}
```

FILE: UserEntity.getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByLastName
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.LastName == lastName && u.RealmId == realmId);
}
```

FILE: UserEntity.getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByFirstLastName
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
}
```

FILE: UserEntity.getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUserByServiceAccount
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>()
            .Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUsersByAttributeNameAndValue
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
        => from u in ctx.Set<UserEntity>()
           from attr in u.Attributes
           where u.RealmId == realmId && attr.Name == name && attr.Value == value
           select u;
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserEntity_getRealmUsersByAttributeNameAndLongValue
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
        => from u in ctx.Set<UserEntity>()
           from attr in u.Attributes
           where u.RealmId == realmId && attr.Name == name && attr.LongValueHash == longValueHash
           select u;
}
```

FILE: UserGroupMembershipEntity.userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userMemberOf
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.UserId == userId && m.GroupId == groupId);
}
```

FILE: UserGroupMembershipEntity.userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userGroupMembership
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.UserId == userId);
}
```

FILE: UserGroupMembershipEntity.userCountInGroups.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipEntity_userCountInGroups
{
    // Single aggregate row, as the HQL count returns one row.
    public static IQueryable<long> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
        => ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.User.RealmId == realmId && groupIds.Contains(m.GroupId))
            .GroupBy(_ => 1)
            .Select(g => g.LongCount());
}
```

FILE: UserRoleMappingEntity.userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userHasRole
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId && m.RoleId == roleId);
}
```

FILE: UserRoleMappingEntity.userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userRoleMappings
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId);
}
```

FILE: UserRoleMappingEntity.userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingEntity_userRoleMappingIds
{
    public static IQueryable<string> userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.UserId == userId)
            .Select(m => m.RoleId);
}
```

FILE: UserConsentEntity.userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentByUserAndClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.User!.Id == userId && consent.ClientId == clientId);
}
```

FILE: UserConsentEntity.userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentByUserAndExternalClient
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.User!.Id == userId
                && consent.ClientStorageProvider == clientStorageProvider
                && consent.ExternalClientId == externalClientId);
}
```

FILE: UserConsentEntity.userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentEntity_userConsentsByUser
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.User!.Id == userId);
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is org.keycloak.models.jpa.entities, the input's package, used as a file-scoped namespace.",
    "Every [Table] carries Schema = \"{{schema}}\".",
    "Nested Key classes (IdClass) are dropped: EF Core uses [PrimaryKey]/[Key], and they would otherwise be registered as entity types. equals/hashCode overrides, Java getter/setter bodies, lazy-initialisation of collections, @Access and @Fetch/@BatchSize are dropped; properties are auto-properties with initialisers.",
    "Element collections are mapped to new entity classes on their tables: WebOriginEntity (WEB_ORIGINS), RedirectUriEntity (REDIRECT_URIS), ScopeMappingEntity (SCOPE_MAPPING). ClientEntity.webOrigins, redirectUris and scopeMappingIds are therefore collections of these entities, not Set<string>.",
    "ClientScopeEntity.scopeMappingIds is an element collection on CLIENT_SCOPE_ROLE_MAPPING, which is already mapped by ClientScopeRoleMappingEntity; it is mapped as a collection of that entity to avoid two entity types on one table.",
    "Each many-to-one association got a scalar foreign-key property named after its column (ClientId, UserId, GroupId, RoleId, ParentRoleId, ChildRoleId, ClientScopeId, UserConsentId, ...), with [ForeignKey] on the navigation. In FederatedIdentityEntity the foreign key is UserEntityId, because userId already names the FEDERATED_USER_ID field.",
    "HQL paths USER_ID and GROUP_ID (in the queries of UserGroupMembershipEntity, UserRoleMappingEntity, GroupRoleMappingEntity and FederatedIdentityEntity) are not attributes of those entities in Hibernate; they are read as the foreign-key column, i.e. the foreign-key property. count(m.USER_ID) is read as a row count, since the user foreign key is part of the key.",
    "userCountInGroups returns IQueryable<long> through GroupBy(_ => 1) and LongCount, which should produce one aggregate row even when no row matches, as the HQL count does. If the provider emits a GROUP BY instead, the query returns zero rows for an empty match.",
    "Unique constraints of the input (CLIENT, CLIENT_SCOPE, KEYCLOAK_GROUP, KEYCLOAK_ROLE, USER_CONSENT, USER_ENTITY) are not mapped, because no index or constraint attributes are used and the caller creates no schema.",
    "CredentialEntity.version (@Version int) is mapped with [ConcurrencyCheck]. EF Core does not increment an int on update, so Hibernate's version increment is not reproduced.",
    "ClientEntity @PrePersist and @PreUpdate methods are kept as ordinary methods (updateTimestampsOnCreate, updateLastModifiedTimestamp) and are not invoked automatically, since the caller adds no interceptor. Time.currentTimeMillis() is replaced by DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().",
    "KeycloakModelUtils.generateId() is replaced by Guid.NewGuid().ToString(). JpaHashUtils and the hash logic of UserAttributeEntity.getValue/setValue are not translated; the hash and long-value columns are mapped as plain columns.",
    "MembershipType (a Keycloak enum) is not available; UserGroupMembershipEntity.MembershipType is the stored string.",
    "UserConsentClientScopeEntity.getParameter() returning Optional is replaced by the unmapped OptionalParameter property, which maps the NOT_AVAILABLE_PARAM sentinel to null.",
    "RoleEntity.setRealmId and setClientId keep CLIENT_REALM_CONSTRAINT in sync as methods setRealmId and setClientId; the property setters do not, because side effects during materialisation could change loaded values.",
    "Non-nationalised String columns: EF Core binds string parameters as nvarchar, while Hibernate binds varchar. No TypeName is set. Results match for data representable in the database code page; for other characters the comparison could differ.",
    "Comparison of the byte[] properties with == in getRealmUsersByAttributeNameAndLongValue is assumed to be translated by EF Core to a SQL equality on varbinary.",
    "In searchFor* and getRoleIdsByNameContainingFromIdList the LIKE pattern is lower-cased on the client with ToLowerInvariant, and the column is lower-cased with SQL LOWER; the Hibernate concat() null behaviour for a null search is not reproduced.",
    "Query methods keep the query names as method names; query classes are named Entity_query, and query files are named Entity.query.cs. No raw SQL is used, so no SqlQuery file exists.",
    "Distinct in getChildRolesFromParentIds is applied to the entity query, as the HQL distinct is.",
    "The list parameters of 'in' conditions are IEnumerable; an empty list yields no rows, as the Hibernate expansion does.",
    "Nullability follows the columns: primary-key columns are non-null, other columns are nullable reference types where the Java field allows null."
  ]
}
```