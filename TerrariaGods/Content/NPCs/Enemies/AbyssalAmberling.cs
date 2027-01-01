using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public class AbyssalEmberling : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Enemies/AbyssalEmberling";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 30;
            NPC.damage = 32;
            NPC.defense = 10;
            NPC.lifeMax = 110;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 300f;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = NPCAIStyleID.Bat;
            AIType = NPCID.Hellbat;
            NPC.lavaImmune = true;
            NPC.color = new Color(210, 60, 220);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Spawns in The Underworld at any point (including Pre-Hardmode)
            return spawnInfo.Player.ZoneUnderworldHeight ? 0.25f : 0f;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame);
                d.noGravity = true;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 1, 3));
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
