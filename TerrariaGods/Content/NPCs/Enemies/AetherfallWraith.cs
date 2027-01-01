using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public class AetherfallWraith : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Enemies/HellfireExpansion/EmberWraith";

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void SetDefaults()
        {
            NPC.width = 42;
            NPC.height = 48;
            NPC.damage = 92;
            NPC.defense = 38;
            NPC.lifeMax = 720;
            NPC.knockBackResist = 0.25f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = Item.buyPrice(silver: 45);
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath3;
            NPC.color = new Color(178, 126, 255);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.GodsOnlyMod.TerrariaGods.Bestiary.AetherfallWraith")));

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.25f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            Vector2 orbit = new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.035f) * 170f, -70f + (float)System.Math.Cos(NPC.ai[0] * 0.027f) * 55f);
            Vector2 desired = target.Center + orbit;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(desired) * 8f, 0.08f);
            NPC.rotation = NPC.velocity.X * 0.025f;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 105f == 0f)
            {
                Vector2 velocity = NPC.DirectionTo(target.Center) * 9f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ProjectileID.ShadowBeamHostile, 34, 1f, Main.myPlayer);
            }
        }

        public override void OnKill()
        {
            AetherfallSystem.RecordWraithDefeat();
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 2, 1, 2));
    }
}
