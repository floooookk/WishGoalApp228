using System;
using System.Collections.Generic;

namespace WishGoalApp.Models
{
    public class WishList
    {
        private string _name;

        public Guid Id { get; private set; }
        public Guid UserId { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название списка не может быть пустым");
                _name = value;
            }
        }

        public DateTime CreatedAt { get; private set; }
        public List<Goal> Goals { get; set; }

        public WishList(string name, Guid userId)
        {
            Id = Guid.NewGuid();
            Name = name;
            UserId = userId;
            CreatedAt = DateTime.Now;
            Goals = new List<Goal>();
        }

        public void AddGoal(Goal goal)
        {
            Goals.Add(goal);
        }

        public void RemoveGoal(Guid goalId)
        {
            Goals.RemoveAll(g => g.Id == goalId);
        }

        public int GetCompletedGoalsCount()
        {
            int count = 0;
            foreach (var goal in Goals)
            {
                if (goal.IsCompleted)
                    count++;
            }
            return count;
        }

        public override string ToString()
        {
            return $"📋 {Name} (ID: {Id}) - Целей: {Goals.Count}, Выполнено: {GetCompletedGoalsCount()}";
        }
    }
}