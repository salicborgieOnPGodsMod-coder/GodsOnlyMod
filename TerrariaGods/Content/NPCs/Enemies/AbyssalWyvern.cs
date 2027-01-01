using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.Material;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public class AbyssalWyvern : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Enemies/AbyssalWyvern";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 48;
            NPC.height = 48;
            NPC.damage = 75;
            NPC.defense = 26;
            NPC.lifeMax = 1400;
            NPC.HitSound = SoundID.NPCHit2;
            NPC.DeathSound = SoundID.NPCDeath2;
            NPC.value = 2500f;
            NPC.knockBackResist = 0.25f;
            NPC.aiStyle = NPCAIStyleID.DemonEye;
            AIType = NPCID.RedDevil;
            NPC.lavaImmune = true;
            NPC.color = new Color(245, 65, 130);

            SpawnModBiomes = new int[] { ModContent.GetInstance<HellfireAbyssBiome>().Type };
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Spawns in the Hellfire Abyss biome during Hardmode
            if (Main.hardMode && spawnInfo.Player.InModBiome<HellfireAbyssBiome>())
                return 0.35f;

            return 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 3, 7));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HellfireGreatsword>(), 15)); // ~6.6% drop
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSoulCore>(), 20));    // 5% drop
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
