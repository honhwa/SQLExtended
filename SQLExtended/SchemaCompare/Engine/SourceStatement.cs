using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>One statement (one GO batch member) as written in a source file.</summary>
    public sealed class SourceStatement
    {
        public SourceStatement(string file, string relativePath, string text, bool isSessionSetting)
        {
            File = file;
            RelativePath = relativePath;
            Text = text;
            IsSessionSetting = isSessionSetting;
        }

        public string File { get; }

        public string RelativePath { get; }

        /// <summary>The statement's own text, including any comments that lead it in the batch.</summary>
        public string Text { get; }

        /// <summary>SET ANSI_NULLS / QUOTED_IDENTIFIER / ANSI_PADDING and similar, attached to the object that follows.</summary>
        public bool IsSessionSetting { get; }

        /// <summary>False when the batch didn't parse; the text is then compared as plain text.</summary>
        public bool Parsed { get; set; } = true;
    }
}
