Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for MyBatis 3.5.19. Translate it into NHibernate 5.7.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless NHibernate requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one) whose mapped properties are `public virtual`, with no attributes.
- **Mapping documents**, role `XML`: `hbm.xml` documents (`<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" …>`), one per entity class or one for all of them, the file name ending in `.hbm.xml`. The root element carries no `assembly` attribute: the caller's build supplies the name of its own assembly, and a name written into the document is replaced by it.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using NHibernate;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQuery MethodName(ISession session, …)`, which returns `session.CreateQuery(hql)` with every parameter set and does not list it; beside it the HQL text alone as a file of role `HqlQuery` (`MethodName.hql`). Where you write the query with NHibernate's LINQ provider instead, the method is `public static IQueryable<TEntity> MethodName(ISession session, …)` over `session.Query<TEntity>()` (`using NHibernate.Linq;`), the role of the file is `CSharpLinqQuery`, and there is no HQL file. The caller compiles the file as it is, together with the entity files, in a project that references NHibernate and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- Where you write a query as native SQL (`session.CreateSQLQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `NHibernate` of the version named above with its dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity`, `CSharpQuery` and `CSharpLinqQuery`, `.xml` for `XML`, `.hql` for `HqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no session factory, no configuration, no connection string.

## How the query is called

Each query method takes the open session (`ISession session`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation, runs every query below and compares its rows with the rows the source query returns over the same data.

- `GetAccountByUsername`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `username` (a string). It reads every row of the result by these fields, in this order: `username`, `email`, `firstName`, `lastName`, `status`, `address1`, `address2`, `city`, `state`, `zip`, `country`, `phone`, `languagePreference`, `favouriteCategoryId`, `listOption`, `bannerOption`, `bannerName`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetAccountByUsernameAndPassword`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `username` (a string) and `password` (a string). It reads every row of the result by these fields, in this order: `username`, `email`, `firstName`, `lastName`, `status`, `address1`, `address2`, `city`, `state`, `zip`, `country`, `phone`, `languagePreference`, `favouriteCategoryId`, `listOption`, `bannerOption`, `bannerName`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetCategory`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `categoryId` (a string). It reads every row of the result by these fields, in this order: `categoryId`, `name`, `description`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetCategoryList`: The caller passes the open session (`ISession session`) and no other argument. It reads every row of the result by these fields, in this order: `categoryId`, `name`, `description`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetItemListByProduct`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `productId` (a string). It reads every row of the result by these fields, in this order: `itemId`, `listPrice`, `unitCost`, `supplierId`, `status`, `attribute1`, `attribute2`, `attribute3`, `attribute4`, `attribute5`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetItem`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `itemId` (a string). It reads every row of the result by these fields, in this order: `itemId`, `listPrice`, `unitCost`, `supplierId`, `status`, `attribute1`, `attribute2`, `attribute3`, `attribute4`, `attribute5`, `quantity`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetInventoryQuantity`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `itemId` (a string). It reads every row of the result by these fields, in this order: `value`. The query returns a projection: in HQL the `select` clause lists these fields in this order and each row comes back as an array of them; in the LINQ form each element is an object whose members carry these names. The order of the rows is not compared.
- `GetLineItemsByOrderId`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `orderId` (an integer). It reads every row of the result by these fields, in this order: `orderId`, `lineNumber`, `itemId`, `quantity`, `unitPrice`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetOrder`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `orderId` (an integer). It reads every row of the result by these fields, in this order: `billAddress1`, `billAddress2`, `billCity`, `billCountry`, `billState`, `billToFirstName`, `billToLastName`, `billZip`, `shipAddress1`, `shipAddress2`, `shipCity`, `shipCountry`, `shipState`, `shipToFirstName`, `shipToLastName`, `shipZip`, `cardType`, `courier`, `creditCard`, `expiryDate`, `locale`, `orderDate`, `orderId`, `totalPrice`, `username`, `status`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetOrdersByUsername`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `username` (a string). It reads every row of the result by these fields, in this order: `billAddress1`, `billAddress2`, `billCity`, `billCountry`, `billState`, `billToFirstName`, `billToLastName`, `billZip`, `shipAddress1`, `shipAddress2`, `shipCity`, `shipCountry`, `shipState`, `shipToFirstName`, `shipToLastName`, `shipZip`, `cardType`, `courier`, `creditCard`, `expiryDate`, `locale`, `orderDate`, `orderId`, `totalPrice`, `username`, `status`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is compared.
- `GetProduct`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `productId` (a string). It reads every row of the result by these fields, in this order: `productId`, `name`, `description`, `categoryId`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `GetProductListByCategory`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `categoryId` (a string). It reads every row of the result by these fields, in this order: `productId`, `name`, `description`, `categoryId`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.
- `SearchProductList`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `keywords` (a string). It reads every row of the result by these fields, in this order: `productId`, `name`, `description`, `categoryId`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The session factory is built from the mapping documents of the answer alone, with these properties: `dialect` = `NHibernate.Dialect.MsSql2012Dialect`, `connection.driver_class` = `NHibernate.Driver.MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` = `none`. Every other property has its default.
- With `hbm2ddl.keywords` = `none`, NHibernate does not quote reserved words by itself.
- The caller sets no `default_schema` and registers no naming strategy, no user type, no filter, no custom function and no LINQ generator. The flush mode is `Auto`.

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
--
--    Copyright 2010-2026 the original author or authors.
--
--    Licensed under the Apache License, Version 2.0 (the "License");
--    you may not use this file except in compliance with the License.
--    You may obtain a copy of the License at
--
--       https://www.apache.org/licenses/LICENSE-2.0
--
--    Unless required by applicable law or agreed to in writing, software
--    distributed under the License is distributed on an "AS IS" BASIS,
--    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
--    See the License for the specific language governing permissions and
--    limitations under the License.
--
-- This file was modified from its original.

create table [{{schema}}].supplier (
    suppid int not null,
    name varchar(80) null,
    status varchar(2) not null,
    addr1 varchar(80) null,
    addr2 varchar(80) null,
    city varchar(80) null,
    state varchar(80) null,
    zip varchar(5) null,
    phone varchar(80) null,
    constraint pk_supplier primary key (suppid)
);

create table [{{schema}}].signon (
    username varchar(25) not null,
    password varchar(25)  not null,
    constraint pk_signon primary key (username)
);

create table [{{schema}}].account (
    userid varchar(80) not null,
    email varchar(80) not null,
    firstname varchar(80) not null,
    lastname varchar(80) not null,
    status varchar(2)  null,
    addr1 varchar(80) not null,
    addr2 varchar(40) null,
    city varchar(80) not  null,
    state varchar(80) not null,
    zip varchar(20) not null,
    country varchar(20) not null,
    phone varchar(80) not null,
    constraint pk_account primary key (userid)
);

create table [{{schema}}].profile (
    userid varchar(80) not null,
    langpref varchar(80) not null,
    favcategory varchar(30),
    mylistopt int,
    banneropt int,
    constraint pk_profile primary key (userid)
);

create table [{{schema}}].bannerdata (
    favcategory varchar(80) not null,
    bannername varchar(255)  null,
    constraint pk_bannerdata primary key (favcategory)
);

create table [{{schema}}].orders (
      orderid int not null,
      userid varchar(80) not null,
      orderdate date not null,
      shipaddr1 varchar(80) not null,
      shipaddr2 varchar(80) null,
      shipcity varchar(80) not null,
      shipstate varchar(80) not null,
      shipzip varchar(20) not null,
      shipcountry varchar(20) not null,
      billaddr1 varchar(80) not null,
      billaddr2 varchar(80)  null,
      billcity varchar(80) not null,
      billstate varchar(80) not null,
      billzip varchar(20) not null,
      billcountry varchar(20) not null,
      courier varchar(80) not null,
      totalprice decimal(10,2) not null,
      billtofirstname varchar(80) not null,
      billtolastname varchar(80) not null,
      shiptofirstname varchar(80) not null,
      shiptolastname varchar(80) not null,
      creditcard varchar(80) not null,
      exprdate varchar(7) not null,
      cardtype varchar(80) not null,
      locale varchar(80) not null,
      constraint pk_orders primary key (orderid)
);

create table [{{schema}}].orderstatus (
      orderid int not null,
      linenum int not null,
      [timestamp] date not null,
      status varchar(2) not null,
      constraint pk_orderstatus primary key (orderid, linenum)
);

create table [{{schema}}].lineitem (
      orderid int not null,
      linenum int not null,
      itemid varchar(10) not null,
      quantity int not null,
      unitprice decimal(10,2) not null,
      constraint pk_lineitem primary key (orderid, linenum)
);

create table [{{schema}}].category (
	catid varchar(10) not null,
	name varchar(80) null,
	descn varchar(255) null,
	constraint pk_category primary key (catid)
);

create table [{{schema}}].product (
    productid varchar(10) not null,
    category varchar(10) not null,
    name varchar(80) null,
    descn varchar(255) null,
    constraint pk_product primary key (productid),
        constraint fk_product_1 foreign key (category)
        references [{{schema}}].category (catid)
);

create table [{{schema}}].item (
    itemid varchar(10) not null,
    productid varchar(10) not null,
    listprice decimal(10,2) null,
    unitcost decimal(10,2) null,
    supplier int null,
    status varchar(2) null,
    attr1 varchar(80) null,
    attr2 varchar(80) null,
    attr3 varchar(80) null,
    attr4 varchar(80) null,
    attr5 varchar(80) null,
    constraint pk_item primary key (itemid),
        constraint fk_item_1 foreign key (productid)
        references [{{schema}}].product (productid),
        constraint fk_item_2 foreign key (supplier)
        references [{{schema}}].supplier (suppid)
);

create table [{{schema}}].inventory (
    itemid varchar(10) not null,
    qty int not null,
    constraint pk_inventory primary key (itemid)
);

CREATE TABLE [{{schema}}].sequence
(
    name               varchar(30)  not null,
    nextid             int          not null,
    constraint pk_sequence primary key (name)
);
```

## The input

FILE: Account.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.domain;

import java.io.Serializable;

/**
 * The Class Account.
 */
public class Account implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8751282105532159742L;

  /** The username. */
  private String username;
  /** The password. */
  private String password;
  /** The email. */
  private String email;
  /** The first name. */
  private String firstName;
  /** The last name. */
  private String lastName;
  /** The status. */
  private String status;
  /** The address1. */
  private String address1;
  /** The address2. */
  private String address2;
  /** The city. */
  private String city;
  /** The state. */
  private String state;
  /** The zip. */
  private String zip;
  /** The country. */
  private String country;
  /** The phone. */
  private String phone;
  /** The favourite category id. */
  private String favouriteCategoryId;
  /** The language preference. */
  private String languagePreference;
  /** The list option. */
  private boolean listOption;
  /** The banner option. */
  private boolean bannerOption;
  /** The banner name. */
  private String bannerName;

  /**
   * Gets the username.
   *
   * @return the username
   */
  public String getUsername() {
    return username;
  }

  /**
   * Sets the username.
   *
   * @param username
   *          the username
   */
  public void setUsername(String username) {
    this.username = username;
  }

  /**
   * Gets the password.
   *
   * @return the password
   */
  public String getPassword() {
    return password;
  }

  /**
   * Sets the password.
   *
   * @param password
   *          the password
   */
  public void setPassword(String password) {
    this.password = password;
  }

  /**
   * Gets the email.
   *
   * @return the email
   */
  public String getEmail() {
    return email;
  }

  /**
   * Sets the email.
   *
   * @param email
   *          the email
   */
  public void setEmail(String email) {
    this.email = email;
  }

  /**
   * Gets the first name.
   *
   * @return the first name
   */
  public String getFirstName() {
    return firstName;
  }

  /**
   * Sets the first name.
   *
   * @param firstName
   *          the first name
   */
  public void setFirstName(String firstName) {
    this.firstName = firstName;
  }

  /**
   * Gets the last name.
   *
   * @return the last name
   */
  public String getLastName() {
    return lastName;
  }

  /**
   * Sets the last name.
   *
   * @param lastName
   *          the last name
   */
  public void setLastName(String lastName) {
    this.lastName = lastName;
  }

  /**
   * Gets the status.
   *
   * @return the status
   */
  public String getStatus() {
    return status;
  }

  /**
   * Sets the status.
   *
   * @param status
   *          the status
   */
  public void setStatus(String status) {
    this.status = status;
  }

  /**
   * Gets the address1.
   *
   * @return the address1
   */
  public String getAddress1() {
    return address1;
  }

  /**
   * Sets the address1.
   *
   * @param address1
   *          the address1
   */
  public void setAddress1(String address1) {
    this.address1 = address1;
  }

  /**
   * Gets the address2.
   *
   * @return the address2
   */
  public String getAddress2() {
    return address2;
  }

  /**
   * Sets the address2.
   *
   * @param address2
   *          the address2
   */
  public void setAddress2(String address2) {
    this.address2 = address2;
  }

  /**
   * Gets the city.
   *
   * @return the city
   */
  public String getCity() {
    return city;
  }

  /**
   * Sets the city.
   *
   * @param city
   *          the city
   */
  public void setCity(String city) {
    this.city = city;
  }

  /**
   * Gets the state.
   *
   * @return the state
   */
  public String getState() {
    return state;
  }

  /**
   * Sets the state.
   *
   * @param state
   *          the state
   */
  public void setState(String state) {
    this.state = state;
  }

  /**
   * Gets the zip.
   *
   * @return the zip
   */
  public String getZip() {
    return zip;
  }

  /**
   * Sets the zip.
   *
   * @param zip
   *          the zip
   */
  public void setZip(String zip) {
    this.zip = zip;
  }

  /**
   * Gets the country.
   *
   * @return the country
   */
  public String getCountry() {
    return country;
  }

  /**
   * Sets the country.
   *
   * @param country
   *          the country
   */
  public void setCountry(String country) {
    this.country = country;
  }

  /**
   * Gets the phone.
   *
   * @return the phone
   */
  public String getPhone() {
    return phone;
  }

  /**
   * Sets the phone.
   *
   * @param phone
   *          the phone
   */
  public void setPhone(String phone) {
    this.phone = phone;
  }

  /**
   * Gets the favourite category id.
   *
   * @return the favourite category id
   */
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  /**
   * Sets the favourite category id.
   *
   * @param favouriteCategoryId
   *          the favourite category id
   */
  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  /**
   * Gets the language preference.
   *
   * @return the language preference
   */
  public String getLanguagePreference() {
    return languagePreference;
  }

  /**
   * Sets the language preference.
   *
   * @param languagePreference
   *          the language preference
   */
  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  /**
   * Checks if is list option.
   *
   * @return true, if successful
   */
  public boolean isListOption() {
    return listOption;
  }

  /**
   * Sets the list option.
   *
   * @param listOption
   *          the list option
   */
  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  /**
   * Checks if is banner option.
   *
   * @return true, if successful
   */
  public boolean isBannerOption() {
    return bannerOption;
  }

  /**
   * Sets the banner option.
   *
   * @param bannerOption
   *          the banner option
   */
  public void setBannerOption(boolean bannerOption) {
    this.bannerOption = bannerOption;
  }

  /**
   * Gets the banner name.
   *
   * @return the banner name
   */
  public String getBannerName() {
    return bannerName;
  }

  /**
   * Sets the banner name.
   *
   * @param bannerName
   *          the banner name
   */
  public void setBannerName(String bannerName) {
    this.bannerName = bannerName;
  }

}
```

FILE: Category.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.domain;

import java.io.Serializable;

/**
 * The Class Category.
 */
public class Category implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 3992469837058393712L;

  /** The category id. */
  private String categoryId;
  /** The name. */
  private String name;
  /** The description. */
  private String description;

  /**
   * Gets the category id.
   *
   * @return the category id
   */
  public String getCategoryId() {
    return categoryId;
  }

  /**
   * Sets the category id.
   *
   * @param categoryId
   *          the category id
   */
  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId.trim();
  }

  /**
   * Gets the name.
   *
   * @return the name
   */
  public String getName() {
    return name;
  }

  /**
   * Sets the name.
   *
   * @param name
   *          the name
   */
  public void setName(String name) {
    this.name = name;
  }

  /**
   * Gets the description.
   *
   * @return the description
   */
  public String getDescription() {
    return description;
  }

  /**
   * Sets the description.
   *
   * @param description
   *          the description
   */
  public void setDescription(String description) {
    this.description = description;
  }

  @Override
  public String toString() {
    return getCategoryId();
  }

}
```

FILE: Item.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item.
 */
public class Item implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -2159121673445254631L;

  /** The item id. */
  private String itemId;
  /** The list price. */
  private BigDecimal listPrice;
  /** The unit cost. */
  private BigDecimal unitCost;
  /** The supplier id. */
  private int supplierId;
  /** The status. */
  private String status;
  /** The attribute1. */
  private String attribute1;
  /** The attribute2. */
  private String attribute2;
  /** The attribute3. */
  private String attribute3;
  /** The attribute4. */
  private String attribute4;
  /** The attribute5. */
  private String attribute5;
  /** The product. */
  private Product product;
  /** The quantity. */
  private int quantity;

  /**
   * Gets the item id.
   *
   * @return the item id
   */
  public String getItemId() {
    return itemId;
  }

  /**
   * Sets the item id.
   *
   * @param itemId
   *          the item id
   */
  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  /**
   * Gets the quantity.
   *
   * @return the quantity
   */
  public int getQuantity() {
    return quantity;
  }

  /**
   * Sets the quantity.
   *
   * @param quantity
   *          the quantity
   */
  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  /**
   * Gets the product.
   *
   * @return the product
   */
  public Product getProduct() {
    return product;
  }

  /**
   * Sets the product.
   *
   * @param product
   *          the product
   */
  public void setProduct(Product product) {
    this.product = product;
  }

  /**
   * Gets the supplier id.
   *
   * @return the supplier id
   */
  public int getSupplierId() {
    return supplierId;
  }

  /**
   * Sets the supplier id.
   *
   * @param supplierId
   *          the supplier id
   */
  public void setSupplierId(int supplierId) {
    this.supplierId = supplierId;
  }

  /**
   * Gets the list price.
   *
   * @return the list price
   */
  public BigDecimal getListPrice() {
    return listPrice;
  }

  /**
   * Sets the list price.
   *
   * @param listPrice
   *          the list price
   */
  public void setListPrice(BigDecimal listPrice) {
    this.listPrice = listPrice;
  }

  /**
   * Gets the unit cost.
   *
   * @return the unit cost
   */
  public BigDecimal getUnitCost() {
    return unitCost;
  }

  /**
   * Sets the unit cost.
   *
   * @param unitCost
   *          the unit cost
   */
  public void setUnitCost(BigDecimal unitCost) {
    this.unitCost = unitCost;
  }

  /**
   * Gets the status.
   *
   * @return the status
   */
  public String getStatus() {
    return status;
  }

  /**
   * Sets the status.
   *
   * @param status
   *          the status
   */
  public void setStatus(String status) {
    this.status = status;
  }

  /**
   * Gets the attribute1.
   *
   * @return the attribute1
   */
  public String getAttribute1() {
    return attribute1;
  }

  /**
   * Sets the attribute1.
   *
   * @param attribute1
   *          the attribute1
   */
  public void setAttribute1(String attribute1) {
    this.attribute1 = attribute1;
  }

  /**
   * Gets the attribute2.
   *
   * @return the attribute2
   */
  public String getAttribute2() {
    return attribute2;
  }

  /**
   * Sets the attribute2.
   *
   * @param attribute2
   *          the attribute2
   */
  public void setAttribute2(String attribute2) {
    this.attribute2 = attribute2;
  }

  /**
   * Gets the attribute3.
   *
   * @return the attribute3
   */
  public String getAttribute3() {
    return attribute3;
  }

  /**
   * Sets the attribute3.
   *
   * @param attribute3
   *          the attribute3
   */
  public void setAttribute3(String attribute3) {
    this.attribute3 = attribute3;
  }

  /**
   * Gets the attribute4.
   *
   * @return the attribute4
   */
  public String getAttribute4() {
    return attribute4;
  }

  /**
   * Sets the attribute4.
   *
   * @param attribute4
   *          the attribute4
   */
  public void setAttribute4(String attribute4) {
    this.attribute4 = attribute4;
  }

  /**
   * Gets the attribute5.
   *
   * @return the attribute5
   */
  public String getAttribute5() {
    return attribute5;
  }

  /**
   * Sets the attribute5.
   *
   * @param attribute5
   *          the attribute5
   */
  public void setAttribute5(String attribute5) {
    this.attribute5 = attribute5;
  }

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
  }

}
```

FILE: LineItem.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Optional;

/**
 * The Class LineItem.
 */
public class LineItem implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6804536240033522156L;

  /** The order id. */
  private int orderId;
  /** The line number. */
  private int lineNumber;
  /** The quantity. */
  private int quantity;
  /** The item id. */
  private String itemId;
  /** The unit price. */
  private BigDecimal unitPrice;
  /** The item. */
  private Item item;
  /** The total. */
  private BigDecimal total;

  /**
   * Instantiates a new line item.
   */
  public LineItem() {
  }

  /**
   * Instantiates a new line item.
   *
   * @param lineNumber
   *          the line number
   * @param cartItem
   *          the cart item
   */
  public LineItem(int lineNumber, CartItem cartItem) {
    this.lineNumber = lineNumber;
    this.quantity = cartItem.getQuantity();
    this.itemId = cartItem.getItem().getItemId();
    this.unitPrice = cartItem.getItem().getListPrice();
    this.item = cartItem.getItem();
    calculateTotal();
  }

  /**
   * Gets the order id.
   *
   * @return the order id
   */
  public int getOrderId() {
    return orderId;
  }

  /**
   * Sets the order id.
   *
   * @param orderId
   *          the order id
   */
  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  /**
   * Gets the line number.
   *
   * @return the line number
   */
  public int getLineNumber() {
    return lineNumber;
  }

  /**
   * Sets the line number.
   *
   * @param lineNumber
   *          the line number
   */
  public void setLineNumber(int lineNumber) {
    this.lineNumber = lineNumber;
  }

  /**
   * Gets the item id.
   *
   * @return the item id
   */
  public String getItemId() {
    return itemId;
  }

  /**
   * Sets the item id.
   *
   * @param itemId
   *          the item id
   */
  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  /**
   * Gets the unit price.
   *
   * @return the unit price
   */
  public BigDecimal getUnitPrice() {
    return unitPrice;
  }

  /**
   * Sets the unit price.
   *
   * @param unitprice
   *          the unitprice
   */
  public void setUnitPrice(BigDecimal unitprice) {
    this.unitPrice = unitprice;
  }

  /**
   * Gets the total.
   *
   * @return the total
   */
  public BigDecimal getTotal() {
    return total;
  }

  /**
   * Gets the item.
   *
   * @return the item
   */
  public Item getItem() {
    return item;
  }

  /**
   * Sets the item.
   *
   * @param item
   *          the item
   */
  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

  /**
   * Gets the quantity.
   *
   * @return the quantity
   */
  public int getQuantity() {
    return quantity;
  }

  /**
   * Sets the quantity.
   *
   * @param quantity
   *          the quantity
   */
  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  /**
   * Calculate total.
   */
  private void calculateTotal() {
    total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(quantity)))
        .orElse(null);
  }

}
```

FILE: Order.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

/**
 * The Class Order.
 */
public class Order implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6321792448424424931L;

  /** The order id. */
  private int orderId;
  /** The username. */
  private String username;
  /** The order date. */
  private LocalDateTime orderDate;
  /** The ship address1. */
  private String shipAddress1;
  /** The ship address2. */
  private String shipAddress2;
  /** The ship city. */
  private String shipCity;
  /** The ship state. */
  private String shipState;
  /** The ship zip. */
  private String shipZip;
  /** The ship country. */
  private String shipCountry;
  /** The bill address1. */
  private String billAddress1;
  /** The bill address2. */
  private String billAddress2;
  /** The bill city. */
  private String billCity;
  /** The bill state. */
  private String billState;
  /** The bill zip. */
  private String billZip;
  /** The bill country. */
  private String billCountry;
  /** The courier. */
  private String courier;
  /** The total price. */
  private BigDecimal totalPrice;
  /** The bill to first name. */
  private String billToFirstName;
  /** The bill to last name. */
  private String billToLastName;
  /** The ship to first name. */
  private String shipToFirstName;
  /** The ship to last name. */
  private String shipToLastName;
  /** The credit card. */
  private String creditCard;
  /** The expiry date. */
  private String expiryDate;
  /** The card type. */
  private String cardType;
  /** The locale. */
  private String locale;
  /** The status. */
  private String status;
  /** The line items. */
  private List<LineItem> lineItems = new ArrayList<>();

  /**
   * Gets the order id.
   *
   * @return the order id
   */
  public int getOrderId() {
    return orderId;
  }

  /**
   * Sets the order id.
   *
   * @param orderId
   *          the order id
   */
  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  /**
   * Gets the username.
   *
   * @return the username
   */
  public String getUsername() {
    return username;
  }

  /**
   * Sets the username.
   *
   * @param username
   *          the username
   */
  public void setUsername(String username) {
    this.username = username;
  }

  /**
   * Gets the order date.
   *
   * @return the order date
   */
  public LocalDateTime getOrderDate() {
    return orderDate;
  }

  /**
   * Sets the order date.
   *
   * @param orderDate
   *          the order date
   */
  public void setOrderDate(LocalDateTime orderDate) {
    this.orderDate = orderDate;
  }

  /**
   * Gets the ship address1.
   *
   * @return the ship address1
   */
  public String getShipAddress1() {
    return shipAddress1;
  }

  /**
   * Sets the ship address1.
   *
   * @param shipAddress1
   *          the ship address1
   */
  public void setShipAddress1(String shipAddress1) {
    this.shipAddress1 = shipAddress1;
  }

  /**
   * Gets the ship address2.
   *
   * @return the ship address2
   */
  public String getShipAddress2() {
    return shipAddress2;
  }

  /**
   * Sets the ship address2.
   *
   * @param shipAddress2
   *          the ship address2
   */
  public void setShipAddress2(String shipAddress2) {
    this.shipAddress2 = shipAddress2;
  }

  /**
   * Gets the ship city.
   *
   * @return the ship city
   */
  public String getShipCity() {
    return shipCity;
  }

  /**
   * Sets the ship city.
   *
   * @param shipCity
   *          the ship city
   */
  public void setShipCity(String shipCity) {
    this.shipCity = shipCity;
  }

  /**
   * Gets the ship state.
   *
   * @return the ship state
   */
  public String getShipState() {
    return shipState;
  }

  /**
   * Sets the ship state.
   *
   * @param shipState
   *          the ship state
   */
  public void setShipState(String shipState) {
    this.shipState = shipState;
  }

  /**
   * Gets the ship zip.
   *
   * @return the ship zip
   */
  public String getShipZip() {
    return shipZip;
  }

  /**
   * Sets the ship zip.
   *
   * @param shipZip
   *          the ship zip
   */
  public void setShipZip(String shipZip) {
    this.shipZip = shipZip;
  }

  /**
   * Gets the ship country.
   *
   * @return the ship country
   */
  public String getShipCountry() {
    return shipCountry;
  }

  /**
   * Sets the ship country.
   *
   * @param shipCountry
   *          the ship country
   */
  public void setShipCountry(String shipCountry) {
    this.shipCountry = shipCountry;
  }

  /**
   * Gets the bill address1.
   *
   * @return the bill address1
   */
  public String getBillAddress1() {
    return billAddress1;
  }

  /**
   * Sets the bill address1.
   *
   * @param billAddress1
   *          the bill address1
   */
  public void setBillAddress1(String billAddress1) {
    this.billAddress1 = billAddress1;
  }

  /**
   * Gets the bill address2.
   *
   * @return the bill address2
   */
  public String getBillAddress2() {
    return billAddress2;
  }

  /**
   * Sets the bill address2.
   *
   * @param billAddress2
   *          the bill address2
   */
  public void setBillAddress2(String billAddress2) {
    this.billAddress2 = billAddress2;
  }

  /**
   * Gets the bill city.
   *
   * @return the bill city
   */
  public String getBillCity() {
    return billCity;
  }

  /**
   * Sets the bill city.
   *
   * @param billCity
   *          the bill city
   */
  public void setBillCity(String billCity) {
    this.billCity = billCity;
  }

  /**
   * Gets the bill state.
   *
   * @return the bill state
   */
  public String getBillState() {
    return billState;
  }

  /**
   * Sets the bill state.
   *
   * @param billState
   *          the bill state
   */
  public void setBillState(String billState) {
    this.billState = billState;
  }

  /**
   * Gets the bill zip.
   *
   * @return the bill zip
   */
  public String getBillZip() {
    return billZip;
  }

  /**
   * Sets the bill zip.
   *
   * @param billZip
   *          the bill zip
   */
  public void setBillZip(String billZip) {
    this.billZip = billZip;
  }

  /**
   * Gets the bill country.
   *
   * @return the bill country
   */
  public String getBillCountry() {
    return billCountry;
  }

  /**
   * Sets the bill country.
   *
   * @param billCountry
   *          the bill country
   */
  public void setBillCountry(String billCountry) {
    this.billCountry = billCountry;
  }

  /**
   * Gets the courier.
   *
   * @return the courier
   */
  public String getCourier() {
    return courier;
  }

  /**
   * Sets the courier.
   *
   * @param courier
   *          the courier
   */
  public void setCourier(String courier) {
    this.courier = courier;
  }

  /**
   * Gets the total price.
   *
   * @return the total price
   */
  public BigDecimal getTotalPrice() {
    return totalPrice;
  }

  /**
   * Sets the total price.
   *
   * @param totalPrice
   *          the total price
   */
  public void setTotalPrice(BigDecimal totalPrice) {
    this.totalPrice = totalPrice;
  }

  /**
   * Gets the bill to first name.
   *
   * @return the bill to first name
   */
  public String getBillToFirstName() {
    return billToFirstName;
  }

  /**
   * Sets the bill to first name.
   *
   * @param billToFirstName
   *          the bill to first name
   */
  public void setBillToFirstName(String billToFirstName) {
    this.billToFirstName = billToFirstName;
  }

  /**
   * Gets the bill to last name.
   *
   * @return the bill to last name
   */
  public String getBillToLastName() {
    return billToLastName;
  }

  /**
   * Sets the bill to last name.
   *
   * @param billToLastName
   *          the bill to last name
   */
  public void setBillToLastName(String billToLastName) {
    this.billToLastName = billToLastName;
  }

  /**
   * Gets the ship to first name.
   *
   * @return the ship to first name
   */
  public String getShipToFirstName() {
    return shipToFirstName;
  }

  /**
   * Sets the ship to first name.
   *
   * @param shipFoFirstName
   *          the ship fo first name
   */
  public void setShipToFirstName(String shipFoFirstName) {
    this.shipToFirstName = shipFoFirstName;
  }

  /**
   * Gets the ship to last name.
   *
   * @return the ship to last name
   */
  public String getShipToLastName() {
    return shipToLastName;
  }

  /**
   * Sets the ship to last name.
   *
   * @param shipToLastName
   *          the ship to last name
   */
  public void setShipToLastName(String shipToLastName) {
    this.shipToLastName = shipToLastName;
  }

  /**
   * Gets the credit card.
   *
   * @return the credit card
   */
  public String getCreditCard() {
    return creditCard;
  }

  /**
   * Sets the credit card.
   *
   * @param creditCard
   *          the credit card
   */
  public void setCreditCard(String creditCard) {
    this.creditCard = creditCard;
  }

  /**
   * Gets the expiry date.
   *
   * @return the expiry date
   */
  public String getExpiryDate() {
    return expiryDate;
  }

  /**
   * Sets the expiry date.
   *
   * @param expiryDate
   *          the expiry date
   */
  public void setExpiryDate(String expiryDate) {
    this.expiryDate = expiryDate;
  }

  /**
   * Gets the card type.
   *
   * @return the card type
   */
  public String getCardType() {
    return cardType;
  }

  /**
   * Sets the card type.
   *
   * @param cardType
   *          the card type
   */
  public void setCardType(String cardType) {
    this.cardType = cardType;
  }

  /**
   * Gets the locale.
   *
   * @return the locale
   */
  public String getLocale() {
    return locale;
  }

  /**
   * Sets the locale.
   *
   * @param locale
   *          the locale
   */
  public void setLocale(String locale) {
    this.locale = locale;
  }

  /**
   * Gets the status.
   *
   * @return the status
   */
  public String getStatus() {
    return status;
  }

  /**
   * Sets the status.
   *
   * @param status
   *          the status
   */
  public void setStatus(String status) {
    this.status = status;
  }

  /**
   * Sets the line items.
   *
   * @param lineItems
   *          the line items
   */
  public void setLineItems(List<LineItem> lineItems) {
    this.lineItems = lineItems;
  }

  /**
   * Gets the line items.
   *
   * @return the line items
   */
  public List<LineItem> getLineItems() {
    return lineItems;
  }

  /**
   * Inits the order.
   *
   * @param account
   *          the account
   * @param cart
   *          the cart
   */
  public void initOrder(Account account, Cart cart) {

    username = account.getUsername();
    orderDate = LocalDateTime.now(ZoneId.systemDefault());

    shipToFirstName = account.getFirstName();
    shipToLastName = account.getLastName();
    shipAddress1 = account.getAddress1();
    shipAddress2 = account.getAddress2();
    shipCity = account.getCity();
    shipState = account.getState();
    shipZip = account.getZip();
    shipCountry = account.getCountry();

    billToFirstName = account.getFirstName();
    billToLastName = account.getLastName();
    billAddress1 = account.getAddress1();
    billAddress2 = account.getAddress2();
    billCity = account.getCity();
    billState = account.getState();
    billZip = account.getZip();
    billCountry = account.getCountry();

    totalPrice = cart.getSubTotal();

    creditCard = "999 9999 9999 9999";
    expiryDate = "12/03";
    cardType = "Visa";
    courier = "UPS";
    locale = "CA";
    status = "P";

    Iterator<CartItem> i = cart.getAllCartItems();
    while (i.hasNext()) {
      CartItem cartItem = i.next();
      addLineItem(cartItem);
    }

  }

  /**
   * Add line item.
   *
   * @param cartItem
   *          the cart item
   */
  public void addLineItem(CartItem cartItem) {
    LineItem lineItem = new LineItem(lineItems.size() + 1, cartItem);
    addLineItem(lineItem);
  }

  /**
   * Add line item.
   *
   * @param lineItem
   *          the line item
   */
  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  /**
   * Gets the formatted order date.
   *
   * @return the formatted order date
   */
  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

  /** The Constant ORDER_DATE_FORMATTER. */
  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

}
```

FILE: Product.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.domain;

import java.io.Serializable;

/**
 * The Class Product.
 */
public class Product implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -7492639752670189553L;

  /** The product id. */
  private String productId;
  /** The category id. */
  private String categoryId;
  /** The name. */
  private String name;
  /** The description. */
  private String description;

  /**
   * Gets the product id.
   *
   * @return the product id
   */
  public String getProductId() {
    return productId;
  }

  /**
   * Sets the product id.
   *
   * @param productId
   *          the product id
   */
  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  /**
   * Gets the category id.
   *
   * @return the category id
   */
  public String getCategoryId() {
    return categoryId;
  }

  /**
   * Sets the category id.
   *
   * @param categoryId
   *          the category id
   */
  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId;
  }

  /**
   * Gets the name.
   *
   * @return the name
   */
  public String getName() {
    return name;
  }

  /**
   * Sets the name.
   *
   * @param name
   *          the name
   */
  public void setName(String name) {
    this.name = name;
  }

  /**
   * Gets the description.
   *
   * @return the description
   */
  public String getDescription() {
    return description;
  }

  /**
   * Sets the description.
   *
   * @param description
   *          the description
   */
  public void setDescription(String description) {
    this.description = description;
  }

  @Override
  public String toString() {
    return getName();
  }

}
```

FILE: Sequence.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.domain;

import java.io.Serializable;

/**
 * The Class Sequence.
 */
public class Sequence implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8278780133180137281L;

  /** The name. */
  private String name;
  /** The next id. */
  private int nextId;

  /**
   * Instantiates a new sequence.
   */
  public Sequence() {
  }

  /**
   * Instantiates a new sequence.
   *
   * @param name
   *          the name
   * @param nextId
   *          the next id
   */
  public Sequence(String name, int nextId) {
    this.name = name;
    this.nextId = nextId;
  }

  /**
   * Gets the name.
   *
   * @return the name
   */
  public String getName() {
    return name;
  }

  /**
   * Sets the name.
   *
   * @param name
   *          the name
   */
  public void setName(String name) {
    this.name = name;
  }

  /**
   * Gets the next id.
   *
   * @return the next id
   */
  public int getNextId() {
    return nextId;
  }

  /**
   * Sets the next id.
   *
   * @param nextId
   *          the next id
   */
  public void setNextId(int nextId) {
    this.nextId = nextId;
  }

}
```

FILE: AccountMapper.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original.
package org.mybatis.jpetstore.mapper;

import org.apache.ibatis.annotations.Param;
import org.mybatis.jpetstore.domain.Account;

/**
 * The Interface AccountMapper.
 */
public interface AccountMapper {

  /**
   * Get account by username.
   *
   * @param username
   *          the username
   *
   * @return the account
   */
  Account getAccountByUsername(String username);

  /**
   * Get account by username and password.
   *
   * @param username
   *          the username
   * @param password
   *          the password
   *
   * @return the account
   */
  Account getAccountByUsernameAndPassword(@Param("username") String username, @Param("password") String password);

  /**
   * Insert account.
   *
   * @param account
   *          the account
   */
  void insertAccount(Account account);

  /**
   * Insert profile.
   *
   * @param account
   *          the account
   */
  void insertProfile(Account account);

  /**
   * Insert signon.
   *
   * @param account
   *          the account
   */
  void insertSignon(Account account);

  /**
   * Update account.
   *
   * @param account
   *          the account
   */
  void updateAccount(Account account);

  /**
   * Update profile.
   *
   * @param account
   *          the account
   */
  void updateProfile(Account account);

  /**
   * Update signon.
   *
   * @param account
   *          the account
   */
  void updateSignon(Account account);

}
```

FILE: AccountMapper.xml
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!--

       Copyright 2010-2026 the original author or authors.

       Licensed under the Apache License, Version 2.0 (the "License");
       you may not use this file except in compliance with the License.
       You may obtain a copy of the License at

          https://www.apache.org/licenses/LICENSE-2.0

       Unless required by applicable law or agreed to in writing, software
       distributed under the License is distributed on an "AS IS" BASIS,
       WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
       See the License for the specific language governing permissions and
       limitations under the License.

-->
<!-- This file was modified from its original. -->
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
"http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="org.mybatis.jpetstore.mapper.AccountMapper">

  <cache />

  <select id="getAccountByUsername" resultType="Account">
    SELECT
          SIGNON.USERNAME,
          ACCOUNT.EMAIL,
          ACCOUNT.FIRSTNAME,
          ACCOUNT.LASTNAME,
          ACCOUNT.STATUS,
          ACCOUNT.ADDR1 AS address1,
          ACCOUNT.ADDR2 AS address2,
          ACCOUNT.CITY,
          ACCOUNT.STATE,
          ACCOUNT.ZIP,
          ACCOUNT.COUNTRY,
          ACCOUNT.PHONE,
          PROFILE.LANGPREF AS languagePreference,
          PROFILE.FAVCATEGORY AS favouriteCategoryId,
          PROFILE.MYLISTOPT AS listOption,
          PROFILE.BANNEROPT AS bannerOption,
          BANNERDATA.BANNERNAME
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = #{username}
  </select>

  <select id="getAccountByUsernameAndPassword" resultType="Account">
    SELECT
      SIGNON.USERNAME,
      ACCOUNT.EMAIL,
      ACCOUNT.FIRSTNAME,
      ACCOUNT.LASTNAME,
      ACCOUNT.STATUS,
      ACCOUNT.ADDR1 AS address1,
      ACCOUNT.ADDR2 AS address2,
      ACCOUNT.CITY,
      ACCOUNT.STATE,
      ACCOUNT.ZIP,
      ACCOUNT.COUNTRY,
      ACCOUNT.PHONE,
      PROFILE.LANGPREF AS languagePreference,
      PROFILE.FAVCATEGORY AS favouriteCategoryId,
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
      BANNERDATA.BANNERNAME
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = #{username}
      AND SIGNON.PASSWORD = #{password}
  </select>

</mapper>
```

FILE: CategoryMapper.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.mapper;

import java.util.List;

import org.mybatis.jpetstore.domain.Category;

/**
 * The Interface CategoryMapper.
 */
public interface CategoryMapper {

  /**
   * Gets the category list.
   *
   * @return the category list
   */
  List<Category> getCategoryList();

  /**
   * Get category.
   *
   * @param categoryId
   *          the category id
   *
   * @return the category
   */
  Category getCategory(String categoryId);

}
```

FILE: CategoryMapper.xml
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!--

       Copyright 2010-2026 the original author or authors.

       Licensed under the Apache License, Version 2.0 (the "License");
       you may not use this file except in compliance with the License.
       You may obtain a copy of the License at

          https://www.apache.org/licenses/LICENSE-2.0

       Unless required by applicable law or agreed to in writing, software
       distributed under the License is distributed on an "AS IS" BASIS,
       WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
       See the License for the specific language governing permissions and
       limitations under the License.

-->
<!-- This file was modified from its original. -->
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
"http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="org.mybatis.jpetstore.mapper.CategoryMapper">

  <cache />

  <select id="getCategory" resultType="Category">
    SELECT
      CATID AS categoryId,
      NAME,
      DESCN AS description
    FROM {{schema}}.CATEGORY
    WHERE CATID = #{categoryId}
  </select>

  <select id="getCategoryList" resultType="Category">
    SELECT
      CATID AS categoryId,
      NAME,
      DESCN AS description
    FROM {{schema}}.CATEGORY
  </select>

</mapper>
```

FILE: ItemMapper.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.mapper;

import java.util.List;
import java.util.Map;

import org.mybatis.jpetstore.domain.Item;

/**
 * The Interface ItemMapper.
 */
public interface ItemMapper {

  /**
   * Update inventory quantity.
   *
   * @param param
   *          the param
   */
  void updateInventoryQuantity(Map<String, Object> param);

  /**
   * Get inventory quantity.
   *
   * @param itemId
   *          the item id
   *
   * @return the int
   */
  int getInventoryQuantity(String itemId);

  /**
   * Get item list by product.
   *
   * @param productId
   *          the product id
   *
   * @return the list
   */
  List<Item> getItemListByProduct(String productId);

  /**
   * Get item.
   *
   * @param itemId
   *          the item id
   *
   * @return the item
   */
  Item getItem(String itemId);

}
```

FILE: ItemMapper.xml
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!--

       Copyright 2010-2026 the original author or authors.

       Licensed under the Apache License, Version 2.0 (the "License");
       you may not use this file except in compliance with the License.
       You may obtain a copy of the License at

          https://www.apache.org/licenses/LICENSE-2.0

       Unless required by applicable law or agreed to in writing, software
       distributed under the License is distributed on an "AS IS" BASIS,
       WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
       See the License for the specific language governing permissions and
       limitations under the License.

-->
<!-- This file was modified from its original. -->
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
"http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="org.mybatis.jpetstore.mapper.ItemMapper">

  <cache />

  <select id="getItemListByProduct" resultType="Item">
    SELECT
      I.ITEMID,
      LISTPRICE,
      UNITCOST,
      SUPPLIER AS supplierId,
      I.PRODUCTID AS "product.productId",
      NAME AS "product.name",
      DESCN AS "product.description",
      CATEGORY AS "product.categoryId",
      STATUS,
      ATTR1 AS attribute1,
      ATTR2 AS attribute2,
      ATTR3 AS attribute3,
      ATTR4 AS attribute4,
      ATTR5 AS attribute5
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.PRODUCTID = #{productId}
  </select>

  <select id="getItem" resultType="Item">
    select
      I.ITEMID,
      LISTPRICE,
      UNITCOST,
      SUPPLIER AS supplierId,
      I.PRODUCTID AS "product.productId",
      NAME AS "product.name",
      DESCN AS "product.description",
      CATEGORY AS "product.categoryId",
      STATUS,
      ATTR1 AS attribute1,
      ATTR2 AS attribute2,
      ATTR3 AS attribute3,
      ATTR4 AS attribute4,
      ATTR5 AS attribute5,
      QTY AS quantity
    from {{schema}}.ITEM I
    inner join {{schema}}.INVENTORY V on I.ITEMID = V.ITEMID
    inner join {{schema}}.PRODUCT P on P.PRODUCTID = I.PRODUCTID
    where I.ITEMID = #{itemId}
  </select>

  <select id="getInventoryQuantity" resultType="int">
    SELECT QTY AS value
    FROM {{schema}}.INVENTORY
    WHERE ITEMID = #{itemId}
  </select>

</mapper>
```

FILE: LineItemMapper.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.mapper;

import java.util.List;

import org.mybatis.jpetstore.domain.LineItem;

/**
 * The Interface LineItemMapper.
 */
public interface LineItemMapper {

  /**
   * Get line items by order id.
   *
   * @param orderId
   *          the order id
   *
   * @return the list
   */
  List<LineItem> getLineItemsByOrderId(int orderId);

  /**
   * Insert line item.
   *
   * @param lineItem
   *          the line item
   */
  void insertLineItem(LineItem lineItem);

}
```

FILE: LineItemMapper.xml
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!--

       Copyright 2010-2026 the original author or authors.

       Licensed under the Apache License, Version 2.0 (the "License");
       you may not use this file except in compliance with the License.
       You may obtain a copy of the License at

          https://www.apache.org/licenses/LICENSE-2.0

       Unless required by applicable law or agreed to in writing, software
       distributed under the License is distributed on an "AS IS" BASIS,
       WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
       See the License for the specific language governing permissions and
       limitations under the License.

-->
<!-- This file was modified from its original. -->
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
"http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="org.mybatis.jpetstore.mapper.LineItemMapper">

  <cache />

  <select id="getLineItemsByOrderId" resultType="LineItem">
    SELECT
      ORDERID,
      LINENUM AS lineNumber,
      ITEMID,
      QUANTITY,
      UNITPRICE
    FROM {{schema}}.LINEITEM
    WHERE ORDERID = #{orderId}
  </select>

</mapper>
```

FILE: OrderMapper.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.mapper;

import java.util.List;

import org.mybatis.jpetstore.domain.Order;

/**
 * The Interface OrderMapper.
 */
public interface OrderMapper {

  /**
   * Get orders by username.
   *
   * @param username
   *          the username
   *
   * @return the list
   */
  List<Order> getOrdersByUsername(String username);

  /**
   * Get order.
   *
   * @param orderId
   *          the order id
   *
   * @return the order
   */
  Order getOrder(int orderId);

  /**
   * Insert order.
   *
   * @param order
   *          the order
   */
  void insertOrder(Order order);

  /**
   * Insert order status.
   *
   * @param order
   *          the order
   */
  void insertOrderStatus(Order order);

}
```

FILE: OrderMapper.xml
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!--

       Copyright 2010-2026 the original author or authors.

       Licensed under the Apache License, Version 2.0 (the "License");
       you may not use this file except in compliance with the License.
       You may obtain a copy of the License at

          https://www.apache.org/licenses/LICENSE-2.0

       Unless required by applicable law or agreed to in writing, software
       distributed under the License is distributed on an "AS IS" BASIS,
       WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
       See the License for the specific language governing permissions and
       limitations under the License.

-->
<!-- This file was modified from its original. -->
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
"http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="org.mybatis.jpetstore.mapper.OrderMapper">

  <cache />

  <select id="getOrder" resultType="Order">
    select
      BILLADDR1 AS billAddress1,
      BILLADDR2 AS billAddress2,
      BILLCITY,
      BILLCOUNTRY,
      BILLSTATE,
      BILLTOFIRSTNAME,
      BILLTOLASTNAME,
      BILLZIP,
      SHIPADDR1 AS shipAddress1,
      SHIPADDR2 AS shipAddress2,
      SHIPCITY,
      SHIPCOUNTRY,
      SHIPSTATE,
      SHIPTOFIRSTNAME,
      SHIPTOLASTNAME,
      SHIPZIP,
      CARDTYPE,
      COURIER,
      CREDITCARD,
      EXPRDATE AS expiryDate,
      LOCALE,
      ORDERDATE,
      ORDERS.ORDERID,
      TOTALPRICE,
      USERID AS username,
      STATUS
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.ORDERID = #{orderId}
  </select>

  <select id="getOrdersByUsername" resultType="Order">
    SELECT
      BILLADDR1 AS billAddress1,
      BILLADDR2 AS billAddress2,
      BILLCITY,
      BILLCOUNTRY,
      BILLSTATE,
      BILLTOFIRSTNAME,
      BILLTOLASTNAME,
      BILLZIP,
      SHIPADDR1 AS shipAddress1,
      SHIPADDR2 AS shipAddress2,
      SHIPCITY,
      SHIPCOUNTRY,
      SHIPSTATE,
      SHIPTOFIRSTNAME,
      SHIPTOLASTNAME,
      SHIPZIP,
      CARDTYPE,
      COURIER,
      CREDITCARD,
      EXPRDATE AS expiryDate,
      LOCALE,
      ORDERDATE,
      ORDERS.ORDERID,
      TOTALPRICE,
      USERID AS username,
      STATUS
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.USERID = #{username}
    ORDER BY ORDERDATE
  </select>

</mapper>
```

FILE: ProductMapper.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.mapper;

import java.util.List;

import org.mybatis.jpetstore.domain.Product;

/**
 * The Interface ProductMapper.
 */
public interface ProductMapper {

  /**
   * Get product list by category.
   *
   * @param categoryId
   *          the category id
   *
   * @return the list
   */
  List<Product> getProductListByCategory(String categoryId);

  /**
   * Get product.
   *
   * @param productId
   *          the product id
   *
   * @return the product
   */
  Product getProduct(String productId);

  /**
   * Search product list.
   *
   * @param keywords
   *          the keywords
   *
   * @return the list
   */
  List<Product> searchProductList(String keywords);

}
```

FILE: ProductMapper.xml
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!--

       Copyright 2010-2026 the original author or authors.

       Licensed under the Apache License, Version 2.0 (the "License");
       you may not use this file except in compliance with the License.
       You may obtain a copy of the License at

          https://www.apache.org/licenses/LICENSE-2.0

       Unless required by applicable law or agreed to in writing, software
       distributed under the License is distributed on an "AS IS" BASIS,
       WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
       See the License for the specific language governing permissions and
       limitations under the License.

-->
<!-- This file was modified from its original. -->
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
"http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="org.mybatis.jpetstore.mapper.ProductMapper">

  <cache />

  <select id="getProduct" resultType="Product">
    SELECT
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    FROM {{schema}}.PRODUCT
    WHERE PRODUCTID = #{productId}
  </select>

  <select id="getProductListByCategory" resultType="Product">
    SELECT
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    FROM {{schema}}.PRODUCT
    WHERE CATEGORY = #{categoryId}
  </select>

  <select id="searchProductList" resultType="Product">
    select
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    from {{schema}}.PRODUCT
    WHERE lower(name) like #{keywords}
  </select>

</mapper>
```

FILE: SequenceMapper.java
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

package org.mybatis.jpetstore.mapper;

import org.mybatis.jpetstore.domain.Sequence;

/**
 * The Interface SequenceMapper.
 */
public interface SequenceMapper {

  /**
   * Get sequence.
   *
   * @param sequence
   *          the sequence
   *
   * @return the sequence
   */
  Sequence getSequence(Sequence sequence);

  /**
   * Update sequence.
   *
   * @param sequence
   *          the sequence
   */
  void updateSequence(Sequence sequence);
}
```

FILE: SequenceMapper.xml
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!--

       Copyright 2010-2026 the original author or authors.

       Licensed under the Apache License, Version 2.0 (the "License");
       you may not use this file except in compliance with the License.
       You may obtain a copy of the License at

          https://www.apache.org/licenses/LICENSE-2.0

       Unless required by applicable law or agreed to in writing, software
       distributed under the License is distributed on an "AS IS" BASIS,
       WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
       See the License for the specific language governing permissions and
       limitations under the License.

-->
<!-- This file was modified from its original. -->
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
"http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="org.mybatis.jpetstore.mapper.SequenceMapper">

  <cache />

  <select id="getSequence" resultType="Sequence">
    SELECT name, nextid
    FROM {{schema}}.SEQUENCE
    WHERE NAME = #{name}
  </select>

</mapper>
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `XML`, `CSharpQuery`, `HqlQuery`, `CSharpLinqQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.
````

## The answer that was given

````markdown
FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public virtual string? username { get; set; }
    public virtual string? password { get; set; }
    public virtual string? email { get; set; }
    public virtual string? firstName { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? status { get; set; }
    public virtual string? address1 { get; set; }
    public virtual string? address2 { get; set; }
    public virtual string? city { get; set; }
    public virtual string? state { get; set; }
    public virtual string? zip { get; set; }
    public virtual string? country { get; set; }
    public virtual string? phone { get; set; }
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string? languagePreference { get; set; }
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    public virtual string? categoryId { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    public virtual string? itemId { get; set; }
    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }
    public virtual int supplierId { get; set; }
    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product? product { get; set; }
    public virtual int quantity { get; set; }
    public virtual bool inventoryExists { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public virtual Item? item { get; set; }
    public virtual decimal? total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int orderId { get; set; }
    public virtual int statusLineNumber { get; set; }
    public virtual string? username { get; set; }
    public virtual DateTime orderDate { get; set; }
    public virtual string? shipAddress1 { get; set; }
    public virtual string? shipAddress2 { get; set; }
    public virtual string? shipCity { get; set; }
    public virtual string? shipState { get; set; }
    public virtual string? shipZip { get; set; }
    public virtual string? shipCountry { get; set; }
    public virtual string? billAddress1 { get; set; }
    public virtual string? billAddress2 { get; set; }
    public virtual string? billCity { get; set; }
    public virtual string? billState { get; set; }
    public virtual string? billZip { get; set; }
    public virtual string? billCountry { get; set; }
    public virtual string? courier { get; set; }
    public virtual decimal totalPrice { get; set; }
    public virtual string? billToFirstName { get; set; }
    public virtual string? billToLastName { get; set; }
    public virtual string? shipToFirstName { get; set; }
    public virtual string? shipToLastName { get; set; }
    public virtual string? creditCard { get; set; }
    public virtual string? expiryDate { get; set; }
    public virtual string? cardType { get; set; }
    public virtual string? locale { get; set; }
    public virtual string? status { get; set; }
    public virtual List<LineItem> lineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual string? productId { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? categoryId { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public virtual string? name { get; set; }
    public virtual int nextId { get; set; }
}
```

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Account" mutable="false">
    <subselect><![CDATA[
      SELECT
        S.USERNAME AS username,
        S.PASSWORD AS password,
        A.EMAIL AS email,
        A.FIRSTNAME AS firstName,
        A.LASTNAME AS lastName,
        A.STATUS AS status,
        A.ADDR1 AS address1,
        A.ADDR2 AS address2,
        A.CITY AS city,
        A.STATE AS state,
        A.ZIP AS zip,
        A.COUNTRY AS country,
        A.PHONE AS phone,
        P.LANGPREF AS languagePreference,
        P.FAVCATEGORY AS favouriteCategoryId,
        ISNULL(CAST(P.MYLISTOPT AS bit), 0) AS listOption,
        ISNULL(CAST(P.BANNEROPT AS bit), 0) AS bannerOption,
        B.BANNERNAME AS bannerName
      FROM [{{schema}}].ACCOUNT A
      INNER JOIN [{{schema}}].SIGNON S ON S.USERNAME = A.USERID
      INNER JOIN [{{schema}}].PROFILE P ON P.USERID = A.USERID
      INNER JOIN [{{schema}}].BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
    ]]></subselect>
    <id name="username" column="username" type="String">
      <generator class="assigned" />
    </id>
    <property name="password" column="password" type="String" />
    <property name="email" column="email" type="String" />
    <property name="firstName" column="firstName" type="String" />
    <property name="lastName" column="lastName" type="String" />
    <property name="status" column="status" type="String" />
    <property name="address1" column="address1" type="String" />
    <property name="address2" column="address2" type="String" />
    <property name="city" column="city" type="String" />
    <property name="state" column="state" type="String" />
    <property name="zip" column="zip" type="String" />
    <property name="country" column="country" type="String" />
    <property name="phone" column="phone" type="String" />
    <property name="languagePreference" column="languagePreference" type="String" />
    <property name="favouriteCategoryId" column="favouriteCategoryId" type="String" />
    <property name="listOption" column="listOption" type="Boolean" />
    <property name="bannerOption" column="bannerOption" type="Boolean" />
    <property name="bannerName" column="bannerName" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Category" schema="{{schema}}" table="category">
    <id name="categoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Item" mutable="false">
    <subselect><![CDATA[
      SELECT
        I.ITEMID AS itemId,
        I.LISTPRICE AS listPrice,
        I.UNITCOST AS unitCost,
        ISNULL(I.SUPPLIER, 0) AS supplierId,
        I.STATUS AS status,
        I.ATTR1 AS attribute1,
        I.ATTR2 AS attribute2,
        I.ATTR3 AS attribute3,
        I.ATTR4 AS attribute4,
        I.ATTR5 AS attribute5,
        I.PRODUCTID AS productId,
        ISNULL(V.QTY, 0) AS quantity,
        CAST(CASE WHEN V.ITEMID IS NULL THEN 0 ELSE 1 END AS bit) AS inventoryExists
      FROM [{{schema}}].ITEM I
      LEFT JOIN [{{schema}}].INVENTORY V ON V.ITEMID = I.ITEMID
    ]]></subselect>
    <id name="itemId" column="itemId" type="String">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listPrice" type="Decimal" />
    <property name="unitCost" column="unitCost" type="Decimal" />
    <property name="supplierId" column="supplierId" type="Int32" />
    <property name="status" column="status" type="String" />
    <property name="attribute1" column="attribute1" type="String" />
    <property name="attribute2" column="attribute2" type="String" />
    <property name="attribute3" column="attribute3" type="String" />
    <property name="attribute4" column="attribute4" type="String" />
    <property name="attribute5" column="attribute5" type="String" />
    <many-to-one name="product" class="Shop.Product" column="productId" />
    <property name="quantity" column="quantity" type="Int32" />
    <property name="inventoryExists" column="inventoryExists" type="Boolean" />
  </class>
</hibernate-mapping>
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.LineItem" schema="{{schema}}" table="lineitem">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="itemId" column="itemid" type="String" />
    <property name="quantity" column="quantity" type="Int32" />
    <property name="unitPrice" column="unitprice" type="Decimal" />
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Order" mutable="false">
    <subselect><![CDATA[
      SELECT
        O.BILLADDR1 AS billAddress1,
        O.BILLADDR2 AS billAddress2,
        O.BILLCITY AS billCity,
        O.BILLCOUNTRY AS billCountry,
        O.BILLSTATE AS billState,
        O.BILLTOFIRSTNAME AS billToFirstName,
        O.BILLTOLASTNAME AS billToLastName,
        O.BILLZIP AS billZip,
        O.SHIPADDR1 AS shipAddress1,
        O.SHIPADDR2 AS shipAddress2,
        O.SHIPCITY AS shipCity,
        O.SHIPCOUNTRY AS shipCountry,
        O.SHIPSTATE AS shipState,
        O.SHIPTOFIRSTNAME AS shipToFirstName,
        O.SHIPTOLASTNAME AS shipToLastName,
        O.SHIPZIP AS shipZip,
        O.CARDTYPE AS cardType,
        O.COURIER AS courier,
        O.CREDITCARD AS creditCard,
        O.EXPRDATE AS expiryDate,
        O.LOCALE AS locale,
        O.ORDERDATE AS orderDate,
        O.ORDERID AS orderId,
        O.TOTALPRICE AS totalPrice,
        O.USERID AS username,
        S.STATUS AS status,
        S.LINENUM AS statusLineNumber
      FROM [{{schema}}].ORDERS O
      INNER JOIN [{{schema}}].ORDERSTATUS S ON O.ORDERID = S.ORDERID
    ]]></subselect>
    <composite-id>
      <key-property name="orderId" column="orderId" type="Int32" />
      <key-property name="statusLineNumber" column="statusLineNumber" type="Int32" />
    </composite-id>
    <property name="billAddress1" column="billAddress1" type="String" />
    <property name="billAddress2" column="billAddress2" type="String" />
    <property name="billCity" column="billCity" type="String" />
    <property name="billCountry" column="billCountry" type="String" />
    <property name="billState" column="billState" type="String" />
    <property name="billToFirstName" column="billToFirstName" type="String" />
    <property name="billToLastName" column="billToLastName" type="String" />
    <property name="billZip" column="billZip" type="String" />
    <property name="shipAddress1" column="shipAddress1" type="String" />
    <property name="shipAddress2" column="shipAddress2" type="String" />
    <property name="shipCity" column="shipCity" type="String" />
    <property name="shipCountry" column="shipCountry" type="String" />
    <property name="shipState" column="shipState" type="String" />
    <property name="shipToFirstName" column="shipToFirstName" type="String" />
    <property name="shipToLastName" column="shipToLastName" type="String" />
    <property name="shipZip" column="shipZip" type="String" />
    <property name="cardType" column="cardType" type="String" />
    <property name="courier" column="courier" type="String" />
    <property name="creditCard" column="creditCard" type="String" />
    <property name="expiryDate" column="expiryDate" type="String" />
    <property name="locale" column="locale" type="String" />
    <property name="orderDate" column="orderDate" type="Date" />
    <property name="totalPrice" column="totalPrice" type="Decimal" />
    <property name="username" column="username" type="String" />
    <property name="status" column="status" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Product" schema="{{schema}}" table="product">
    <id name="productId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
    <property name="categoryId" column="category" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Sequence" schema="{{schema}}" table="`sequence`">
    <id name="name" column="name" type="String">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="Int32" />
  </class>
</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery("from Shop.Account a where a.username = :username")
            .SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
from Shop.Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery("from Shop.Account a where a.username = :username and a.password = :password")
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
from Shop.Account a where a.username = :username and a.password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Shop.Category c where c.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Shop.Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery("from Shop.Category");
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```hql
from Shop.Category
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Shop.Item i where i.product.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
from Shop.Item i where i.product.productId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery("from Shop.Item i where i.itemId = :itemId and i.inventoryExists = true")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
from Shop.Item i where i.itemId = :itemId and i.inventoryExists = true
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery("select i.quantity from Shop.Item i where i.itemId = :itemId and i.inventoryExists = true")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select i.quantity from Shop.Item i where i.itemId = :itemId and i.inventoryExists = true
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery("from Shop.LineItem l where l.orderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from Shop.LineItem l where l.orderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery("from Shop.Order o where o.orderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
from Shop.Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery("from Shop.Order o where o.username = :username order by o.orderDate")
            .SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
from Shop.Order o where o.username = :username order by o.orderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Shop.Product p where p.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Shop.Product p where p.productId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Shop.Product p where p.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Shop.Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery("from Shop.Product p where lower(p.name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Shop.Product p where lower(p.name) like :keywords
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the thirteen read queries listed under 'How the query is called' are emitted as query methods; the mutating mapper methods and the uncalled SequenceMapper.getSequence are not emitted. The Sequence entity and its mapping are included because Sequence is an input domain class.",
    "Account, Item, and Order are mapped as read-only entities over SQL subselects so that their inner/outer join semantics and projected columns match the source mapper SQL. Hidden mapped properties inventoryExists and statusLineNumber preserve inventory-join filtering and multiple orderstatus rows.",
    "SQL ISNULL and CAST expressions reproduce MyBatis conversions of nullable int columns to primitive int/boolean values, including zero/false for NULL.",
    "The source ORDER BY ORDERDATE has no secondary ordering; the translated GetOrdersByUsername query likewise orders only by orderDate, so equal order dates have the same unspecified tie behavior.",
    "The reserved table name sequence is explicitly quoted with NHibernate backticks; all table references use {{schema}}."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `not accepted` and reached level 2 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem

Queries:
- `GetAccountByUsername`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetAccountByUsernameAndPassword`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetCategory`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetCategoryList`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetItemListByProduct`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetItem`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetInventoryQuantity`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetLineItemsByOrderId`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetOrder`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetOrdersByUsername`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetProduct`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `GetProductListByCategory`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem
- `SearchProductList`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Shop.LineItem

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
