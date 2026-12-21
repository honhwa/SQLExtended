using System;

namespace SQLExtended.Validation
{

    /// <summary>Progress update reported while validation runs: how many databases are done, the total, and a status line.</summary>
    internal readonly struct ValidationProgress
    {
        public ValidationProgress(int completed, int total, string message)
        {
            Completed = completed;
            Total = total;
            Message = message;
        }

        public int Completed { get; }
        public int Total { get; }
        public string Message { get; }
    }
}
