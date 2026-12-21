using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.SchemaCompare.Engine;

public enum SchemaObjectType
{
    Schema,
    Table,
    View,
    Procedure,
    Function,
    Trigger,
    DatabaseTrigger,
    TableType,
    UserDefinedType,
    Sequence,
    Synonym,
    User,
    Role,
    Login,
    Permissions,
    ExtendedProperties,
    Other,
}
