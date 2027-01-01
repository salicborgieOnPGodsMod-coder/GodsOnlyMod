using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.Consumables;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public class VoidSnail : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Ocean/VoidSnail";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Snail];
            NPCID.Sets.CountsAsCritter[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.Snail);
            NPC.aiStyle = NPCAIStyleID.Snail;
            AIType = NPCID.Snail;
            AnimationType = NPCID.Snail;
            NPC.catchItem = ItemID.Snail;
            NPC.friendly = true;
            NPC.damage = 0;
            NPC.lifeMax = 5;
            NPC.defense = 0;
            NPC.value = 0f;
            NPC.color = new Microsoft.Xna.Framework.Color(112, 73, 177);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return NPC.downedPlantBoss && spawnInfo.Player.InModBiome<VoidDepthsBiome>() ? 0.12f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidSnailShell>(), 1, 1, 2));
        }
    }
}
