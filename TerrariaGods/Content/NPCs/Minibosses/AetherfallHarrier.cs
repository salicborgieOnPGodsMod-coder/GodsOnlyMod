using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Minibosses
{
    public class AetherfallHarrier : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Minibosses/DesertMegalodonMini";

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void SetDefaults()
        {
            NPC.width = 92;
            NPC.height = 92;
            NPC.damage = 145;
            NPC.defense = 62;
            NPC.lifeMax = 65000;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.npcSlots = 8f;
            NPC.value = Item.buyPrice(gold: 40);
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.color = new Color(174, 125, 240);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.GodsOnlyMod.TerrariaGods.Bestiary.AetherfallHarrier")));

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.4f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            float angle = NPC.ai[0] * 0.025f;
            Vector2 offset = new Vector2((float)System.Math.Cos(angle) * 230f, -140f + (float)System.Math.Sin(angle * 1.4f) * 90f);
            Vector2 destination = target.Center + offset;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(destination) * 15f, 0.08f);
            NPC.rotation = NPC.velocity.X * 0.018f;
            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 82f == 0f)
            {
                for (int i = -2; i <= 2; i++)
                {
                    Vector2 velocity = NPC.DirectionTo(target.Center).RotatedBy(MathHelper.ToRadians(i * 12f)) * 10f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ProjectileID.ShadowBeamHostile, 52, 1f, Main.myPlayer);
                }
            }
        }

        public override void OnKill() => AetherfallSystem.RecordHarrierDefeat();

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 8, 12));
    }
}
