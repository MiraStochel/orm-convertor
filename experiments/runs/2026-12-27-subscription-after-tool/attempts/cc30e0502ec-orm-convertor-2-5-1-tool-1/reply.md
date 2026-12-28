FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public ClientEntity client { get; set; }

    public string name { get; set; }

    public string? value { get; set; }

    public string CLIENT_ID { get; set; }

}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public string id { get; set; }

    public string? name { get; set; }

    public string? description { get; set; }

    public string? clientId { get; set; }

    public bool enabled { get; set; }

    public bool alwaysDisplayInConsole { get; set; }

    public string? secret { get; set; }

    public string? registrationToken { get; set; }

    public string? clientAuthenticatorType { get; set; }

    public int notBefore { get; set; }

    public bool publicClient { get; set; }

    public string? protocol { get; set; }

    public bool frontchannelLogout { get; set; }

    public bool fullScopeAllowed { get; set; }

    public string? realmId { get; set; }

    public long? createdTimestamp { get; }

    public long? lastModifiedTimestamp { get; }

    public List<ClientAttributeEntity> attributes { get; set; }

    public List<ProtocolMapperEntity> protocolMappers { get; set; }

    public bool surrogateAuthRequired { get; set; }

    public string? rootUrl { get; set; }

    public string? baseUrl { get; set; }

    public string? managementUrl { get; set; }

    public bool bearerOnly { get; set; }

    public bool consentRequired { get; set; }

    public bool standardFlowEnabled { get; set; }

    public bool implicitFlowEnabled { get; set; }

    public bool directAccessGrantsEnabled { get; set; }

    public bool serviceAccountsEnabled { get; set; }

    public int nodeReRegistrationTimeout { get; set; }

}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public ClientScopeEntity clientScope { get; set; }

    public string name { get; set; }

    public string? value { get; set; }

    public string SCOPE_ID { get; set; }

}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string clientScopeId { get; set; }

    public string clientId { get; set; }

    public bool defaultScope { get; set; }

}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public string id { get; set; }

    public string? name { get; set; }

    public string? description { get; set; }

    public List<ProtocolMapperEntity> protocolMappers { get; set; }

    public string? realmId { get; set; }

    public string? protocol { get; set; }

    public List<ClientScopeAttributeEntity> attributes { get; set; }

}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public ClientScopeEntity clientScope { get; set; }

    public RoleEntity role { get; set; }

    public string SCOPE_ID { get; set; }

    public string ROLE_ID { get; set; }

}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public RoleEntity parentRole { get; set; }

    public RoleEntity childRole { get; set; }

    public string COMPOSITE { get; set; }

    public string CHILD_ROLE { get; set; }

}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public string id { get; set; }

    public string? type { get; set; }

    public string? userLabel { get; set; }

    public long? createdDate { get; set; }

    public UserEntity? user { get; set; }

    public string? secretData { get; set; }

    public string? credentialData { get; set; }

    public int priority { get; set; }

    public byte[]? salt { get; set; }

    public int version { get; set; }

}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public UserEntity user { get; set; }

    public string? realmId { get; set; }

    public string identityProvider { get; set; }

    public string? userId { get; set; }

    public string? userName { get; set; }

    public string? token { get; set; }

    public string USER_ID { get; set; }

}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public string id { get; set; }

    public GroupEntity? group { get; set; }

    public string? name { get; set; }

    public string? value { get; set; }

}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public string id { get; set; }

    public string? name { get; set; }

    public string? description { get; set; }

    public string? parentId { get; set; }

    public string? realm { get; set; }

    public int type { get; set; }

    public long? createdTimestamp { get; set; }

    public long? lastModifiedTimestamp { get; set; }

    public string? organizationId { get; set; }

    public List<GroupAttributeEntity> attributes { get; set; }

}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public GroupEntity group { get; set; }

    public string roleId { get; set; }

    public string GROUP_ID { get; set; }

}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public string id { get; set; }

    public string? name { get; set; }

    public string? protocol { get; set; }

    public string? protocolMapper { get; set; }

    public ClientEntity? client { get; set; }

    public ClientScopeEntity? clientScope { get; set; }

}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public string id { get; set; }

    public RoleEntity? role { get; set; }

    public string? name { get; set; }

    public string? value { get; set; }

}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public string id { get; set; }

    public string? name { get; set; }

    public string? description { get; set; }

    public string? realmId { get; set; }

    public bool clientRole { get; set; }

    public string? clientId { get; set; }

    public string? clientRealmConstraint { get; set; }

    public List<RoleAttributeEntity> attributes { get; set; }

}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public string id { get; set; }

    public UserEntity? user { get; set; }

    public string? name { get; set; }

    public string? value { get; set; }

    public byte[]? longValueHash { get; set; }

    public byte[]? longValueHashLowerCase { get; set; }

    public string? longValue { get; set; }

}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public UserConsentEntity userConsent { get; set; }

    public string scopeId { get; set; }

    public string parameter { get; set; }

    public string USER_CONSENT_ID { get; set; }

}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public string id { get; set; }

    public UserEntity? user { get; set; }

    public string? clientId { get; set; }

    public string? clientStorageProvider { get; set; }

    public string? externalClientId { get; set; }

    public List<UserConsentClientScopeEntity> grantedClientScopes { get; set; }

    public long? createdDate { get; set; }

    public long? lastUpdatedDate { get; set; }

}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public string id { get; set; }

    public string? username { get; set; }

    public string? firstName { get; set; }

    public long? createdTimestamp { get; set; }

    public long? lastModifiedTimestamp { get; set; }

    public string? lastName { get; set; }

    public string? email { get; }

    public bool enabled { get; set; }

    public bool emailVerified { get; set; }

    public string? emailConstraint { get; set; }

    public string? realmId { get; set; }

    public List<UserAttributeEntity> attributes { get; set; }

    public List<UserRequiredActionEntity> requiredActions { get; set; }

    public List<CredentialEntity> credentials { get; set; }

    public List<FederatedIdentityEntity> federatedIdentities { get; set; }

    public string? federationLink { get; set; }

    public string? serviceAccountClientLink { get; set; }

    public int notBefore { get; set; }

}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public UserEntity user { get; set; }

    public string groupId { get; set; }

    public string? membershipType { get; set; }

    public string USER_ID { get; set; }

}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public UserEntity user { get; set; }

    public string action { get; set; }

    public string USER_ID { get; set; }

}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public UserEntity user { get; set; }

    public string roleId { get; set; }

    public string USER_ID { get; set; }

}
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
public static List<ClientEntity> GetClientById(IDbConnection connection, string id, string realm)
{
    return connection.Query<ClientEntity>(
        """
        SELECT *
        FROM CLIENT AS client
        WHERE client.ID = @id AND client.REALM_ID = @realm
        """, new { id, realm }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM CLIENT AS client
WHERE client.ID = @id AND client.REALM_ID = @realm
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
public static List<dynamic> GetAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
{
    return connection.Query(
        """
        SELECT client.ID
        FROM CLIENT AS client
        WHERE client.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND client.REALM_ID = @realm
        ORDER BY client.CLIENT_ID ASC
        """, new { realm }).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT client.ID
FROM CLIENT AS client
WHERE client.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND client.REALM_ID = @realm
ORDER BY client.CLIENT_ID ASC
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
public static List<dynamic> FindClientIdByClientId(IDbConnection connection, string clientId, string realm)
{
    return connection.Query(
        """
        SELECT client.ID
        FROM CLIENT AS client
        WHERE client.CLIENT_ID = @clientId AND client.REALM_ID = @realm
        """, new { clientId, realm }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT client.ID
FROM CLIENT AS client
WHERE client.CLIENT_ID = @clientId AND client.REALM_ID = @realm
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
public static List<ClientEntity> FindClientByClientId(IDbConnection connection, string clientId, string realm)
{
    return connection.Query<ClientEntity>(
        """
        SELECT *
        FROM CLIENT AS client
        WHERE client.CLIENT_ID = @clientId AND client.REALM_ID = @realm
        """, new { clientId, realm }).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT *
FROM CLIENT AS client
WHERE client.CLIENT_ID = @clientId AND client.REALM_ID = @realm
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
public static List<dynamic> ClientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
{
    return connection.Query(
        """
        SELECT m.SCOPE_ID
        FROM CLIENT_SCOPE_CLIENT AS m
        WHERE m.CLIENT_ID = @clientId AND m.DEFAULT_SCOPE = @defaultScope
        """, new { clientId, defaultScope }).ToList();
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT m.SCOPE_ID
FROM CLIENT_SCOPE_CLIENT AS m
WHERE m.CLIENT_ID = @clientId AND m.DEFAULT_SCOPE = @defaultScope
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
public static List<dynamic> GetClientScopeIds(IDbConnection connection, string realm)
{
    return connection.Query(
        """
        SELECT scope.ID
        FROM CLIENT_SCOPE AS scope
        WHERE scope.REALM_ID = @realm
        """, new { realm }).ToList();
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT scope.ID
FROM CLIENT_SCOPE AS scope
WHERE scope.REALM_ID = @realm
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
public static List<ClientScopeEntity> GetClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
{
    return connection.Query<ClientScopeEntity>(
        """
        SELECT *
        FROM CLIENT_SCOPE AS S
        WHERE S.REALM_ID = @realm AND S.PROTOCOL = @protocol
        """, new { realm, protocol }).ToList();
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT *
FROM CLIENT_SCOPE AS S
WHERE S.REALM_ID = @realm AND S.PROTOCOL = @protocol
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
public static List<CredentialEntity> CredentialByUser(IDbConnection connection, string userId)
{
    return connection.Query<CredentialEntity>(
        """
        SELECT *
        FROM CREDENTIAL AS cred
        WHERE EXISTS (SELECT * FROM USER_ENTITY AS u WHERE cred.USER_ID = u.ID AND u.ID = @userId)
        ORDER BY cred.PRIORITY ASC
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery8.sql | SqlQuery
```sql
SELECT *
FROM CREDENTIAL AS cred
WHERE EXISTS (SELECT * FROM USER_ENTITY AS u WHERE cred.USER_ID = u.ID AND u.ID = @userId)
ORDER BY cred.PRIORITY ASC
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
public static List<FederatedIdentityEntity> FindFederatedIdentityByUser(IDbConnection connection, string userId)
{
    return connection.Query<FederatedIdentityEntity>(
        """
        SELECT *
        FROM FEDERATED_IDENTITY AS link
        WHERE link.USER_ID = @userId
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery9.sql | SqlQuery
```sql
SELECT *
FROM FEDERATED_IDENTITY AS link
WHERE link.USER_ID = @userId
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
public static List<FederatedIdentityEntity> FindFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
{
    return connection.Query<FederatedIdentityEntity>(
        """
        SELECT *
        FROM FEDERATED_IDENTITY AS link
        WHERE link.USER_ID = @userId AND link.IDENTITY_PROVIDER = @identityProvider
        """, new { userId, identityProvider }).ToList();
}
}
```

FILE: SqlQuery10.sql | SqlQuery
```sql
SELECT *
FROM FEDERATED_IDENTITY AS link
WHERE link.USER_ID = @userId AND link.IDENTITY_PROVIDER = @identityProvider
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
public static List<UserEntity> FindUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
{
    return connection.Query<UserEntity>(
        """
        SELECT *
        FROM USER_ENTITY AS u
        WHERE EXISTS (SELECT * FROM FEDERATED_IDENTITY AS link WHERE link.USER_ID = u.ID AND link.REALM_ID = @realmId AND link.IDENTITY_PROVIDER = @identityProvider AND link.FEDERATED_USER_ID = @userId)
        """, new { realmId, identityProvider, userId }).ToList();
}
}
```

FILE: SqlQuery11.sql | SqlQuery
```sql
SELECT *
FROM USER_ENTITY AS u
WHERE EXISTS (SELECT * FROM FEDERATED_IDENTITY AS link WHERE link.USER_ID = u.ID AND link.REALM_ID = @realmId AND link.IDENTITY_PROVIDER = @identityProvider AND link.FEDERATED_USER_ID = @userId)
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
public static List<GroupAttributeEntity> GetGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
{
    return connection.Query<GroupAttributeEntity>(
        """
        SELECT *
        FROM GROUP_ATTRIBUTE AS attr
        WHERE attr.NAME = @name AND attr.VALUE = @value
        """, new { name, value }).ToList();
}
}
```

FILE: SqlQuery12.sql | SqlQuery
```sql
SELECT *
FROM GROUP_ATTRIBUTE AS attr
WHERE attr.NAME = @name AND attr.VALUE = @value
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
public static List<dynamic> GetGroupIdsByParent(IDbConnection connection, string realm, string parent)
{
    return connection.Query(
        """
        SELECT u.ID
        FROM KEYCLOAK_GROUP AS u
        WHERE u.REALM_ID = @realm AND u.TYPE = 0 AND u.PARENT_GROUP = @parent
        ORDER BY u.NAME ASC
        """, new { realm, parent }).ToList();
}
}
```

FILE: SqlQuery13.sql | SqlQuery
```sql
SELECT u.ID
FROM KEYCLOAK_GROUP AS u
WHERE u.REALM_ID = @realm AND u.TYPE = 0 AND u.PARENT_GROUP = @parent
ORDER BY u.NAME ASC
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
public static List<dynamic> GetChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
{
    return connection.Query(
        """
        SELECT g.ID
        FROM KEYCLOAK_GROUP AS g
        WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP IN @parentIds
        """, new { realm, parentIds }).ToList();
}
}
```

FILE: SqlQuery14.sql | SqlQuery
```sql
SELECT g.ID
FROM KEYCLOAK_GROUP AS g
WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP IN @parentIds
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
public static List<GroupRoleMappingEntity> GroupHasRole(IDbConnection connection, string groupId, string roleId)
{
    return connection.Query<GroupRoleMappingEntity>(
        """
        SELECT *
        FROM GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = @groupId AND m.ROLE_ID = @roleId
        """, new { groupId, roleId }).ToList();
}
}
```

FILE: SqlQuery15.sql | SqlQuery
```sql
SELECT *
FROM GROUP_ROLE_MAPPING AS m
WHERE m.GROUP_ID = @groupId AND m.ROLE_ID = @roleId
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
public static List<GroupRoleMappingEntity> GroupRoleMappings(IDbConnection connection, string groupId)
{
    return connection.Query<GroupRoleMappingEntity>(
        """
        SELECT *
        FROM GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = @groupId
        """, new { groupId }).ToList();
}
}
```

FILE: SqlQuery16.sql | SqlQuery
```sql
SELECT *
FROM GROUP_ROLE_MAPPING AS m
WHERE m.GROUP_ID = @groupId
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
public static List<dynamic> GroupRoleMappingIds(IDbConnection connection, string groupId)
{
    return connection.Query(
        """
        SELECT m.ROLE_ID
        FROM GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = @groupId
        """, new { groupId }).ToList();
}
}
```

FILE: SqlQuery17.sql | SqlQuery
```sql
SELECT m.ROLE_ID
FROM GROUP_ROLE_MAPPING AS m
WHERE m.GROUP_ID = @groupId
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
public static List<RoleEntity> GetClientRoles(IDbConnection connection, string client)
{
    return connection.Query<RoleEntity>(
        """
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT = @client
        ORDER BY role.NAME ASC
        """, new { client }).ToList();
}
}
```

FILE: SqlQuery18.sql | SqlQuery
```sql
SELECT *
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT = @client
ORDER BY role.NAME ASC
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
public static List<dynamic> GetClientRoleIds(IDbConnection connection, string client)
{
    return connection.Query(
        """
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT = @client
        """, new { client }).ToList();
}
}
```

FILE: SqlQuery19.sql | SqlQuery
```sql
SELECT role.ID
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT = @client
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
public static List<RoleEntity> GetClientRoleByName(IDbConnection connection, string name, string client)
{
    return connection.Query<RoleEntity>(
        """
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.NAME = @name AND role.CLIENT = @client
        """, new { name, client }).ToList();
}
}
```

FILE: SqlQuery20.sql | SqlQuery
```sql
SELECT *
FROM KEYCLOAK_ROLE AS role
WHERE role.NAME = @name AND role.CLIENT = @client
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
public static List<dynamic> GetClientRoleIdByName(IDbConnection connection, string name, string client)
{
    return connection.Query(
        """
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.NAME = @name AND role.CLIENT = @client
        """, new { name, client }).ToList();
}
}
```

FILE: SqlQuery21.sql | SqlQuery
```sql
SELECT role.ID
FROM KEYCLOAK_ROLE AS role
WHERE role.NAME = @name AND role.CLIENT = @client
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
public static List<RoleEntity> SearchForClientRoles(IDbConnection connection, string client, string search)
{
    return connection.Query<RoleEntity>(
        """
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT = @client AND (LOWER(role.NAME) LIKE @search OR LOWER(role.DESCRIPTION) LIKE @search)
        ORDER BY role.NAME ASC
        """, new { client, search }).ToList();
}
}
```

FILE: SqlQuery22.sql | SqlQuery
```sql
SELECT *
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT = @client AND (LOWER(role.NAME) LIKE @search OR LOWER(role.DESCRIPTION) LIKE @search)
ORDER BY role.NAME ASC
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
public static List<RoleEntity> GetRealmRoles(IDbConnection connection, string realm)
{
    return connection.Query<RoleEntity>(
        """
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm
        ORDER BY role.NAME ASC
        """, new { realm }).ToList();
}
}
```

FILE: SqlQuery23.sql | SqlQuery
```sql
SELECT *
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm
ORDER BY role.NAME ASC
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
public static List<dynamic> GetRealmRoleIds(IDbConnection connection, string realm)
{
    return connection.Query(
        """
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm
        """, new { realm }).ToList();
}
}
```

FILE: SqlQuery24.sql | SqlQuery
```sql
SELECT role.ID
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
public static List<RoleEntity> GetRealmRoleByName(IDbConnection connection, string name, string realm)
{
    return connection.Query<RoleEntity>(
        """
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.NAME = @name AND role.REALM_ID = @realm
        """, new { name, realm }).ToList();
}
}
```

FILE: SqlQuery25.sql | SqlQuery
```sql
SELECT *
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT_ROLE = 0 AND role.NAME = @name AND role.REALM_ID = @realm
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
public static List<dynamic> GetRealmRoleIdByName(IDbConnection connection, string name, string realm)
{
    return connection.Query(
        """
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.NAME = @name AND role.REALM_ID = @realm
        """, new { name, realm }).ToList();
}
}
```

FILE: SqlQuery26.sql | SqlQuery
```sql
SELECT role.ID
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT_ROLE = 0 AND role.NAME = @name AND role.REALM_ID = @realm
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
public static List<RoleEntity> SearchForRealmRoles(IDbConnection connection, string realm, string search)
{
    return connection.Query<RoleEntity>(
        """
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm AND (LOWER(role.NAME) LIKE @search OR LOWER(role.DESCRIPTION) LIKE @search)
        ORDER BY role.NAME ASC
        """, new { realm, search }).ToList();
}
}
```

FILE: SqlQuery27.sql | SqlQuery
```sql
SELECT *
FROM KEYCLOAK_ROLE AS role
WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm AND (LOWER(role.NAME) LIKE @search OR LOWER(role.DESCRIPTION) LIKE @search)
ORDER BY role.NAME ASC
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
public static List<dynamic> GetRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
{
    return connection.Query(
        """
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.REALM_ID = @realm AND role.ID IN @ids
        ORDER BY role.NAME ASC
        """, new { realm, ids }).ToList();
}
}
```

FILE: SqlQuery28.sql | SqlQuery
```sql
SELECT role.ID
FROM KEYCLOAK_ROLE AS role
WHERE role.REALM_ID = @realm AND role.ID IN @ids
ORDER BY role.NAME ASC
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
public static List<dynamic> GetRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
{
    return connection.Query(
        """
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.REALM_ID = @realm AND LOWER(role.NAME) LIKE LOWER('%' + @search + '%') AND role.ID IN @ids
        ORDER BY role.NAME ASC
        """, new { realm, search, ids }).ToList();
}
}
```

FILE: SqlQuery29.sql | SqlQuery
```sql
SELECT role.ID
FROM KEYCLOAK_ROLE AS role
WHERE role.REALM_ID = @realm AND LOWER(role.NAME) LIKE LOWER('%' + @search + '%') AND role.ID IN @ids
ORDER BY role.NAME ASC
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
public static List<RoleEntity> GetChildRoles(IDbConnection connection, string parentRoleId)
{
    return connection.Query<RoleEntity>(
        """
        SELECT DISTINCT r.*
        FROM KEYCLOAK_ROLE AS r
        INNER JOIN COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE = @parentRoleId
        """, new { parentRoleId }).ToList();
}
}
```

FILE: SqlQuery30.sql | SqlQuery
```sql
SELECT DISTINCT r.*
FROM KEYCLOAK_ROLE AS r
INNER JOIN COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
WHERE c.COMPOSITE = @parentRoleId
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
public static List<RoleEntity> GetChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
{
    return connection.Query<RoleEntity>(
        """
        SELECT DISTINCT r.*
        FROM KEYCLOAK_ROLE AS r
        INNER JOIN COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE IN @parentRoleIds
        """, new { parentRoleIds }).ToList();
}
}
```

FILE: SqlQuery31.sql | SqlQuery
```sql
SELECT DISTINCT r.*
FROM KEYCLOAK_ROLE AS r
INNER JOIN COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
WHERE c.COMPOSITE IN @parentRoleIds
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
public static List<UserConsentEntity> UserConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
{
    return connection.Query<UserConsentEntity>(
        """
        SELECT *
        FROM USER_CONSENT AS consent
        WHERE consent.USER_ID = @userId AND consent.CLIENT_ID = @clientId
        """, new { userId, clientId }).ToList();
}
}
```

FILE: SqlQuery32.sql | SqlQuery
```sql
SELECT *
FROM USER_CONSENT AS consent
WHERE consent.USER_ID = @userId AND consent.CLIENT_ID = @clientId
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
public static List<UserConsentEntity> UserConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
{
    return connection.Query<UserConsentEntity>(
        """
        SELECT *
        FROM USER_CONSENT AS consent
        WHERE consent.USER_ID = @userId AND consent.CLIENT_STORAGE_PROVIDER = @clientStorageProvider AND consent.EXTERNAL_CLIENT_ID = @externalClientId
        """, new { userId, clientStorageProvider, externalClientId }).ToList();
}
}
```

FILE: SqlQuery33.sql | SqlQuery
```sql
SELECT *
FROM USER_CONSENT AS consent
WHERE consent.USER_ID = @userId AND consent.CLIENT_STORAGE_PROVIDER = @clientStorageProvider AND consent.EXTERNAL_CLIENT_ID = @externalClientId
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
public static List<UserConsentEntity> UserConsentsByUser(IDbConnection connection, string userId)
{
    return connection.Query<UserConsentEntity>(
        """
        SELECT *
        FROM USER_CONSENT AS consent
        WHERE consent.USER_ID = @userId
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery34.sql | SqlQuery
```sql
SELECT *
FROM USER_CONSENT AS consent
WHERE consent.USER_ID = @userId
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
public static List<UserEntity> GetRealmUserByUsername(IDbConnection connection, string username, string realmId)
{
    return connection.Query<UserEntity>(
        """
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.USERNAME = @username AND u.REALM_ID = @realmId
        """, new { username, realmId }).ToList();
}
}
```

FILE: SqlQuery35.sql | SqlQuery
```sql
SELECT *
FROM USER_ENTITY AS u
WHERE u.USERNAME = @username AND u.REALM_ID = @realmId
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
public static List<UserEntity> GetRealmUserByEmail(IDbConnection connection, string email, string realmId)
{
    return connection.Query<UserEntity>(
        """
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.EMAIL = @email AND u.REALM_ID = @realmId
        """, new { email, realmId }).ToList();
}
}
```

FILE: SqlQuery36.sql | SqlQuery
```sql
SELECT *
FROM USER_ENTITY AS u
WHERE u.EMAIL = @email AND u.REALM_ID = @realmId
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
public static List<UserEntity> GetRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
{
    return connection.Query<UserEntity>(
        """
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.LAST_NAME = @lastName AND u.REALM_ID = @realmId
        """, new { lastName, realmId }).ToList();
}
}
```

FILE: SqlQuery37.sql | SqlQuery
```sql
SELECT *
FROM USER_ENTITY AS u
WHERE u.LAST_NAME = @lastName AND u.REALM_ID = @realmId
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
public static List<UserEntity> GetRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
{
    return connection.Query<UserEntity>(
        """
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.FIRST_NAME = @first AND u.LAST_NAME = @last AND u.REALM_ID = @realmId
        """, new { first, last, realmId }).ToList();
}
}
```

FILE: SqlQuery38.sql | SqlQuery
```sql
SELECT *
FROM USER_ENTITY AS u
WHERE u.FIRST_NAME = @first AND u.LAST_NAME = @last AND u.REALM_ID = @realmId
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
public static List<UserEntity> GetRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
{
    return connection.Query<UserEntity>(
        """
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND u.REALM_ID = @realmId
        """, new { clientInternalId, realmId }).ToList();
}
}
```

FILE: SqlQuery39.sql | SqlQuery
```sql
SELECT *
FROM USER_ENTITY AS u
WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND u.REALM_ID = @realmId
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
public static List<UserEntity> GetRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
{
    return connection.Query<UserEntity>(
        """
        SELECT DISTINCT u.*
        FROM USER_ENTITY AS u
        INNER JOIN USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.VALUE = @value
        """, new { realmId, name, value }).ToList();
}
}
```

FILE: SqlQuery40.sql | SqlQuery
```sql
SELECT DISTINCT u.*
FROM USER_ENTITY AS u
INNER JOIN USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.VALUE = @value
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
public static List<UserEntity> GetRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
{
    return connection.Query<UserEntity>(
        """
        SELECT DISTINCT u.*
        FROM USER_ENTITY AS u
        INNER JOIN USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
        """, new { realmId, name, longValueHash }).ToList();
}
}
```

FILE: SqlQuery41.sql | SqlQuery
```sql
SELECT DISTINCT u.*
FROM USER_ENTITY AS u
INNER JOIN USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
public static List<UserGroupMembershipEntity> UserMemberOf(IDbConnection connection, string userId, string groupId)
{
    return connection.Query<UserGroupMembershipEntity>(
        """
        SELECT *
        FROM USER_GROUP_MEMBERSHIP AS m
        WHERE m.USER_ID = @userId AND m.GROUP_ID = @groupId
        """, new { userId, groupId }).ToList();
}
}
```

FILE: SqlQuery42.sql | SqlQuery
```sql
SELECT *
FROM USER_GROUP_MEMBERSHIP AS m
WHERE m.USER_ID = @userId AND m.GROUP_ID = @groupId
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
public static List<UserGroupMembershipEntity> UserGroupMembership(IDbConnection connection, string userId)
{
    return connection.Query<UserGroupMembershipEntity>(
        """
        SELECT *
        FROM USER_GROUP_MEMBERSHIP AS m
        WHERE m.USER_ID = @userId
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery43.sql | SqlQuery
```sql
SELECT *
FROM USER_GROUP_MEMBERSHIP AS m
WHERE m.USER_ID = @userId
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
public static List<dynamic> UserCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
{
    return connection.Query(
        """
        SELECT COUNT(m.USER_ID)
        FROM USER_GROUP_MEMBERSHIP AS m
        INNER JOIN USER_ENTITY m_user ON m.USER_ID = m_user.ID
        WHERE m_user.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds
        """, new { realmId, groupIds }).ToList();
}
}
```

FILE: SqlQuery44.sql | SqlQuery
```sql
SELECT COUNT(m.USER_ID)
FROM USER_GROUP_MEMBERSHIP AS m
INNER JOIN USER_ENTITY m_user ON m.USER_ID = m_user.ID
WHERE m_user.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
public static List<UserRoleMappingEntity> UserHasRole(IDbConnection connection, string userId, string roleId)
{
    return connection.Query<UserRoleMappingEntity>(
        """
        SELECT *
        FROM USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = @userId AND m.ROLE_ID = @roleId
        """, new { userId, roleId }).ToList();
}
}
```

FILE: SqlQuery45.sql | SqlQuery
```sql
SELECT *
FROM USER_ROLE_MAPPING AS m
WHERE m.USER_ID = @userId AND m.ROLE_ID = @roleId
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
public static List<UserRoleMappingEntity> UserRoleMappings(IDbConnection connection, string userId)
{
    return connection.Query<UserRoleMappingEntity>(
        """
        SELECT *
        FROM USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = @userId
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery46.sql | SqlQuery
```sql
SELECT *
FROM USER_ROLE_MAPPING AS m
WHERE m.USER_ID = @userId
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
public static List<dynamic> UserRoleMappingIds(IDbConnection connection, string userId)
{
    return connection.Query(
        """
        SELECT m.ROLE_ID
        FROM USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = @userId
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery47.sql | SqlQuery
```sql
SELECT m.ROLE_ID
FROM USER_ROLE_MAPPING AS m
WHERE m.USER_ID = @userId
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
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
    "Loss (ClientAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.value): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.value): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.client): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.CLIENT_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.client): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.description): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.clientId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.enabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.alwaysDisplayInConsole): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.secret): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.registrationToken): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.clientAuthenticatorType): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.notBefore): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.publicClient): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.protocol): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.frontchannelLogout): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.fullScopeAllowed): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.realmId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.createdTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.lastModifiedTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.surrogateAuthRequired): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.rootUrl): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.baseUrl): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.managementUrl): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.bearerOnly): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.consentRequired): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.standardFlowEnabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.implicitFlowEnabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.directAccessGrantsEnabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.serviceAccountsEnabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.nodeReRegistrationTimeout): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.name): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.description): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.enabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.alwaysDisplayInConsole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.notBefore): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.publicClient): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.frontchannelLogout): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.fullScopeAllowed): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.surrogateAuthRequired): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.bearerOnly): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.consentRequired): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.standardFlowEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.implicitFlowEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.directAccessGrantsEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.serviceAccountsEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.nodeReRegistrationTimeout): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.value): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.value): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.SCOPE_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.clientScope): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.SCOPE_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.clientScope): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity.clientScopeId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity.clientId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity.defaultScope): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity.defaultScope): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.description): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.realmId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.protocol): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.description): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.SCOPE_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.ROLE_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.clientScope): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.SCOPE_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.ROLE_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.clientScope): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.COMPOSITE): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.CHILD_ROLE): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.parentRole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.childRole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.COMPOSITE): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.CHILD_ROLE): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.parentRole): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.childRole): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.type): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.userLabel): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.createdDate): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.secretData): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.credentialData): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.priority): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.salt): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.version): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.priority): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.version): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.version): The source states VersionColumn and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.realmId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.identityProvider): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.userId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.userName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.token): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.USER_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.value): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.value): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.group): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.description): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.parentId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.realm): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.type): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.createdTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.lastModifiedTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.organizationId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.name): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.description): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.type): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.roleId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.GROUP_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.group): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.GROUP_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.group): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.protocol): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.protocolMapper): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.client): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.clientScope): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.value): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.value): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.description): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.realmId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.clientRole): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.clientId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.clientRealmConstraint): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.name): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.description): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.clientRealmConstraint): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.clientRole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.value): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.longValueHash): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.longValueHashLowerCase): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.longValue): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.value): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.longValue): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.scopeId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.parameter): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.USER_CONSENT_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.userConsent): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.USER_CONSENT_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.userConsent): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.clientId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.clientStorageProvider): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.externalClientId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.createdDate): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.lastUpdatedDate): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.id): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.username): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.firstName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.createdTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.lastModifiedTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.lastName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.email): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.enabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.emailVerified): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.emailConstraint): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.realmId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.federationLink): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.serviceAccountClientLink): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.notBefore): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.username): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.firstName): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.lastName): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.enabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.emailVerified): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.notBefore): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.groupId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.membershipType): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.USER_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.action): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.USER_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.roleId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.USER_ID): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query getChildRoles, unit RoleEntity.java, artifact JpqlQuery): The query selects the entity 'r' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndLongValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows."
  ]
}
```
