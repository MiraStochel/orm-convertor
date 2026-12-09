# Notice

The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.

- Every file opens, after the project's own licence header where it has one, with a note that names the project, the commit and the path of the file, and says whether the file was changed. A changed place inside a file has a note of its own. A note begins with `Excerpt note:`.
- `schema.sql` and `fixture.sql` are not files of the project. Their opening note says what they were made from. They hold tables and no rows.
- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of `domain/` and `mapper/`, without their folders.
- Where the description or a note says `README.md`, it means this document. "The tool" in them is the program the excerpt was first prepared for.
- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings.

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
