using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Signature for a built-in T-SQL function, sourced from the SqlBuiltInFunctions
    /// catalog rather than the schema cache. Highlights the current parameter and shows
    /// the function's description as documentation.
    /// </summary>
    internal sealed class BuiltInFunctionSignature : ISignature
    {
        private IParameter _currentParameter;

        public BuiltInFunctionSignature(SqlBuiltInFunction fn, ITrackingSpan applicableToSpan, int currentParameterIndex)
        {
            ApplicableToSpan = applicableToSpan;

            var paramParts = fn.Parameters.Select(p => p.Display).ToList();
            Content = $"{fn.Name}({string.Join(", ", paramParts)})";
            Documentation = $"{fn.Category} function · returns {fn.ReturnType}\n{fn.Description}";
            PrettyPrintedContent = Content;

            var vsParams = new List<IParameter>();
            int offset = fn.Name.Length + 1; // position just after the '('
            for (int i = 0; i < paramParts.Count; i++)
            {
                var locus = new Span(offset, paramParts[i].Length);
                string doc = fn.Parameters[i].IsOptional ? "Optional parameter." : "Parameter.";
                vsParams.Add(new SqlParameter(paramParts[i], doc, locus, locus, this));
                offset += paramParts[i].Length + 2; // +2 for ", "
            }

            Parameters = new ReadOnlyCollection<IParameter>(vsParams);

            if (currentParameterIndex >= 0 && currentParameterIndex < Parameters.Count)
                _currentParameter = Parameters[currentParameterIndex];
            else if (Parameters.Count > 0)
                _currentParameter = Parameters[0];
        }

        public ITrackingSpan ApplicableToSpan { get; }
        public string Content { get; }
        public string Documentation { get; }
        public ReadOnlyCollection<IParameter> Parameters { get; }
        public string PrettyPrintedContent { get; }

        public IParameter CurrentParameter
        {
            get => _currentParameter;
            internal set
            {
                if (_currentParameter != value)
                {
                    var old = _currentParameter;
                    _currentParameter = value;
                    CurrentParameterChanged?.Invoke(this, new CurrentParameterChangedEventArgs(old, value));
                }
            }
        }

        public event EventHandler<CurrentParameterChangedEventArgs> CurrentParameterChanged;
    }
}
