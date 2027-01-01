using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Configs;
using GodsOnlyMod.TerrariaGods.Content.Buffs;

namespace GodsOnlyMod.TerrariaGods.Content.Players
{
    public class CosmicGodsPlayer : ModPlayer
    {
        public int NearbyThreatStacks { get; private set; }
        public bool BossNearby { get; private set; }

        public override void PostUpdateEquips()
        {
            NearbyThreatStacks = 0;
            BossNearby = false;
            if (!TerrariaGodsConfig.Instance.ChaosDifficulty)
                return;

            int nearbyEnemies = 0;
            float radiusSquared = 1200f * 1200f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.damage <= 0 || !npc.CanBeChasedBy())
                    continue;
                if (Vector2.DistanceSquared(Player.Center, npc.Center) > radiusSquared)
                    continue;

                nearbyEnemies++;
                BossNearby |= npc.boss;
                if (nearbyEnemies >= 5 && BossNearby)
                    break;
            }

            NearbyThreatStacks = Math.Min(5, nearbyEnemies);
            if (BossNearby || nearbyEnemies >= 3)
                Player.AddBuff(ModContent.BuffType<CosmicGodsPresenceBuff>(), 2);
            else
                NearbyThreatStacks = 0;
        }
    }
}
