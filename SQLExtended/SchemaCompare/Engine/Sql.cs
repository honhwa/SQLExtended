using Microsoft.SqlServer.TransactSql.ScriptDom;
using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>Shared ScriptDom settings, so the extractor and the normaliser read SQL the same way.</summary>
    public static class Sql
    {
        public static TSqlParser NewParser() => new TSql170Parser(initialQuotedIdentifiers: true);

        public static Sql170ScriptGenerator NewGenerator() => new(new SqlScriptGeneratorOptions
        {
            KeywordCasing = KeywordCasing.Uppercase,
            IncludeSemicolons = false,
            AlignClauseBodies = false,
            AlignColumnDefinitionFields = false,
            MultilineSelectElementsList = false,
            MultilineWherePredicatesList = false,
            MultilineViewColumnsList = false,
            MultilineInsertTargetsList = false,
            MultilineInsertSourcesList = false,
            AsKeywordOnOwnLine = false,
            NewLineBeforeFromClause = false,
            NewLineBeforeWhereClause = false,
            NewLineBeforeOpenParenthesisInMultilineList = false,
            NewLineBeforeCloseParenthesisInMultilineList = false,
            IndentationSize = 4,
        });

        public const string DefaultSchema = "dbo";
    }
}
