using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Snippets
{

    /// <summary>
    /// A T-SQL code snippet with a short prefix that expands into a template.
    /// </summary>
    internal sealed class SqlSnippet
    {
        /// <summary>Short trigger code (e.g., "sel", "selt", "cte"). This is the only thing that triggers the snippet in completion.</summary>
        [JsonProperty("prefix")]
        public string Code { get; set; }

        /// <summary>Human-readable title shown in the completion list.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>Description shown in the completion tooltip.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// The template body to insert. Newlines are literal \n in JSON.
        /// Supports $placeholder$ variables that are resolved at insertion time:
        /// $date$, $time$, $datetime$, $year$, $month$, $day$,
        /// $user$, $machine$, $dbname$, $server$, $guid$.
        /// Custom placeholders (any name not in the built-in list) become interactive
        /// tab stops when the snippet is expanded via the VS expansion engine.
        /// </summary>
        [JsonProperty("body")]
        public string Body { get; set; }

        /// <summary>
        /// Default values for custom (non-system) placeholders.
        /// Keys are placeholder names without $ delimiters (e.g., "count", "table").
        /// Null or empty means no custom placeholder defaults.
        /// </summary>
        [JsonProperty("defaults", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, string> Defaults { get; set; }
    }
}
