using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Minibosses
{
    public class CosmicGeneralMini : AstralMinibossBase
    {
        protected override string SpriteName => "CosmicGeneralMini";
        protected override Microsoft.Xna.Framework.Color Tint => new Microsoft.Xna.Framework.Color(112, 80, 245);
        protected override int Life => 56000;
        protected override int ContactDamage => 180;
        protected override int Defense => 72;
        protected override int AttackPattern => 0;

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            NPC.downedMoonlord && spawnInfo.Player.InModBiome<AstralBiome>() && !NPC.AnyNPCs(Type) ? 0.015f : 0f;

        protected override void AddDrops(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AstralShard>(), 1, 12, 20));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AstralBar>(), 1, 8, 14));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulOfWorthy>(), 4));
        }
    }
}
