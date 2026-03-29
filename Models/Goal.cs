using System;

namespace WishGoalApp.Models
{
    public class Goal
    {
        private string _title;
        private string _description;

        public Guid Id { get; private set; }

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва цілі не може бути порожньою");
                _title = value;
            }
        }

        public string Description
        {
            get => _description;
            set => _description = value ?? string.Empty;
        }

        public DateTime CreatedAt { get; private set; }
        public DateTime? Deadline { get; set; }
        public bool IsCompleted { get; set; }
        public int Priority { get; set; } // 1 - високий, 2 - середній, 3 - низький

        
        public Goal(string title, string description, DateTime? deadline = null, int priority = 2)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            CreatedAt = DateTime.Now;
            Deadline = deadline;
            IsCompleted = false;
            Priority = priority;
        }

        
        public void MarkAsCompleted()
        {
            IsCompleted = true;
        }

        public override string ToString()
        {
            string status = IsCompleted ? "✅ Виконано" : "❌ Не виконано";
            string deadlineStr = Deadline.HasValue ? $" до {Deadline.Value:dd.MM.yyyy}" : "";
            string priorityStr = Priority == 1 ? "🔥 Високий" : (Priority == 2 ? "⚡ Середній" : "🍃 Низький");
            return $"{status} | {Title} {deadlineStr} | {priorityStr}";
        }
    }
}