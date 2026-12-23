using System;

namespace TeamPanelCRM.Models
{
    public class TaskItem
    {
        public string Id { get; set; }
        public string OwnerId { get; set; }
        public string Title { get; set; }
        public int CountValue { get; set; }
        public DateTime DayDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
