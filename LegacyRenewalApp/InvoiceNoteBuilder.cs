using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal sealed class InvoiceNoteBuilder
    {
        private readonly List<string> _notes = new List<string>();

        public void Add(string note)
        {
            _notes.Add(note);
        }

        public string Build()
        {
            return string.Join("; ", _notes);
        }
    }
}
