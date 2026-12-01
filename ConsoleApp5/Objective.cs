namespace QuestProgressTracker
{

    public class Objective
    {
        public string Name { get; set; }
        public int RequiredAmount { get; set; } 
        public int CurrentAmount { get; private set; }

        public Objective(string name, int requiredAmount)
        {
            Name = name;
            RequiredAmount = requiredAmount;
            CurrentAmount = 0;
        }

        public void AddProgress(int amount)
        {
            if (amount < 0)
            {
                throw new Exception("Amount cannot be negative.");
            }
            CurrentAmount += amount;
            if (CurrentAmount > RequiredAmount)
            {
                CurrentAmount = RequiredAmount;
            }
        }
    }
}
