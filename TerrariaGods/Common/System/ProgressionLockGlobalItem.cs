using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalItems
{
    public class ProgressionLockGlobalItem : GlobalItem
    {
        public override bool CanUseItem(Item item, Player player)
        {
            // --- PRE-HARDMODE BOSS LOCKS ---
            // Eye of Cthulhu requires King Slime
            if (item.type == ItemID.SuspiciousLookingEye && !NPC.downedSlimeKing)
                return BlockSummon(player, "King Slime must be defeated before awakening the Eye of Cthulhu!");

            // Eater of Worlds / Brain of Cthulhu requires Eye of Cthulhu
            if ((item.type == ItemID.WormFood || item.type == ItemID.BloodySpine) && !NPC.downedBoss1)
                return BlockSummon(player, "The Eye of Cthulhu must fall before challenging the World Evil!");

            // Queen Bee requires EoW or BoC
            if (item.type == ItemID.Abeemination && !NPC.downedBoss2)
                return BlockSummon(player, "The Eater of Worlds or Brain of Cthulhu must be defeated before summoning Queen Bee!");

            // Skeletron (Clothier Voodoo Doll) requires Queen Bee
            if (item.type == ItemID.ClothierVoodooDoll && !NPC.downedQueenBee)
                return BlockSummon(player, "Queen Bee must be defeated before breaking Skeletron's curse!");

            // Wall of Flesh (Guide Voodoo Doll) requires Skeletron
            if (item.type == ItemID.GuideVoodooDoll && !NPC.downedBoss3)
                return BlockSummon(player, "Skeletron must be defeated before sacrificing the Guide!");

            // --- HARDMODE MECHANICAL BOSS LOCKS (Queen Slime -> Twins -> Prime -> Destroyer) ---
            if (item.type == ItemID.MechanicalEye && !NPC.downedQueenSlime)
                return BlockSummon(player, "Queen Slime must be defeated before summoning The Twins!");
            // 1st Mech: The Twins follow Queen Slime.
            // 2nd Mech: Skeletron Prime requires The Twins (downedMechBoss2)
            if (item.type == ItemID.MechanicalSkull && !NPC.downedMechBoss2)
                return BlockSummon(player, "The Twins must be defeated before summoning Skeletron Prime!");

            // 3rd Mech: The Destroyer requires Skeletron Prime (downedMechBoss3)
            if (item.type == ItemID.MechanicalWorm && (!NPC.downedMechBoss2 || !NPC.downedMechBoss3))
                return BlockSummon(player, "Both The Twins and Skeletron Prime must fall before awakening The Destroyer!");

            // --- POST-MECH LOCKS ---
            // Golem (Lihzahrd Power Cell) requires Plantera
            if (item.type == ItemID.LihzahrdPowerCell && !NPC.downedPlantBoss)
                return BlockSummon(player, "Plantera must be defeated before activating the Lihzahrd Altar!");

            // Duke Fishron (Truffle Worm) requires Plantera
            if (item.type == ItemID.TruffleWorm && !NPC.downedPlantBoss)
                return BlockSummon(player, "The ocean's apex terror refuses to surface until Plantera is slain!");

            // Empress of Light (Prismatic Lacewing) requires Plantera
            if (item.type == ItemID.EmpressButterfly && !NPC.downedPlantBoss)
                return BlockSummon(player, "The Hallow's Empress will not answer until Plantera is defeated!");

            // Moon Lord (Celestial Sigil) requires Lunatic Cultist
            if (item.type == ItemID.CelestialSigil && !NPC.downedAncientCultist)
                return BlockSummon(player, "The Lunatic Cultist must be defeated before calling the Moon Lord!");

            return base.CanUseItem(item, player);
        }

        private static bool BlockSummon(Player player, string message)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                Main.NewText(message, new Color(255, 75, 75));
            }
            return false;
        }
    }
}

