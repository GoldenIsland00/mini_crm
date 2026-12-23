using System;

namespace TeamPanelCRM.Models
{
    public class Lead
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Company { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Source { get; set; }
        public string Stage { get; set; }          // new, contacted, qualified, proposal, won, lost
        public decimal ValueAmount { get; set; }
        public DateTime? FollowupDate { get; set; }
        public string AssignedTo { get; set; }
        public string CreatedBy { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
    }

    public static class LeadStages
    {
        public static readonly string[] Ids = { "new", "contacted", "qualified", "proposal", "won", "lost" };
        public static readonly string[] Labels =
        {
            "سرنخ جدید",
            "تماس گرفته‌شده",
            "واجد شرایط",
            "ارسال پیشنهاد",
            "موفق / فروش",
            "از دست‌رفته"
        };

        public static string GetLabel(string id)
        {
            for (int i = 0; i < Ids.Length; i++)
                if (Ids[i] == id) return Labels[i];
            return Labels[0];
        }
    }
}
