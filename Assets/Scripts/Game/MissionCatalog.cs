namespace GTAKhan
{
    public class MissionInfo
    {
        public readonly string id, title, brief;
        public readonly int reward;
        public MissionInfo(string id, string title, string brief, int reward)
        {
            this.id = id; this.title = title; this.brief = brief; this.reward = reward;
        }
    }

    /// <summary>
    /// The story campaign list. Stage 1 only reads it (menu shows progress from the save file);
    /// the mission runner that actually plays them is built in Stage 5.
    /// </summary>
    public static class MissionCatalog
    {
        public static readonly MissionInfo[] All =
        {
            new MissionInfo("m01_arrival", "Welcome to Roshanabad", "Meet your cousin Bilal at Chowk Bazaar and pick up the keys to your first car.", 5000),
            new MissionInfo("m02_first_drive", "First Drive", "Drive to Gulshan Market before sunset without wrecking the car.", 8000),
            new MissionInfo("m03_chai_dhaba", "Chai at the Dhaba", "Hear out Haji Sahib's offer over a cup of chai.", 6000),
            new MissionInfo("m04_the_debt", "The Debt", "Collect what the Rana brothers owe your uncle.", 12000),
            new MissionInfo("m05_night_run", "Night Run", "Deliver a sealed package across the city before dawn.", 15000),
            new MissionInfo("m06_rooftops", "Rooftops of the Old City", "Chase a runner across the rooftops of Purana Bazaar.", 12000),
            new MissionInfo("m07_betrayal", "Betrayal", "Find out who sold you out.", 20000),
            new MissionInfo("m08_rule_the_city", "Rule Your City", "Take Shah Alam Chowk and claim the throne.", 50000)
        };

        /// <summary>"DONE", "CURRENT" or "LOCKED".</summary>
        public static string StatusOf(SaveData save, int index)
        {
            if (save == null) return index == 0 ? "CURRENT" : "LOCKED";
            if (save.completedMissions.Contains(All[index].id)) return "DONE";
            return index == save.currentMissionIndex ? "CURRENT" : "LOCKED";
        }
    }
}
