using Terraria.Achievements;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Content.Achievements
{
    public class HollowSovereignAchievement : ModAchievement
    {
        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(AchievementCategory.Slayer);
            AddNPCKilledCondition(ModContent.NPCType<TheHollowSovereign>());
        }
    }
}
