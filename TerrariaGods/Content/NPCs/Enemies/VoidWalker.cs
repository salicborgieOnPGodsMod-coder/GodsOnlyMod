using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public class VoidWalker : TrackedEnemyBase
    {
        protected override string SpriteName => "VoidWalker";
        protected override Color Tint => new Color(75, 42, 133);
        protected override int Life => 7600;
        protected override int ContactDamage => 126;
        protected override int Defense => 48;
        protected override int DropItemType => ModContent.ItemType<AbyssalCinder>();
        protected override int DropChanceDenominator => 1;
        protected override int MinDrop => 4;
        protected override int MaxDrop => 8;
        protected override int AttackPattern => 2;

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            NPC.downedMoonlord && spawnInfo.Player.ZoneRockLayerHeight ? 0.06f : 0f;
    }
}
