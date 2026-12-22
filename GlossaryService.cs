using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MoneySpeakLite
{
    public class GlossaryService
    {
        private readonly string _dataPath;
        private List<FinanceTerm> _terms = new();

        public IReadOnlyList<FinanceTerm> Terms => _terms;

        public GlossaryService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var folder = Path.Combine(appData, "MoneySpeakLite");
            Directory.CreateDirectory(folder);

            _dataPath = Path.Combine(folder, "glossary.json");

            Load();
        }

        private void Load()
        {
            if (File.Exists(_dataPath))
            {
                try
                {
                    string json = File.ReadAllText(_dataPath);
                    _terms = JsonSerializer.Deserialize<List<FinanceTerm>>(json) ?? GetDefaultTerms();
                }
                catch
                {
                    _terms = GetDefaultTerms();
                }
            }
            else
            {
                _terms = GetDefaultTerms();
                Save();
            }
        }

        public void Save()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(_terms, options);
            File.WriteAllText(_dataPath, json);
        }

        public IEnumerable<string> GetCategories()
        {
            return _terms
                .Select(t => t.Category)
                .Distinct()
                .OrderBy(c => c);
        }

        public IEnumerable<FinanceTerm> Search(string? query, string? category, bool favoritesOnly)
        {
            query ??= string.Empty;
            category ??= "All";

            var q = _terms.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                string lowered = query.ToLowerInvariant();
                q = q.Where(t =>
                    t.Term.ToLowerInvariant().Contains(lowered) ||
                    t.Definition.ToLowerInvariant().Contains(lowered) ||
                    t.Example.ToLowerInvariant().Contains(lowered));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                q = q.Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            if (favoritesOnly)
            {
                q = q.Where(t => t.IsFavorite);
            }

            return q.OrderBy(t => t.Term);
        }

        private List<FinanceTerm> GetDefaultTerms()
        {
            return new List<FinanceTerm>
            {
                new FinanceTerm
                {
                    Term = "APR",
                    Category = "Credit & Loans",
                    Definition = "APR (Annual Percentage Rate) is the yearly cost of borrowing money, including interest and some fees.",
                    Example = "If a credit card has a 24% APR, it costs about 2% per month when you carry a balance."
                },
                new FinanceTerm
                {
                    Term = "Amortization",
                    Category = "Credit & Loans",
                    Definition = "Amortization is the process of paying off a loan over time with regular payments.",
                    Example = "A 30-year mortgage is amortized, meaning each monthly payment slowly reduces the balance."
                },
                new FinanceTerm
                {
                    Term = "Compound Interest",
                    Category = "Savings & Investing",
                    Definition = "Compound interest is interest earned on both your original money and the interest it has already earned.",
                    Example = "If $1,000 earns 5% interest, next year you earn interest on $1,050, not just $1,000."
                },
                new FinanceTerm
                {
                    Term = "Escrow",
                    Category = "Home & Real Estate",
                    Definition = "Escrow is an account where a neutral third party holds money until a deal is complete.",
                    Example = "Your mortgage payment may include extra money that goes into escrow to pay property taxes and insurance."
                },
                new FinanceTerm
                {
                    Term = "Principal",
                    Category = "Credit & Loans",
                    Definition = "Principal is the original amount of money you borrowed or invested, not including interest.",
                    Example = "If you borrow $10,000, that $10,000 is your principal."
                },
                new FinanceTerm
                {
                    Term = "Credit Score",
                    Category = "Credit & Loans",
                    Definition = "A credit score is a number that shows how risky it may be to lend you money.",
                    Example = "A higher credit score can help you qualify for lower interest rates."
                },
                new FinanceTerm
                {
                    Term = "Budget",
                    Category = "Budgeting",
                    Definition = "A budget is a plan for how you will spend and save your money over a period of time.",
                    Example = "You can make a monthly budget that lists your income and all of your expenses."
                },
                new FinanceTerm
                {
                    Term = "Emergency Fund",
                    Category = "Savings & Investing",
                    Definition = "An emergency fund is money you set aside to cover unexpected expenses.",
                    Example = "Many experts suggest saving 3–6 months of expenses in an emergency fund."
                }
            };
        }
    }
}
