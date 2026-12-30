FILE: ClientAttributeEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
    public override bool Equals(object? obj) => obj is ClientAttributeEntity o && name == o.name && Equals(client?.id, o.client?.id);
    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}
```
FILE: ClientEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class ClientEntity
{
    public virtual string id { get; set; } = null!;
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
    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();
    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();
    public virtual IList<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```
FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
    public override bool Equals(object? obj) => obj is ClientScopeAttributeEntity o && name == o.name && Equals(clientScope?.id, o.clientScope?.id);
    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}
```
FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = null!;
    public virtual string clientId { get; set; } = null!;
    public virtual bool defaultScope { get; set; }
    public override bool Equals(object? obj) => obj is ClientScopeClientMappingEntity o && clientScopeId == o.clientScopeId && clientId == o.clientId;
    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}
```
FILE: ClientScopeEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class ClientScopeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```
FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual RoleEntity role { get; set; } = null!;
    public override bool Equals(object? obj) => obj is ClientScopeRoleMappingEntity o && Equals(clientScope?.id, o.clientScope?.id) && Equals(role?.id, o.role?.id);
    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}
```
FILE: CompositeRoleEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class CompositeRoleEntity
{
    public virtual RoleEntity parentRole { get; set; } = null!;
    public virtual RoleEntity childRole { get; set; } = null!;
    public override bool Equals(object? obj) => obj is CompositeRoleEntity o && Equals(parentRole?.id, o.parentRole?.id) && Equals(childRole?.id, o.childRole?.id);
    public override int GetHashCode() => HashCode.Combine(parentRole?.id, childRole?.id);
}
```
FILE: CredentialEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class CredentialEntity
{
    public virtual string id { get; set; } = null!;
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
```cs
namespace org.keycloak.models.jpa.entities;
public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string? realmId { get; set; }
    public virtual string identityProvider { get; set; } = null!;
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }
    public override bool Equals(object? obj) => obj is FederatedIdentityEntity o && identityProvider == o.identityProvider && Equals(user?.id, o.user?.id);
    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}
```
FILE: GroupAttributeEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class GroupAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual GroupEntity group { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
}
```
FILE: GroupEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class GroupEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string parentId { get; set; } = null!;
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual IList<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```
FILE: GroupRoleMappingEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;
    public override bool Equals(object? obj) => obj is GroupRoleMappingEntity o && roleId == o.roleId && Equals(group?.id, o.group?.id);
    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}
```
FILE: ProtocolMapperEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```
FILE: RoleAttributeEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class RoleAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual RoleEntity role { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```
FILE: RoleEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class RoleEntity
{
    public virtual string id { get; set; } = null!;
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
```cs
namespace org.keycloak.models.jpa.entities;
public class UserAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity user { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }
}
```
FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";
    public virtual UserConsentEntity userConsent { get; set; } = null!;
    public virtual string scopeId { get; set; } = null!;
    public virtual string parameter { get; set; } = null!;
    public override bool Equals(object? obj) => obj is UserConsentClientScopeEntity o && scopeId == o.scopeId && parameter == o.parameter && Equals(userConsent?.id, o.userConsent?.id);
    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
}
```
FILE: UserConsentEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class UserConsentEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity user { get; set; } = null!;
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}
```
FILE: UserEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class UserEntity
{
    public virtual string id { get; set; } = null!;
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
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }
    public virtual IList<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual IList<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
}
```
FILE: UserGroupMembershipEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string groupId { get; set; } = null!;
    public virtual string? membershipType { get; set; }
    public override bool Equals(object? obj) => obj is UserGroupMembershipEntity o && groupId == o.groupId && Equals(user?.id, o.user?.id);
    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}
```
FILE: UserRequiredActionEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string action { get; set; } = null!;
    public override bool Equals(object? obj) => obj is UserRequiredActionEntity o && action == o.action && Equals(user?.id, o.user?.id);
    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}
```
FILE: UserRoleMappingEntity.cs | CSharpEntity
```cs
namespace org.keycloak.models.jpa.entities;
public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;
    public override bool Equals(object? obj) => obj is UserRoleMappingEntity o && roleId == o.roleId && Equals(user?.id, o.user?.id);
    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}
```
FILE: Mappings.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">
  <class name="org.keycloak.models.jpa.entities.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <property name="clientId" column="CLIENT_ID" type="String"/>
    <property name="enabled" column="ENABLED" type="Boolean"/>
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean"/>
    <property name="secret" column="SECRET" type="String"/>
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="String"/>
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="String"/>
    <property name="notBefore" column="NOT_BEFORE" type="Int32"/>
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean"/>
    <property name="protocol" column="PROTOCOL" type="String"/>
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean"/>
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean"/>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean"/>
    <property name="rootUrl" column="ROOT_URL" type="String"/>
    <property name="baseUrl" column="BASE_URL" type="String"/>
    <property name="managementUrl" column="MANAGEMENT_URL" type="String"/>
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean"/>
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean"/>
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean"/>
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean"/>
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean"/>
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean"/>
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32"/>
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID"/><element column="VALUE" type="String"/>
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID"/><element column="VALUE" type="String"/>
    </set>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID"/><element column="ROLE_ID" type="String"/>
    </set>
    <bag name="attributes" table="CLIENT_ATTRIBUTES" schema="{{schema}}" inverse="true">
      <key column="CLIENT_ID"/><one-to-many class="org.keycloak.models.jpa.entities.ClientAttributeEntity"/>
    </bag>
    <bag name="protocolMappers" table="PROTOCOL_MAPPER" schema="{{schema}}" inverse="true">
      <key column="CLIENT_ID"/><one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity"/>
    </bag>
  </class>
  <class name="org.keycloak.models.jpa.entities.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity"/>
      <key-property name="name" column="NAME" type="String"/>
    </composite-id>
    <property name="value" column="VALUE" type="String"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="protocol" column="PROTOCOL" type="String"/>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID"/><element column="ROLE_ID" type="String"/>
    </set>
    <bag name="protocolMappers" table="PROTOCOL_MAPPER" schema="{{schema}}" inverse="true">
      <key column="CLIENT_SCOPE_ID"/><one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity"/>
    </bag>
    <bag name="attributes" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}" inverse="true">
      <key column="SCOPE_ID"/><one-to-many class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity"/>
    </bag>
  </class>
  <class name="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity"/>
      <key-property name="name" column="NAME" type="String"/>
    </composite-id>
    <property name="value" column="VALUE" type="String"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="String"/>
      <key-property name="clientId" column="CLIENT_ID" type="String"/>
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity"/>
      <key-many-to-one name="role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity"/>
    </composite-id>
  </class>
  <class name="org.keycloak.models.jpa.entities.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" column="COMPOSITE" class="org.keycloak.models.jpa.entities.RoleEntity"/>
      <key-many-to-one name="childRole" column="CHILD_ROLE" class="org.keycloak.models.jpa.entities.RoleEntity"/>
    </composite-id>
  </class>
  <class name="org.keycloak.models.jpa.entities.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <property name="type" column="TYPE" type="String"/>
    <property name="userLabel" column="USER_LABEL" type="String"/>
    <property name="createdDate" column="CREATED_DATE" type="Int64"/>
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity"/>
    <property name="secretData" column="SECRET_DATA" type="String"/>
    <property name="credentialData" column="CREDENTIAL_DATA" type="String"/>
    <property name="priority" column="PRIORITY" type="Int32"/>
    <property name="salt" column="SALT" type="BinaryBlob"/>
    <property name="version" column="VERSION" type="Int32"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity"/>
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="String"/>
    </composite-id>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="userId" column="FEDERATED_USER_ID" type="String"/>
    <property name="userName" column="FEDERATED_USERNAME" type="String"/>
    <property name="token" column="TOKEN" type="String"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <many-to-one name="group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <property name="parentId" column="PARENT_GROUP" type="String"/>
    <property name="realm" column="REALM_ID" type="String"/>
    <property name="type" column="TYPE" type="Int32"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="organizationId" column="ORG_ID" type="String"/>
    <bag name="attributes" table="GROUP_ATTRIBUTE" schema="{{schema}}" inverse="true">
      <key column="GROUP_ID"/><one-to-many class="org.keycloak.models.jpa.entities.GroupAttributeEntity"/>
    </bag>
  </class>
  <class name="org.keycloak.models.jpa.entities.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity"/>
      <key-property name="roleId" column="ROLE_ID" type="String"/>
    </composite-id>
  </class>
  <class name="org.keycloak.models.jpa.entities.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <property name="name" column="NAME" type="String"/>
    <property name="protocol" column="PROTOCOL" type="String"/>
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="String"/>
    <many-to-one name="client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity"/>
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <many-to-one name="role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean"/>
    <property name="clientId" column="CLIENT" type="String"/>
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="String"/>
    <bag name="attributes" table="ROLE_ATTRIBUTE" schema="{{schema}}" inverse="true">
      <key column="ROLE_ID"/><one-to-many class="org.keycloak.models.jpa.entities.RoleAttributeEntity"/>
    </bag>
  </class>
  <class name="org.keycloak.models.jpa.entities.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
    <property name="longValueHash" column="LONG_VALUE_HASH" type="BinaryBlob"/>
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="BinaryBlob"/>
    <property name="longValue" column="LONG_VALUE" type="String"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity"/>
    <property name="clientId" column="CLIENT_ID" type="String"/>
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="String"/>
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="String"/>
    <property name="createdDate" column="CREATED_DATE" type="Int64"/>
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64"/>
    <bag name="grantedClientScopes" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}" inverse="true">
      <key column="USER_CONSENT_ID"/><one-to-many class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity"/>
    </bag>
  </class>
  <class name="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" class="org.keycloak.models.jpa.entities.UserConsentEntity"/>
      <key-property name="scopeId" column="SCOPE_ID" type="String"/>
      <key-property name="parameter" column="PARAMETER" type="String"/>
    </composite-id>
  </class>
  <class name="org.keycloak.models.jpa.entities.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="String"><generator class="assigned"/></id>
    <property name="username" column="USERNAME" type="String"/>
    <property name="firstName" column="FIRST_NAME" type="String"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="lastName" column="LAST_NAME" type="String"/>
    <property name="email" column="EMAIL" type="String"/>
    <property name="enabled" column="ENABLED" type="Boolean"/>
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean"/>
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="String"/>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="federationLink" column="FEDERATION_LINK" type="String"/>
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="String"/>
    <property name="notBefore" column="NOT_BEFORE" type="Int32"/>
    <bag name="attributes" table="USER_ATTRIBUTE" schema="{{schema}}" inverse="true">
      <key column="USER_ID"/><one-to-many class="org.keycloak.models.jpa.entities.UserAttributeEntity"/>
    </bag>
    <bag name="requiredActions" table="USER_REQUIRED_ACTION" schema="{{schema}}" inverse="true">
      <key column="USER_ID"/><one-to-many class="org.keycloak.models.jpa.entities.UserRequiredActionEntity"/>
    </bag>
    <bag name="credentials" table="CREDENTIAL" schema="{{schema}}" inverse="true">
      <key column="USER_ID"/><one-to-many class="org.keycloak.models.jpa.entities.CredentialEntity"/>
    </bag>
    <bag name="federatedIdentities" table="FEDERATED_IDENTITY" schema="{{schema}}" inverse="true">
      <key column="USER_ID"/><one-to-many class="org.keycloak.models.jpa.entities.FederatedIdentityEntity"/>
    </bag>
  </class>
  <class name="org.keycloak.models.jpa.entities.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity"/>
      <key-property name="groupId" column="GROUP_ID" type="String"/>
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="String"/>
  </class>
  <class name="org.keycloak.models.jpa.entities.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity"/>
      <key-property name="action" column="REQUIRED_ACTION" type="String"/>
    </composite-id>
  </class>
  <class name="org.keycloak.models.jpa.entities.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity"/>
      <key-property name="roleId" column="ROLE_ID" type="String"/>
    </composite-id>
  </class>
</hibernate-mapping>
```
FILE: getClientById.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        var q = session.CreateQuery("select client from ClientEntity client where client.id = :id and client.realmId = :realm");
        q.SetParameter("id", id);
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: getClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```
FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        var q = session.CreateQuery("select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId");
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```
FILE: findClientIdByClientId.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class findClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        var q = session.CreateQuery("select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm");
        q.SetParameter("clientId", clientId);
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: findClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```
FILE: findClientByClientId.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class findClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        var q = session.CreateQuery("select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm");
        q.SetParameter("clientId", clientId);
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: findClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```
FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        var q = session.CreateQuery("select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope");
        q.SetParameter("clientId", clientId);
        q.SetParameter("defaultScope", defaultScope);
        return q;
    }
}
```
FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```
FILE: getClientScopeIds.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        var q = session.CreateQuery("select scope.id from ClientScopeEntity scope where scope.realmId = :realm");
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: getClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```
FILE: getClientScopesByProtocol.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        var q = session.CreateQuery("select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol");
        q.SetParameter("realm", realm);
        q.SetParameter("protocol", protocol);
        return q;
    }
}
```
FILE: getClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```
FILE: credentialByUser.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class credentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        var q = session.CreateQuery("select cred from CredentialEntity cred where cred.user.id = :userId order by cred.priority");
        q.SetParameter("userId", userId);
        return q;
    }
}
```
FILE: credentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where cred.user.id = :userId order by cred.priority
```
FILE: findFederatedIdentityByUser.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class findFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        var q = session.CreateQuery("select link from FederatedIdentityEntity link where link.user.id = :userId");
        q.SetParameter("userId", userId);
        return q;
    }
}
```
FILE: findFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```
FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        var q = session.CreateQuery("select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider");
        q.SetParameter("userId", userId);
        q.SetParameter("identityProvider", identityProvider);
        return q;
    }
}
```
FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```
FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        var q = session.CreateQuery("select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)");
        q.SetParameter("realmId", realmId);
        q.SetParameter("identityProvider", identityProvider);
        q.SetParameter("userId", userId);
        return q;
    }
}
```
FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```
FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        var q = session.CreateQuery("select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value");
        q.SetParameter("name", name);
        q.SetParameter("value", value);
        return q;
    }
}
```
FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```
FILE: getGroupIdsByParent.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        var q = session.CreateQuery("select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC");
        q.SetParameter("realm", realm);
        q.SetParameter("parent", parent);
        return q;
    }
}
```
FILE: getGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```
FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, ICollection<string> parentIds)
    {
        var q = session.CreateQuery("select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)");
        q.SetParameter("realm", realm);
        q.SetParameterList("parentIds", parentIds);
        return q;
    }
}
```
FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```
FILE: groupHasRole.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class groupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        var q = session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId");
        q.SetParameter("groupId", groupId);
        q.SetParameter("roleId", roleId);
        return q;
    }
}
```
FILE: groupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```
FILE: groupRoleMappings.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class groupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        var q = session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId");
        q.SetParameter("groupId", groupId);
        return q;
    }
}
```
FILE: groupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```
FILE: groupRoleMappingIds.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class groupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        var q = session.CreateQuery("select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId");
        q.SetParameter("groupId", groupId);
        return q;
    }
}
```
FILE: groupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```
FILE: getClientRoles.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        var q = session.CreateQuery("select role from RoleEntity role where role.clientId = :client order by role.name");
        q.SetParameter("client", client);
        return q;
    }
}
```
FILE: getClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```
FILE: getClientRoleIds.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        var q = session.CreateQuery("select role.id from RoleEntity role where role.clientId = :client");
        q.SetParameter("client", client);
        return q;
    }
}
```
FILE: getClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```
FILE: getClientRoleByName.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        var q = session.CreateQuery("select role from RoleEntity role where role.name = :name and role.clientId = :client");
        q.SetParameter("name", name);
        q.SetParameter("client", client);
        return q;
    }
}
```
FILE: getClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```
FILE: getClientRoleIdByName.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        var q = session.CreateQuery("select role.id from RoleEntity role where role.name = :name and role.clientId = :client");
        q.SetParameter("name", name);
        q.SetParameter("client", client);
        return q;
    }
}
```
FILE: getClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```
FILE: searchForClientRoles.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class searchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        var q = session.CreateQuery("select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name");
        q.SetParameter("client", client);
        q.SetParameter("search", search);
        return q;
    }
}
```
FILE: searchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```
FILE: getRealmRoles.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        var q = session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name");
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: getRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```
FILE: getRealmRoleIds.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        var q = session.CreateQuery("select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm");
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: getRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```
FILE: getRealmRoleByName.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        var q = session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm");
        q.SetParameter("name", name);
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: getRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```
FILE: getRealmRoleIdByName.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        var q = session.CreateQuery("select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm");
        q.SetParameter("name", name);
        q.SetParameter("realm", realm);
        return q;
    }
}
```
FILE: getRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```
FILE: searchForRealmRoles.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class searchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        var q = session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name");
        q.SetParameter("realm", realm);
        q.SetParameter("search", search);
        return q;
    }
}
```
FILE: searchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```
FILE: getRoleIdsFromIdList.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, ICollection<string> ids)
    {
        var q = session.CreateQuery("select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC");
        q.SetParameter("realm", realm);
        q.SetParameterList("ids", ids);
        return q;
    }
}
```
FILE: getRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```
FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, ICollection<string> ids)
    {
        var q = session.CreateQuery("select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(:search) and role.id in (:ids) order by role.name ASC");
        q.SetParameter("realm", realm);
        q.SetParameter("search", "%" + search + "%");
        q.SetParameterList("ids", ids);
        return q;
    }
}
```
FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(:search) and role.id in (:ids) order by role.name ASC
```
FILE: getChildRoles.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        var q = session.CreateQuery("select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId");
        q.SetParameter("parentRoleId", parentRoleId);
        return q;
    }
}
```
FILE: getChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```
FILE: getChildRolesFromParentIds.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, ICollection<string> parentRoleIds)
    {
        var q = session.CreateQuery("select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)");
        q.SetParameterList("parentRoleIds", parentRoleIds);
        return q;
    }
}
```
FILE: getChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```
FILE: userConsentByUserAndClient.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        var q = session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId");
        q.SetParameter("userId", userId);
        q.SetParameter("clientId", clientId);
        return q;
    }
}
```
FILE: userConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```
FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        var q = session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId");
        q.SetParameter("userId", userId);
        q.SetParameter("clientStorageProvider", clientStorageProvider);
        q.SetParameter("externalClientId", externalClientId);
        return q;
    }
}
```
FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```
FILE: userConsentsByUser.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        var q = session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId");
        q.SetParameter("userId", userId);
        return q;
    }
}
```
FILE: userConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```
FILE: getRealmUserByUsername.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        var q = session.CreateQuery("select u from UserEntity u where u.username = :username and u.realmId = :realmId");
        q.SetParameter("username", username);
        q.SetParameter("realmId", realmId);
        return q;
    }
}
```
FILE: getRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```
FILE: getRealmUserByEmail.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        var q = session.CreateQuery("select u from UserEntity u where u.email = :email and u.realmId = :realmId");
        q.SetParameter("email", email);
        q.SetParameter("realmId", realmId);
        return q;
    }
}
```
FILE: getRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```
FILE: getRealmUserByLastName.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        var q = session.CreateQuery("select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId");
        q.SetParameter("lastName", lastName);
        q.SetParameter("realmId", realmId);
        return q;
    }
}
```
FILE: getRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```
FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        var q = session.CreateQuery("select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId");
        q.SetParameter("first", first);
        q.SetParameter("last", last);
        q.SetParameter("realmId", realmId);
        return q;
    }
}
```
FILE: getRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```
FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        var q = session.CreateQuery("select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId");
        q.SetParameter("clientInternalId", clientInternalId);
        q.SetParameter("realmId", realmId);
        return q;
    }
}
```
FILE: getRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```
FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        var q = session.CreateQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value");
        q.SetParameter("realmId", realmId);
        q.SetParameter("name", name);
        q.SetParameter("value", value);
        return q;
    }
}
```
FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```
FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        var q = session.CreateQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash");
        q.SetParameter("realmId", realmId);
        q.SetParameter("name", name);
        q.SetParameter("longValueHash", longValueHash);
        return q;
    }
}
```
FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```
FILE: userMemberOf.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        var q = session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId");
        q.SetParameter("userId", userId);
        q.SetParameter("groupId", groupId);
        return q;
    }
}
```
FILE: userMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```
FILE: userGroupMembership.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        var q = session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId");
        q.SetParameter("userId", userId);
        return q;
    }
}
```
FILE: userGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```
FILE: userCountInGroups.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, ICollection<string> groupIds)
    {
        var q = session.CreateQuery("select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)");
        q.SetParameter("realmId", realmId);
        q.SetParameterList("groupIds", groupIds);
        return q;
    }
}
```
FILE: userCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```
FILE: userHasRole.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        var q = session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId");
        q.SetParameter("userId", userId);
        q.SetParameter("roleId", roleId);
        return q;
    }
}
```
FILE: userHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```
FILE: userRoleMappings.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        var q = session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId");
        q.SetParameter("userId", userId);
        return q;
    }
}
```
FILE: userRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```
FILE: userRoleMappingIds.cs | CSharpQuery
```cs
using NHibernate;
namespace org.keycloak.models.jpa.entities;
public static class userRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        var q = session.CreateQuery("select m.roleId from UserRoleMappingEntity m where m.user.id = :userId");
        q.SetParameter("userId", userId);
        return q;
    }
}
```
FILE: userRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```
REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Preserved the input Java package as the C# namespace org.keycloak.models.jpa.entities and kept Java property names in camelCase.",
    "Translated every @NamedQuery declaration into a query file and HQL file under its original query name and parameter names.",
    "Used NHibernate mapped property paths (user.id, group.id) instead of physical column spellings such as USER_ID and GROUP_ID.",
    "Rewrote the entity join in getChildRoles and getChildRolesFromParentIds as a comma join in HQL.",
    "For getRoleIdsByNameContainingFromIdList, wrapped the search parameter with '%' in the method and used lower(:search) in HQL to match the source lower(concat('%', :search, '%')).",
    "Mapped byte[] columns with NHibernate's BinaryBlob type because Binary and BinaryType could not be instantiated by the caller's NHibernate version.",
    "Assumed all input named queries are required as query files; the check tool reported that it does not execute query rows for this task."
  ]
}
```