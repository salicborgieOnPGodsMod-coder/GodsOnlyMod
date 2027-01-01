using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.Utilities
{
    public class VanillaBossProgressionGlobalItem : GlobalItem
    {
        public override bool CanUseItem(Item item, Player player)
        {
            string conditionKey = item.type switch
            {
                ItemID.WormFood or ItemID.BloodySpine => NPC.downedBoss1 ? null : "EyeOfCthulhuFirst",
                ItemID.Abeemination or ItemID.ClothierVoodooDoll => NPC.downedBoss2 ? null : "EvilBossFirst",
                ItemID.GuideVoodooDoll => NPC.downedBoss3 ? null : "SkeletronFirst",
                ItemID.MechanicalEye => NPC.downedBoss3 && NPC.downedQueenSlime ? null : "QueenSlimeFirst",
                ItemID.MechanicalSkull => NPC.downedBoss3 && NPC.downedMechBoss2 ? null : "TwinsFirst",
                ItemID.MechanicalWorm => NPC.downedBoss3 && NPC.downedMechBoss2 && NPC.downedMechBoss3 ? null : "PrimeFirst",
                ItemID.TruffleWorm or ItemID.EmpressButterfly => NPC.downedPlantBoss ? null : "PlanteraFirst",
                _ => null
            };

            if (conditionKey == null)
                return true;

            Main.NewText(Language.GetTextValue($"Mods.GodsOnlyMod.TerrariaGods.Progression.{conditionKey}"), Color.OrangeRed);
            return false;
        }
    }
}

