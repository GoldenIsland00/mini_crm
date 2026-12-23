using System;

namespace TeamPanelCRM.Models
{
    public class NoteItem
    {
        public string Id { get; set; }
        public string OwnerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string PackageNo { get; set; }
        public string NoteText { get; set; }
        public DateTime NoteDate { get; set; }
        public bool IsDone { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
