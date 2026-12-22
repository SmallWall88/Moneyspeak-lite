using System;

namespace MoneySpeakLite
{
    public class FinanceTerm
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Term { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Definition { get; set; } = string.Empty;
        public string Example { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
        public string Notes { get; set; } = string.Empty;

        public override string ToString() => Term;
    }
}
