FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_ATTRIBUTES")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    public required string CLIENT_ID { get; set; }

    [Column("NAME")]
    public required string name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }

    [ForeignKey("CLIENT_ID")]
    public required ClientEntity client { get; set; }

}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT")]
[Index(nameof(realmId), nameof(clientId), IsUnique = true)]
public class ClientEntity
{
    [Key]
    [Column("ID")]
    public required string id { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public required bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public required bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public required int notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public required bool publicClient { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public required bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public required bool fullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; private set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; private set; }

    [Column("SURROGATE_AUTH_REQUIRED")]
    public required bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    public string? rootUrl { get; set; }

    [Column("BASE_URL")]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
    public string? managementUrl { get; set; }

    [Column("BEARER_ONLY")]
    public required bool bearerOnly { get; set; }

    [Column("CONSENT_REQUIRED")]
    public required bool consentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED")]
    public required bool standardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED")]
    public required bool implicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED")]
    public required bool directAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED")]
    public required bool serviceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT")]
    public required int nodeReRegistrationTimeout { get; set; }

    public required List<ClientAttributeEntity> attributes { get; set; }

    public required List<ProtocolMapperEntity> protocolMappers { get; set; }

}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE_ATTRIBUTES")]
[PrimaryKey(nameof(SCOPE_ID), nameof(name))]
public class ClientScopeAttributeEntity
{
    [MaxLength(36)]
    public required string SCOPE_ID { get; set; }

    [Column("NAME")]
    public required string name { get; set; }

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? value { get; set; }

    [ForeignKey("SCOPE_ID")]
    public required ClientScopeEntity clientScope { get; set; }

}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE_CLIENT")]
[PrimaryKey(nameof(clientScopeId), nameof(clientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    public required string clientScopeId { get; set; }

    [Column("CLIENT_ID")]
    public required string clientId { get; set; }

    [Column("DEFAULT_SCOPE")]
    public required bool defaultScope { get; set; }

}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE")]
[Index(nameof(realmId), nameof(name), IsUnique = true)]
public class ClientScopeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    public required List<ProtocolMapperEntity> protocolMappers { get; set; }

    public required List<ClientScopeAttributeEntity> attributes { get; set; }

}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE_ROLE_MAPPING")]
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [MaxLength(36)]
    public required string SCOPE_ID { get; set; }

    [MaxLength(36)]
    public required string ROLE_ID { get; set; }

    [ForeignKey("SCOPE_ID")]
    public required ClientScopeEntity clientScope { get; set; }

    [ForeignKey("ROLE_ID")]
    public required RoleEntity role { get; set; }

}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("COMPOSITE_ROLE")]
[PrimaryKey(nameof(COMPOSITE), nameof(CHILD_ROLE))]
public class CompositeRoleEntity
{
    [MaxLength(36)]
    public required string COMPOSITE { get; set; }

    [MaxLength(36)]
    public required string CHILD_ROLE { get; set; }

    [ForeignKey("COMPOSITE")]
    public required RoleEntity parentRole { get; set; }

    [ForeignKey("CHILD_ROLE")]
    public required RoleEntity childRole { get; set; }

}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CREDENTIAL")]
public class CredentialEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("TYPE")]
    public string? type { get; set; }

    [Column("USER_LABEL")]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("SECRET_DATA")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public required int priority { get; set; }

    [Column("SALT")]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public required int version { get; set; }

    [Column("USER_ID")]
    public string? userid { get; set; }

    [ForeignKey("userid")]
    public UserEntity? user { get; set; }

}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FEDERATED_IDENTITY")]
[PrimaryKey(nameof(USER_ID), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("IDENTITY_PROVIDER")]
    public required string identityProvider { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("FEDERATED_USER_ID")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME")]
    public string? userName { get; set; }

    [Column("TOKEN")]
    public string? token { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("GROUP_ATTRIBUTE")]
public class GroupAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }

    [Column("GROUP_ID")]
    public string? groupid { get; set; }

    [ForeignKey("groupid")]
    public GroupEntity? group { get; set; }

}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("KEYCLOAK_GROUP")]
[Index(nameof(realm), nameof(parentId), nameof(name), IsUnique = true)]
public class GroupEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("PARENT_GROUP")]
    public string? parentId { get; set; }

    [Column("REALM_ID")]
    public string? realm { get; set; }

    [Column("TYPE")]
    public required int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("ORG_ID")]
    public string? organizationId { get; set; }

    public required List<GroupAttributeEntity> attributes { get; set; }

}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("GROUP_ROLE_MAPPING")]
[PrimaryKey(nameof(GROUP_ID), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [MaxLength(36)]
    public required string GROUP_ID { get; set; }

    [Column("ROLE_ID")]
    public required string roleId { get; set; }

    [ForeignKey("GROUP_ID")]
    public required GroupEntity group { get; set; }

}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("PROTOCOL_MAPPER")]
public class ProtocolMapperEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("PROTOCOL_MAPPER_NAME")]
    public string? protocolMapper { get; set; }

    [Column("CLIENT_ID")]
    public string? clientid { get; set; }

    [ForeignKey("clientid")]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    public string? clientScopeid { get; set; }

    [ForeignKey("clientScopeid")]
    public ClientScopeEntity? clientScope { get; set; }

}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ROLE_ATTRIBUTE")]
public class RoleAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }

    [Column("ROLE_ID")]
    public string? roleid { get; set; }

    [ForeignKey("roleid")]
    public RoleEntity? role { get; set; }

}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("KEYCLOAK_ROLE")]
[Index(nameof(name), nameof(clientRealmConstraint), IsUnique = true)]
public class RoleEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public required bool clientRole { get; set; }

    [Column("CLIENT")]
    public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
    public string? clientRealmConstraint { get; set; }

    public required List<RoleAttributeEntity> attributes { get; set; }

}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_ATTRIBUTE")]
public class UserAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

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

    [Column("USER_ID")]
    public string? userid { get; set; }

    [ForeignKey("userid")]
    public UserEntity? user { get; set; }

}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_CONSENT_CLIENT_SCOPE")]
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    [MaxLength(36)]
    public required string USER_CONSENT_ID { get; set; }

    [Column("SCOPE_ID")]
    public required string scopeId { get; set; }

    [Column("PARAMETER")]
    public required string parameter { get; set; }

    [ForeignKey("USER_CONSENT_ID")]
    public required UserConsentEntity userConsent { get; set; }

}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_CONSENT")]
[Index(nameof(userid), nameof(clientId), IsUnique = true)]
public class UserConsentEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    public string? externalClientId { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? lastUpdatedDate { get; set; }

    [Column("USER_ID")]
    public string? userid { get; set; }

    [ForeignKey("userid")]
    public UserEntity? user { get; set; }

    public required List<UserConsentClientScopeEntity> grantedClientScopes { get; set; }

}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_ENTITY")]
[Index(nameof(realmId), nameof(username), IsUnique = true)]
[Index(nameof(realmId), nameof(emailConstraint), IsUnique = true)]
public class UserEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    public required string id { get; set; }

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
    public string? email { get; private set; }

    [Column("ENABLED")]
    public required bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public required bool emailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT")]
    public string? emailConstraint { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("FEDERATION_LINK")]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public required int notBefore { get; set; }

    public required List<UserAttributeEntity> attributes { get; set; }

    public required List<UserRequiredActionEntity> requiredActions { get; set; }

    public required List<CredentialEntity> credentials { get; set; }

    public required List<FederatedIdentityEntity> federatedIdentities { get; set; }

}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_GROUP_MEMBERSHIP")]
[PrimaryKey(nameof(USER_ID), nameof(groupId))]
public class UserGroupMembershipEntity
{
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("GROUP_ID")]
    public required string groupId { get; set; }

    [Column("MEMBERSHIP_TYPE")]
    public string? membershipType { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_REQUIRED_ACTION")]
[PrimaryKey(nameof(USER_ID), nameof(action))]
public class UserRequiredActionEntity
{
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("REQUIRED_ACTION")]
    public required string action { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_ROLE_MAPPING")]
[PrimaryKey(nameof(USER_ID), nameof(roleId))]
public class UserRoleMappingEntity
{
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("ROLE_ID")]
    public required string roleId { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
public static IQueryable<ClientEntity> GetClientById(DbContext ctx, string id, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.id == id && client.realmId == realm);
}
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
public static IQueryable GetAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.alwaysDisplayInConsole == true && client.realmId == realm)
        .OrderBy(client => client.clientId)
        .Select(client => new { id = client.id });
}
}
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
public static IQueryable FindClientIdByClientId(DbContext ctx, string clientId, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.clientId == clientId && client.realmId == realm)
        .Select(client => new { id = client.id });
}
}
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
public static IQueryable<ClientEntity> FindClientByClientId(DbContext ctx, string clientId, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.clientId == clientId && client.realmId == realm);
}
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
public static IQueryable ClientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
{
    return ctx.Set<ClientScopeClientMappingEntity>()
        .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
        .Select(m => new { clientScopeId = m.clientScopeId });
}
}
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
public static IQueryable GetClientScopeIds(DbContext ctx, string realm)
{
    return ctx.Set<ClientScopeEntity>()
        .Where(scope => scope.realmId == realm)
        .Select(scope => new { id = scope.id });
}
}
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
public static IQueryable<ClientScopeEntity> GetClientScopesByProtocol(DbContext ctx, string realm, string protocol)
{
    return ctx.Set<ClientScopeEntity>()
        .Where(S => S.realmId == realm && S.protocol == protocol);
}
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
public static IQueryable<CredentialEntity> CredentialByUser(DbContext ctx, string userId)
{
    return ctx.Set<CredentialEntity>()
        .Where(cred => ctx.Set<UserEntity>().Where(u => cred.userid == u.id && u.id == userId).Any())
        .OrderBy(cred => cred.priority);
}
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUser(DbContext ctx, string userId)
{
    return ctx.Set<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId);
}
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
{
    return ctx.Set<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
public static IQueryable<UserEntity> FindUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
{
    return ctx.Set<UserEntity>()
        .Where(u => ctx.Set<FederatedIdentityEntity>().Where(link => link.USER_ID == u.id && link.realmId == realmId && link.identityProvider == identityProvider && link.userId == userId).Any());
}
}
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
public static IQueryable<GroupAttributeEntity> GetGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
{
    return ctx.Set<GroupAttributeEntity>()
        .Where(attr => attr.name == name && attr.value == value);
}
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
public static IQueryable GetGroupIdsByParent(DbContext ctx, string realm, string parent)
{
    return ctx.Set<GroupEntity>()
        .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
        .OrderBy(u => u.name)
        .Select(u => new { id = u.id });
}
}
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
public static IQueryable GetChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
{
    return ctx.Set<GroupEntity>()
        .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
        .Select(g => new { id = g.id });
}
}
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupHasRole(DbContext ctx, string groupId, string roleId)
{
    return ctx.Set<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupRoleMappings(DbContext ctx, string groupId)
{
    return ctx.Set<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId);
}
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
public static IQueryable GroupRoleMappingIds(DbContext ctx, string groupId)
{
    return ctx.Set<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId)
        .Select(m => new { roleId = m.roleId });
}
}
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
public static IQueryable<RoleEntity> GetClientRoles(DbContext ctx, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientId == client)
        .OrderBy(role => role.name);
}
}
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
public static IQueryable GetClientRoleIds(DbContext ctx, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientId == client)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
public static IQueryable<RoleEntity> GetClientRoleByName(DbContext ctx, string name, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.name == name && role.clientId == client);
}
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
public static IQueryable GetClientRoleIdByName(DbContext ctx, string name, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.name == name && role.clientId == client)
        .Select(role => new { id = role.id });
}
}
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
public static IQueryable<RoleEntity> SearchForClientRoles(DbContext ctx, string client, string search)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientId == client && (EF.Functions.Like(role.name.ToLower(), search) || EF.Functions.Like(role.description.ToLower(), search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
public static IQueryable<RoleEntity> GetRealmRoles(DbContext ctx, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm)
        .OrderBy(role => role.name);
}
}
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
public static IQueryable GetRealmRoleIds(DbContext ctx, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
public static IQueryable<RoleEntity> GetRealmRoleByName(DbContext ctx, string name, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
}
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
public static IQueryable GetRealmRoleIdByName(DbContext ctx, string name, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
        .Select(role => new { id = role.id });
}
}
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
public static IQueryable<RoleEntity> SearchForRealmRoles(DbContext ctx, string realm, string search)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm && (EF.Functions.Like(role.name.ToLower(), search) || EF.Functions.Like(role.description.ToLower(), search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
public static IQueryable GetRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.realmId == realm && ids.Contains(role.id))
        .OrderBy(role => role.name)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
public static IQueryable GetRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.realmId == realm && EF.Functions.Like(role.name.ToLower(), ("%" + search + "%").ToLower()) && ids.Contains(role.id))
        .OrderBy(role => role.name)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
public static IQueryable<RoleEntity> GetChildRoles(DbContext ctx, string parentRoleId)
{
    return ctx.Set<RoleEntity>()
        .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
        .Where(t => t.c.COMPOSITE == parentRoleId)
        .Select(t => t.r)
        .Distinct();
}
}
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
public static IQueryable<RoleEntity> GetChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
{
    return ctx.Set<RoleEntity>()
        .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
        .Where(t => parentRoleIds.Contains(t.c.COMPOSITE))
        .Select(t => t.r)
        .Distinct();
}
}
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndClient(DbContext ctx, string userId, string clientId)
{
    return ctx.Set<UserConsentEntity>()
        .Where(consent => consent.userid == userId && consent.clientId == clientId);
}
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
{
    return ctx.Set<UserConsentEntity>()
        .Where(consent => consent.userid == userId && consent.clientStorageProvider == clientStorageProvider && consent.externalClientId == externalClientId);
}
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
public static IQueryable<UserConsentEntity> UserConsentsByUser(DbContext ctx, string userId)
{
    return ctx.Set<UserConsentEntity>()
        .Where(consent => consent.userid == userId);
}
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
public static IQueryable<UserEntity> GetRealmUserByUsername(DbContext ctx, string username, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.username == username && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
public static IQueryable<UserEntity> GetRealmUserByEmail(DbContext ctx, string email, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.email == email && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
public static IQueryable<UserEntity> GetRealmUserByLastName(DbContext ctx, string lastName, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.lastName == lastName && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
public static IQueryable<UserEntity> GetRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
public static IQueryable<UserEntity> GetRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
{
    return ctx.Set<UserEntity>()
        .Join(ctx.Set<UserAttributeEntity>(), u => u.id, attr => attr.userid, (u, attr) => new { u, attr })
        .Where(t => t.u.realmId == realmId && t.attr.name == name && t.attr.value == value)
        .Select(t => t.u)
        .Distinct();
}
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
{
    return ctx.Set<UserEntity>()
        .Join(ctx.Set<UserAttributeEntity>(), u => u.id, attr => attr.userid, (u, attr) => new { u, attr })
        .Where(t => t.u.realmId == realmId && t.attr.name == name && t.attr.longValueHash == longValueHash)
        .Select(t => t.u)
        .Distinct();
}
}
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
public static IQueryable<UserGroupMembershipEntity> UserMemberOf(DbContext ctx, string userId, string groupId)
{
    return ctx.Set<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId && m.groupId == groupId);
}
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
public static IQueryable<UserGroupMembershipEntity> UserGroupMembership(DbContext ctx, string userId)
{
    return ctx.Set<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
public static IQueryable UserCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
{
    return ctx.Set<UserGroupMembershipEntity>()
        .Join(ctx.Set<UserEntity>(), m => m.USER_ID, m_user => m_user.id, (m, m_user) => new { m, m_user })
        .Where(t => t.m_user.realmId == realmId && groupIds.Contains(t.m.groupId))
        .GroupBy(t => 1)
        .Select(g => new { USER_ID = (int?)(g.Count(t => t.m.USER_ID != null)) })
        .DefaultIfEmpty()
        .Select(r => new { USER_ID = r.USER_ID ?? 0 });
}
}
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
public static IQueryable<UserRoleMappingEntity> UserHasRole(DbContext ctx, string userId, string roleId)
{
    return ctx.Set<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId && m.roleId == roleId);
}
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
public static IQueryable<UserRoleMappingEntity> UserRoleMappings(DbContext ctx, string userId)
{
    return ctx.Set<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
public static IQueryable UserRoleMappingIds(DbContext ctx, string userId)
{
    return ctx.Set<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId)
        .Select(m => new { roleId = m.roleId });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Loss (ClientAttributeEntity.client, unit ClientAttributeEntity.java, artifact JavaEntity): @Id on the relation 'client' (derived identity) is read as its join column(s) 'CLIENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.webOrigins, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.redirectUris, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.scopeMappingIds, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.id, unit ClientEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeAttributeEntity.clientScope, unit ClientScopeAttributeEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new HashSet<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientScopeEntity.id, unit ClientScopeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeRoleMappingEntity.clientScope, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeRoleMappingEntity.role, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'role' (derived identity) is read as its join column(s) 'ROLE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.parentRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'parentRole' (derived identity) is read as its join column(s) 'COMPOSITE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.childRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'childRole' (derived identity) is read as its join column(s) 'CHILD_ROLE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CredentialEntity.id, unit CredentialEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (CredentialEntity.salt, unit CredentialEntity.java, artifact JavaEntity): The annotation @Deprecated has no counterpart in the intermediate representation and was dropped.",
    "Loss (FederatedIdentityEntity.user, unit FederatedIdentityEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (GroupAttributeEntity.id, unit GroupAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (GroupEntity.id, unit GroupEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupRoleMappingEntity.group, unit GroupRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'group' (derived identity) is read as its join column(s) 'GROUP_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ProtocolMapperEntity.id, unit ProtocolMapperEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleAttributeEntity.id, unit RoleAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (RoleEntity.id, unit RoleEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserAttributeEntity.id, unit UserAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentClientScopeEntity.userConsent, unit UserConsentClientScopeEntity.java, artifact JavaEntity): @Id on the relation 'userConsent' (derived identity) is read as its join column(s) 'USER_CONSENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserConsentEntity.id, unit UserConsentEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.emailConstraint, unit UserEntity.java, artifact JavaEntity): The initializer 'KeycloakModelUtils.generateId()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.id, unit UserEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserGroupMembershipEntity.user, unit UserGroupMembershipEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRequiredActionEntity.user, unit UserRequiredActionEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRoleMappingEntity.user, unit UserRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ClientAttributeEntity.CLIENT_ID): The property has no language type; it was taken over from the key part 'id' of 'ClientEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (ClientScopeAttributeEntity.SCOPE_ID): The property has no language type; it was taken over from the key part 'id' of 'ClientScopeEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (ClientScopeRoleMappingEntity.SCOPE_ID): The property has no language type; it was taken over from the key part 'id' of 'ClientScopeEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (ClientScopeRoleMappingEntity.ROLE_ID): The property has no language type; it was taken over from the key part 'id' of 'RoleEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (CompositeRoleEntity.COMPOSITE): The property has no language type; it was taken over from the key part 'id' of 'RoleEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (CompositeRoleEntity.CHILD_ROLE): The property has no language type; it was taken over from the key part 'id' of 'RoleEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (FederatedIdentityEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (GroupRoleMappingEntity.GROUP_ID): The property has no language type; it was taken over from the key part 'id' of 'GroupEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserConsentClientScopeEntity.USER_CONSENT_ID): The property has no language type; it was taken over from the key part 'id' of 'UserConsentEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserGroupMembershipEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserRequiredActionEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserRoleMappingEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Loss (CredentialEntity.version, artifact CSharpEntity): The source states a version its framework increments itself; EF Core's annotations cannot state the increment, so [ConcurrencyCheck] compares the value on write and the application has to increment it ([Timestamp] would claim the database produces it).",
    "Convention (query getChildRoles, unit RoleEntity.java, artifact JpqlQuery): The query selects the entity 'r' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndLongValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows."
  ]
}
```
