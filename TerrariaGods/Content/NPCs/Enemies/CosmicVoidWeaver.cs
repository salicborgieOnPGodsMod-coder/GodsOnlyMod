using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies.CosmicVoidWeaver
{
    public class CosmicVoidweaver : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Enemies/CosmicVoidweaver";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 52;
            NPC.height = 52;
            NPC.damage = 135;
            NPC.defense = 45;
            NPC.lifeMax = 8500;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath3;
            NPC.value = 10000f;
            NPC.knockBackResist = 0.1f;
            NPC.aiStyle = NPCAIStyleID.NebulaFloater;
            AIType = NPCID.NebulaBrain;
            NPC.lavaImmune = true;
            NPC.color = new Color(210, 60, 255);

            SpawnModBiomes = new int[] { ModContent.GetInstance<HellfireAbyssBiome>().Type };
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Spawns in the Hellfire Abyss biome after Moon Lord is defeated
            if (NPC.downedMoonlord && spawnInfo.Player.InModBiome<HellfireAbyssBiome>())
                return 0.30f;

            return 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 8, 16));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalInfernoStaff>(), 12));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalHellbow>(), 12));
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
