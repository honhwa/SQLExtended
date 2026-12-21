using System;

namespace SQLExtended.Decryption
{

    /// <summary>One module defined WITH ENCRYPTION, and what is needed to write a valid dummy for it.</summary>
    internal sealed class EncryptedModule
    {
        public string Schema { get; set; }
        public string Name { get; set; }

        /// <summary>Type code from sys.objects — P, V, FN, IF, TF, TR. Decides the shape of the dummy.</summary>
        public string ObjectType { get; set; }

        /// <summary>Owning table of a DML trigger. ALTER TRIGGER has to name it and cannot change it.</summary>
        public string ParentSchema { get; set; }
        public string ParentName { get; set; }

        /// <summary>Version stamp for the memo — a module that changes is decrypted again.</summary>
        public DateTime? ModifyDate { get; set; }

        /// <summary>Set only when a batch spans databases; otherwise the connection's database is used.</summary>
        public string Database { get; set; }

        public string Key => $"{Schema}.{Name}";
    }
}
