FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")] public string CLIENT_ID { get; set; } = null!;
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity client { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string name { get; set; } = null!;
    [Column("VALUE", TypeName = "nvarchar(max)")] public string? value { get; set; }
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("NAME", TypeName = "nvarchar(255)")] public string? name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? description { get; set; }
    [Column("CLIENT_ID", TypeName = "varchar(255)")] public string? clientId { get; set; }
    [Column("ENABLED")] public bool enabled { get; set; }
    [Column("ALWAYS_DISPLAY_IN_CONSOLE")] public bool alwaysDisplayInConsole { get; set; }
    [Column("SECRET", TypeName = "varchar(255)")] public string? secret { get; set; }
    [Column("REGISTRATION_TOKEN", TypeName = "varchar(255)")] public string? registrationToken { get; set; }
    [Column("CLIENT_AUTHENTICATOR_TYPE", TypeName = "varchar(255)")] public string? clientAuthenticatorType { get; set; }
    [Column("NOT_BEFORE")] public int? notBefore { get; set; }
    [Column("PUBLIC_CLIENT")] public bool publicClient { get; set; }
    [Column("PROTOCOL", TypeName = "varchar(255)")] public string? protocol { get; set; }
    [Column("FRONTCHANNEL_LOGOUT")] public bool frontchannelLogout { get; set; }
    [Column("FULL_SCOPE_ALLOWED")] public bool fullScopeAllowed { get; set; }
    [Column("REALM_ID", TypeName = "varchar(36)")] public string? realmId { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [InverseProperty(nameof(WebOriginEntity.client))] public ICollection<WebOriginEntity> webOrigins { get; set; } = new List<WebOriginEntity>();
    [InverseProperty(nameof(RedirectUriEntity.client))] public ICollection<RedirectUriEntity> redirectUris { get; set; } = new List<RedirectUriEntity>();
    [InverseProperty(nameof(ClientAttributeEntity.client))] public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    [InverseProperty(nameof(ProtocolMapperEntity.client))] public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    [Column("SURROGATE_AUTH_REQUIRED")] public bool surrogateAuthRequired { get; set; }
    [Column("ROOT_URL", TypeName = "varchar(255)")] public string? rootUrl { get; set; }
    [Column("BASE_URL", TypeName = "varchar(255)")] public string? baseUrl { get; set; }
    [Column("MANAGEMENT_URL", TypeName = "varchar(255)")] public string? managementUrl { get; set; }
    [Column("BEARER_ONLY")] public bool bearerOnly { get; set; }
    [Column("CONSENT_REQUIRED")] public bool consentRequired { get; set; }
    [Column("STANDARD_FLOW_ENABLED")] public bool standardFlowEnabled { get; set; }
    [Column("IMPLICIT_FLOW_ENABLED")] public bool implicitFlowEnabled { get; set; }
    [Column("DIRECT_ACCESS_GRANTS_ENABLED")] public bool directAccessGrantsEnabled { get; set; }
    [Column("SERVICE_ACCOUNTS_ENABLED")] public bool serviceAccountsEnabled { get; set; }
    [Column("NODE_REREG_TIMEOUT")] public int? nodeReRegistrationTimeout { get; set; }
    [InverseProperty(nameof(ScopeMappingEntity.client))] public ICollection<ScopeMappingEntity> scopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")] public string CLIENT_ID { get; set; } = null!;
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity client { get; set; } = null!;
    [Column("VALUE", TypeName = "varchar(255)")] public string value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")] public string CLIENT_ID { get; set; } = null!;
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity client { get; set; } = null!;
    [Column("VALUE", TypeName = "varchar(255)")] public string value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(roleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")] public string CLIENT_ID { get; set; } = null!;
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity client { get; set; } = null!;
    [Column("ROLE_ID", TypeName = "varchar(36)")] public string roleId { get; set; } = null!;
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
    [Column("SCOPE_ID", TypeName = "varchar(36)")] public string SCOPE_ID { get; set; } = null!;
    [ForeignKey(nameof(SCOPE_ID))] public ClientScopeEntity clientScope { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string name { get; set; } = null!;
    [Column("VALUE", TypeName = "varchar(2048)")] public string? value { get; set; }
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
    [Column("SCOPE_ID", TypeName = "varchar(255)")] public string clientScopeId { get; set; } = null!;
    [Column("CLIENT_ID", TypeName = "varchar(255)")] public string clientId { get; set; } = null!;
    [Column("DEFAULT_SCOPE")] public bool defaultScope { get; set; }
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string? name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? description { get; set; }
    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))] public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    [Column("REALM_ID", TypeName = "varchar(36)")] public string? realmId { get; set; }
    [Column("PROTOCOL", TypeName = "varchar(255)")] public string? protocol { get; set; }
    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))] public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    [InverseProperty(nameof(ClientScopeRoleMappingEntity.clientScope))] public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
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
    [Column("SCOPE_ID", TypeName = "varchar(36)")] public string SCOPE_ID { get; set; } = null!;
    [ForeignKey(nameof(SCOPE_ID))] public ClientScopeEntity clientScope { get; set; } = null!;
    [Column("ROLE_ID", TypeName = "varchar(36)")] public string ROLE_ID { get; set; } = null!;
    [ForeignKey(nameof(ROLE_ID))] public RoleEntity role { get; set; } = null!;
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
    [Column("COMPOSITE", TypeName = "varchar(36)")] public string COMPOSITE { get; set; } = null!;
    [ForeignKey(nameof(COMPOSITE))] public RoleEntity parentRole { get; set; } = null!;
    [Column("CHILD_ROLE", TypeName = "varchar(36)")] public string CHILD_ROLE { get; set; } = null!;
    [ForeignKey(nameof(CHILD_ROLE))] public RoleEntity childRole { get; set; } = null!;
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("SALT", TypeName = "varbinary(16)")] public byte[]? salt { get; set; }
    [Column("TYPE", TypeName = "varchar(255)")] public string? type { get; set; }
    [Column("USER_ID", TypeName = "varchar(36)")] public string? USER_ID { get; set; }
    [ForeignKey(nameof(USER_ID))] public UserEntity? user { get; set; }
    [Column("CREATED_DATE")] public long? createdDate { get; set; }
    [Column("USER_LABEL", TypeName = "varchar(255)")] public string? userLabel { get; set; }
    [Column("SECRET_DATA", TypeName = "varchar(max)")] public string? secretData { get; set; }
    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")] public string? credentialData { get; set; }
    [Column("PRIORITY")] public int? priority { get; set; }
    [Column("VERSION")] [ConcurrencyCheck] public int? version { get; set; }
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
    [Column("USER_ID", TypeName = "varchar(36)")] public string USER_ID { get; set; } = null!;
    [ForeignKey(nameof(USER_ID))] public UserEntity user { get; set; } = null!;
    [Column("REALM_ID", TypeName = "varchar(36)")] public string? realmId { get; set; }
    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")] public string identityProvider { get; set; } = null!;
    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")] public string? userId { get; set; }
    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")] public string? userName { get; set; }
    [Column("TOKEN", TypeName = "varchar(max)")] public string? token { get; set; }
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("GROUP_ID", TypeName = "varchar(36)")] public string GROUP_ID { get; set; } = null!;
    [ForeignKey(nameof(GROUP_ID))] public GroupEntity group { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string name { get; set; } = null!;
    [Column("VALUE", TypeName = "nvarchar(255)")] public string? value { get; set; }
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("NAME", TypeName = "nvarchar(255)")] public string? name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? description { get; set; }
    [Column("PARENT_GROUP", TypeName = "varchar(36)")] public string parentId { get; set; } = null!;
    [Column("REALM_ID", TypeName = "varchar(36)")] public string? realm { get; set; }
    [Column("TYPE")] public int type { get; set; }
    [Column("ORG_ID", TypeName = "varchar(255)")] public string? organizationId { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [InverseProperty(nameof(GroupAttributeEntity.group))] public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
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
    [Column("GROUP_ID", TypeName = "varchar(36)")] public string GROUP_ID { get; set; } = null!;
    [ForeignKey(nameof(GROUP_ID))] public GroupEntity group { get; set; } = null!;
    [Column("ROLE_ID", TypeName = "varchar(36)")] public string roleId { get; set; } = null!;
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string name { get; set; } = null!;
    [Column("PROTOCOL", TypeName = "varchar(255)")] public string protocol { get; set; } = null!;
    [Column("PROTOCOL_MAPPER_NAME", TypeName = "varchar(255)")] public string protocolMapper { get; set; } = null!;
    [Column("CLIENT_ID", TypeName = "varchar(36)")] public string? CLIENT_ID { get; set; }
    [ForeignKey(nameof(CLIENT_ID))] public ClientEntity? client { get; set; }
    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")] public string? CLIENT_SCOPE_ID { get; set; }
    [ForeignKey(nameof(CLIENT_SCOPE_ID))] public ClientScopeEntity? clientScope { get; set; }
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("ROLE_ID", TypeName = "varchar(36)")] public string ROLE_ID { get; set; } = null!;
    [ForeignKey(nameof(ROLE_ID))] public RoleEntity role { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string name { get; set; } = null!;
    [Column("VALUE", TypeName = "nvarchar(255)")] public string? value { get; set; }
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("NAME", TypeName = "nvarchar(255)")] public string? name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? description { get; set; }
    [Column("REALM_ID", TypeName = "varchar(255)")] public string? realmId { get; set; }
    [Column("CLIENT_ROLE")] public bool clientRole { get; set; }
    [Column("CLIENT", TypeName = "varchar(36)")] public string? clientId { get; set; }
    [Column("CLIENT_REALM_CONSTRAINT", TypeName = "varchar(255)")] public string? clientRealmConstraint { get; set; }
    [InverseProperty(nameof(RoleAttributeEntity.role))] public List<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("USER_ID", TypeName = "varchar(36)")] public string USER_ID { get; set; } = null!;
    [ForeignKey(nameof(USER_ID))] public UserEntity user { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string name { get; set; } = null!;
    [Column("VALUE", TypeName = "nvarchar(255)")] public string? value { get; set; }
    [Column("LONG_VALUE_HASH", TypeName = "binary(64)")] public byte[]? longValueHash { get; set; }
    [Column("LONG_VALUE_HASH_LOWER_CASE", TypeName = "binary(64)")] public byte[]? longValueHashLowerCase { get; set; }
    [Column("LONG_VALUE", TypeName = "nvarchar(max)")] public string? longValue { get; set; }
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
    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")] public string USER_CONSENT_ID { get; set; } = null!;
    [ForeignKey(nameof(USER_CONSENT_ID))] public UserConsentEntity userConsent { get; set; } = null!;
    [Column("SCOPE_ID", TypeName = "varchar(36)")] public string scopeId { get; set; } = null!;
    [Column("PARAMETER", TypeName = "varchar(255)")] public string parameter { get; set; } = null!;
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("USER_ID", TypeName = "varchar(36)")] public string USER_ID { get; set; } = null!;
    [ForeignKey(nameof(USER_ID))] public UserEntity user { get; set; } = null!;
    [Column("CLIENT_ID", TypeName = "varchar(255)")] public string? clientId { get; set; }
    [Column("CLIENT_STORAGE_PROVIDER", TypeName = "varchar(36)")] public string? clientStorageProvider { get; set; }
    [Column("EXTERNAL_CLIENT_ID", TypeName = "varchar(255)")] public string? externalClientId { get; set; }
    [InverseProperty(nameof(UserConsentClientScopeEntity.userConsent))] public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    [Column("CREATED_DATE")] public long? createdDate { get; set; }
    [Column("LAST_UPDATED_DATE")] public long? lastUpdatedDate { get; set; }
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
    [Key] [Column("ID", TypeName = "varchar(36)")] public string id { get; set; } = null!;
    [Column("USERNAME", TypeName = "nvarchar(255)")] public string? username { get; set; }
    [Column("FIRST_NAME", TypeName = "nvarchar(255)")] public string? firstName { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? createdTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? lastModifiedTimestamp { get; set; }
    [Column("LAST_NAME", TypeName = "nvarchar(255)")] public string? lastName { get; set; }
    [Column("EMAIL", TypeName = "varchar(255)")] public string? email { get; set; }
    [Column("ENABLED")] public bool enabled { get; set; }
    [Column("EMAIL_VERIFIED")] public bool emailVerified { get; set; }
    [Column("EMAIL_CONSTRAINT", TypeName = "varchar(255)")] public string? emailConstraint { get; set; }
    [Column("REALM_ID", TypeName = "varchar(255)")] public string? realmId { get; set; }
    [InverseProperty(nameof(UserAttributeEntity.user))] public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    [InverseProperty(nameof(UserRequiredActionEntity.user))] public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    [InverseProperty(nameof(CredentialEntity.user))] public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    [InverseProperty(nameof(FederatedIdentityEntity.user))] public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    [Column("FEDERATION_LINK", TypeName = "varchar(255)")] public string? federationLink { get; set; }
    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName = "varchar(255)")] public string? serviceAccountClientLink { get; set; }
    [Column("NOT_BEFORE")] public int notBefore { get; set; }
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
    [Column("USER_ID", TypeName = "varchar(36)")] public string USER_ID { get; set; } = null!;
    [ForeignKey(nameof(USER_ID))] public UserEntity user { get; set; } = null!;
    [Column("GROUP_ID", TypeName = "varchar(36)")] public string groupId { get; set; } = null!;
    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")] public string membershipType { get; set; } = null!;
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
    [Column("USER_ID", TypeName = "varchar(36)")] public string USER_ID { get; set; } = null!;
    [ForeignKey(nameof(USER_ID))] public UserEntity user { get; set; } = null!;
    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")] public string action { get; set; } = null!;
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
    [Column("USER_ID", TypeName = "varchar(36)")] public string USER_ID { get; set; } = null!;
    [ForeignKey(nameof(USER_ID))] public UserEntity user { get; set; } = null!;
    [Column("ROLE_ID", TypeName = "varchar(255)")] public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.id == id && client.realmId == realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole && client.realmId == realm)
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
    public static IQueryable findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(client => client.clientId == clientId && client.realmId == realm)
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
        => ctx.Set<ClientEntity>().Where(client => client.clientId == clientId && client.realmId == realm);
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm)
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
        => ctx.Set<ClientScopeEntity>().Where(scope => scope.realmId == realm && scope.protocol == protocol);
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
            .Where(cred => ctx.Set<UserEntity>().Any(u => cred.user == u && u.id == userId))
            .OrderBy(cred => cred.priority);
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
        => ctx.Set<FederatedIdentityEntity>().Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
        => ctx.Set<UserEntity>().Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
            link.USER_ID == u.id && link.realmId == realmId && link.identityProvider == identityProvider && link.userId == userId));
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>().Where(attr => attr.name == name && attr.value == value);
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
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
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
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
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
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
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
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
            .Where(role => role.clientId == client)
            .OrderBy(role => role.name);
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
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
        => ctx.Set<RoleEntity>().Where(role => role.name == name && role.clientId == client);
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client)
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
            .Where(role => role.clientId == client
                && (EF.Functions.Like(role.name!.ToLower(), search) || EF.Functions.Like(role.description!.ToLower(), search)))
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
            .Where(role => !role.clientRole && role.realmId == realm)
            .OrderBy(role => role.name);
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && role.realmId == realm)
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
        => ctx.Set<RoleEntity>().Where(role => !role.clientRole && role.name == name && role.realmId == realm);
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => !role.clientRole && role.name == name && role.realmId == realm)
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
            .Where(role => !role.clientRole && role.realmId == realm
                && (EF.Functions.Like(role.name!.ToLower(), search) || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm && ids.Contains(role.id))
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
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        string pattern = ("%" + search + "%").ToLower();
        return ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm
                && EF.Functions.Like(role.name!.ToLower(), pattern)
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
        => ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.childRole.id, (r, c) => new { r, c })
            .Where(x => x.c.parentRole.id == parentRoleId)
            .Select(x => x.r);
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.childRole.id, (r, c) => new { r, c })
            .Where(x => parentRoleIds.Contains(x.c.parentRole.id))
            .Select(x => x.r)
            .Distinct();
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.username == username && u.realmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.email == email && u.realmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.lastName == lastName && u.realmId == realmId);
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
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
            .Where(x => x.u.realmId == realmId && x.attr.name == name && x.attr.value == value)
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
            .Where(x => x.u.realmId == realmId && x.attr.name == name && x.attr.longValueHash == longValueHash)
            .Select(x => x.u);
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.user.id == userId && consent.clientId == clientId);
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.user.id == userId
            && consent.clientStorageProvider == clientStorageProvider
            && consent.externalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.user.id == userId);
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId && m.groupId == groupId);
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
    // The statement of userCountInGroups.sql. The list of group ids is passed as a JSON array
    // and read by OPENJSON, so that the statement keeps one shape for every list length.
    private const string Sql = """
        SELECT COUNT_BIG(m.[USER_ID])
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
        INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
        WHERE u.[REALM_ID] = {0}
          AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON({1}))
        """;

    public static IQueryable userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
        => ctx.Database.SqlQueryRaw<long>(Sql, realmId, JsonSerializer.Serialize(groupIds));
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId && m.roleId == roleId);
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
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId)
            .Select(m => m.roleId);
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID])
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = {0}
  AND m.[GROUP_ID] IN (SELECT value FROM OPENJSON({1}))
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and query files use the input namespace org.keycloak.models.jpa.entities as a file-scoped namespace. Class names, property names, query names and parameter names keep the Java spelling (camelCase), since EF Core requires no other spelling; the query classes are named <query>Query because a class cannot share its name with its method.",
    "Each ManyToOne key column is mapped by a scalar property named after the column (CLIENT_ID, USER_ID, GROUP_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID), and the Java association keeps its Java name as a navigation. The rewritten queries of the input compare these key columns by their column names, so the scalar properties carry those names.",
    "Composite keys are declared with [PrimaryKey] over scalar properties; the Java IdClass Key classes are not translated, since they would be registered as entity types.",
    "Column types follow the DDL of the excerpt, not the Java annotations: varchar(n), nvarchar(n), varbinary(16), binary(64) and varchar(max)/nvarchar(max) are given through TypeName, so that query parameters take the column's SQL type.",
    "Nullable DDL columns are nullable C# types. NOT_BEFORE and NODE_REREG_TIMEOUT of CLIENT, and PRIORITY and VERSION of CREDENTIAL, are nullable int (int?) because the DDL allows NULL; the Java primitives would fail on such rows. Bigint columns are long?.",
    "A navigation is optional exactly when its key column is nullable (CREDENTIAL.USER_ID, PROTOCOL_MAPPER.CLIENT_ID and CLIENT_SCOPE_ID), so that rows with a NULL key are not dropped by joins.",
    "Element collections of strings are mapped as entity types of their own tables: WebOriginEntity (WEB_ORIGINS), RedirectUriEntity (REDIRECT_URIS) and ScopeMappingEntity (SCOPE_MAPPING). ClientEntity.webOrigins, redirectUris and scopeMappingIds hold those entities instead of strings. ClientScopeEntity.scopeMappingIds holds ClientScopeRoleMappingEntity rows of CLIENT_SCOPE_ROLE_MAPPING.",
    "The element collections of maps (authFlowBindings, registeredNodes, config) are not translated, as the input's own notes leave them out; their tables are not mapped.",
    "The bulk delete, bulk update and bulk insert named queries, which the input's notes leave out, are not translated. The 47 read-only named queries are translated, one file each. The UserEntity queries are translated, but the excerpt's getAllRedirectUrisOfEnabledClients is not, because the input leaves it out.",
    "Entity relationships are declared with [ForeignKey] and [InverseProperty] only. Navigations without a Java counterpart are not added. Inverse collections exist only where the Java entity has the collection.",
    "The Java equals and hashCode methods, getters and setters, lifecycle callbacks (@PrePersist, @PreUpdate), static fields and constants, the @Access annotations, the unique constraints and the @Nationalized annotations are not translated; the column types come from the DDL instead.",
    "@Version on CredentialEntity.version is translated to [ConcurrencyCheck]. No [DatabaseGenerated] attributes are added, since the caller creates no rows through this code and the keys are strings.",
    "KEYCLOAK_ROLE.REALM is not mapped, because the Java entity has no field for it; GROUP ORG_ID is kept as a plain column (organizationId) in place of the association to OrganizationEntity, which the input rewrites the same way.",
    "UserGroupMembershipEntity.membershipType stays a string; the Java enum conversion (MembershipType.valueOf) is not translated.",
    "UserEntity.emailConstraint loses the Java field initializer, which calls KeycloakModelUtils.generateId(), because the mapping does not run Java code.",
    "Projections return the non-generic IQueryable, as the caller's contract for projections requires; entity queries return IQueryable<TEntity>.",
    "The queries that span an association (credentialByUser, the attribute queries of UserEntity, the consent queries) are written with the navigation: cred.user == u for an EXISTS, SelectMany over u.attributes for the join (keeping the duplicate rows a join yields), and consent.user.id for the association's key.",
    "The 'in :list' parameters are IEnumerable<string>, translated with Contains. The getChildRoles pair uses an explicit Join on the key columns, as the HQL joins the entity CompositeRoleEntity by a condition rather than an association; the distinct variant calls Distinct on the entity.",
    "The 'lower(...) like :search' comparisons use EF.Functions.Like over the lower-cased column. The search pattern is passed in as the caller supplies it. In getRoleIdsByNameContainingFromIdList the pattern is built and lower-cased on the client, which is equivalent to the HQL's lower(concat(...)).",
    "userCountInGroups is a count, which LINQ cannot return without executing the query, so it is written as SQL through SqlQueryRaw<long> (SqlQuery file userCountInGroups.sql, with the same text embedded in the C# file). The group id list is passed as a JSON array read by OPENJSON, which keeps the statement one shape for every list length; an empty list gives a count of 0. COUNT_BIG yields bigint, the Java Long.",
    "Schema placeholders: every table annotation, mapping attribute and SQL text carries {{schema}}, as the task requires; no table is created, altered or dropped.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied on only in query files, as the caller's contract states. Entity files name their own System.Collections.Generic and System.ComponentModel usings. Query files name Microsoft.EntityFrameworkCore and, where needed, System.Text.Json."
  ]
}
```