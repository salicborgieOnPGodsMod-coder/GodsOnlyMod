using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Minibosses
{
    public class DesertMegalodonMini : AstralMinibossBase
    {
        protected override string SpriteName => "DesertMegalodonMini";
        protected override Microsoft.Xna.Framework.Color Tint => new Microsoft.Xna.Framework.Color(226, 156, 75);
        protected override int Life => 28000;
        protected override int ContactDamage => 145;
        protected override int Defense => 55;
        protected override int AttackPattern => 1;

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            Main.hardMode && NPC.downedPlantBoss && !Main.dayTime && spawnInfo.Player.ZoneDesert && !NPC.AnyNPCs(Type) ? 0.025f : 0f;

        protected override void AddDrops(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.SharkFin, 1, 12, 20));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 10, 18));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AstralShard>(), 3, 2, 5));
        }
    }
}
