namespace SQLExtended.Validation.Models
{

    /// <summary>
    /// A raw dependency row read from <c>sys.sql_expression_dependencies</c> joined to <c>sys.objects</c>.
    /// Plain data — no SQL/VS dependencies — so it can be unit tested without a database.
    /// </summary>
    internal struct RawDependency
    {
        /// <summary>sys.objects.object_id of the referencing module — used to fetch its definition.</summary>
        public int ReferencingId;

        /// <summary>sys.objects type code of the referencing module: V, P, FN, IF, TF, TR.</summary>
        public string ReferencingType;
        public string ReferencingSchema;
        public string ReferencingName;

        public string ReferencedServer;
        public string ReferencedDatabase;
        public string ReferencedSchema;
        public string ReferencedEntity;

        /// <summary>True when sys.sql_expression_dependencies.referenced_id is NULL (could not be bound).</summary>
        public bool ReferencedIdIsNull;

        public bool IsCallerDependent;
        public bool IsAmbiguous;
    }
}
