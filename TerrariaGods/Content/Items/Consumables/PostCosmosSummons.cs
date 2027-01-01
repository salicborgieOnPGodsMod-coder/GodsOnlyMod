using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.CosmicMechs;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.DevourerOfCosmos;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class CosmicVoidCore : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/SummonItems/CosmicWorm")
            ? "CalamityMod/Items/SummonItems/CosmicWorm" : "Terraria/Images/Item_" + ItemID.CelestialSigil;

        public override void SetDefaults() { Item.width = 28; Item.height = 28; Item.maxStack = 20; Item.useTime = 30; Item.useAnimation = 30; Item.useStyle = ItemUseStyleID.HoldUp; Item.consumable = true; Item.rare = ItemRarityID.Purple; Item.color = new Color(215, 70, 255); }
        public override bool CanUseItem(Player player) => DownedBossSystem.downedCosmosHarbinger && !NPC.AnyNPCs(ModContent.NPCType<DevourerOfCosmosHead>());
        public override bool? UseItem(Player player)
        {
#pragma warning disable IDE0058 // Expression value is never used
            if (player.whoAmI == Main.myPlayer) { SoundEngine.PlaySound(SoundID.Roar, player.position); int type = ModContent.NPCType<DevourerOfCosmosHead>(); if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, type); else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type); }
#pragma warning restore IDE0058 // Expression value is never used
            return true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ModContent.ItemType<AbyssalCinder>(), 30).AddTile(TileID.LunarCraftingStation).Register();
    }

    public class BlazingDragonEgg : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/SummonItems/BlessedPhoenixEgg")
            ? "CalamityMod/Items/SummonItems/BlessedPhoenixEgg" : "Terraria/Images/Item_" + ItemID.SolarTablet;

        public override void SetDefaults() { Item.width = 28; Item.height = 28; Item.maxStack = 20; Item.useTime = 30; Item.useAnimation = 30; Item.useStyle = ItemUseStyleID.HoldUp; Item.consumable = true; Item.rare = ItemRarityID.Purple; Item.color = new Color(255, 135, 55); }
        public override bool CanUseItem(Player player) => DownedBossSystem.downedDevourerOfCosmos && !NPC.AnyNPCs(ModContent.NPCType<Yharon>());
        public override bool? UseItem(Player player)
        {
#pragma warning disable IDE0058 // Expression value is never used
            if (player.whoAmI == Main.myPlayer) { SoundEngine.PlaySound(SoundID.Roar, player.position); int t = ModContent.NPCType<Yharon>(); if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, t); else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: t); }
#pragma warning restore IDE0058 // Expression value is never used
            return true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.FragmentSolar, 15).AddIngredient(ModContent.ItemType<AbyssalCinder>(), 35).AddTile(TileID.LunarCraftingStation).Register();
    }

    public class CosmicExoPrism : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicAres_Head";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(150, 220, 255);
        }

        public override bool CanUseItem(Player player) => DownedBossSystem.downedYharonBlazingDragon
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicAres>())
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicArtemis>())
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicApollo>());

        public override bool? UseItem(Player player)
        {
            CosmicMechSummonHelper.Summon(player, ModContent.NPCType<CosmicAres>());
            return true;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.LunarBar, 15)
            .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 40)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public class CosmicArtemisSigil : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicArtemis_Head";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(236, 72, 153);
        }

        public override bool CanUseItem(Player player) => DownedBossSystem.downedCosmicAres
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicAres>())
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicArtemis>())
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicApollo>());

        public override bool? UseItem(Player player)
        {
            CosmicMechSummonHelper.Summon(player, ModContent.NPCType<CosmicArtemis>());
            return true;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ModContent.ItemType<CosmicExoPrism>())
            .AddIngredient(ItemID.LunarBar, 10)
            .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 25)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public class CosmicApolloSigil : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicApollo_Head";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(6, 182, 212);
        }

        public override bool CanUseItem(Player player) => DownedBossSystem.downedCosmicArtemis
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicAres>())
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicArtemis>())
            && !NPC.AnyNPCs(ModContent.NPCType<CosmicApollo>());

        public override bool? UseItem(Player player)
        {
            CosmicMechSummonHelper.Summon(player, ModContent.NPCType<CosmicApollo>());
            return true;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ModContent.ItemType<CosmicArtemisSigil>())
            .AddIngredient(ItemID.LunarBar, 10)
            .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 30)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    internal static class CosmicMechSummonHelper
    {
        public static void Summon(Player player, int bossType)
        {
            if (player.whoAmI != Main.myPlayer)
                return;

            SoundEngine.PlaySound(SoundID.Roar, player.position);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: bossType);
            else
                NPC.SpawnOnPlayer(player.whoAmI, bossType);
        }
    }

    public class BrimstoneGoddessChalice : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/SummonItems/AshesofCalamity")
            ? "CalamityMod/Items/SummonItems/AshesofCalamity" : "Terraria/Images/Item_" + ItemID.GuideVoodooDoll;

        public override void SetDefaults() { Item.width = 28; Item.height = 28; Item.maxStack = 20; Item.useTime = 30; Item.useAnimation = 30; Item.useStyle = ItemUseStyleID.HoldUp; Item.consumable = true; Item.rare = ItemRarityID.Purple; Item.color = new Color(255, 65, 95); }
        public override bool CanUseItem(Player player) => DownedBossSystem.downedCosmicMechs && !NPC.AnyNPCs(ModContent.NPCType<SupremeGoddessCalamitas>());
        public override bool? UseItem(Player player)
        {
#pragma warning disable IDE0058 // Expression value is never used
            if (player.whoAmI == Main.myPlayer) { SoundEngine.PlaySound(SoundID.Roar, player.position); int t = ModContent.NPCType<SupremeGoddessCalamitas>(); if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, t); else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: t); }
#pragma warning restore IDE0058 // Expression value is never used
            return true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.LunarBar, 20).AddIngredient(ModContent.ItemType<AbyssalCinder>(), 50).AddTile(TileID.LunarCraftingStation).Register();
    }
}
