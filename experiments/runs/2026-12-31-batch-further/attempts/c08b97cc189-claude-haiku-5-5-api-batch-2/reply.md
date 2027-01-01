FILE: Entities.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}

public class ClientEntity
{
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
    public virtual ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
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

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}

public class ClientScopeClientMappingEntity
{
    public virtual string? clientScopeId { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool defaultScope { get; set; }
}

public class ClientScopeEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }
}

public class CompositeRoleEntity
{
    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }
}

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

public class FederatedIdentityEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? identityProvider { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }
}

public class GroupAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual GroupEntity? group { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}

public class GroupEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? parentId { get; set; }
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string? roleId { get; set; }
}

public class ProtocolMapperEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}

public class RoleAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual RoleEntity? role { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}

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

public class UserConsentClientScopeEntity
{
    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string? scopeId { get; set; }
    public virtual string? parameter { get; set; }
}

public class UserConsentEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}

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
    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }
}

public class UserGroupMembershipEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? groupId { get; set; }
    public virtual string? membershipType { get; set; }
}

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? action { get; set; }
}

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? roleId { get; set; }
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="client" column="CLIENT_ID" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" />
    <property name="secret" column="SECRET" type="AnsiString" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" />
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="clientScope" column="SCOPE_ID" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="description" column="DESCRIPTION" type="String" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" />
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
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="AnsiString" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <many-to-one name="user" column="USER_ID" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" />
    <property name="priority" column="PRIORITY" type="Int32" />
    <property name="salt" column="SALT" type="Binary" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" />
    <property name="token" column="TOKEN" type="AnsiString" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" />
    <property name="name" column="NAME" type="AnsiString" />
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" />
    <property name="realm" column="REALM_ID" type="AnsiString" />
    <property name="type" column="TYPE" type="Int32" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="group" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" />
    <many-to-one name="client" column="CLIENT_ID" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" />
    <property name="name" column="NAME" type="AnsiString" />
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" />
    <property name="clientId" column="CLIENT" type="AnsiString" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" />
    <property name="name" column="NAME" type="AnsiString" />
    <property name="value" column="VALUE" type="String" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" />
    <property name="longValue" column="LONG_VALUE" type="String" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" />
    <property name="firstName" column="FIRST_NAME" type="String" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="lastName" column="LAST_NAME" type="String" />
    <property name="email" column="EMAIL" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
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
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
    </composite-id>
  </class>
</hibernate-mapping>
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQuery GetClientById(ISession session, string id, string realm)
    {
        return session.CreateQuery(
                "select client from ClientEntity client where client.id = :id and client.realmId = :realm")
            .SetParameter("id", id, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery GetAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        return session.CreateQuery(
                "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQuery FindClientIdByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(
                "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: FindClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQuery FindClientByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(
                "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: FindClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery ClientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        return session.CreateQuery(
                "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope")
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQuery GetClientScopeIds(ISession session, string realm)
    {
        return session.CreateQuery(
                "select scope.id from ClientScopeEntity scope where scope.realmId = :realm")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery GetClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        return session.CreateQuery(
                "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("protocol", protocol, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQuery CredentialByUser(ISession session, string userId)
    {
        return session.CreateQuery(
                "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: CredentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery FindFederatedIdentityByUser(ISession session, string userId)
    {
        return session.CreateQuery(
                "select link from FederatedIdentityEntity link where link.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: FindFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery FindFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        return session.CreateQuery(
                "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.AnsiString);
    }
}
```

FILE: FindFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery FindUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.AnsiString)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: FindUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery GetGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        return session.CreateQuery(
                "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value")
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("value", value, NHibernateUtil.String);
    }
}
```

FILE: GetGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQuery GetGroupIdsByParent(ISession session, string realm, string parent)
    {
        return session.CreateQuery(
                "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("parent", parent, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery GetChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        return session.CreateQuery(
                "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameterList("parentIds", parentIds, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQuery GroupHasRole(ISession session, string groupId, string roleId)
    {
        return session.CreateQuery(
                "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId")
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString)
            .SetParameter("roleId", roleId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GroupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery GroupRoleMappings(ISession session, string groupId)
    {
        return session.CreateQuery(
                "select m from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GroupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery GroupRoleMappingIds(ISession session, string groupId)
    {
        return session.CreateQuery(
                "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GroupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQuery GetClientRoles(ISession session, string client)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientId = :client order by role.name")
            .SetParameter("client", client, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQuery GetClientRoleIds(ISession session, string client)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.clientId = :client")
            .SetParameter("client", client, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQuery GetClientRoleByName(ISession session, string name, string client)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery GetClientRoleIdByName(ISession session, string name, string client)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQuery SearchForClientRoles(ISession session, string client, string search)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name")
            .SetParameter("client", client, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String);
    }
}
```

FILE: SearchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQuery GetRealmRoles(ISession session, string realm)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQuery GetRealmRoleIds(ISession session, string realm)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQuery GetRealmRoleByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery GetRealmRoleIdByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQuery SearchForRealmRoles(ISession session, string realm, string search)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String);
    }
}
```

FILE: SearchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery GetRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameterList("ids", ids, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery GetRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String)
            .SetParameterList("ids", ids, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQuery GetChildRoles(ISession session, string parentRoleId)
    {
        return session.CreateQuery(
                "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId")
            .SetParameter("parentRoleId", parentRoleId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery GetChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        return session.CreateQuery(
                "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in :parentRoleIds")
            .SetParameterList("parentRoleIds", parentRoleIds, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in :parentRoleIds
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery GetRealmUserByUsername(ISession session, string username, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.username = :username and u.realmId = :realmId")
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQuery GetRealmUserByEmail(ISession session, string email, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.email = :email and u.realmId = :realmId")
            .SetParameter("email", email, NHibernateUtil.AnsiString)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery GetRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId")
            .SetParameter("lastName", lastName, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery GetRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId")
            .SetParameter("first", first, NHibernateUtil.String)
            .SetParameter("last", last, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery GetRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId")
            .SetParameter("clientInternalId", clientInternalId, NHibernateUtil.AnsiString)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery GetRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        return session.CreateQuery(
                "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("value", value, NHibernateUtil.String);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery GetRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        return session.CreateQuery(
                "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("longValueHash", longValueHash, NHibernateUtil.Binary);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery UserConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        return session.CreateQuery(
                "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery UserConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        return session.CreateQuery(
                "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("clientStorageProvider", clientStorageProvider, NHibernateUtil.AnsiString)
            .SetParameter("externalClientId", externalClientId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQuery UserConsentsByUser(ISession session, string userId)
    {
        return session.CreateQuery(
                "select consent from UserConsentEntity consent where consent.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQuery UserMemberOf(ISession session, string userId, string groupId)
    {
        return session.CreateQuery(
                "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQuery UserGroupMembership(ISession session, string userId)
    {
        return session.CreateQuery(
                "select m from UserGroupMembershipEntity m where m.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQuery UserCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        return session.CreateQuery(
                "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameterList("groupIds", groupIds, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery UserHasRole(ISession session, string userId, string roleId)
    {
        return session.CreateQuery(
                "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("roleId", roleId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQuery UserRoleMappings(ISession session, string userId)
    {
        return session.CreateQuery(
                "select m from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery UserRoleMappingIds(ISession session, string userId)
    {
        return session.CreateQuery(
                "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Names are kept as the Java field names (camelCase, e.g. realmId, clientRole); HQL uses these property names. Named-query methods and their query classes are spelled in PascalCase (GetClientById in GetClientByIdQuery.cs), following the worked example.",
    "The namespace org.keycloak.models.jpa.entities is kept as written in the input, for entities and queries alike.",
    "The @IdClass nested Key classes and their equals/hashCode overrides are not translated. Composite keys use composite-id mapped=true, so the entity itself is the identifier; the Java equals/hashCode overrides and the constructors are not carried over.",
    "Entity-level behaviour is not translated: accessor logic (UserAttributeEntity.setValue/getValue splitting, UserConsentClientScopeEntity Optional parameter, UserGroupMembershipEntity enum conversion, RoleEntity/ClientEntity setters that copy fields), lifecycle callbacks (@PrePersist/@PreUpdate), the default generateId for emailConstraint, the static constants and the @Access(PROPERTY) hints. Only the mapped fields are translated, as plain properties.",
    "Named queries that refer to properties that do not exist in the Java entities (m.USER_ID in UserGroupMembershipEntity, UserRoleMappingEntity and FederatedIdentityEntity; m.GROUP_ID in GroupRoleMappingEntity; count(m.USER_ID)) are corrected to the association path, m.user.id or m.group.id, which is the column they name. Without this correction NHibernate would reject them at startup.",
    "The ad hoc joins written with 'join ... on' (getChildRoles, getChildRolesFromParentIds) are rewritten as theta joins in the from clause with the condition in the where clause. The rows returned are the same as the inner join with on.",
    "The HQL literals true and false are kept as in the input.",
    "Parameters bound to varchar columns (non-@Nationalized Strings) are set as NHibernateUtil.AnsiString, parameters bound to nvarchar columns (@Nationalized Strings) as NHibernateUtil.String, binary parameters as NHibernateUtil.Binary, and the remaining ones are inferred from their CLR type. List parameters (in :ids, in :parentIds, in :groupIds, in :parentRoleIds) are set with SetParameterList.",
    "Mapping types: varchar columns are AnsiString, nvarchar columns are String, binary columns are Binary, bigint is Int64, int is Int32, bit is Boolean. Java primitives map to non-nullable CLR types and Java reference types to nullable ones (string?, long?, byte[]?).",
    "Collection mapping: Java Set<String> element collections are <set> with ISet<string>; Java Collection and List are <bag> with ICollection or IList. mappedBy becomes inverse=true with the key on the join column of the child's many-to-one. CascadeType.REMOVE becomes delete, and orphanRemoval=true adds delete-orphan (cascade='delete,delete-orphan'), which assumes NHibernate accepts a comma-separated cascade list.",
    "FetchMode.SELECT and @BatchSize(20) become fetch='select' and batch-size='20' on the bag. Lazy fetching of @ManyToOne(LAZY) is not mirrored; NHibernate's default many-to-one laziness is used.",
    "@Version on CredentialEntity.version becomes the NHibernate version element with the column VERSION, and the Java int is kept.",
    "Every table is written with schema {{schema}}. No naming strategy, default schema or hbm2ddl setting is added. The hbm root element has no assembly attribute.",
    "The DB defaults (for example the 'sybase-needs-something-here' ID default, or DEFAULT 0 columns), the NOT NULL constraints and the @Nationalized length options are not mapped, since they only affect inserts that the caller does not perform through these mappings.",
    "Equality for the entities is not translated. NHibernate compares composite identifiers by their component values, and single-column entities use reference identity within a session.",
    "Parameter names first and last of getRealmUserByFirstLastName are kept as written. I assumed the NHibernate HQL parser accepts them after the colon; if it does not, they would have to be renamed.",
    "No native SQL is used, so there are no SqlQuery files. No LINQ queries are used, so there are no CSharpLinqQuery files.",
    "The tables are assumed to exist exactly as the input DDL describes, with the foreign keys in the DDL (CLIENT_ROLE and others are not constrained in the DDL where the Java entities imply it, and these are mapped without enforcing it)."
  ]
}
```