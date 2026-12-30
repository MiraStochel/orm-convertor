FILE: Entities.cs | CSharpEntity
```csharp
#nullable disable

using System;
using System.Collections.Generic;

namespace Shop;

public class ClientAttributeEntity
{
    public virtual ClientEntity Client { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class ClientEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual string ClientId { get; set; }
    public virtual bool Enabled { get; set; }
    public virtual bool AlwaysDisplayInConsole { get; set; }
    public virtual string Secret { get; set; }
    public virtual string RegistrationToken { get; set; }
    public virtual string ClientAuthenticatorType { get; set; }
    public virtual int NotBefore { get; set; }
    public virtual bool PublicClient { get; set; }
    public virtual string Protocol { get; set; }
    public virtual bool FrontchannelLogout { get; set; }
    public virtual bool FullScopeAllowed { get; set; }
    public virtual string RealmId { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual ISet<string> WebOrigins { get; set; }
    public virtual ISet<string> RedirectUris { get; set; }
    public virtual ICollection<ClientAttributeEntity> Attributes { get; set; }
    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; }
    public virtual bool SurrogateAuthRequired { get; set; }
    public virtual string RootUrl { get; set; }
    public virtual string BaseUrl { get; set; }
    public virtual string ManagementUrl { get; set; }
    public virtual bool BearerOnly { get; set; }
    public virtual bool ConsentRequired { get; set; }
    public virtual bool StandardFlowEnabled { get; set; }
    public virtual bool ImplicitFlowEnabled { get; set; }
    public virtual bool DirectAccessGrantsEnabled { get; set; }
    public virtual bool ServiceAccountsEnabled { get; set; }
    public virtual int NodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> ScopeMappingIds { get; set; }
}

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class ClientScopeClientMappingEntity
{
    public virtual string ClientScopeId { get; set; }
    public virtual string ClientId { get; set; }
    public virtual bool DefaultScope { get; set; }
}

public class ClientScopeEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; }
    public virtual string RealmId { get; set; }
    public virtual string Protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> Attributes { get; set; }
    public virtual ISet<string> ScopeMappingIds { get; set; }
}

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; }
    public virtual RoleEntity Role { get; set; }
}

public class CompositeRoleEntity
{
    public virtual RoleEntity ParentRole { get; set; }
    public virtual RoleEntity ChildRole { get; set; }
}

public class CredentialEntity
{
    public virtual string Id { get; set; }
    public virtual string Type { get; set; }
    public virtual string UserLabel { get; set; }
    public virtual long? CreatedDate { get; set; }
    public virtual UserEntity User { get; set; }
    public virtual string SecretData { get; set; }
    public virtual string CredentialData { get; set; }
    public virtual int Priority { get; set; }
    public virtual byte[] Salt { get; set; }
    public virtual int Version { get; set; }
}

public class FederatedIdentityEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string RealmId { get; set; }
    public virtual string IdentityProvider { get; set; }
    public virtual string UserId { get; set; }
    public virtual string UserName { get; set; }
    public virtual string Token { get; set; }
}

public class GroupAttributeEntity
{
    public virtual string Id { get; set; }
    public virtual GroupEntity Group { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class GroupEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual string ParentId { get; set; }
    public virtual string Realm { get; set; }
    public virtual int Type { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual string OrganizationId { get; set; }
    public virtual ICollection<GroupAttributeEntity> Attributes { get; set; }
}

public class GroupRoleMappingEntity
{
    public virtual GroupEntity Group { get; set; }
    public virtual string RoleId { get; set; }
}

public class ProtocolMapperEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Protocol { get; set; }
    public virtual string ProtocolMapper { get; set; }
    public virtual ClientEntity Client { get; set; }
    public virtual ClientScopeEntity ClientScope { get; set; }
}

public class RoleAttributeEntity
{
    public virtual string Id { get; set; }
    public virtual RoleEntity Role { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class RoleEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual string RealmId { get; set; }
    public virtual bool ClientRole { get; set; }
    public virtual string ClientId { get; set; }
    public virtual string ClientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> Attributes { get; set; }
}

public class UserAttributeEntity
{
    public virtual string Id { get; set; }
    public virtual UserEntity User { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
    public virtual byte[] LongValueHash { get; set; }
    public virtual byte[] LongValueHashLowerCase { get; set; }
    public virtual string LongValue { get; set; }
}

public class UserConsentClientScopeEntity
{
    public virtual UserConsentEntity UserConsent { get; set; }
    public virtual string ScopeId { get; set; }
    public virtual string Parameter { get; set; }
}

public class UserConsentEntity
{
    public virtual string Id { get; set; }
    public virtual UserEntity User { get; set; }
    public virtual string ClientId { get; set; }
    public virtual string ClientStorageProvider { get; set; }
    public virtual string ExternalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; }
    public virtual long? CreatedDate { get; set; }
    public virtual long? LastUpdatedDate { get; set; }
}

public class UserEntity
{
    public virtual string Id { get; set; }
    public virtual string Username { get; set; }
    public virtual string FirstName { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual string LastName { get; set; }
    public virtual string Email { get; set; }
    public virtual bool Enabled { get; set; }
    public virtual bool EmailVerified { get; set; }
    public virtual string EmailConstraint { get; set; }
    public virtual string RealmId { get; set; }
    public virtual ICollection<UserAttributeEntity> Attributes { get; set; }
    public virtual ICollection<UserRequiredActionEntity> RequiredActions { get; set; }
    public virtual ICollection<CredentialEntity> Credentials { get; set; }
    public virtual ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; }
    public virtual string FederationLink { get; set; }
    public virtual string ServiceAccountClientLink { get; set; }
    public virtual int NotBefore { get; set; }
}

public class UserGroupMembershipEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string GroupId { get; set; }
    public virtual string MembershipType { get; set; }
}

public class UserRequiredActionEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string Action { get; set; }
}

public class UserRoleMappingEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string RoleId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ClientId" column="CLIENT_ID"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="AlwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE"/>
    <property name="Secret" column="SECRET"/>
    <property name="RegistrationToken" column="REGISTRATION_TOKEN"/>
    <property name="ClientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <property name="PublicClient" column="PUBLIC_CLIENT"/>
    <property name="Protocol" column="PROTOCOL"/>
    <property name="FrontchannelLogout" column="FRONTCHANNEL_LOGOUT"/>
    <property name="FullScopeAllowed" column="FULL_SCOPE_ALLOWED"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="SurrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED"/>
    <property name="RootUrl" column="ROOT_URL"/>
    <property name="BaseUrl" column="BASE_URL"/>
    <property name="ManagementUrl" column="MANAGEMENT_URL"/>
    <property name="BearerOnly" column="BEARER_ONLY"/>
    <property name="ConsentRequired" column="CONSENT_REQUIRED"/>
    <property name="StandardFlowEnabled" column="STANDARD_FLOW_ENABLED"/>
    <property name="ImplicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED"/>
    <property name="DirectAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED"/>
    <property name="ServiceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED"/>
    <property name="NodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT"/>
    <set name="WebOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element type="String" column="VALUE"/>
    </set>
    <set name="RedirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element type="String" column="VALUE"/>
    </set>
    <set name="ScopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element type="String" column="ROLE_ID"/>
    </set>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
      <one-to-many class="Shop.ClientAttributeEntity"/>
    </bag>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
      <one-to-many class="Shop.ProtocolMapperEntity"/>
    </bag>
  </class>

  <class name="Shop.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Client" class="Shop.ClientEntity" column="CLIENT_ID"/>
      <key-property name="Name" column="NAME"/>
    </composite-id>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="Protocol" column="PROTOCOL"/>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_SCOPE_ID"/>
      <one-to-many class="Shop.ProtocolMapperEntity"/>
    </bag>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="SCOPE_ID"/>
      <one-to-many class="Shop.ClientScopeAttributeEntity"/>
    </bag>
    <set name="ScopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID"/>
      <element type="String" column="ROLE_ID"/>
    </set>
  </class>

  <class name="Shop.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="SCOPE_ID"/>
      <key-property name="Name" column="NAME"/>
    </composite-id>
    <property name="Value" column="VALUE" length="2048"/>
  </class>

  <class name="Shop.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="ClientScopeId" column="SCOPE_ID"/>
      <key-property name="ClientId" column="CLIENT_ID"/>
    </composite-id>
    <property name="DefaultScope" column="DEFAULT_SCOPE"/>
  </class>

  <class name="Shop.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="SCOPE_ID"/>
      <key-many-to-one name="Role" class="Shop.RoleEntity" column="ROLE_ID"/>
    </composite-id>
  </class>

  <class name="Shop.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ParentRole" class="Shop.RoleEntity" column="COMPOSITE"/>
      <key-many-to-one name="ChildRole" class="Shop.RoleEntity" column="CHILD_ROLE"/>
    </composite-id>
  </class>

  <class name="Shop.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Type" column="TYPE"/>
    <property name="UserLabel" column="USER_LABEL"/>
    <property name="CreatedDate" column="CREATED_DATE"/>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID" lazy="true"/>
    <property name="SecretData" column="SECRET_DATA"/>
    <property name="CredentialData" column="CREDENTIAL_DATA"/>
    <property name="Priority" column="PRIORITY"/>
    <property name="Salt" column="SALT" type="Binary"/>
    <version name="Version" column="VERSION"/>
  </class>

  <class name="Shop.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="IdentityProvider" column="IDENTITY_PROVIDER"/>
    </composite-id>
    <property name="RealmId" column="REALM_ID"/>
    <property name="UserId" column="FEDERATED_USER_ID"/>
    <property name="UserName" column="FEDERATED_USERNAME"/>
    <property name="Token" column="TOKEN"/>
  </class>

  <class name="Shop.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ParentId" column="PARENT_GROUP"/>
    <property name="Realm" column="REALM_ID"/>
    <property name="Type" column="TYPE"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="OrganizationId" column="ORG_ID"/>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="GROUP_ID"/>
      <one-to-many class="Shop.GroupAttributeEntity"/>
    </bag>
  </class>

  <class name="Shop.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Group" class="Shop.GroupEntity" column="GROUP_ID" lazy="true"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Group" class="Shop.GroupEntity" column="GROUP_ID"/>
      <key-property name="RoleId" column="ROLE_ID"/>
    </composite-id>
  </class>

  <class name="Shop.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Protocol" column="PROTOCOL"/>
    <property name="ProtocolMapper" column="PROTOCOL_MAPPER_NAME"/>
    <many-to-one name="Client" class="Shop.ClientEntity" column="CLIENT_ID" lazy="true"/>
    <many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="true"/>
  </class>

  <class name="Shop.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="ClientRole" column="CLIENT_ROLE"/>
    <property name="ClientId" column="CLIENT"/>
    <property name="ClientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" length="36"/>
    <bag name="Attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="ROLE_ID"/>
      <one-to-many class="Shop.RoleAttributeEntity"/>
    </bag>
  </class>

  <class name="Shop.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Role" class="Shop.RoleEntity" column="ROLE_ID" lazy="true"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Username" column="USERNAME"/>
    <property name="FirstName" column="FIRST_NAME"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="LastName" column="LAST_NAME"/>
    <property name="Email" column="EMAIL"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="EmailVerified" column="EMAIL_VERIFIED"/>
    <property name="EmailConstraint" column="EMAIL_CONSTRAINT"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="FederationLink" column="FEDERATION_LINK"/>
    <property name="ServiceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <bag name="Attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.UserAttributeEntity"/>
    </bag>
    <bag name="RequiredActions" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.UserRequiredActionEntity"/>
    </bag>
    <bag name="Credentials" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.CredentialEntity"/>
    </bag>
    <bag name="FederatedIdentities" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.FederatedIdentityEntity"/>
    </bag>
  </class>

  <class name="Shop.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID" lazy="true"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
    <property name="LongValueHash" column="LONG_VALUE_HASH" type="Binary"/>
    <property name="LongValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary"/>
    <property name="LongValue" column="LONG_VALUE"/>
  </class>

  <class name="Shop.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID" lazy="true"/>
    <property name="ClientId" column="CLIENT_ID"/>
    <property name="ClientStorageProvider" column="CLIENT_STORAGE_PROVIDER"/>
    <property name="ExternalClientId" column="EXTERNAL_CLIENT_ID"/>
    <property name="CreatedDate" column="CREATED_DATE"/>
    <property name="LastUpdatedDate" column="LAST_UPDATED_DATE"/>
    <bag name="GrantedClientScopes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID"/>
      <one-to-many class="Shop.UserConsentClientScopeEntity"/>
    </bag>
  </class>

  <class name="Shop.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="UserConsent" class="Shop.UserConsentEntity" column="USER_CONSENT_ID"/>
      <key-property name="ScopeId" column="SCOPE_ID"/>
      <key-property name="Parameter" column="PARAMETER"/>
    </composite-id>
  </class>

  <class name="Shop.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="Action" column="REQUIRED_ACTION"/>
    </composite-id>
  </class>

  <class name="Shop.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="RoleId" column="ROLE_ID"/>
    </composite-id>
  </class>

  <class name="Shop.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="GroupId" column="GROUP_ID"/>
    </composite-id>
    <property name="MembershipType" column="MEMBERSHIP_TYPE"/>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        const string hql = "select client from Shop.ClientEntity client where client.Id = :id and client.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```
select client from Shop.ClientEntity client where client.Id = :id and client.RealmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        const string hql = "select client.Id from Shop.ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```
select client.Id from Shop.ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client.Id from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```
select client.Id from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```
select client from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        const string hql = "select scope.Id from Shop.ClientScopeEntity scope where scope.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```
select scope.Id from Shop.ClientScopeEntity scope where scope.RealmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        const string hql = "select S from Shop.ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```
select S from Shop.ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        const string hql = "select m.ClientScopeId from Shop.ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```
select m.ClientScopeId from Shop.ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class CredentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        const string hql = "select cred from Shop.CredentialEntity cred where exists (select u from Shop.UserEntity u where u.Id = cred.User.Id and u.Id = :userId) order by cred.Priority";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from Shop.CredentialEntity cred where exists (select u from Shop.UserEntity u where u.Id = cred.User.Id and u.Id = :userId) order by cred.Priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        const string hql = "select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```
select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        const string hql = "select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```
select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        const string hql = "select u from Shop.UserEntity u where exists (select link from Shop.FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from Shop.UserEntity u where exists (select link from Shop.FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        const string hql = "select attr from Shop.GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```
select attr from Shop.GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        const string hql = "select u.Id from Shop.GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
select u.Id from Shop.GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IList<string> parentIds)
    {
        const string hql = "select g.Id from Shop.GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in :parentIds";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds.ToList());
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```
select g.Id from Shop.GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in :parentIds
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GroupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        const string hql = "select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```
select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        const string hql = "select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```
select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        const string hql = "select m.RoleId from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```
select m.RoleId from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientId = :client order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientId = :client order by role.Name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.ClientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.ClientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        const string hql = "select role from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientId = :client and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientId = :client and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IList<string> ids)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.RealmId = :realm and role.Id in :ids order by role.Name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids.ToList());
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.RealmId = :realm and role.Id in :ids order by role.Name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IList<string> ids)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(:search) and role.Id in :ids order by role.Name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", "%" + search + "%")
            .SetParameterList("ids", ids.ToList());
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(:search) and role.Id in :ids order by role.Name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        const string hql = "select r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId";
        return session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IList<string> parentRoleIds)
    {
        const string hql = "select distinct r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in :parentRoleIds";
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds.ToList());
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in :parentRoleIds
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        const string hql = "select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```
select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        const string hql = "select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```
select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        const string hql = "select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.Username = :username and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```
select u from Shop.UserEntity u where u.Username = :username and u.RealmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.Email = :email and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```
select u from Shop.UserEntity u where u.Email = :email and u.RealmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.LastName = :lastName and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```
select u from Shop.UserEntity u where u.LastName = :lastName and u.RealmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```
select u from Shop.UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```
select u from Shop.UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        const string hql = "select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```
select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        const string hql = "select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        const string hql = "select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```
select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        const string hql = "select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```
select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IList<string> groupIds)
    {
        const string hql = "select count(m.User.Id) from Shop.UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in :groupIds";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds.ToList());
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.User.Id) from Shop.UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in :groupIds
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        const string hql = "select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```
select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        const string hql = "select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```
select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        const string hql = "select m.RoleId from Shop.UserRoleMappingEntity m where m.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```
select m.RoleId from Shop.UserRoleMappingEntity m where m.User.Id = :userId
```

REPORT:

```json
{
  "model": "Qwen (Alibaba); the model version is not disclosed to me in this conversation, so I cannot name it.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: every entity class and every query class is placed in the file-scoped namespace 'Shop', as the answer form shows; the Java package org.keycloak.models.jpa.entities is not used. Class names, query names and parameter names are kept from the input; property names are the Java ones in C# PascalCase (clientId -> ClientId, realmId -> RealmId, alwaysDisplayInConsole -> AlwaysDisplayInConsole, ...).",
    "All 22 entity classes are written into one CSharpEntity file (Entities.cs), with public virtual properties and no attributes. The nested @IdClass 'Key' classes and the non-mapping Java logic (equals/hashCode, @PrePersist/@PreUpdate timestamp filling, Optional-returning getters, MembershipType enum conversion, UserAttributeEntity long-value hashing, ClientEntity.setRealmId/setClientId side effects) are dropped, since they do not affect which rows a query reads.",
    "The mapping document has no assembly attribute; class names are written fully qualified ('Shop.ClientEntity') and the HQL refers to entities by the same names, so no short-name or assembly resolution is needed.",
    "Composite identifiers (@IdClass) are mapped with <composite-id> containing <key-many-to-one> for the association parts and <key-property> for the scalar parts, with no separate key class and no name attribute - NHibernate builds an anonymous composite identifier for that.",
    "The 'not-null' attribute is not declared on <key-many-to-one> in NHibernate's hbm.xsd (this was the only validation error reported), so every not-null attribute was removed from the document, including the ones on <many-to-one> (they are the default anyway and change no query result). For the same reason of caution the 'length' attribute was dropped from every <key-property>; column length only matters for schema generation and inserts, not for reading rows.",
    "The byte[] properties (CREDENTIAL.SALT, USER_ATTRIBUTE.LONG_VALUE_HASH, USER_ATTRIBUTE.LONG_VALUE_HASH_LOWER_CASE) are mapped with an explicit type=\"Binary\" (NHibernate's registered binary basic type for byte[]) rather than relying on automatic type guessing, so that the mapping binds without depending on inference from the CLR type. They read the same bytes from the same columns.",
    "cascade={REMOVE} with orphanRemoval=true is mapped as cascade=\"all-delete-orphan\"; cascade={REMOVE} with orphanRemoval=false (UserEntity.attributes, RoleEntity.attributes) as cascade=\"delete\". @Fetch(FetchMode.SELECT)/@BatchSize(20) are mapped as batch-size=\"20\"; NHibernate collections are lazy by default, so no extra lazy attribute was needed on associations.",
    "@Nationalized columns (nvarchar) are mapped as plain String properties: NHibernate's StringType binds as nvarchar on SQL Server, and varchar/nvarchar comparisons under collation SQL_Latin1_General_CP1_CI_AS return the same rows.",
    "The element collections (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING) are mapped as <set> with a schema attribute; no translated query reads them, so even a differing treatment of the collection schema would not change any query result.",
    "credentialByUser: the source subquery 'exists (select u from UserEntity u where cred.user = u and u.id = :userId)' is written as 'u.Id = cred.User.Id and u.Id = :userId' (identifier comparison instead of entity comparison). USER_ID has a foreign key to USER_ENTITY, so the row set is identical.",
    "getRoleIdsByNameContainingFromIdList: the '%'+'%'+search pattern is built in C# ('%' + search + '%') and the HQL keeps 'lower(role.Name) like lower(:search)', which is equivalent to the source's lower(concat('%',:search,'%')).",
    "getChildRoles / getChildRolesFromParentIds: the source 'join CompositeRoleEntity c on r.id = c.childRole.id' is not valid HQL, so it is written as a theta-style join ('from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and ...'), keeping the duplicate rows of getChildRoles (no distinct) and 'select distinct' for getChildRolesFromParentIds.",
    "Collection-valued query parameters (parentIds, ids, parentRoleIds, groupIds) are declared as IList<string> and bound with SetParameterList after ToList(); the other parameters keep the source names (search, client, realm, userId, groupId, roleId, name, value, longValueHash, ...).",
    "UserConsentClientScopeEntity.Parameter, UserGroupMembershipEntity.MembershipType and UserAttributeEntity.Value/LongValue are mapped as the raw columns (string) without the Java-side conventions ('#N A#' sentinel, enum conversion, long-value fallback and hashing); the rows read from the database are the same.",
    "Nothing is created, altered or dropped: no DDL and no schema generation. Every table and every collection table carries schema '{{schema}}'. No table or column name used is a T-SQL reserved word, so hbm2ddl.keywords=none is harmless."
  ]
}
```