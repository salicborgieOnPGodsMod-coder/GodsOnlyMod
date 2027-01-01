using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public class TrackerOfVoid : TrackedEnemyBase
    {
        protected override string SpriteName => "TrackerOfVoid";
        protected override Color Tint => new Color(122, 79, 235);
        protected override int Life => 5400;
        protected override int ContactDamage => 112;
        protected override int Defense => 42;
        protected override int DropItemType => ModContent.ItemType<AstralShard>();
        protected override int DropChanceDenominator => 1;
        protected override int MinDrop => 2;
        protected override int MaxDrop => 4;
        protected override int AttackPattern => 1;

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            NPC.downedMoonlord && spawnInfo.Player.InModBiome<AstralBiome>() ? 0.08f : 0f;
    }
}
