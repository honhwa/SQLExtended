using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using SQLExtended.Cache.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Represents a single signature (parameter list) for a stored procedure or function.
    /// </summary>
    internal sealed class SqlSignature : ISignature
    {
        private IParameter _currentParameter;

        public SqlSignature(
            string schemaName, string objectName, string objectTypeDisplay,
            IReadOnlyList<CachedParameter> parameters,
            ITrackingSpan applicableToSpan,
            int currentParameterIndex)
        {
            ApplicableToSpan = applicableToSpan;

            var paramParts = new List<string>();
            var vsParams = new List<IParameter>();
            int contentStart = $"{schemaName}.{objectName}(".Length;

            foreach (var p in parameters.OrderBy(p => p.Ordinal))
            {
                string part = FormatParameter(p);
                paramParts.Add(part);
            }

            Content = $"{schemaName}.{objectName}({string.Join(", ", paramParts)})";
            Documentation = objectTypeDisplay;
            PrettyPrintedContent = Content;

            int offset = contentStart;
            for (int i = 0; i < paramParts.Count; i++)
            {
                var span = new Span(offset, paramParts[i].Length);
                var locus = new Span(offset, paramParts[i].Length);
                var param = new SqlParameter(
                    paramParts[i],
                    FormatParameterDoc(parameters.OrderBy(p => p.Ordinal).ElementAt(i)),
                    locus, span, this);
                vsParams.Add(param);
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
                    CurrentParameterChanged?.Invoke(this,
                        new CurrentParameterChangedEventArgs(old, value));
                }
            }
        }

        public event EventHandler<CurrentParameterChangedEventArgs> CurrentParameterChanged;

        private static string FormatParameter(CachedParameter p)
        {
            string type = p.DataType ?? "unknown";
            string output = p.IsOutput ? " OUTPUT" : "";
            string def = p.HasDefault ? " = default" : "";
            return $"{p.ParameterName} {type}{output}{def}";
        }

        private static string FormatParameterDoc(CachedParameter p)
        {
            string type = p.DataType ?? "unknown";
            var parts = new List<string> { type };
            if (p.IsOutput) parts.Add("OUTPUT");
            if (p.HasDefault) parts.Add("has default value");
            return string.Join(", ", parts);
        }
    }
}
