using System;
using System.Collections.Generic;

namespace CouplesNexus.Models.ViewModels
{
    public class DiaryViewModel
    {
        public List<DiaryEntry> MyEntries { get; set; } = new();
        public List<DiaryEntry> PartnerEntries { get; set; } = new();
        public string PartnerName { get; set; } = "Партнер";

        // Поля для поиска
        public string? SearchQuery { get; set; }
        public DateTime? SearchDate { get; set; }
    }
}