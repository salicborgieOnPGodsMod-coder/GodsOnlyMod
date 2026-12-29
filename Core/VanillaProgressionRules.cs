using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class VanillaProgressionGlobalNPC : GlobalNPC
    {
        public override void SetDefaults(NPC npc)
        {
            if (npc.ModNPC != null)
                return;

            GodsOnlyConfig config = ModContent.GetInstance<GodsOnlyConfig>();
            float difficulty = config.DifficultyMultiplier;

            float lifeMultiplier = 1f;
            float damageMultiplier = 1f;
            float defenseMultiplier = 1f;

            switch (npc.type)
            {
                case NPCID.Retinazer:
            case NPCID.Spazmatism:
                    lifeMultiplier = 1.5f;
                    damageMultiplier = 1.4f;
                    defenseMultiplier = 1.25f;
                    break;

                case NPCID.SkeletronPrime:
                case NPCID.PrimeCannon:
                case NPCID.PrimeSaw:
                case NPCID.PrimeVice:
                case NPCID.PrimeLaser:
                    lifeMultiplier = 2.5f;
                    damageMultiplier = 2f;
                    defenseMultiplier = 2f;
                    break;

                case NPCID.TheDestroyer:
                case NPCID.TheDestroyerBody:
                case NPCID.TheDestroyerTail:
                case NPCID.Probe:
                    lifeMultiplier = 5f;
                    damageMultiplier = 5f;
                    defenseMultiplier = 5f;
                    break;
            }

            if (lifeMultiplier > 1f)
            {
                lifeMultiplier = 1f + (lifeMultiplier - 1f) * difficulty;
                damageMultiplier = 1f + (damageMultiplier - 1f) * difficulty;
                defenseMultiplier = 1f + (defenseMultiplier - 1f) * difficulty;
                npc.lifeMax = (int)(npc.lifeMax * lifeMultiplier);
                npc.damage = (int)(npc.damage * damageMultiplier);
                npc.defense = (int)(npc.defense * defenseMultiplier);
            }
            else if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type])
            {
                float progression = 1f;
                if (Main.hardMode)
                    progression += 0.2f;
                if (NPC.downedMechBoss1)
                    progression += 0.1f;
                if (NPC.downedMechBoss2)
                    progression += 0.1f;
                if (NPC.downedMechBoss3)
                    progression += 0.1f;
                if (NPC.downedPlantBoss)
                    progression += 0.15f;
                if (NPC.downedMoonlord)
                    progression += 0.25f;

                float bossStrength = (config.VanillaBossStatMultiplier - 1f) * progression * difficulty;
                lifeMultiplier = 1f + bossStrength;
                damageMultiplier = 1f + bossStrength * 0.7f;
                npc.lifeMax = (int)(npc.lifeMax * lifeMultiplier);
                npc.damage = (int)(npc.damage * damageMultiplier);
                npc.defense += (int)(8 * progression * difficulty);
            }
            else if (config.ReworkVanillaEnemies && !npc.friendly && !npc.townNPC && npc.lifeMax > 5)
            {
                float progression = 1f;
                if (Main.hardMode)
                    progression += 0.35f;
                if (NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3)
                    progression += 0.35f;
                if (NPC.downedPlantBoss)
                    progression += 0.3f;
                if (NPC.downedMoonlord)
                    progression += 0.5f;

                float enemyMultiplier = 1f + (config.VanillaEnemyStatMultiplier - 1f) * progression * difficulty;
                npc.lifeMax = (int)(npc.lifeMax * enemyMultiplier);
                npc.damage = (int)(npc.damage * (1f + (enemyMultiplier - 1f) * 0.8f));
                npc.defense += (int)((enemyMultiplier - 1f) * npc.defense);
            }

            if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type])
            {
                if (config.EnlargeVanillaBosses)
                    npc.scale *= 1.12f;
                if (config.RecolorVanillaBosses)
                    npc.color = new Microsoft.Xna.Framework.Color(225, 225, 235);
            }
            else if (config.ReworkVanillaEnemies && !npc.friendly && !npc.townNPC && npc.lifeMax > 5)
            {
                if (config.EnlargeVanillaEnemies)
                    npc.scale *= 1.05f;
                if (config.RecolorVanillaEnemies)
                    npc.color = new Microsoft.Xna.Framework.Color(225, 225, 235);
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.TheDestroyer || npc.type == NPCID.SkeletronPrime || npc.type == NPCID.Retinazer || npc.type == NPCID.Spazmatism)
                npcLoot.RemoveWhere(rule => rule is CommonDrop drop && drop.itemId == ItemID.HallowedBar);
        }
    }

    public class MechanicalProgressionGlobalItem : GlobalItem
    {
        public override void SetDefaults(Item item)
        {
            if (item.ModItem != null)
                return;

            GodsOnlyConfig config = ModContent.GetInstance<GodsOnlyConfig>();
            if (item.damage > 0)
                item.damage = (int)(item.damage * config.VanillaWeaponDamageMultiplier);
            if (item.defense > 0)
                item.defense = (int)(item.defense * config.VanillaArmorDefenseMultiplier);
        }

        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ItemID.DestroyerBossBag || item.type == ItemID.TwinsBossBag || item.type == ItemID.SkeletronPrimeBossBag)
                itemLoot.RemoveWhere(rule => rule is CommonDrop drop && drop.itemId == ItemID.HallowedBar);
        }

        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ItemID.MechanicalEye && !Main.hardMode)
                return Block(player, "The Mechanical Eye can only be used in Hardmode.");

            if (item.type == ItemID.MechanicalSkull && !NPC.downedMechBoss2)
                return Block(player, "Defeat the Twins before summoning Skeletron Prime.");

            if (item.type == ItemID.MechanicalWorm && (!NPC.downedMechBoss2 || !NPC.downedMechBoss3))
                return Block(player, "Defeat the Twins and Skeletron Prime before summoning the Destroyer.");

            if (item.type == ItemID.LihzahrdPowerCell && !AllMechanicalBossesDown())
                return Block(player, "Defeat the Twins, Skeletron Prime, and the Destroyer before challenging Plantera.");

            if (item.type == ItemID.TruffleWorm && !NPC.downedPlantBoss)
                return Block(player, "Defeat Plantera before summoning Duke Fishron.");

            if (item.type == ItemID.CelestialSigil && !NPC.downedAncientCultist)
                return Block(player, "Defeat the Lunatic Cultist before summoning the Moon Lord.");

            return base.CanUseItem(item, player);
        }

        private static bool AllMechanicalBossesDown()
        {
            return NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
        }

        private static bool Block(Player player, string message)
        {
            if (player.whoAmI == Main.myPlayer)
                Main.NewText(message, Microsoft.Xna.Framework.Color.White);
            return false;
        }
    }

    public class NoAltarOreGlobalTile : GlobalTile
    {
        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
        {
            if (type == TileID.DemonAltar)
                return false;

            if (type == TileID.PlanteraBulb && (!NPC.downedMechBoss1 || !NPC.downedMechBoss2 || !NPC.downedMechBoss3))
                return false;

            return true;
        }
    }
}
