FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    // Foreign key column of the association "client" (part of the composite key).
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.attributes))]
    public ClientEntity client { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    public string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    [Key]
    [Column("ID")]
    [MaxLength(ID_MAX_LENGTH)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    [MaxLength(255)]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    [MaxLength(255)]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    [MaxLength(255)]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int? notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool publicClient { get; set; }

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool fullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    // @ElementCollection on table WEB_ORIGINS
    [InverseProperty(nameof(ClientWebOriginEntity.client))]
    public ICollection<ClientWebOriginEntity> webOrigins { get; set; } = new List<ClientWebOriginEntity>();

    // @ElementCollection on table REDIRECT_URIS
    [InverseProperty(nameof(ClientRedirectUriEntity.client))]
    public ICollection<ClientRedirectUriEntity> redirectUris { get; set; } = new List<ClientRedirectUriEntity>();

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    [MaxLength(255)]
    public string? rootUrl { get; set; }

    [Column("BASE_URL")]
    [MaxLength(255)]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
    [MaxLength(255)]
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

    // @ElementCollection on table SCOPE_MAPPING
    [InverseProperty(nameof(ClientScopeMappingEntity.client))]
    public ICollection<ClientScopeMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeMappingEntity>();
}

// Element of the collection ClientEntity.webOrigins (table WEB_ORIGINS).
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientWebOriginEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.webOrigins))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string value { get; set; } = null!;
}

// Element of the collection ClientEntity.redirectUris (table REDIRECT_URIS).
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientRedirectUriEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.redirectUris))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string value { get; set; } = null!;
}

// Element of the collection ClientEntity.scopeMappingIds (table SCOPE_MAPPING).
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(roleId))]
public class ClientScopeMappingEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.scopeMappingIds))]
    public ClientEntity client { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string roleId { get; set; } = null!;
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(name))]
public class ClientScopeAttributeEntity
{
    // Foreign key column of the association "clientScope" (part of the composite key).
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    [InverseProperty(nameof(ClientScopeEntity.attributes))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(clientScopeId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(255)]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string clientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool defaultScope { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    // @ElementCollection on table CLIENT_SCOPE_ROLE_MAPPING; the table is also mapped by
    // ClientScopeRoleMappingEntity, so its rows are the elements of the collection.
    [InverseProperty(nameof(ClientScopeRoleMappingEntity.clientScope))]
    public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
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
    // Foreign key column of the association "clientScope" (part of the composite key).
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    [InverseProperty(nameof(ClientScopeEntity.scopeMappingIds))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    // Foreign key column of the association "role" (part of the composite key).
    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity role { get; set; } = null!;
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
    // Foreign key column of the association "parentRole" (part of the composite key).
    [Column("COMPOSITE")]
    [MaxLength(36)]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity parentRole { get; set; } = null!;

    // Foreign key column of the association "childRole" (part of the composite key).
    [Column("CHILD_ROLE")]
    [MaxLength(36)]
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("TYPE")]
    [MaxLength(255)]
    public string? type { get; set; }

    [Column("USER_LABEL")]
    [MaxLength(255)]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    // Foreign key column of the association "user".
    [Column("USER_ID")]
    [MaxLength(36)]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.credentials))]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int? priority { get; set; }

    [Column("SALT")]
    [MaxLength(16)]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int? version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(identityProvider), nameof(USER_ID))]
public class FederatedIdentityEntity
{
    // Foreign key column of the association "user" (part of the composite key).
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.federatedIdentities))]
    public UserEntity user { get; set; } = null!;

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    [MaxLength(255)]
    public string identityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID")]
    [MaxLength(255)]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME")]
    [MaxLength(255)]
    public string? userName { get; set; }

    [Column("TOKEN")]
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the association "group".
    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    [InverseProperty(nameof(GroupEntity.attributes))]
    public GroupEntity group { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? value { get; set; }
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
    // ID set in the PARENT column to mark the group as top level.
    public static string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("PARENT_GROUP")]
    [MaxLength(36)]
    public string parentId { get; set; } = null!;

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realm { get; set; }

    [Column("TYPE")]
    public int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("ORG_ID")]
    [MaxLength(255)]
    public string? organizationId { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.group))]
    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(roleId), nameof(GROUP_ID))]
public class GroupRoleMappingEntity
{
    // Foreign key column of the association "group" (part of the composite key).
    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity group { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME")]
    [MaxLength(255)]
    public string protocolMapper { get; set; } = null!;

    // Foreign key column of the association "client".
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.protocolMappers))]
    public ClientEntity? client { get; set; }

    // Foreign key column of the association "clientScope".
    [Column("CLIENT_SCOPE_ID")]
    [MaxLength(36)]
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the association "role".
    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    [InverseProperty(nameof(RoleEntity.attributes))]
    public RoleEntity role { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? value { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("REALM_ID")]
    [MaxLength(255)]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool clientRole { get; set; }

    [Column("CLIENT")]
    [MaxLength(36)]
    public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(255)]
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the association "user".
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.attributes))]
    public UserEntity user { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH")]
    [MaxLength(64)]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
    [MaxLength(64)]
    public byte[]? longValueHashLowerCase { get; set; }

    [Column("LONG_VALUE")]
    public string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    // Foreign key column of the association "userConsent" (part of the composite key).
    [Column("USER_CONSENT_ID")]
    [MaxLength(36)]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    [InverseProperty(nameof(UserConsentEntity.grantedClientScopes))]
    public UserConsentEntity userConsent { get; set; } = null!;

    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER")]
    [MaxLength(255)]
    public string parameter { get; set; } = null!;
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the association "user".
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    [MaxLength(36)]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    [MaxLength(255)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("USERNAME")]
    [MaxLength(255)]
    public string? username { get; set; }

    [Column("FIRST_NAME")]
    [MaxLength(255)]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    [MaxLength(255)]
    public string? lastName { get; set; }

    [Column("EMAIL")]
    [MaxLength(255)]
    public string? email { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool emailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT")]
    [MaxLength(255)]
    public string? emailConstraint { get; set; }

    [Column("REALM_ID")]
    [MaxLength(255)]
    public string? realmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.user))]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.user))]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.user))]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.user))]
    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK")]
    [MaxLength(255)]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    [MaxLength(255)]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(USER_ID))]
public class UserGroupMembershipEntity
{
    // Foreign key column of the association "user" (part of the composite key).
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    [MaxLength(255)]
    public string membershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(action), nameof(USER_ID))]
public class UserRequiredActionEntity
{
    // Foreign key column of the association "user" (part of the composite key).
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.requiredActions))]
    public UserEntity user { get; set; } = null!;

    [Column("REQUIRED_ACTION")]
    [MaxLength(255)]
    public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(roleId), nameof(USER_ID))]
public class UserRoleMappingEntity
{
    // Foreign key column of the association "user" (part of the composite key).
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(255)]
    public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string? id, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => id != null && client.id == id
                && realm != null && client.realmId == realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.alwaysDisplayInConsole
                && realm != null && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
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

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string? clientId, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => clientId != null && client.clientId == clientId
                && realm != null && client.realmId == realm);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string? clientId, bool defaultScope)
    {
        return ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => clientId != null && m.clientId == clientId
                && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(scope => realm != null && scope.realmId == realm)
            .Select(scope => scope.id);
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string? realm, string? protocol)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(S => realm != null && S.realmId == realm
                && protocol != null && S.protocol == protocol);
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string? userId)
    {
        var users = ctx.Set<UserEntity>();

        return ctx.Set<CredentialEntity>()
            .Where(cred => users.Any(u => cred.USER_ID == u.id
                && userId != null && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string? userId)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => userId != null && link.USER_ID == userId);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string? userId, string? identityProvider)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => userId != null && link.USER_ID == userId
                && identityProvider != null && link.identityProvider == identityProvider);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string? realmId, string? identityProvider, string? userId)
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string? name, string? value)
    {
        return ctx.Set<GroupAttributeEntity>()
            .Where(attr => name != null && attr.name == name
                && value != null && attr.value == value);
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string? realm, string? parent)
    {
        return ctx.Set<GroupEntity>()
            .Where(u => realm != null && u.realm == realm
                && u.type == 0
                && parent != null && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string? realm, IEnumerable<string> parentIds)
    {
        return ctx.Set<GroupEntity>()
            .Where(g => realm != null && g.realm == realm
                && g.type == 0
                && parentIds.Contains(g.parentId))
            .Select(g => g.id);
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string? groupId, string? roleId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId
                && roleId != null && m.roleId == roleId);
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string? groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId);
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string? groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId)
            .Select(m => m.roleId);
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .OrderBy(role => role.name);
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string? name, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => name != null && role.name == name
                && client != null && role.clientId == client);
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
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

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string? client, string? search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client
                && search != null
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false
                && realm != null && role.realmId == realm)
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false
                && realm != null && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false
                && name != null && role.name == name
                && realm != null && role.realmId == realm);
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false
                && name != null && role.name == name
                && realm != null && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string? realm, string? search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false
                && realm != null && role.realmId == realm
                && search != null
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string? realm, IEnumerable<string> ids)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string? realm, string? search, IEnumerable<string> ids)
    {
        // EF.Parameter keeps the concatenation and LOWER on the server, as in the source query:
        // LOWER([NAME]) LIKE LOWER(N'%' + @search + N'%')
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null && role.realmId == realm
                && search != null
                && EF.Functions.Like(role.name!.ToLower(), ("%" + EF.Parameter(search) + "%").ToLower())
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string? parentRoleId)
    {
        return ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
            .Where(x => parentRoleId != null && x.c.COMPOSITE == parentRoleId)
            .Select(x => x.r);
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
    {
        return ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
            .Where(x => parentRoleIds.Contains(x.c.COMPOSITE))
            .Select(x => x.r)
            .Distinct();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string? userId, string? clientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId
                && clientId != null && consent.clientId == clientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId
                && clientStorageProvider != null && consent.clientStorageProvider == clientStorageProvider
                && externalClientId != null && consent.externalClientId == externalClientId);
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string? userId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId);
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string? username, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => username != null && u.username == username
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string? email, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => email != null && u.email == email
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string? lastName, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => lastName != null && u.lastName == lastName
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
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

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string? clientInternalId, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => clientInternalId != null && u.serviceAccountClientLink == clientInternalId
                && realmId != null && u.realmId == realmId);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string? realmId, string? name, string? value)
    {
        return ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && x.u.realmId == realmId
                && name != null && x.attr.name == name
                && value != null && x.attr.value == value)
            .Select(x => x.u);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string? realmId, string? name, byte[]? longValueHash)
    {
        return ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && x.u.realmId == realmId
                && name != null && x.attr.name == name
                && longValueHash != null && x.attr.longValueHash == longValueHash)
            .Select(x => x.u);
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string? userId, string? groupId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && m.USER_ID == userId
                && groupId != null && m.groupId == groupId);
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string? userId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQueryable userCountInGroups(DbContext ctx, string? realmId, IEnumerable<string> groupIds)
    {
        // USER_ID is NOT NULL, so count(m.USER_ID) equals the number of matching rows.
        var memberships = ctx.Set<UserGroupMembershipEntity>()
            .Where(m => realmId != null && m.user.realmId == realmId
                && groupIds.Contains(m.groupId));

        // An aggregate without GROUP BY always returns exactly one row, also when nothing matches.
        // The one-row source keeps that: SELECT (SELECT COUNT_BIG(*) ...) FROM (SELECT 1 AS [Value]) AS s
        return ctx.Database
            .SqlQueryRaw<int>("SELECT 1 AS [Value]")
            .Select(one => memberships.LongCount());
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT 1 AS [Value]
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string? userId, string? roleId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId
                && roleId != null && m.roleId == roleId);
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string? userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string? userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId)
            .Select(m => m.roleId);
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface stating the agent identity and the model name and ID; used only to fill the 'model' field of this report.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date, knowledge cutoff, notes on tools and untrusted files); ignored for the translation.",
    "An automatically attached account context block containing the user's e-mail address; ignored, not used and not repeated here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM and EF Core only.",
    "The namespace is the Java package verbatim (org.keycloak.models.jpa.entities). Class names and property names are the Java class and field names with their original casing; each query method carries the name of its named query and sits in a static class named <queryName>Query, because a C# member cannot have the name of its enclosing type.",
    "The HQL paths link.USER_ID, m.USER_ID and m.GROUP_ID (FederatedIdentityEntity, UserGroupMembershipEntity, UserRoleMappingEntity, GroupRoleMappingEntity) are not mapped attributes in the Java sources, and Hibernate would most likely reject them when it checks the named queries. They are read as the foreign-key column of the association user/group, which is the evident intent; if the source queries fail in Hibernate there is no reference result to match.",
    "EF Core needs a scalar foreign-key property for every association, in particular for associations that are part of a composite key. These added properties are named after their column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID), which also makes the HQL paths above resolve literally. Every navigation carries an explicit [ForeignKey] so conventions cannot pick another property (for example FederatedIdentityEntity.userId, which maps FEDERATED_USER_ID).",
    "@IdClass Key classes, equals/hashCode, constructors, getter/setter side effects and @PrePersist/@PreUpdate callbacks are not translated; composite keys are declared with [PrimaryKey] in the column order of the table's primary key. @Version becomes [ConcurrencyCheck].",
    "EF Core has no element collection, so the @ElementCollection tables WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING are mapped by three additional entity classes in ClientEntity.cs (ClientWebOriginEntity, ClientRedirectUriEntity, ClientScopeMappingEntity); the collection properties keep their names but hold these row entities instead of strings. ClientScopeEntity.scopeMappingIds is the inverse collection of ClientScopeRoleMappingEntity, because EF Core cannot map two unrelated entity types to CLIENT_SCOPE_ROLE_MAPPING.",
    "Nullability follows the DDL, not the Java type: a Java primitive int over a nullable column (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION) is int?. Hibernate would throw on a NULL in these columns; the translation reads it as null. The unmapped column KEYCLOAK_ROLE.REALM stays unmapped as in the source.",
    "String properties are deliberately left as EF Core's default Unicode mapping (only [MaxLength] is set, no varchar type name). String parameters are then sent as nvarchar, as the Microsoft JDBC driver does by default (sendStringParametersAsUnicode=true, assumed not to be changed), so comparisons against varchar columns follow the same conversion and collation rules as under Hibernate. The model therefore does not state varchar/nvarchar per column; that has no effect because no table is created.",
    "SQL three-valued logic is kept: relational null semantics are off, so EF Core would turn 'column == null parameter' into IS NULL. Each parameter compared by = or LIKE is guarded with 'parameter != null', so a null parameter yields no rows as in Hibernate. String and byte[] parameters are declared nullable for that reason; the boolean parameter defaultScope is a plain bool; collection parameters are IEnumerable<string> and must not be null (Hibernate also fails on a null list). All columns tested with IN are NOT NULL.",
    "Method parameters follow the order of first appearance in the source query. Queries with a projection return the non-generic IQueryable; its elements are string (ids) or long (count).",
    "userCountInGroups: the source returns exactly one row with a Long, also when no row matches. A GroupBy-based LINQ aggregate would return no row in that case, so the count is a scalar subquery projected over a one-row source obtained with SqlQueryRaw (\"SELECT 1 AS [Value]\"); that statement is the content of userCountInGroups.sql. Everything else of the query is LINQ.",
    "getRoleIdsByNameContainingFromIdList: Hibernate's concat on SQL Server is assumed to be rendered with the + operator, so a null :search gives a NULL pattern and no rows. EF.Parameter is used so that the concatenation and LOWER run on the server (LOWER(N'%' + @search + N'%')) rather than as .NET ToLower on the client; this relies on EF Core not folding an expression that contains EF.Parameter into a single client-evaluated parameter.",
    "LIKE is written with EF.Functions.Like without an ESCAPE clause, assuming Hibernate renders none for SQL Server when the HQL has no escape.",
    "Queries without ORDER BY, and ties within an ORDER BY, have no defined row order in either framework. 'select u ... join u.attributes' keeps one result per joined row (no de-duplication), as Hibernate does for a non-fetch join. Associations are not loaded eagerly (all are lazy in the source)."
  ]
}
```