using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public class JungleSlayer : TrackedEnemyBase
    {
        protected override string SpriteName => "JungleSlayer";
        protected override Color Tint => new Color(78, 210, 105);
        protected override int Life => 720;
        protected override int ContactDamage => 52;
        protected override int Defense => 24;
        protected override int DropItemType => ModContent.ItemType<OvergrowthPetals>();
        protected override int DropChanceDenominator => 1;
        protected override int MinDrop => 1;
        protected override int MaxDrop => 2;
        protected override int AttackPattern => 0;

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            Main.hardMode && spawnInfo.Player.ZoneJungle ? 0.12f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npcLoot);
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulOfNature>(), 8));
        }
    }
}
