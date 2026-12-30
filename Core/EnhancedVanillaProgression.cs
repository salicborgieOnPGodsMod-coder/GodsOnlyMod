using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;

namespace GodsOnlyMod.Core
{
    /// <summary>
    /// Enhanced vanilla progression with better item balance and boss difficulty scaling
    /// </summary>
    public class EnhancedVanillaProgression : GlobalItem
    {
        public override void SetDefaults(Item item)
        {
            // Pre-hardmode ore drops improvement
            if (item.type == ItemID.CopperOre || item.type == ItemID.TinOre)
                item.stack *= 2;

            if (item.type == ItemID.IronOre || item.type == ItemID.LeadOre)
                item.stack = (int)(item.stack * 1.5f);

            // Hardmode ore drops
            if (item.type == ItemID.MythrilOre || item.type == ItemID.OrichalcumOre)
                item.stack = (int)(item.stack * 1.3f);

            // Better corruption/crimson ore drops
            if (item.type == ItemID.DemoniteOre || item.type == ItemID.CrimtaneOre)
                item.stack = (int)(item.stack * 1.5f);
        }
    }

    /// <summary>
    /// Enhanced boss difficulty with better rewards
    /// </summary>
    public class EnhancedBossDifficulty : GlobalNPC
    {
        private float difficultyMultiplier = 1f;

        public override void SetDefaults(NPC npc)
        {
            if (!NPC.downedBoss1 && npc.type == NPCID.EyeofCthulhu)
            {
                // Boss difficulty increases based on player progression
                int playerCount = 0;
                for (int i = 0; i < Main.maxPlayers; i++)
                    if (Main.player[i].active)
                        playerCount++;

                difficultyMultiplier = 1f + (playerCount - 1) * 0.3f;
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            // Increased boss loot drops
            if (npc.boss)
            {
                // Boss soul drops (vanilla souls)
                if (npc.type == NPCID.WallofFlesh)
                {
                    npcLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 20, 35));
                    npcLoot.Add(ItemDropRule.Common(ItemID.SoulofSight, 1, 20, 35));
                }

                if (npc.type == NPCID.SkeletronPrime || npc.type == NPCID.TheDestroyer || npc.type == NPCID.Spazmatism)
                {
                    npcLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 25, 45));
                    npcLoot.Add(ItemDropRule.Common(ItemID.SoulofMight, 1, 20, 35));
                }

                if (npc.type == NPCID.MoonLordCore)
                {
                    npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 15, 25));
                    npcLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 30, 50));
                }
            }
        }

        public override void OnKill(NPC npc)
        {
            // Boss defeated announcements
            if (npc.boss && Main.netMode != NetmodeID.Server)
            {
                string bossName = npc.FullName;
                Main.NewText($"{bossName} has been defeated! Progress onwards!", new Color(255, 200, 100));
            }
        }
    }

    /// <summary>
    /// Progressive boss stat scaling for increased difficulty
    /// </summary>
    public class ProgressiveBossScaling : GlobalNPC
    {
        public override void SetDefaults(NPC npc)
        {
            if (!npc.boss)
                return;

            // Scale boss stats based on progression
            float healthMultiplier = 1f;
            float damageMultiplier = 1f;
            float defenseMultiplier = 1f;

            // Sky boss adjustments
            if (NPC.downedPlantBoss && npc.type == NPCID.WyvernHead)
            {
                healthMultiplier = 1.25f;
                damageMultiplier = 1.15f;
            }

            // Hardmode boss scaling
            if (Main.hardMode && npc.type == NPCID.SkeletronPrime)
            {
                healthMultiplier = 1.3f;
                damageMultiplier = 1.2f;
                defenseMultiplier = 1.15f;
            }

            if (Main.hardMode && npc.type == NPCID.TheDestroyer)
            {
                healthMultiplier = 1.25f;
                damageMultiplier = 1.18f;
            }

            if (Main.hardMode && npc.type == NPCID.Spazmatism)
            {
                healthMultiplier = 1.25f;
                damageMultiplier = 1.18f;
            }

            // Moon Lord scaling
            if (NPC.downedPlantBoss && npc.type == NPCID.MoonLordCore)
            {
                healthMultiplier = 1.4f;
                damageMultiplier = 1.3f;
                defenseMultiplier = 1.2f;
            }

            npc.lifeMax = (int)(npc.lifeMax * healthMultiplier);
            npc.damage = (int)(npc.damage * damageMultiplier);
            npc.defense = (int)(npc.defense * defenseMultiplier);
        }
    }

    /// <summary>
    /// Balance changes for existing items
    /// </summary>
    public class ItemBalanceChanges : GlobalItem
    {
        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            // Buff early game swords
            if (item.type == ItemID.WoodenSword || item.type == ItemID.CopperShortsword)
                damage *= 1.15f;

            if (item.type == ItemID.IronShortsword || item.type == ItemID.LeadShortsword)
                damage *= 1.2f;

            // Buff early bows
            if (item.type == ItemID.WoodenBow)
                damage *= 1.2f;

            if (item.type == ItemID.CopperBow || item.type == ItemID.TinBow)
                damage *= 1.15f;

            return;
        }
    }
}
