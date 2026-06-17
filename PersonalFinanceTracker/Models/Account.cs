namespace PersonalFinanceTracker.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal OpeningBalance { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
