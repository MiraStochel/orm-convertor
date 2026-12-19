FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool alwaysDisplayInConsole { get; set; }
    public virtual string? secret { get; set; }
    public virtual string? registrationToken { get; set; }
    public virtual string? clientAuthenticatorType { get; set; }
    public virtual int notBefore { get; set; }
    public virtual bool publicClient { get; set; }
    public virtual string? protocol { get; set; }
    public virtual bool frontchannelLogout { get; set; }
    public virtual bool fullScopeAllowed { get; set; }
    public virtual string? realmId { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();
    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();
    public virtual IList<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual bool surrogateAuthRequired { get; set; }
    public virtual string? rootUrl { get; set; }
    public virtual string? baseUrl { get; set; }
    public virtual string? managementUrl { get; set; }
    public virtual bool bearerOnly { get; set; }
    public virtual bool consentRequired { get; set; }
    public virtual bool standardFlowEnabled { get; set; }
    public virtual bool implicitFlowEnabled { get; set; }
    public virtual bool directAccessGrantsEnabled { get; set; }
    public virtual bool serviceAccountsEnabled { get; set; }
    public virtual int nodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string? clientScopeId { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool defaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string? id { get; set; }
    public virtual string? type { get; set; }
    public virtual string? userLabel { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? secretData { get; set; }
    public virtual string? credentialData { get; set; }
    public virtual int priority { get; set; }
    public virtual byte[]? salt { get; set; }
    public virtual int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? identityProvider { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual GroupEntity? group { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? parentId { get; set; }
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual IList<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string? roleId { get; set; }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual RoleEntity? role { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string? scopeId { get; set; }
    public virtual string? parameter { get; set; }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string? id { get; set; }
    public virtual string? username { get; set; }
    public virtual string? firstName { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? email { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool emailVerified { get; set; }
    public virtual string? emailConstraint { get; set; }
    public virtual string? realmId { get; set; }
    public virtual IList<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual IList<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? groupId { get; set; }
    public virtual string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? action { get; set; }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? roleId { get; set; }
}
```

FILE: Keycloak.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="client" column="CLIENT_ID" />
      <key-property name="name" column="NAME" />
    </composite-id>
    <property name="value" column="VALUE" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="clientId" column="CLIENT_ID" />
    <property name="enabled" column="ENABLED" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" />
    <property name="secret" column="SECRET" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" />
    <property name="notBefore" column="NOT_BEFORE" />
    <property name="publicClient" column="PUBLIC_CLIENT" />
    <property name="protocol" column="PROTOCOL" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" />
    <property name="realmId" column="REALM_ID" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" />
    <property name="rootUrl" column="ROOT_URL" />
    <property name="baseUrl" column="BASE_URL" />
    <property name="managementUrl" column="MANAGEMENT_URL" />
    <property name="bearerOnly" column="BEARER_ONLY" />
    <property name="consentRequired" column="CONSENT_REQUIRED" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="clientScope" column="SCOPE_ID" />
      <key-property name="name" column="NAME" />
    </composite-id>
    <property name="value" column="VALUE" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="clientScopeId" column="SCOPE_ID" />
      <key-property name="clientId" column="CLIENT_ID" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" />
    <property name="protocol" column="PROTOCOL" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="clientScope" column="SCOPE_ID" />
      <key-many-to-one name="role" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="parentRole" column="COMPOSITE" />
      <key-many-to-one name="childRole" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" />
    <property name="type" column="TYPE" />
    <property name="userLabel" column="USER_LABEL" />
    <property name="createdDate" column="CREATED_DATE" />
    <many-to-one name="user" column="USER_ID" />
    <property name="secretData" column="SECRET_DATA" />
    <property name="credentialData" column="CREDENTIAL_DATA" />
    <property name="priority" column="PRIORITY" />
    <property name="salt" column="SALT" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" />
    </composite-id>
    <property name="realmId" column="REALM_ID" />
    <property name="userId" column="FEDERATED_USER_ID" />
    <property name="userName" column="FEDERATED_USERNAME" />
    <property name="token" column="TOKEN" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="parentId" column="PARENT_GROUP" />
    <property name="realm" column="REALM_ID" />
    <property name="type" column="TYPE" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="organizationId" column="ORG_ID" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="group" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="protocol" column="PROTOCOL" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" />
    <many-to-one name="client" column="CLIENT_ID" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="realmId" column="REALM_ID" />
    <property name="clientRole" column="CLIENT_ROLE" />
    <property name="clientId" column="CLIENT" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" length="36" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
    <property name="longValueHash" column="LONG_VALUE_HASH" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" />
    <property name="longValue" column="LONG_VALUE" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" />
      <key-property name="parameter" column="PARAMETER" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" />
    <property name="clientId" column="CLIENT_ID" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" />
    <property name="firstName" column="FIRST_NAME" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="lastName" column="LAST_NAME" />
    <property name="email" column="EMAIL" />
    <property name="enabled" column="ENABLED" />
    <property name="emailVerified" column="EMAIL_VERIFIED" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" />
    <property name="realmId" column="REALM_ID" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" />
    <property name="notBefore" column="NOT_BEFORE" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        string hql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        string hql = "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        string hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        string hql = "select role.id from RoleEntity role where role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        string hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        string hql = "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId";
        return session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in :parentRoleIds";
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in :parentRoleIds
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetBinary("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        string hql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the mapped properties as public virtual auto-properties. Java getters, setters, equals and hashCode are not translated, and neither are their side effects: the RoleEntity and ClientScope/UserEntity realm and email setters, the UserAttributeEntity value/longValue split, the lazy collection getters, the GroupEntity organization accessors, and the UserConsentClientScopeEntity and UserGroupMembershipEntity Optional and enum accessors. The mapped properties keep the Java field names.",
    "The nested Key classes are not translated. Composite keys use composite-id mapped=true with key-many-to-one and key-property, so the entity class is its own identifier and no Key class is needed.",
    "Java types were mapped as follows: Collection to IList with bag, Set to ISet with set, Long to long?, and byte[] to byte[]. The @Nationalized annotation was dropped, because the NHibernate default string type is nvarchar on SQL Server.",
    "The equality methods, the default initializers (UserEntity.emailConstraint and similar) and the Java annotations (@Access, @Fetch, @BatchSize, unique constraints) were not carried over as code. batch-size and fetch=select were kept in the XML for the bags that had them.",
    "The ProtocolMapperEntity config map, the ClientEntity authFlowBindings and registeredNodes element collections, and the excerpt-omitted bulk DML queries are not in the input as mapped fields or queries, so none was translated.",
    "Rewritten queries that compare the key column (USER_ID, GROUP_ID) were written as m.user.id and m.group.id, and the same applies to the FederatedIdentityEntity link.USER_ID references. These compare the same column without a join. count(m.USER_ID) became count(m.user.id).",
    "getChildRoles and getChildRolesFromParentIds use the theta-style join (from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id) instead of the ANSI join with an on clause, because ad-hoc join support in NHibernate 5.7 HQL was not verified. The rows returned are the same.",
    "Each query method declares its HQL text as a local string that repeats the .hql file exactly, since the method must call session.CreateQuery(hql). Parameter types: strings and bool use SetParameter, IEnumerable<string> lists use SetParameterList, and byte[] uses SetBinary. Parameters are non-nullable.",
    "The C# class holding each query method is named after the query with a Query suffix, because a class cannot share the name of its method.",
    "All entities share the namespace org.keycloak.models.jpa.entities, which is the Java package, and the single mapping document uses the namespace attribute on hibernate-mapping. The document carries no assembly attribute.",
    "Every table name carries the schema placeholder {{schema}} in the class element and in each collection table.",
    "The HQL keywords group and first/last are used as a property name (m.group) and as parameter names (:first, :last). It was assumed that the NHibernate HQL parser accepts keywords after a dot and as parameter names. This was not verified.",
    "Cascade: REMOVE maps to cascade delete, and orphanRemoval maps to delete-orphan. Bulk deletes are not part of the translation, so no extra statements exist.",
    "ClientScopeEntity.scopeMappingIds and ClientScopeRoleMappingEntity map the same CLIENT_SCOPE_ROLE_MAPPING table, as the input does. ClientEntity.scopeMappingIds maps SCOPE_MAPPING as in the input.",
    "The CredentialEntity version field is mapped with the version element, placed directly after the id.",
    "UserEntity and UserAttributeEntity lists and collections use IList, because a Java List without OrderColumn is a bag.",
    "No code was compiled or run, and no database was queried. Compile-level behaviour and HQL validity were checked only by reading."
  ]
}
```