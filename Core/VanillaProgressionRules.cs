using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class VanillaProgressionGlobalNPC : GlobalNPC
    {
        public override bool PreAI(NPC npc)
        {
            if (npc.type == NPCID.EyeofCthulhu && !NPC.downedSlimeKing)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.EyeRequiresSlimeKing");

            if ((npc.type == NPCID.EaterofWorldsHead || npc.type == NPCID.BrainofCthulhu) && !NPC.downedBoss1)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.EvilRequiresEye");

            if (npc.type == NPCID.QueenBee && !NPC.downedBoss2)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.QueenBeeRequiresEvil");

            if (npc.type == NPCID.SkeletronHead && !NPC.downedQueenBee)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.SkeletronRequiresQueenBee");

            if (npc.type == NPCID.Deerclops && !NPC.downedBoss3)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.DeerclopsRequiresSkeletron");

            if (npc.type == NPCID.WallofFlesh && (!NPC.downedBoss2 || !NPC.downedQueenBee || !NPC.downedBoss3))
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.WallRequiresPreHardmodeBosses");

            if ((npc.type == NPCID.Retinazer || npc.type == NPCID.Spazmatism) && !Main.hardMode)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.MechanicalRequiresHardmode");

            if ((npc.type == NPCID.Retinazer || npc.type == NPCID.Spazmatism) && !NPC.downedQueenSlime)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.TwinsRequiresQueenSlime");

            if (npc.type == NPCID.SkeletronPrime && !NPC.downedMechBoss2)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.PrimeRequiresTwins");

            if ((npc.type == NPCID.TheDestroyer || npc.type == NPCID.TheDestroyerBody || npc.type == NPCID.TheDestroyerTail)
                && (!NPC.downedMechBoss2 || !NPC.downedMechBoss3))
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.DestroyerRequiresTwinsAndPrime");

            if (npc.type == NPCID.QueenSlimeBoss && !Main.hardMode)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.QueenSlimeRequiresHardmode");

            if (npc.type == NPCID.Plantera && !(NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3))
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.PlanteraRequiresMechs");

            if (npc.type == NPCID.Golem && !NPC.downedPlantBoss)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.GolemRequiresPlantera");

            if (npc.type == NPCID.DukeFishron && !NPC.downedPlantBoss)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.DukeRequiresPlantera");

            if (npc.type == NPCID.CultistBoss && !NPC.downedGolemBoss)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.CultistRequiresGolem");

            if (npc.type == NPCID.HallowBoss && !NPC.downedPlantBoss)
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.EmpressRequiresPlantera");

            if (npc.type == NPCID.MoonLordCore && (!NPC.downedGolemBoss || !NPC.downedAncientCultist))
                return BlockBossSpawn(npc, "Mods.GodsOnlyMod.BossAnnouncements.MoonLordRequiresCultist");

            return true;
        }

        public override void SetDefaults(NPC npc)
        {
            if (npc.ModNPC != null)
                return;

            GodsOnlyConfig config = ModContent.GetInstance<GodsOnlyConfig>();
            float difficulty = config.DifficultyMultiplier * (GodsOnlyWorld.LegendaryWorld ? 1.25f : 1f);

            float lifeMultiplier = 1f;
            float damageMultiplier = 1f;
            float defenseMultiplier = 1f;

            switch (npc.type)
            {
                case NPCID.Retinazer:
                case NPCID.Spazmatism:
                    if (NPC.downedQueenSlime)
                    {
                        lifeMultiplier = 1.75f;
                        damageMultiplier = 1.6f;
                        defenseMultiplier = 1.4f;
                    }
                    else
                    {
                        lifeMultiplier = 1.5f;
                        damageMultiplier = 1.4f;
                        defenseMultiplier = 1.25f;
                    }
                    break;

                case NPCID.SkeletronPrime:
                case NPCID.PrimeCannon:
                case NPCID.PrimeSaw:
                case NPCID.PrimeVice:
                case NPCID.PrimeLaser:
                    lifeMultiplier = 2f;
                    damageMultiplier = 2f;
                    defenseMultiplier = 2f;
                    break;

                case NPCID.TheDestroyer:
                case NPCID.TheDestroyerBody:
                case NPCID.TheDestroyerTail:
                case NPCID.Probe:
                    lifeMultiplier = 4.5f;
                    damageMultiplier = 3.2f;
                    defenseMultiplier = 2f;
                    npc.takenDamageMultiplier *= 0.8f;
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

            if (npc.type == NPCID.Plantera)
                npcLoot.Add(ItemDropRule.Common(ItemID.HallowedBar, 1, 15, 20));
        }

        private static bool BlockBossSpawn(NPC npc, string localizationKey)
        {
            if (Main.netMode != NetmodeID.Server)
                Main.NewText(Language.GetTextValue(localizationKey), Microsoft.Xna.Framework.Color.White);

            npc.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
            return false;
        }
    }

    public class MechanicalProgressionGlobalItem : GlobalItem
    {
        private static readonly Dictionary<int, float> VanillaWeaponAdjustments = new()
        {
            [ItemID.CopperShortsword] = 1.2f, [ItemID.TinShortsword] = 1.2f,
            [ItemID.IronShortsword] = 1.2f, [ItemID.LeadShortsword] = 1.2f,
            [ItemID.SilverShortsword] = 1.2f, [ItemID.TungstenShortsword] = 1.2f,
            [ItemID.GoldShortsword] = 1.2f, [ItemID.PlatinumShortsword] = 1.2f,
            [ItemID.WoodenSword] = 1.2f, [ItemID.CactusSword] = 1.2f,
            [ItemID.BorealWoodSword] = 1.2f, [ItemID.PalmWoodSword] = 1.2f,
            [ItemID.RichMahoganySword] = 1.2f, [ItemID.EbonwoodSword] = 1.2f,
            [ItemID.ShadewoodSword] = 1.2f, [ItemID.AshWoodSword] = 1.2f,
            [ItemID.CopperBroadsword] = 1.2f, [ItemID.TinBroadsword] = 1.2f,
            [ItemID.IronBroadsword] = 1.2f, [ItemID.LeadBroadsword] = 1.2f,
            [ItemID.SilverBroadsword] = 1.2f, [ItemID.TungstenBroadsword] = 1.2f,
            [ItemID.GoldBroadsword] = 1.2f, [ItemID.PlatinumBroadsword] = 1.2f,
            [ItemID.BloodButcherer] = 1.15f, [ItemID.LightsBane] = 1.15f,
            [ItemID.BladeofGrass] = 1.15f, [ItemID.Muramasa] = 1.15f,
            [ItemID.FieryGreatsword] = 1.12f, [ItemID.NightsEdge] = 1.12f,
            [ItemID.BeeKeeper] = 1.12f, [ItemID.Starfury] = 1.12f,
            [ItemID.EnchantedSword] = 1.12f, [ItemID.IceBlade] = 1.12f,
            [ItemID.Katana] = 1.15f,

            [ItemID.WoodenBow] = 1.2f, [ItemID.BorealWoodBow] = 1.2f,
            [ItemID.PalmWoodBow] = 1.2f, [ItemID.RichMahoganyBow] = 1.2f,
            [ItemID.EbonwoodBow] = 1.2f, [ItemID.ShadewoodBow] = 1.2f,
            [ItemID.AshWoodBow] = 1.2f, [ItemID.DemonBow] = 1.15f,
            [ItemID.TendonBow] = 1.15f, [ItemID.MoltenFury] = 1.12f,
            [ItemID.HellwingBow] = 1.12f, [ItemID.Marrow] = 1.12f,
            [ItemID.IceBow] = 1.12f, [ItemID.DartRifle] = 1.1f,
            [ItemID.DaedalusStormbow] = 1.05f, [ItemID.PulseBow] = 1.08f,
            [ItemID.Phantasm] = 1.05f, [ItemID.Tsunami] = 1.05f,
            [ItemID.ElfMelter] = 1.08f,
            [ItemID.CobaltRepeater] = 1.15f, [ItemID.PalladiumRepeater] = 1.15f,
            [ItemID.MythrilRepeater] = 1.12f, [ItemID.OrichalcumRepeater] = 1.12f,
            [ItemID.AdamantiteRepeater] = 1.1f, [ItemID.TitaniumRepeater] = 1.1f,
            [ItemID.HallowedRepeater] = 1.08f, [ItemID.ChlorophyteShotbow] = 1.05f,
            [ItemID.FlintlockPistol] = 1.15f, [ItemID.Musket] = 1.15f,
            [ItemID.TheUndertaker] = 1.15f,

            [ItemID.Minishark] = 1.12f, [ItemID.Boomstick] = 1.12f,
            [ItemID.PhoenixBlaster] = 1.12f, [ItemID.ClockworkAssaultRifle] = 1.1f,
            [ItemID.Megashark] = 1.08f, [ItemID.Uzi] = 1.08f,
            [ItemID.SniperRifle] = 1.05f, [ItemID.TacticalShotgun] = 1.08f,
            [ItemID.ChainGun] = 1.05f, [ItemID.VortexBeater] = 1.05f,
            [ItemID.Xenopopper] = 1.05f, [ItemID.OnyxBlaster] = 1.08f,
            [ItemID.Shotgun] = 1.12f, [ItemID.QuadBarrelShotgun] = 1.12f,
            [ItemID.CandyCornRifle] = 1.1f, [ItemID.NailGun] = 1.12f,
            [ItemID.CoinGun] = 1.05f, [ItemID.StarCannon] = 1.08f,
            [ItemID.SnowmanCannon] = 1.08f, [ItemID.SDMG] = 1.03f,

            [ItemID.WandofSparking] = 1.2f, [ItemID.AmethystStaff] = 1.2f,
            [ItemID.TopazStaff] = 1.2f, [ItemID.SapphireStaff] = 1.2f,
            [ItemID.EmeraldStaff] = 1.2f, [ItemID.RubyStaff] = 1.2f,
            [ItemID.DiamondStaff] = 1.2f, [ItemID.AmberStaff] = 1.2f,
            [ItemID.Vilethorn] = 1.15f, [ItemID.WaterBolt] = 1.15f,
            [ItemID.DemonScythe] = 1.12f, [ItemID.Flamelash] = 1.12f,
            [ItemID.FlowerofFire] = 1.12f, [ItemID.BeeGun] = 1.12f,
            [ItemID.SpaceGun] = 1.12f, [ItemID.LaserRifle] = 1.1f,
            [ItemID.CrystalStorm] = 1.1f, [ItemID.CursedFlames] = 1.1f,
            [ItemID.GoldenShower] = 1.08f, [ItemID.MagnetSphere] = 1.08f,

            [ItemID.VampireFrogStaff] = 1.2f, [ItemID.SlimeStaff] = 1.2f,
            [ItemID.HornetStaff] = 1.15f, [ItemID.ImpStaff] = 1.15f,
            [ItemID.SpiderStaff] = 1.12f, [ItemID.OpticStaff] = 1.1f,
            [ItemID.PirateStaff] = 1.1f, [ItemID.PygmyStaff] = 1.08f,
            [ItemID.RavenStaff] = 1.08f, [ItemID.TempestStaff] = 1.08f,
            [ItemID.XenoStaff] = 1.05f, [ItemID.StardustCellStaff] = 1.05f,
            [ItemID.StardustDragonStaff] = 1.03f, [ItemID.SanguineStaff] = 1.03f,
            [ItemID.Flamarang] = 1.2f
        };

        public override void SetDefaults(Item item)
        {
            if (item.ModItem != null)
                return;

            GodsOnlyConfig config = ModContent.GetInstance<GodsOnlyConfig>();
            if (item.damage > 0)
            {
                float adjustment = VanillaWeaponAdjustments.TryGetValue(item.type, out float value) ? value : 1f;
                item.damage = (int)(item.damage * config.VanillaWeaponDamageMultiplier * adjustment);
            }
            if (item.defense > 0)
                item.defense = (int)(item.defense * config.VanillaArmorDefenseMultiplier);
        }

        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ItemID.DestroyerBossBag || item.type == ItemID.TwinsBossBag || item.type == ItemID.SkeletronPrimeBossBag)
                itemLoot.RemoveWhere(rule => rule is CommonDrop drop && drop.itemId == ItemID.HallowedBar);

            if (item.type == ItemID.DestroyerBossBag)
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnhallowedBar>(), 167));
        }

        public override bool CanUseItem(Item item, Player player)
        {
            if (IsBossSummonItem(item.type))
            {
                int cooldown = player.GetModPlayer<GodsOnlyDrivePlayer>().BossSummonCooldownTicks;
                if (cooldown > 0)
                {
                    if (player.whoAmI == Main.myPlayer && Main.GameUpdateCount % 60 == 0)
                    {
                        int seconds = (cooldown + 59) / 60;
                        Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.BossSummonCooldown", seconds), Microsoft.Xna.Framework.Color.White);
                    }
                    return false;
                }
            }

            if (item.type == ItemID.SuspiciousLookingEye && !NPC.downedSlimeKing)
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.EyeRequiresSlimeKing"));

            if ((item.type == ItemID.WormFood || item.type == ItemID.BloodySpine) && !NPC.downedBoss1)
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.EvilRequiresEye"));

            if (item.type == ItemID.Abeemination && !NPC.downedBoss2)
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.QueenBeeRequiresEvil"));

            if (item.type == ItemID.DeerThing && !NPC.downedBoss3)
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.DeerclopsRequiresSkeletron"));

            if (item.type == ItemID.GuideVoodooDoll && (!NPC.downedBoss2 || !NPC.downedQueenBee || !NPC.downedBoss3))
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.WallRequiresPreHardmodeBosses"));

            if (item.type == ItemID.MechanicalEye && !Main.hardMode)
                return Block(player, "The Mechanical Eye can only be used in Hardmode.");

            if (item.type == ItemID.MechanicalEye && !NPC.downedQueenSlime)
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.TwinsRequiresQueenSlime"));

            if (item.type == ItemID.QueenSlimeCrystal && !Main.hardMode)
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.QueenSlimeRequiresHardmode"));

            if (item.type == ItemID.MechanicalSkull && !NPC.downedMechBoss2)
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.PrimeRequiresTwins"));

            if (item.type == ItemID.MechanicalWorm && (!NPC.downedMechBoss2 || !NPC.downedMechBoss3))
                return Block(player, Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.DestroyerRequiresTwinsAndPrime"));

            if (item.type == ItemID.LihzahrdPowerCell && (!AllMechanicalBossesDown() || !NPC.downedPlantBoss))
                return Block(player, "Defeat all three Mechanical Bosses and Plantera before challenging Golem.");

            if (item.type == ItemID.TruffleWorm && !NPC.downedPlantBoss)
                return Block(player, "Defeat Plantera before summoning Duke Fishron.");

            if (item.type == ItemID.CelestialSigil && (!NPC.downedGolemBoss || !NPC.downedAncientCultist))
                return Block(player, "Defeat Golem and the Lunatic Cultist before summoning the Moon Lord.");

            return base.CanUseItem(item, player);
        }

        public override bool? UseItem(Item item, Player player)
        {
            if (IsBossSummonItem(item.type))
                player.GetModPlayer<GodsOnlyDrivePlayer>().StartBossSummonCooldown();

            return null;
        }

        private static bool IsBossSummonItem(int itemType)
        {
            return itemType == ItemID.SuspiciousLookingEye
                || itemType == ItemID.SlimeCrown
                || itemType == ItemID.WormFood
                || itemType == ItemID.BloodySpine
                || itemType == ItemID.Abeemination
                || itemType == ItemID.DeerThing
                || itemType == ItemID.MechanicalEye
                || itemType == ItemID.MechanicalWorm
                || itemType == ItemID.MechanicalSkull
                || itemType == ItemID.LihzahrdPowerCell
                || itemType == ItemID.TruffleWorm
                || itemType == ItemID.CelestialSigil
                || itemType == ModContent.ItemType<SovereignSigil>()
                || itemType == ModContent.ItemType<MarsCoreSigil>()
                || itemType == ModContent.ItemType<VoidSnailLure>()
                || itemType == ModContent.ItemType<AbyssalTideLure>()
                || itemType == ModContent.ItemType<VoidforgedSigil>()
                || itemType == ModContent.ItemType<VerdantHeart>();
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
