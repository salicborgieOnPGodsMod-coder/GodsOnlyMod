using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public abstract class PostSovereignSigil : ModItem
    {
        protected abstract int BossType { get; }
        protected virtual bool ProgressionUnlocked => true;

        public override string Texture => "Terraria/Images/Item_" + ItemID.CelestialSigil;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 25);
        }

        public override bool CanUseItem(Player player) => ProgressionUnlocked && !NPC.AnyNPCs(BossType);

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, BossType);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: BossType);
            }

            return true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentNebula, 10)
                .AddIngredient(ItemID.FragmentVortex, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class HeartOfCthulhuSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<HeartOfCthulhu>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedCosmosSovereign;
    }

    public class CosmosSovereignSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<CosmosSovereign>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedBrimstoneHerald && DownedBossSystem.AllHeraldPillarsDefeated;
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Consumables/CosmosSovereignSigil";

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 20)
                .AddIngredient(ItemID.FragmentSolar, 10)
                .AddIngredient(ItemID.FragmentVortex, 10)
                .AddIngredient(ItemID.FragmentNebula, 10)
                .AddIngredient(ItemID.FragmentStardust, 10)
                .AddIngredient(ModContent.ItemType<HeraldPillarFragment>(), 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class TrueVoidSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<TheTrueVoid>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedCosmosSovereign;
    }

    public class CosmicChampionSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<CosmicChampion>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedTrueVoid;
    }

    public class CosmicVoidSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<TheCosmicVoid>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedCosmicChampion;
    }

    public class TrueCosmosVoidSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<TrueCosmosVoid>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedCosmicVoid;
    }

    public class EricPrimordialLeviathanSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<EricPrimordialLeviathan>();
        protected override bool ProgressionUnlocked => NPC.downedMoonlord;

        public override bool CanUseItem(Player player)
        {
            return base.CanUseItem(player) && EricPrimordialLeviathan.CanSummonAt(player);
        }
    }

    public class CosmosChampionOfVoidSigil : PostSovereignSigil
    {
        protected override int BossType => ModContent.NPCType<CosmosChampionOfVoid>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedEricPrimordialLeviathan;
    }
}
