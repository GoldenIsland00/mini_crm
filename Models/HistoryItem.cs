using System;

namespace TeamPanelCRM.Models
{
    public class HistoryItem
    {
        public string Id { get; set; }
        public string OwnerId { get; set; }
        public DateTime DayDate { get; set; }
        public int Total { get; set; }
        public string ItemsJson { get; set; }
    }
}
