# Notice

The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.

- The notes that name the project, the commit and the path of every file, say whether it was changed, and mark each changed place are in *Changes in the files* at the end of this document; the files hold none of them, so a prompt shows the code alone. A changed file of a project under the Apache License 2.0 keeps one line saying that it was modified from its original.
- `schema.sql` is the project's schema script and `fixture.sql` its schema and sample data scripts, changed as *Changes in the files* says; `fixture.sql` opens with a note of what it was made from. The orders, order statuses and line items at the end of `fixture.sql` are not the project's: its sample data has none, and they were written for this input on 2026-12-20.
- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of `domain/` and `mapper/`, without their folders.
- Where the description or a note says `README.md`, it means this document. "The tool" in them is the program the excerpt was first prepared for.
- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings. On 2026-12-20 every table name of the mapper documents was qualified with `{{schema}}`, so that their SQL reads the schema the judge creates for an attempt, as every other input whose source holds SQL does.

## The items of this input

Written on 2026-12-20, so that this input is judged to level 4.

- One item per `<select>` of the mapper documents but `getSequence`, named after its mapper method with an upper-case first letter (`getAccountByUsername` is the item `GetAccountByUsername`). `getSequence` takes a `Sequence` object, and an item's arguments are plain values a judge binds to a parameter of a plain type; no item calls it.
- The arguments are values of the fixture. Each item returns at least one row, and a list at least two where the data allow.
- `fields` are the properties of the domain class the statement fills, in the order of its select list, as the class names them. `GetInventoryQuantity` returns a number, read as the one field `value`, the label of its column. The nested `product` of an item, which the dotted aliases fill, is no field: the readers of both judges read a property of the row's own class.
- `listOption` and `bannerOption` of `Account` are `boolean` properties over `int` columns, which MyBatis reads as `true` for a value other than 0; their references cast the column to `bit`.
- `GetOrdersByUsername` is `ordered`: its `ORDER BY ORDERDATE` orders the two orders of `j2ee` it returns, whose dates differ and run against their keys. No other statement orders its rows.
- The references are the statements as T-SQL with `@name` parameters. `check/source/reply.md` is the input's own files as a reply with MyBatis as the target; judged by the Java judge it agrees on every item, so every reference is `source-run`. The reply adds the project's `Cart.java` and `CartItem.java` at the same commit, which the domain classes use and the excerpt leaves out, and names the class of every `resultType` in full, because the judge registers no type alias.
- The fixture's limits: every row of `inventory` has the quantity 10000, so `GetInventoryQuantity` over another item returns the same value; order 1003 has no order status, so the inner join of the order statements leaves it out.

---

## MyBatis JPetStore 6

- **Project:** [mybatis/jpetstore-6](https://github.com/mybatis/jpetstore-6), the MyBatis team's
  reference web shop: plain domain classes, mapper interfaces and XML mapper documents.
- **Commit:** `344ef63ddf05dd83cd5bfc325a9e8ef7b143f860` (2026-10-11).
- **Licence:** Apache License 2.0, [`LICENSE.txt`](LICENSE.txt) and the project's `NOTICE` file, reproduced at the end of this document.
- **Taken from:** `src/main/java/org/mybatis/jpetstore/domain/` (the seven persistent classes;
  `Cart` and `CartItem` live in the session and are left out), `…/mapper/*.java` and
  `src/main/resources/org/mybatis/jpetstore/mapper/*.xml` (all seven mappers).

### Schema

`schema.sql` is the project's `src/main/resources/database/jpetstore-hsqldb-schema.sql` at the
same commit: the thirteen tables as the HSQLDB script writes them - its types are T-SQL as they
stand -, every table qualified with `{{schema}}`, the column `timestamp` of `orderstatus`
bracketed and the four indexes left out.

### What was changed

1. **Domain classes and six mapper interfaces are unchanged** apart from the provenance note.
   `AccountMapper.getAccountByUsernameAndPassword` names its two parameters with `@Param`, so its
   statement can bind them by name instead of `#{param1}` and `#{param2}`.
2. **The statements that write are left out** of the mapper documents (`<insert>`, `<update>`):
   the tool translates reads.
3. **The selects are rewritten where the tool reads them only in another form**, and each mapper
   document lists its changes in its note:
   - comma-separated tables (`FROM ITEM I, PRODUCT P WHERE P.PRODUCTID = I.PRODUCTID ...`) are
     written as `INNER JOIN ... ON` with the same conditions - the tool refuses a cross join;
   - `#{value}`, which MyBatis binds to the method's only parameter whatever its name, names that
     parameter (`#{productId}`, `#{orderId}`, ...) - the tool types a parameter from the interface
     by its name.

   The columns the joined selects leave bare (`LISTPRICE`, `NAME`, `STATUS`) and the dotted aliases
   of the item selects (`I.PRODUCTID AS "product.productId"`), with which MyBatis fills `item.product`
   by auto-mapping, stay as the project wrote them: the tool gives a bare column to the row whose
   class declares it and writes a delimited alias delimited, with a record that the nesting of the
   auto-mapping is not carried.

The SQL is the project's HSQLDB SQL, which is also T-SQL as far as these selects go.

---

## The NOTICE file of the project

```text
MyBatis JPetStore
Copyright 2010-2023

This product includes software developed by
The MyBatis Team (http://mybatis.org/).

iBATIS
   This product includes software developed by
   The Apache Software Foundation (http://www.apache.org/).

   Copyright 2010 The Apache Software Foundation

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.

OGNL
//--------------------------------------------------------------------------
//  Copyright (c) 2004, Drew Davidson and Luke Blanshard
//  All rights reserved.
//
//  Redistribution and use in source and binary forms, with or without
//  modification, are permitted provided that the following conditions are
//  met:
//
//  Redistributions of source code must retain the above copyright notice,
//  this list of conditions and the following disclaimer.
//  Redistributions in binary form must reproduce the above copyright
//  notice, this list of conditions and the following disclaimer in the
//  documentation and/or other materials provided with the distribution.
//  Neither the name of the Drew Davidson nor the names of its contributors
//  may be used to endorse or promote products derived from this software
//  without specific prior written permission.
//
//  THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
//  "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
//  LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS
//  FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE
//  COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT,
//  INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING,
//  BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS
//  OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED
//  AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
//  OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF
//  THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH
//  DAMAGE.
//--------------------------------------------------------------------------
```

---

## Changes in the files

The notes below stood as comments in the files until 2026-12-20 and were moved here, so that a prompt holds the code without them. Each note is kept as it was written; "the tool" in them is the program the excerpt was first prepared for. A changed file keeps one line saying that it was modified from its original, as section 4(b) of the Apache License 2.0 asks.

### `Account.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/domain/Account.java.
    Unchanged apart from this note.

### `AccountMapper.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/mapper/AccountMapper.java.
    Changed: the two parameters of getAccountByUsernameAndPassword are named by @Param, so the
    mapper document can bind them by name. See README.md in the folder above.

### `AccountMapper.xml`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/org/mybatis/jpetstore/mapper/AccountMapper.xml.
    Changed: the statements that write (updateAccount, insertAccount, updateProfile,
    insertProfile, updateSignon, insertSignon) are left out; in the selects, the comma-separated
    tables are written as INNER JOIN ... ON with the same conditions; #{param1} and #{param2}
    become #{username} and #{password}. See README.md in the folder above.
    Changed for this input on 2026-12-20: every table name is qualified with {{schema}}.

### `Category.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/domain/Category.java.
    Unchanged apart from this note.

### `CategoryMapper.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/mapper/CategoryMapper.java.
    Unchanged apart from this note.

### `CategoryMapper.xml`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/org/mybatis/jpetstore/mapper/CategoryMapper.xml.
    Unchanged apart from this note.
    Changed for this input on 2026-12-20: every table name is qualified with {{schema}}. The line saying
    that the file was modified from its original was added with it.

### `Item.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/domain/Item.java.
    Unchanged apart from this note.

### `ItemMapper.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/mapper/ItemMapper.java.
    Unchanged apart from this note.

### `ItemMapper.xml`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/org/mybatis/jpetstore/mapper/ItemMapper.xml.
    Changed: the statements that write (updateInventoryQuantity) are left out; in the selects,
    the comma-separated tables are written as INNER JOIN ... ON with the same conditions;
    #{value} becomes #{productId}; #{value} becomes #{itemId}. The columns the original leaves
    bare and its dotted aliases ("product.productId") stay as they are. See README.md in the
    folder above.
    Changed for this input on 2026-12-20: every table name is qualified with {{schema}}.

### `LineItem.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/domain/LineItem.java.
    Unchanged apart from this note.

### `LineItemMapper.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/mapper/LineItemMapper.java.
    Unchanged apart from this note.

### `LineItemMapper.xml`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/org/mybatis/jpetstore/mapper/LineItemMapper.xml.
    Changed: the statements that write (insertLineItem) are left out. See README.md in the
    folder above.
    Changed for this input on 2026-12-20: every table name is qualified with {{schema}}.

### `Order.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/domain/Order.java.
    Unchanged apart from this note.

### `OrderMapper.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/mapper/OrderMapper.java.
    Unchanged apart from this note.

### `OrderMapper.xml`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/org/mybatis/jpetstore/mapper/OrderMapper.xml.
    Changed: the statements that write (insertOrder, insertOrderStatus) are left out; in the
    selects, the comma-separated tables are written as INNER JOIN ... ON with the same
    conditions; #{value} becomes #{orderId}; #{value} becomes #{username}. The columns the
    original leaves bare stay as they are. See README.md in the folder above.
    Changed for this input on 2026-12-20: every table name is qualified with {{schema}}.

### `Product.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/domain/Product.java.
    Unchanged apart from this note.

### `ProductMapper.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/mapper/ProductMapper.java.
    Unchanged apart from this note.

### `ProductMapper.xml`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/org/mybatis/jpetstore/mapper/ProductMapper.xml.
    Changed: in the selects, #{value} becomes #{categoryId}; #{value} becomes #{keywords}. See
    README.md in the folder above.
    Changed for this input on 2026-12-20: every table name is qualified with {{schema}}.

### `Sequence.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/domain/Sequence.java.
    Unchanged apart from this note.

### `SequenceMapper.java`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/java/org/mybatis/jpetstore/mapper/SequenceMapper.java.
    Unchanged apart from this note.

### `SequenceMapper.xml`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/org/mybatis/jpetstore/mapper/SequenceMapper.xml.
    Changed: the statements that write (updateSequence) are left out. See README.md in the
    folder above.
    Changed for this input on 2026-12-20: every table name is qualified with {{schema}}.

### `schema.sql`

    Excerpt note: taken from mybatis/jpetstore-6 at 344ef63, src/main/resources/database/jpetstore-hsqldb-schema.sql.
    Changed: the thirteen tables and their constraints are kept as the HSQLDB script writes them -
    the types int, varchar(n), decimal(10,2) and date are T-SQL as they stand -, every table is
    qualified with {{schema}}, the schema the caller creates, and the column timestamp of
    orderstatus is bracketed, because unbracketed T-SQL reads a column named timestamp as the
    rowversion shorthand. The four indexes are left out; the catalog reads none.

    The test suites put these tables, empty, into a schema of their own as the catalog of the
    excerpt.

This note stood at the top of `schema.sql` until 2026-12-20, where a prompt of the variant `schema` showed it.

### `fixture.sql`

Written for this input on 2026-12-20: the tables of `schema.sql`, then every statement of the project's `src/main/resources/database/jpetstore-hsqldb-dataload.sql` at the same commit with its tables qualified with `{{schema}}`, then four orders of the two sample accounts, three order statuses and six line items, which are not the project's. Its opening note says the same.
