using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class UltimateSingularitySigil : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Consumables/UltimateSingularitySigil";

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.buyPrice(platinum: 1);
        }

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMoonlord
                && NPC.downedEmpressOfLight
                && AllTerrariaGodsBossesDefeated()
                && !NPC.AnyNPCs(ModContent.NPCType<UltimateSingularity>());
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                int bossType = ModContent.NPCType<UltimateSingularity>();
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, bossType);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: bossType);
            }

            return true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.Zenith)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 99)
                .AddIngredient(ModContent.ItemType<AstralShard>(), 99)
                .AddIngredient(ItemID.LunarBar, 99)
                .AddIngredient(ItemID.FragmentSolar, 25)
                .AddIngredient(ItemID.FragmentVortex, 25)
                .AddIngredient(ItemID.FragmentNebula, 25)
                .AddIngredient(ItemID.FragmentStardust, 25)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }

        private static bool AllTerrariaGodsBossesDefeated()
        {
            return DownedBossSystem.downedCrimsonicPerforators
                && DownedBossSystem.downedCorruptedHive
                && DownedBossSystem.downedHellfireWarden
                && DownedBossSystem.downedThunderWeaver
                && DownedBossSystem.downedElectricWeaver
                && DownedBossSystem.downedCosmosHarbinger
                && DownedBossSystem.downedDevourerOfCosmos
                && DownedBossSystem.downedYharonBlazingDragon
                && DownedBossSystem.downedCosmicMechs
                && DownedBossSystem.downedBrimstoneGoddessCalamitas
                && DownedBossSystem.downedAstralDeus
                && DownedBossSystem.downedCosmosSlime
                && DownedBossSystem.downedHarbingerOfSeer
                && DownedBossSystem.downedHarbingerOfSoul
                && DownedBossSystem.downedHarbingerOfSpirit
                && DownedBossSystem.downedHarbingerOfDecay
                && DownedBossSystem.downedHarbingerOfDeath
                && DownedBossSystem.downedHarbingerOfLies
                && DownedBossSystem.downedHarbingerOfTruth
                && DownedBossSystem.downedHarbingerOfCosmos
                && DownedBossSystem.downedHarbingerOfLife
                && DownedBossSystem.downedBrimstoneHerald
                && DownedBossSystem.downedHeartOfCthulhu
                && DownedBossSystem.downedCosmosSovereign
                && DownedBossSystem.downedTrueVoid
                && DownedBossSystem.downedCosmicChampion
                && DownedBossSystem.downedCosmicVoid
                && DownedBossSystem.downedTrueCosmosVoid
                && DownedBossSystem.downedEricPrimordialLeviathan
                && DownedBossSystem.downedCosmosChampionOfVoid
                && DownedBossSystem.downedAstralgelionSlime;
        }
    }
}
