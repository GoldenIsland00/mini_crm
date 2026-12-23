using System;

namespace TeamPanelCRM.Models
{
    public class MonthlyGoal
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public int ShamsiYear { get; set; }
        public int ShamsiMonth { get; set; }
        public decimal SalesTargetAmount { get; set; }
        public int SalesTargetCount { get; set; }
        public decimal SupportTargetAmount { get; set; }
        public int SupportTargetCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SupportEntry
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public decimal Amount { get; set; }
        public string Title { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
