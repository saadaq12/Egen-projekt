using System; 

namespace Model
{
    public class Expense
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public decimal Amount { get; set; } =0m;
        public DateTime Date { get; set; } = DateTime.Now;
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public string Notes { get; set; } = "";
        public override string ToString()
        {
            return $"{Title} - {Amount:C} on {Date: yyyy-mm-dd} [{Category?.Name}]";
        }
    }
}