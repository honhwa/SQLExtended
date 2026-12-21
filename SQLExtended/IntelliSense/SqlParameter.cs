using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using System;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Represents a single parameter within a signature.
    /// </summary>
    internal sealed class SqlParameter : IParameter
    {
        public SqlParameter(string name, string documentation, Span locus, Span prettyPrintedLocus, ISignature signature)
        {
            Name = name;
            Documentation = documentation;
            Locus = locus;
            PrettyPrintedLocus = prettyPrintedLocus;
            Signature = signature;
        }

        public string Name { get; }
        public string Documentation { get; }
        public Span Locus { get; }
        public Span PrettyPrintedLocus { get; }
        public ISignature Signature { get; }
    }
}
