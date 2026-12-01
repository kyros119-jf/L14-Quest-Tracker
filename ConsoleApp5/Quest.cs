namespace QuestProgressTracker
{
    public class Quest
    {
        private string v;
        private readonly List<Objective> objectives = new List<Objective>();

        public Quest(string v)
        {
            this.v = v;
        }

        public bool IsCompleted
        {
            get
            {
                return objectives.All(o => o.CurrentAmount >= o.RequiredAmount);
            }   
        }

        public void AddObjective(string name, int requiredAmount)
        {
            objectives.Add(new Objective(name, requiredAmount));
        }

        public Objective? GetObjective(string name)
        {
            return objectives.FirstOrDefault(o => o.Name == name);
        }

        public void ProgressObjective(string name, int amount)

        {
            var objective = GetObjective(name);
            if (objective == null)
            {
                throw new Exception($"Objective '{name}' not found.");
            }
            
                    objective.AddProgress(amount);            
        }
    }
}