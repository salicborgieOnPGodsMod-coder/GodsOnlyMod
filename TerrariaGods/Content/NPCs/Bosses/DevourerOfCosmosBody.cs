using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.DevourerOfCosmos
{
    public class DevourerOfCosmosBody : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/DevourerOfCosmosPNGs/DevourerOfCosmosBody";

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 150;
            NPC.defense = 85;
            NPC.lifeMax = 375000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
            NPC.color = new Color(215, 70, 255);
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override void AI()
        {
            int previousIndex = (int)NPC.ai[1];
            if (previousIndex < 0 || previousIndex >= Main.maxNPCs || !Main.npc[previousIndex].active)
            {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.active = false;
                return;
            }

            NPC previous = Main.npc[previousIndex];
            Vector2 direction = NPC.DirectionTo(previous.Center);
            if (direction.LengthSquared() == 0f)
                direction = Vector2.UnitX;

            Vector2 oldCenter = NPC.Center;
            NPC.Center = previous.Center - direction * ((NPC.width + previous.width) * 0.42f);
            NPC.velocity = NPC.Center - oldCenter;
            NPC.rotation = direction.ToRotation() + MathHelper.PiOver2;
            NPC.spriteDirection = NPC.direction = direction.X >= 0f ? 1 : -1;
        }
    }
}
