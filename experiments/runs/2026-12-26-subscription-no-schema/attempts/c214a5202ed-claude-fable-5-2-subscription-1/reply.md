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
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.attributes))]
    public ClientEntity? client { get; set; }

    [Column("NAME")]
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
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool publicClient { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool fullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [InverseProperty(nameof(ClientWebOriginElement.client))]
    public ICollection<ClientWebOriginElement> webOrigins { get; set; } = new List<ClientWebOriginElement>();

    [InverseProperty(nameof(ClientRedirectUriElement.client))]
    public ICollection<ClientRedirectUriElement> redirectUris { get; set; } = new List<ClientRedirectUriElement>();

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    public string? rootUrl { get; set; }

    [Column("BASE_URL")]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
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
    public int nodeReRegistrationTimeout { get; set; }

    [InverseProperty(nameof(ClientScopeMappingElement.client))]
    public ICollection<ClientScopeMappingElement> scopeMappingIds { get; set; } = new List<ClientScopeMappingElement>();
}

// Row of the element collection ClientEntity.webOrigins (collection table WEB_ORIGINS).
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientWebOriginElement
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.webOrigins))]
    public ClientEntity? client { get; set; }

    [Column("VALUE")]
    public string value { get; set; } = null!;
}

// Row of the element collection ClientEntity.redirectUris (collection table REDIRECT_URIS).
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientRedirectUriElement
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.redirectUris))]
    public ClientEntity? client { get; set; }

    [Column("VALUE")]
    public string value { get; set; } = null!;
}

// Row of the element collection ClientEntity.scopeMappingIds (collection table SCOPE_MAPPING).
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(roleId))]
public class ClientScopeMappingElement
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.scopeMappingIds))]
    public ClientEntity? client { get; set; }

    [Column("ROLE_ID")]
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
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    [InverseProperty(nameof(ClientScopeEntity.attributes))]
    public ClientScopeEntity? clientScope { get; set; }

    [Column("NAME")]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? value { get; set; }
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
    [Column("SCOPE_ID")]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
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
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    // Element collection over CLIENT_SCOPE_ROLE_MAPPING; that table is mapped once, by ClientScopeRoleMappingEntity.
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
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    [InverseProperty(nameof(ClientScopeEntity.scopeMappingIds))]
    public ClientScopeEntity? clientScope { get; set; }

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity? role { get; set; }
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
    public RoleEntity? parentRole { get; set; }

    [Column("CHILD_ROLE")]
    [MaxLength(36)]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey(nameof(CHILD_ROLE))]
    public RoleEntity? childRole { get; set; }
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
    public string? type { get; set; }

    [Column("USER_LABEL")]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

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
    public int priority { get; set; }

    [Column("SALT")]
    public byte[]? salt { get; set; }

    [Column("VERSION")]
    [ConcurrencyCheck]
    public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    // The explicit foreign key keeps the convention from taking userId (FEDERATED_USER_ID) for it.
    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.federatedIdentities))]
    public UserEntity? user { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    public string identityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME")]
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

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string? GROUP_ID { get; set; }

    [ForeignKey(nameof(GROUP_ID))]
    [InverseProperty(nameof(GroupEntity.attributes))]
    public GroupEntity? group { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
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
    public static string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("PARENT_GROUP")]
    public string? parentId { get; set; }

    [Column("REALM_ID")]
    public string? realm { get; set; }

    [Column("TYPE")]
    public int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("ORG_ID")]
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
[PrimaryKey(nameof(GROUP_ID), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity? group { get; set; }

    [Column("ROLE_ID")]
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
    public string? name { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("PROTOCOL_MAPPER_NAME")]
    public string? protocolMapper { get; set; }

    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    [InverseProperty(nameof(ClientEntity.protocolMappers))]
    public ClientEntity? client { get; set; }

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

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string? ROLE_ID { get; set; }

    [ForeignKey(nameof(ROLE_ID))]
    [InverseProperty(nameof(RoleEntity.attributes))]
    public RoleEntity? role { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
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
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool clientRole { get; set; }

    [Column("CLIENT")]
    public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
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

    [Column("USER_ID")]
    [MaxLength(36)]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.attributes))]
    public UserEntity? user { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH")]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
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

    [Column("USER_CONSENT_ID")]
    [MaxLength(36)]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    [InverseProperty(nameof(UserConsentEntity.grantedClientScopes))]
    public UserConsentEntity? userConsent { get; set; }

    [Column("SCOPE_ID")]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER")]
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

    [Column("USER_ID")]
    [MaxLength(36)]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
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
using System;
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
    public string? username { get; set; }

    [Column("FIRST_NAME")]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    public string? lastName { get; set; }

    [Column("EMAIL")]
    public string? email { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool emailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT")]
    public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID")]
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
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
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
[PrimaryKey(nameof(USER_ID), nameof(groupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("GROUP_ID")]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    public string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    [InverseProperty(nameof(UserEntity.requiredActions))]
    public UserEntity? user { get; set; }

    [Column("REQUIRED_ACTION")]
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
[PrimaryKey(nameof(USER_ID), nameof(roleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("ROLE_ID")]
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
    // HQL: select client from ClientEntity client where client.id = :id and client.realmId = :realm
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => id != null && realm != null
                && client.id == id && client.realmId == realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    // HQL: select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => realm != null
                && client.alwaysDisplayInConsole && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    // HQL: select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static IQueryable findClientIdByClientId(DbContext ctx, string clientId, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => clientId != null && realm != null
                && client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    // HQL: select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm) =>
        ctx.Set<ClientEntity>()
            .Where(client => clientId != null && realm != null
                && client.clientId == clientId && client.realmId == realm);
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    // HQL: select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope) =>
        ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => clientId != null
                && m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    // HQL: select scope.id from ClientScopeEntity scope where scope.realmId = :realm
    public static IQueryable getClientScopeIds(DbContext ctx, string realm) =>
        ctx.Set<ClientScopeEntity>()
            .Where(scope => realm != null && scope.realmId == realm)
            .Select(scope => scope.id);
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    // HQL: select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol) =>
        ctx.Set<ClientScopeEntity>()
            .Where(S => realm != null && protocol != null
                && S.realmId == realm && S.protocol == protocol);
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    // HQL: select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId) =>
        ctx.Set<CredentialEntity>()
            .Where(cred => userId != null
                && ctx.Set<UserEntity>().Any(u => cred.USER_ID == u.id && u.id == userId))
            .OrderBy(cred => cred.priority);
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    // HQL: select link from FederatedIdentityEntity link where link.USER_ID = :userId
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId) =>
        ctx.Set<FederatedIdentityEntity>()
            .Where(link => userId != null && link.USER_ID == userId);
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    // HQL: select link from FederatedIdentityEntity link where link.USER_ID = :userId and link.identityProvider = :identityProvider
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider) =>
        ctx.Set<FederatedIdentityEntity>()
            .Where(link => userId != null && identityProvider != null
                && link.USER_ID == userId && link.identityProvider == identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    // HQL: select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId) =>
        ctx.Set<UserEntity>()
            .Where(u => realmId != null && identityProvider != null && userId != null
                && ctx.Set<FederatedIdentityEntity>().Any(link =>
                    link.USER_ID == u.id
                    && link.realmId == realmId
                    && link.identityProvider == identityProvider
                    && link.userId == userId));
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    // HQL: select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value) =>
        ctx.Set<GroupAttributeEntity>()
            .Where(attr => name != null && value != null
                && attr.name == name && attr.value == value);
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    // HQL: select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
    public static IQueryable getGroupIdsByParent(DbContext ctx, string realm, string parent) =>
        ctx.Set<GroupEntity>()
            .Where(u => realm != null && parent != null
                && u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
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
    // HQL: select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds) =>
        ctx.Set<GroupEntity>()
            .Where(g => realm != null
                && g.realm == realm && g.type == 0
                && g.parentId != null && parentIds.Contains(g.parentId))
            .Select(g => g.id);
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    // HQL: select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId and m.roleId = :roleId
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && roleId != null
                && m.GROUP_ID == groupId && m.roleId == roleId);
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    // HQL: select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId);
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    // HQL: select m.roleId from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId) =>
        ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId)
            .Select(m => m.roleId);
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    // HQL: select role from RoleEntity role where role.clientId = :client order by role.name
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .OrderBy(role => role.name);
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    // HQL: select role.id from RoleEntity role where role.clientId = :client
    public static IQueryable getClientRoleIds(DbContext ctx, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .Select(role => role.id);
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    // HQL: select role from RoleEntity role where role.name = :name and role.clientId = :client
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => name != null && client != null
                && role.name == name && role.clientId == client);
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    // HQL: select role.id from RoleEntity role where role.name = :name and role.clientId = :client
    public static IQueryable getClientRoleIdByName(DbContext ctx, string name, string client) =>
        ctx.Set<RoleEntity>()
            .Where(role => name != null && client != null
                && role.name == name && role.clientId == client)
            .Select(role => role.id);
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    // HQL: select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search) =>
        ctx.Set<RoleEntity>()
            .Where(role => client != null && search != null
                && role.clientId == client
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    // HQL: select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => realm != null
                && role.clientRole == false && role.realmId == realm)
            .OrderBy(role => role.name);
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    // HQL: select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
    public static IQueryable getRealmRoleIds(DbContext ctx, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => realm != null
                && role.clientRole == false && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    // HQL: select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => name != null && realm != null
                && role.clientRole == false && role.name == name && role.realmId == realm);
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    // HQL: select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string name, string realm) =>
        ctx.Set<RoleEntity>()
            .Where(role => name != null && realm != null
                && role.clientRole == false && role.name == name && role.realmId == realm)
            .Select(role => role.id);
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    // HQL: select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search) =>
        ctx.Set<RoleEntity>()
            .Where(role => realm != null && search != null
                && role.clientRole == false && role.realmId == realm
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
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
    // HQL: select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids) =>
        ctx.Set<RoleEntity>()
            .Where(role => realm != null
                && role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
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
    // HQL: select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids) =>
        ctx.Set<RoleEntity>()
            .Where(role => realm != null && search != null
                && role.realmId == realm
                && EF.Functions.Like(role.name!.ToLower(), ("%" + search + "%").ToLower())
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    // HQL: select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId) =>
        ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
            .Where(x => parentRoleId != null && x.c.COMPOSITE == parentRoleId)
            .Select(x => x.r);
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
    // HQL: select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds) =>
        ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
            .Where(x => parentRoleIds.Contains(x.c.COMPOSITE))
            .Select(x => x.r)
            .Distinct();
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    // HQL: select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && clientId != null
                && consent.USER_ID == userId && consent.clientId == clientId);
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    // HQL: select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && clientStorageProvider != null && externalClientId != null
                && consent.USER_ID == userId
                && consent.clientStorageProvider == clientStorageProvider
                && consent.externalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    // HQL: select consent from UserConsentEntity consent where consent.user.id = :userId
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId) =>
        ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId);
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    // HQL: select u from UserEntity u where u.username = :username and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => username != null && realmId != null
                && u.username == username && u.realmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    // HQL: select u from UserEntity u where u.email = :email and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => email != null && realmId != null
                && u.email == email && u.realmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    // HQL: select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => lastName != null && realmId != null
                && u.lastName == lastName && u.realmId == realmId);
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    // HQL: select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => first != null && last != null && realmId != null
                && u.firstName == first && u.lastName == last && u.realmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    // HQL: select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId) =>
        ctx.Set<UserEntity>()
            .Where(u => clientInternalId != null && realmId != null
                && u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    // HQL: select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value) =>
        ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && name != null && value != null
                && x.u.realmId == realmId && x.attr.name == name && x.attr.value == value)
            .Select(x => x.u);
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    // HQL: select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash) =>
        ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && name != null && longValueHash != null
                && x.u.realmId == realmId && x.attr.name == name && x.attr.longValueHash == longValueHash)
            .Select(x => x.u);
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    // HQL: select m from UserGroupMembershipEntity m where m.USER_ID = :userId and m.groupId = :groupId
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && groupId != null
                && m.USER_ID == userId && m.groupId == groupId);
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    // HQL: select m from UserGroupMembershipEntity m where m.USER_ID = :userId
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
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
    // HQL: select count(m.USER_ID) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
    // Always one row, as the ungrouped count of the source: DefaultIfEmpty supplies the row when nothing matches.
    public static IQueryable userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds) =>
        ctx.Set<UserGroupMembershipEntity>()
            .Where(m => realmId != null
                && m.user!.realmId == realmId && groupIds.Contains(m.groupId))
            .GroupBy(m => 1)
            .Select(g => (long?)g.LongCount())
            .DefaultIfEmpty()
            .Select(c => c ?? 0L);
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    // HQL: select m from UserRoleMappingEntity m where m.USER_ID = :userId and m.roleId = :roleId
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && roleId != null
                && m.USER_ID == userId && m.roleId == roleId);
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    // HQL: select m from UserRoleMappingEntity m where m.USER_ID = :userId
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    // HQL: select m.roleId from UserRoleMappingEntity m where m.USER_ID = :userId
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId) =>
        ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId)
            .Select(m => m.roleId);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context block attached automatically by the interface, carrying the e-mail address of the user account; ignored and not used.",
    "An environment block in the system prompt (working directory, platform, shell, OS version, current date, model identity); ignored, except the model identity, which fills the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM and EF Core alone.",
    "The namespace is the Java package, written unchanged: org.keycloak.models.jpa.entities.",
    "Property names are the Java field names in their original camelCase spelling. Each query is a method with the exact name of the named query, in a static class called <queryName>Query, in a file <queryName>.cs.",
    "EF Core needs a scalar foreign key property for every many-to-one, in particular for those that are part of a composite key. I added one per join column and named it after the column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID).",
    "Every navigation carries an explicit [ForeignKey], and [InverseProperty] where the association is bidirectional. Without it the EF Core conventions would take FederatedIdentityEntity.userId (column FEDERATED_USER_ID) for the foreign key of the navigation 'user'.",
    "The HQL paths link.USER_ID, m.USER_ID and m.GROUP_ID name columns, not mapped attributes. As far as I know, Hibernate cannot resolve them and would reject those named queries (in FederatedIdentityEntity, GroupRoleMappingEntity, UserGroupMembershipEntity, UserRoleMappingEntity). I translated them by their evident intent, as the join column of the many-to-one 'user' or 'group'.",
    "The nested IdClass Key classes are not translated; [PrimaryKey] on the entity replaces them. equals/hashCode, getters and setters with side effects, @PrePersist/@PreUpdate callbacks, cascade, orphanRemoval, @Fetch and @BatchSize are write-side or loading hints with no effect on the rows of the queries, and are not translated. The extra constructor of CompositeRoleEntity is dropped.",
    "The element collections of ClientEntity (tables WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING) cannot be mapped as sets of strings with attributes alone. They are mapped as the additional entity classes ClientWebOriginElement, ClientRedirectUriElement and ClientScopeMappingElement in ClientEntity.cs, each with an assumed composite key of both its columns, so that the same tables are mapped.",
    "ClientScopeEntity.scopeMappingIds is a collection of ClientScopeRoleMappingEntity, because its collection table CLIENT_SCOPE_ROLE_MAPPING is already mapped by that entity and can be mapped only once.",
    "Lazy associations and collections are not loaded: no query has an Include.",
    "String properties keep the default Unicode mapping of EF Core, whether or not the source marks them @Nationalized, so parameters are sent as nvarchar. This matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true) that Hibernate uses. No column type is asserted; [MaxLength] is set only where the source gives a length.",
    "Java boolean and int fields are non-nullable bool and int; Long is long?; byte[] is byte[]?; every string that is not part of a key is string?. Assigned string ids carry DatabaseGeneratedOption.None. @Version int is an int with [ConcurrencyCheck].",
    "A null parameter value: in SQL a comparison with NULL matches no row, whereas EF Core with C# null semantics would render IS NULL. Every query therefore guards its scalar parameters with '!= null', so that a null value returns no row (and a count of 0 for userCountInGroups), as in Hibernate.",
    "In getChildGroupIdsByParentIds a null element of parentIds does not match a NULL PARENT_GROUP, as in SQL. A null collection parameter is not supported, as in the source.",
    "Collection parameters (ids, parentIds, parentRoleIds, groupIds) are typed IEnumerable<string>. Parameters stand in the order of their first appearance in the HQL text, under the source names.",
    "Queries that select a scalar return the non-generic IQueryable: strings for the id queries, long for userCountInGroups.",
    "userCountInGroups is built as GroupBy on a constant followed by DefaultIfEmpty and a coalesce, so that it yields exactly one row even when nothing matches, as the ungrouped count of the source does. COUNT_BIG(*) stands for count(m.USER_ID), since USER_ID is a key column and never NULL. m.user.realmId becomes an inner join to USER_ENTITY, as the implicit join of HQL.",
    "consent.user.id is translated as the foreign key column USER_ID without a join, which I believe is also what Hibernate renders for the id of a many-to-one.",
    "In getRoleIdsByNameContainingFromIdList, EF Core evaluates lower(concat('%', :search, '%')) on the client (.NET ToLower in the invariant culture) and sends the result as one parameter, where Hibernate lets T-SQL LOWER do it. Under the case-insensitive collation of the database the LIKE gives the same rows, apart from exotic characters whose lower-casing differs between .NET and SQL Server.",
    "lower(x) like :search is translated as EF.Functions.Like(x.ToLower(), search), which renders LOWER(x) LIKE @search without an ESCAPE clause, as the source.",
    "getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue keep the inner join (SelectMany), so a user is returned once per matching attribute, as in HQL. getChildRolesFromParentIds keeps DISTINCT; getChildRoles has none.",
    "No query is written as SQL, so there is no file of role SqlQuery."
  ]
}
```