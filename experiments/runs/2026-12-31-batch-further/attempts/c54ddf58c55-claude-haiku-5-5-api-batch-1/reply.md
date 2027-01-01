FILE: UserEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
    public virtual string? emailConstraint { get; set; } = Guid.NewGuid().ToString();
    public virtual string? realmId { get; set; }
    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity? user { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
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
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string identityProvider { get; set; } = null!;
    public virtual string? realmId { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public record Key
    {
        public virtual UserEntity user { get; set; } = null!;
        public virtual string identityProvider { get; set; } = null!;
    }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity userConsent { get; set; } = null!;
    public virtual string scopeId { get; set; } = null!;
    public virtual string parameter { get; set; } = null!;

    public record Key
    {
        public virtual UserConsentEntity userConsent { get; set; } = null!;
        public virtual string scopeId { get; set; } = null!;
        public virtual string parameter { get; set; } = null!;
    }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string action { get; set; } = null!;

    public record Key
    {
        public virtual UserEntity user { get; set; } = null!;
        public virtual string action { get; set; } = null!;
    }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;

    public record Key
    {
        public virtual UserEntity user { get; set; } = null!;
        public virtual string roleId { get; set; } = null!;
    }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string groupId { get; set; } = null!;
    public virtual string membershipType { get; set; } = null!;

    public record Key
    {
        public virtual UserEntity user { get; set; } = null!;
        public virtual string groupId { get; set; } = null!;
    }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string parentId { get; set; } = null!;
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual GroupEntity? group { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;

    public record Key
    {
        public virtual GroupEntity group { get; set; } = null!;
        public virtual string roleId { get; set; } = null!;
    }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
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
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual RoleEntity? role { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity parentRole { get; set; } = null!;
    public virtual RoleEntity childRole { get; set; } = null!;

    public record Key
    {
        public virtual RoleEntity parentRole { get; set; } = null!;
        public virtual RoleEntity childRole { get; set; } = null!;
    }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public record Key
    {
        public virtual ClientEntity client { get; set; } = null!;
        public virtual string name { get; set; } = null!;
    }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? realmId { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public record Key
    {
        public virtual ClientScopeEntity clientScope { get; set; } = null!;
        public virtual string name { get; set; } = null!;
    }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = null!;
    public virtual string clientId { get; set; } = null!;
    public virtual bool defaultScope { get; set; }

    public record Key
    {
        public virtual string clientScopeId { get; set; } = null!;
        public virtual string clientId { get; set; } = null!;
    }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual RoleEntity role { get; set; } = null!;

    public record Key
    {
        public virtual ClientScopeEntity clientScope { get; set; } = null!;
        public virtual RoleEntity role { get; set; } = null!;
    }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string protocol { get; set; } = null!;
    public virtual string protocolMapper { get; set; } = null!;
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```

FILE: Keycloak.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="org.keycloak.models.jpa.entities.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="string" />
    <property name="firstName" column="FIRST_NAME" type="string" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="lastName" column="LAST_NAME" type="string" />
    <property name="email" column="EMAIL" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="boolean" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="boolean" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="none">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserAttributeEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" length="255" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="int" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="string" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="binary" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="binary" />
    <property name="longValue" column="LONG_VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="int" />
    <property name="type" column="TYPE" type="AnsiString" length="255" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" type="long" />
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" />
    <property name="priority" column="PRIORITY" type="int" />
    <property name="salt" column="SALT" type="binary" />
  </class>

  <class name="org.keycloak.models.jpa.entities.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.FederatedIdentityEntity+Key">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" length="255" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" length="255" />
    <property name="token" column="TOKEN" type="AnsiString" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" length="36" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" type="long" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="long" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity+Key">
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" class="org.keycloak.models.jpa.entities.UserConsentEntity" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserRequiredActionEntity+Key">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserRoleMappingEntity+Key">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserGroupMembershipEntity+Key">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" length="36" />
    <property name="realm" column="REALM_ID" type="AnsiString" length="36" />
    <property name="type" column="TYPE" type="int" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.GroupRoleMappingEntity+Key">
      <key-many-to-one name="group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="36" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <property name="clientRole" column="CLIENT_ROLE" type="boolean" />
    <property name="clientId" column="CLIENT" type="AnsiString" length="36" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.CompositeRoleEntity+Key">
      <key-many-to-one name="parentRole" column="COMPOSITE" class="org.keycloak.models.jpa.entities.RoleEntity" />
      <key-many-to-one name="childRole" column="CHILD_ROLE" class="org.keycloak.models.jpa.entities.RoleEntity" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="boolean" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="boolean" />
    <property name="secret" column="SECRET" type="AnsiString" length="255" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" length="255" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="int" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="boolean" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="boolean" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="boolean" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="boolean" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" length="255" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" length="255" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" length="255" />
    <property name="bearerOnly" column="BEARER_ONLY" type="boolean" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="boolean" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="boolean" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="boolean" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="boolean" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="boolean" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="int" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}" cascade="none">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}" cascade="none">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" cascade="none">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" />
    </set>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientAttributeEntity+Key">
      <key-many-to-one name="client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="string" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="description" column="DESCRIPTION" type="string" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity+Key">
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity+Key">
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="255" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="boolean" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity+Key">
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
      <key-many-to-one name="role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" length="255" />
    <many-to-one name="client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    private const string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";

    public static IQuery getClientById(ISession session, string id, string realm)
    {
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
    private const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";

    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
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
    private const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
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
    private const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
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
    private const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";

    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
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
    private const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";

    public static IQuery getClientScopeIds(ISession session, string realm)
    {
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
    private const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";

    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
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
    private const string hql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";

    public static IQuery credentialByUser(ISession session, string userId)
    {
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
    private const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";

    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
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
    private const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";

    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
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
    private const string hql = "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user = u and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";

    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user = u and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    private const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";

    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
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
    private const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";

    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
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
    private const string hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds";

    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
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
    private const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";

    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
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
    private const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";

    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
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
    private const string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";

    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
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
    private const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";

    public static IQuery getClientRoles(ISession session, string client)
    {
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
    private const string hql = "select role.id from RoleEntity role where role.clientId = :client";

    public static IQuery getClientRoleIds(ISession session, string client)
    {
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
    private const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";

    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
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
    private const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";

    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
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
    private const string hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";

    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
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
    private const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";

    public static IQuery getRealmRoles(ISession session, string realm)
    {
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
    private const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";

    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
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
    private const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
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
    private const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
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
    private const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";

    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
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
    private const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC";

    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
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
    private const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC";

    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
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
    private const string hql = "select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId";

    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        return session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    private const string hql = "select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds";

    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    private const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";

    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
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
    private const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";

    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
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
    private const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";

    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    private const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";

    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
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
    private const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";

    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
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
    private const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";

    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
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
    private const string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";

    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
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
    private const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";

    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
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
    private const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";

    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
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
    private const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";

    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    private const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";

    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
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
    private const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";

    public static IQuery userGroupMembership(ISession session, string userId)
    {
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
    private const string hql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds";

    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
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
    private const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";

    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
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
    private const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";

    public static IQuery userRoleMappings(ISession session, string userId)
    {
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
    private const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";

    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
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
  "model": "Claude, made by Anthropic (exact model version not reported by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is org.keycloak.models.jpa.entities, the Java package of the input, written as a dotted C# file-scoped namespace.",
    "Property names keep the Java field names (camelCase), as the rules require, instead of PascalCase.",
    "Entities map the 25 tables of the input: 22 entity classes, plus the element collections WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING as ISet<string> on ClientEntity.",
    "The element collection CLIENT_SCOPE_ROLE_MAPPING of ClientScopeEntity.scopeMappingIds is not mapped, because the entity ClientScopeRoleMappingEntity already maps that table.",
    "Inverse collections and cascades of the Java model are omitted, except UserEntity.attributes, which a query joins. Lifecycle callbacks (@PrePersist, @PreUpdate), setter side effects, equals/hashCode, Optional and enum accessors are not translated; MembershipType is held as a string.",
    "UserEntity.emailConstraint keeps the Java default as a new GUID string.",
    "Composite identifiers use mapped=\"true\" with a nested record named Key per entity, whose property names match the entity's key properties; the record gives value equality.",
    "Nested key types are named in the mapping as Outer+Key with the full namespace; the root element has no assembly attribute, so the caller's assembly is resolved by NHibernate.",
    "varchar columns map to AnsiString and nvarchar columns (@Nationalized in the input) to string, so query parameters bind with the column's own type.",
    "Query files: one static class per query, named <query>Query, with the method named as the input's query. The HQL text is both a private constant in the C# file and the .hql file; the C# files use the implicit usings System.Collections.Generic for IEnumerable.",
    "Java queries referring to properties that do not exist (m.USER_ID, m.GROUP_ID, link.USER_ID, u-based join of USER_ID) are translated to the intended many-to-one path: m.user.id, m.group.id, link.user.id, link.user = u.",
    "count(m.USER_ID) is translated as count(m.user.id), which counts the same rows.",
    "Boolean literal true/false in HQL is assumed to be rendered by the MsSql dialect as bit values.",
    "The ad-hoc join with an on-clause in getChildRoles and getChildRolesFromParentIds assumes NHibernate's entity join support.",
    "The HQL keyword group after a dot (m.group.id) is assumed to parse as a property path.",
    "Empty collections passed to in-parameters (parentIds, ids, groupIds) are the caller's responsibility; NHibernate would emit an invalid IN () clause.",
    "CLIENT.NOT_BEFORE is mapped as a non-null int, as in the Java entity, although the column is nullable.",
    "CredentialEntity version uses NHibernate's version mapping on the nullable VERSION column with default 0.",
    "No native SQL is used, so no SqlQuery file is produced. The mapping is a single hbm.xml document named Keycloak.hbm.xml with schema={{schema}} on every class and collection table.",
    "Nullable reference properties are declared as nullable; non-null ones are initialised with null! so that the entity files compile under nullable reference types."
  ]
}
```