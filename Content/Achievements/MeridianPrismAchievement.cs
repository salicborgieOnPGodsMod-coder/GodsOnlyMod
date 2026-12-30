using Terraria.Achievements;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Content.Achievements
{
    public class MeridianPrismAchievement : ModAchievement
    {
        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(AchievementCategory.Slayer);
            AddNPCKilledCondition(ModContent.NPCType<MeridianPrism>());
        }
    }
}
