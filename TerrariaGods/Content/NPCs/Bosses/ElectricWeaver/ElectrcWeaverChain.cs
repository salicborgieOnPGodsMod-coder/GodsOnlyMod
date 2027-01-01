using Microsoft.Xna.Framework;
using Terraria;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ElectricWeaver
{
    public static class WormLinkHelper
    {
        public static void FollowParent(NPC npc, float segmentSpacing = 0f)
        {
            int parentIndex = (int)npc.ai[1];
            if (parentIndex < 0 || parentIndex >= Main.maxNPCs || parentIndex == npc.whoAmI || !Main.npc[parentIndex].active)
            {
                npc.life = 0;
                npc.HitEffect();
                npc.active = false;
                return;
            }

            NPC parent = Main.npc[parentIndex];
            npc.realLife = parent.realLife >= 0 ? parent.realLife : parent.whoAmI;
            npc.target = parent.target;

            Vector2 toParent = parent.Center - npc.Center;
            if (toParent.LengthSquared() == 0f)
                toParent = Vector2.UnitX;
            toParent.Normalize();

            float spacing = segmentSpacing > 0f ? segmentSpacing : (npc.width + parent.width) * 0.42f;
            Vector2 oldCenter = npc.Center;
            npc.Center = parent.Center - toParent * spacing;
            npc.velocity = npc.Center - oldCenter;
            npc.rotation = toParent.ToRotation() + MathHelper.PiOver2;
            npc.spriteDirection = npc.direction = toParent.X >= 0f ? 1 : -1;
        }
    }
}
