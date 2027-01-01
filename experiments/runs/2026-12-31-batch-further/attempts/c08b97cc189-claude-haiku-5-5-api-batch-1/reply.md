FILE: KeycloakEntities.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; }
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

public class UserAttributeEntity
{
    public virtual string id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }
}

public class CredentialEntity
{
    public virtual string id { get; set; }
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
    public virtual string identityProvider { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public override bool Equals(object? obj) =>
        obj is FederatedIdentityEntity other && Equals(user?.id, other.user?.id) && identityProvider == other.identityProvider;

    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}

public class UserConsentEntity
{
    public virtual string id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string scopeId { get; set; }
    public virtual string parameter { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserConsentClientScopeEntity other && Equals(userConsent?.id, other.userConsent?.id) && scopeId == other.scopeId && parameter == other.parameter;

    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
}

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string action { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserRequiredActionEntity other && Equals(user?.id, other.user?.id) && action == other.action;

    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string roleId { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserRoleMappingEntity other && Equals(user?.id, other.user?.id) && roleId == other.roleId;

    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}

public class UserGroupMembershipEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string groupId { get; set; }
    public virtual string? membershipType { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserGroupMembershipEntity other && Equals(user?.id, other.user?.id) && groupId == other.groupId;

    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}

public class RoleEntity
{
    public virtual string id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}

public class RoleAttributeEntity
{
    public virtual string id { get; set; }
    public virtual RoleEntity? role { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}

public class CompositeRoleEntity
{
    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }

    public override bool Equals(object? obj) =>
        obj is CompositeRoleEntity other && Equals(parentRole?.id, other.parentRole?.id) && Equals(childRole?.id, other.childRole?.id);

    public override int GetHashCode() => HashCode.Combine(parentRole?.id, childRole?.id);
}

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    public virtual string id { get; set; }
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

public class GroupAttributeEntity
{
    public virtual string id { get; set; }
    public virtual GroupEntity? group { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string roleId { get; set; }

    public override bool Equals(object? obj) =>
        obj is GroupRoleMappingEntity other && Equals(group?.id, other.group?.id) && roleId == other.roleId;

    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string id { get; set; }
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

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientAttributeEntity other && Equals(client?.id, other.client?.id) && name == other.name;

    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}

public class ClientScopeEntity
{
    public virtual string id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeAttributeEntity other && Equals(clientScope?.id, other.clientScope?.id) && name == other.name;

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}

public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; }
    public virtual string clientId { get; set; }
    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeClientMappingEntity other && clientScopeId == other.clientScopeId && clientId == other.clientId;

    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeRoleMappingEntity other && Equals(clientScope?.id, other.clientScope?.id) && Equals(role?.id, other.role?.id);

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}

public class ProtocolMapperEntity
{
    public virtual string id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```

FILE: KeycloakEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" />
    <property name="firstName" column="FIRST_NAME" type="String" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="lastName" column="LAST_NAME" type="String" />
    <property name="email" column="EMAIL" type="String" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" not-null="true" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="String" />
    <property name="realmId" column="REALM_ID" type="String" />
    <bag name="attributes" inverse="true" cascade="delete">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" type="String" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="String" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" not-null="true" />
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="name" column="NAME" type="String" />
    <property name="value" column="VALUE" type="String" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" />
    <property name="longValue" column="LONG_VALUE" type="String" />
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="String" />
    <property name="userLabel" column="USER_LABEL" type="String" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="secretData" column="SECRET_DATA" type="String" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="String" />
    <property name="priority" column="PRIORITY" type="Int32" />
    <property name="salt" column="SALT" type="Binary" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="String" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="String" />
    <property name="userId" column="FEDERATED_USER_ID" type="String" />
    <property name="userName" column="FEDERATED_USERNAME" type="String" />
    <property name="token" column="TOKEN" type="String" />
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="clientId" column="CLIENT_ID" type="String" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="String" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="String" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" class="UserConsentEntity" />
      <key-property name="scopeId" column="SCOPE_ID" type="String" />
      <key-property name="parameter" column="PARAMETER" type="String" />
    </composite-id>
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="action" column="REQUIRED_ACTION" type="String" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="roleId" column="ROLE_ID" type="String" />
    </composite-id>
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="groupId" column="GROUP_ID" type="String" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="String" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="String" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" not-null="true" />
    <property name="clientId" column="CLIENT" type="String" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="String" />
    <bag name="attributes" inverse="true" cascade="delete">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" class="RoleEntity" />
    <property name="name" column="NAME" type="String" />
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" column="COMPOSITE" class="RoleEntity" />
      <key-many-to-one name="childRole" column="CHILD_ROLE" class="RoleEntity" />
    </composite-id>
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="parentId" column="PARENT_GROUP" type="String" />
    <property name="realm" column="REALM_ID" type="String" />
    <property name="type" column="TYPE" type="Int32" not-null="true" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="organizationId" column="ORG_ID" type="String" />
    <bag name="attributes" inverse="true" cascade="delete">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" class="GroupEntity" />
    <property name="name" column="NAME" type="String" />
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" column="GROUP_ID" class="GroupEntity" />
      <key-property name="roleId" column="ROLE_ID" type="String" />
    </composite-id>
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="clientId" column="CLIENT_ID" type="String" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" not-null="true" />
    <property name="secret" column="SECRET" type="String" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="String" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="String" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="String" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" not-null="true" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" not-null="true" />
    <property name="realmId" column="REALM_ID" type="String" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="String" not-null="true" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="String" not-null="true" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" not-null="true" />
    <property name="rootUrl" column="ROOT_URL" type="String" />
    <property name="baseUrl" column="BASE_URL" type="String" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="String" />
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" not-null="true" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" not-null="true" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" not-null="true" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" not-null="true" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="String" not-null="true" />
    </set>
  </class>

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
      <key-property name="name" column="NAME" type="String" />
    </composite-id>
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" type="String" />
    <property name="protocol" column="PROTOCOL" type="String" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="String" not-null="true" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-property name="name" column="NAME" type="String" />
    </composite-id>
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="String" />
      <key-property name="clientId" column="CLIENT_ID" type="String" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" not-null="true" />
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-many-to-one name="role" column="ROLE_ID" class="RoleEntity" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="protocol" column="PROTOCOL" type="String" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="String" />
    <many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" class="ClientScopeEntity" />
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
            .SetParameter("id", id)
            .SetParameter("realm", realm);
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
            .SetParameter("realm", realm);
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
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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
            .SetParameter("clientId", clientId)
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
            .SetParameter("realm", realm);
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
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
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
            .SetParameter("userId", userId);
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
            .SetParameter("userId", userId);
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
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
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
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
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
            .SetParameter("name", name)
            .SetParameter("value", value);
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
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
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
                "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)")
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
    }
}
```

FILE: GetChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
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
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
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
            .SetParameter("groupId", groupId);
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
            .SetParameter("groupId", groupId);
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
            .SetParameter("client", client);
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
            .SetParameter("client", client);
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
            .SetParameter("name", name)
            .SetParameter("client", client);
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
            .SetParameter("name", name)
            .SetParameter("client", client);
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
            .SetParameter("client", client)
            .SetParameter("search", search);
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
            .SetParameter("realm", realm);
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
            .SetParameter("realm", realm);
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
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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
            .SetParameter("realm", realm)
            .SetParameter("search", search);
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
                "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC")
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
    }
}
```

FILE: GetRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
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
                "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC")
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC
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
            .SetParameter("parentRoleId", parentRoleId);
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
                "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)")
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: GetChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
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
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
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
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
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
            .SetParameter("userId", userId);
    }
}
```

FILE: UserConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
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
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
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
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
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
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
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
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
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
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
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
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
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
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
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
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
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
            .SetParameter("userId", userId);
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
                "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)")
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: UserCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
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
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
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
            .SetParameter("userId", userId);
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
            .SetParameter("userId", userId);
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
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java named queries are the input's queries: each of the 47 named queries became one query class (<Name>Query.cs, method <Name>, HQL file <Name>.hql); no native SQL and no LINQ query was written.",
    "Method, class and file names are PascalCase versions of the Java query names, as in the example; parameter names and property names are kept as the input spells them (Java field names such as realmId, clientId stay camelCase).",
    "Several input queries reference properties that do not exist in the Java entities: m.USER_ID (UserGroupMembershipEntity, UserRoleMappingEntity, FederatedIdentityEntity), m.GROUP_ID (GroupRoleMappingEntity). They were rewritten to the mapped many-to-one path (m.user.id, m.group.id), which addresses the same column.",
    "Ad-hoc joins with 'on' (RoleEntity queries joining CompositeRoleEntity) are written as theta-style joins with the condition moved into the where clause; for inner joins this returns the same rows. The example's 'with' form was not used because the unmapped entity join is not certainly supported by NHibernate 5.7 HQL.",
    "Parameters are typed from their use: strings; bool for defaultScope; byte[] for longValueHash; IEnumerable<string> for the list parameters (ids, parentIds, parentRoleIds, groupIds), bound with SetParameterList and 'in (:name)'.",
    "The parameter names first, last and value are kept as the input has them; they rely on NHibernate's HQL accepting keywords used as identifiers after ':' and after '.'. This is not verified.",
    "Entity-typed key properties of composite keys (the @IdClass pattern) are mapped as composite-id without a class attribute (the entity is its own identifier), with key-many-to-one for referenced entities. Equals and GetHashCode are overridden on the key properties for those entities, as NHibernate requires for entity-as-identifier.",
    "Non-composite entities do not carry the Java equals/hashCode overrides; they were omitted.",
    "Java behaviour that is not mapping (lifecycle hooks @PrePersist/@PreUpdate, the timestamp defaults, setValue/getValue splitting of long values, setRealmId and setClientId syncing clientRealmConstraint, setEmail constraint generation, Optional and enum wrappers, the Key classes, static constants other than those kept, and the Fetch/BatchSize annotations) is not translated; the persisted fields are mapped as plain properties.",
    "UserConsentClientScopeEntity.parameter is mapped as the raw stored string including the '#N A#' placeholder; the Java Optional accessor is not reproduced.",
    "Element collections (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING) are mapped as sets of strings, as in the input. CLIENT_SCOPE_ROLE_MAPPING is also mapped by ClientScopeRoleMappingEntity, as the input does.",
    "Cascades were taken from the Java annotations: REMOVE becomes delete, orphanRemoval becomes delete-orphan; bags are inverse on the many side.",
    "Cascade and fetch choices have no effect on which rows the queries return.",
    "The version property of CredentialEntity is mapped with the version element on VERSION.",
    "Column types follow the Java types: Long to Int64, int to Int32, boolean to Boolean, byte[] to Binary, String to String, with no length or precision declared because the tables already exist.",
    "Nationalized is not mapped; the columns already have their nvarchar types in the database.",
    "The namespace is org.keycloak.models.jpa.entities, taken from the input's package, written as a file-scoped namespace; the mapping file's hibernate-mapping has that namespace and no assembly attribute.",
    "Every table is written with the schema {{schema}}; the tables mapped are USER_ENTITY, USER_ATTRIBUTE, CREDENTIAL, FEDERATED_IDENTITY, USER_CONSENT, USER_CONSENT_CLIENT_SCOPE, USER_REQUIRED_ACTION, USER_ROLE_MAPPING, USER_GROUP_MEMBERSHIP, KEYCLOAK_ROLE, ROLE_ATTRIBUTE, COMPOSITE_ROLE, KEYCLOAK_GROUP, GROUP_ATTRIBUTE, GROUP_ROLE_MAPPING, CLIENT, CLIENT_ATTRIBUTES, CLIENT_SCOPE, CLIENT_SCOPE_ATTRIBUTES, CLIENT_SCOPE_CLIENT, CLIENT_SCOPE_ROLE_MAPPING, PROTOCOL_MAPPER, REDIRECT_URIS, WEB_ORIGINS and SCOPE_MAPPING.",
    "Nullable columns are declared as nullable C# types; non-null reference properties are left without initialiser, which can produce nullable-reference warnings but no errors.",
    "Collections are initialised in the entity classes (List, HashSet); NHibernate replaces them with its own collection types when loading.",
    "The entity file carries its own using directives (System, System.Collections.Generic); the query files use NHibernate and rely on the implicit usings System, System.Collections.Generic and System.Linq.",
    "The Java query names are unique across the input, so the generated method names do not collide.",
    "SetParameterList with an empty list is not special-cased; behaviour for empty collections follows NHibernate's default.",
    "The HQL in each .cs file is identical to the .hql file of the same query."
  ]
}
```