FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(Name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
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

    [InverseProperty(nameof(ClientAttributeEntity.Client))]
    public ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.Client))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(Name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(ClientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string ClientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(36)]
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
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity Role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(COMPOSITE), nameof(CHILD_ROLE))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")]
    [MaxLength(36)]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity ParentRole { get; set; } = null!;

    [Column("CHILD_ROLE")]
    [MaxLength(36)]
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
    [MaxLength(36)]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? User { get; set; }

    [Column("SECRET_DATA")]
    public string? SecretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? CredentialData { get; set; }

    [Column("PRIORITY")]
    public int Priority { get; set; }

    [Column("SALT")]
    public byte[]? Salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(IdentityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("REALM_ID")]
    public string? RealmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    [MaxLength(255)]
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
    [MaxLength(36)]
    public string? GROUP_ID { get; set; }

    [ForeignKey(nameof(GROUP_ID))]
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

    [Column("ORG_ID")]
    public string? OrganizationId { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.Group))]
    public ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GROUP_ID), nameof(RoleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity Group { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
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
    [MaxLength(36)]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    [MaxLength(36)]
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string? ROLE_ID { get; set; }

    [ForeignKey(nameof(ROLE_ID))]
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
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("USER_ID")]
    [MaxLength(36)]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(ScopeId), nameof(Parameter))]
public class UserConsentClientScopeEntity
{
    [Column("USER_CONSENT_ID")]
    [MaxLength(36)]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    public UserConsentEntity UserConsent { get; set; } = null!;

    [Column("SCOPE_ID")]
    [MaxLength(255)]
    public string ScopeId { get; set; } = null!;

    [Column("PARAMETER")]
    [MaxLength(255)]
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
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public string Id { get; set; } = null!;

    [Column("USER_ID")]
    [MaxLength(36)]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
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

    [Column("EMAIL_CONSTRAINT")]
    public string? EmailConstraint { get; set; }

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
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(GroupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GroupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    public string? MembershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(Action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("REQUIRED_ACTION")]
    [MaxLength(255)]
    public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(RoleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity User { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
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
            .Where(client => client.AlwaysDisplayInConsole && client.RealmId == realm)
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
        => ctx.Set<ClientScopeEntity>().Where(s => s.RealmId == realm && s.Protocol == protocol);
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
        => ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>().Any(u => cred.USER_ID == u.Id && u.Id == userId))
            .OrderBy(cred => cred.Priority);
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
        => ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.USER_ID == u.Id && link.RealmId == realmId && link.IdentityProvider == identityProvider && link.UserId == userId));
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
                && (EF.Functions.Like(role.Name.ToLower(), search) || EF.Functions.Like(role.Description.ToLower(), search)))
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
            .Where(role => !role.ClientRole && role.RealmId == realm)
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
            .Where(role => !role.ClientRole && role.RealmId == realm)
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
            .Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm);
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
            .Where(role => !role.ClientRole && role.Name == name && role.RealmId == realm)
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
            .Where(role => !role.ClientRole && role.RealmId == realm
                && (EF.Functions.Like(role.Name.ToLower(), search) || EF.Functions.Like(role.Description.ToLower(), search)))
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
                && EF.Functions.Like(role.Name.ToLower(), pattern)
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
            .Where(consent => consent.User!.Id == userId && consent.ClientId == clientId);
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
            .Where(consent => consent.User!.Id == userId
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
        => ctx.Set<UserConsentEntity>().Where(consent => consent.User!.Id == userId);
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
        => ctx.Set<UserEntity>().Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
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
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId && m.GroupId == groupId);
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
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQueryable<int> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT(m.USER_ID) AS [Value]
            FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
            INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
            WHERE u.REALM_ID = @realmId
              AND m.GROUP_ID IN (SELECT value FROM OPENJSON(@groupIds))
            """;

        return ctx.Database.SqlQueryRaw<int>(
            sql,
            new SqlParameter("realmId", realmId),
            new SqlParameter("groupIds", JsonSerializer.Serialize(groupIds)));
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT(m.USER_ID) AS [Value]
FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
WHERE u.REALM_ID = @realmId
  AND m.GROUP_ID IN (SELECT value FROM OPENJSON(@groupIds));
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId && m.RoleId == roleId);
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId);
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
            .Where(m => m.USER_ID == userId)
            .Select(m => m.RoleId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of all entity and query files: org.keycloak.models.jpa.entities, the namespace of the input.",
    "Every join column is mapped by a scalar foreign-key property named after the column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID) plus a navigation with [ForeignKey]; EF Core needs the scalar, and the rewritten input queries already compare USER_ID, GROUP_ID and similar names.",
    "Plain Java fields that are not associations keep their Java names as C# properties (for example Name, RoleId, ClientId, RealmId); columns are set with [Column].",
    "Entities with a single key use [Key]; the composite keys of the IdClass entities use [PrimaryKey] on the class, with the same key properties as the Java IdClass.",
    "Only the mapped collections of the input are kept as ICollection navigations with [InverseProperty], and they are not configured for cascade or orphan removal, which matters for writes only; the translation is read-only.",
    "Element collections (ClientEntity.webOrigins, redirectUris, scopeMappingIds; ClientScopeEntity.scopeMappingIds) are not mapped: EF Core has no attribute mapping for an element collection to a table, and no translated query reads them. Map-valued element collections (authFlowBindings, registeredNodes, ProtocolMapperEntity.config) were already left out by the input.",
    "Accessors with logic, equals/hashCode, static fields, the Key classes and the UserAttributeEntity value/longValue split are not translated; UserAttributeEntity exposes the raw VALUE, LONG_VALUE and hash columns. MembershipType is kept as the stored string. UserConsentClientScopeEntity.Parameter exposes the raw PARAMETER column, without the '#N A#' sentinel handling.",
    "@Version on CredentialEntity is mapped as an int with [ConcurrencyCheck]; EF Core does not increment it, which only matters for writes.",
    "Unique constraints, nationalization and default values (for example emailConstraint generated by KeycloakModelUtils) are not reproduced, because the tables exist and no DDL is generated. String ID columns carry MaxLength(36) as in the input.",
    "Named queries that write (bulk delete and bulk insert/update) are left out, as the input states; their absence is not a translation of them.",
    "Named queries that return a projection are typed IQueryable<string> or IQueryable<int>; the rest return IQueryable<entity>.",
    "The query userCountInGroups returns a count. LINQ cannot express an aggregate without GROUP BY that yields one row even when no rows match, so it is written as SqlQueryRaw<int> with the SQL in the query file and in a .sql file. The IN list is passed as a JSON array read with OPENJSON; the inner join to USER_ENTITY reproduces the implicit join of m.user.realmId.",
    "Named-query parameters are typed as non-null strings (or IEnumerable<string>, bool, byte[]); a null binding behaves differently in HQL (no match) and in EF Core (null comparison); the caller is assumed not to pass null.",
    "Comparisons of byte[] (LONG_VALUE_HASH) with == are assumed to be translated to a SQL equality by the SQL Server provider.",
    "Relational joins and the SelectMany over u.Attributes are kept without Distinct, as in the HQL; duplicate users are possible in the same way as in the original query, except for getChildRolesFromParentIds, which keeps the Distinct of its HQL source.",
    "Reference comparisons such as consent.User!.Id are written with the null-forgiving operator and are expected to be translated to the foreign-key column without a join; the resulting nullable-reference warnings are expected and are not errors.",
    "Operators: lower(x) like pattern is written as EF.Functions.Like(x.ToLower(), pattern); the pattern of getRoleIdsByNameContainingFromIdList is built with ToLower on the caller side; the boolean clientRole = false is written as !ClientRole.",
    "Query methods are named as the named queries and take the parameters in the order they first appear in the query text; query classes are named <name>Query, which is unique in the assembly and is not registered as an entity type.",
    "The query credentialByUser uses the rewritten text of the input, which compares the association through the foreign-key column USER_ID.",
    "The rewritten input queries that compare key columns (USER_ID, GROUP_ID, the rewritten userCountInGroups count) are translated to the corresponding scalar property names.",
    "The schema placeholder {{schema}} is written in every table annotation and in the SQL text.",
    "No tool, source or context beyond this message was used."
  ]
}
```