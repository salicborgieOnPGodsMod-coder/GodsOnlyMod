using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public abstract class CosmicMechSigil : ModItem
    {
        protected abstract int MechIndex { get; }
        protected abstract int BossType { get; }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 45);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player) => NPC.downedMoonlord
            && GodsOnlyWorld.DownedStarforgedWorm
            && PreviousMechDefeated
            && !AnyCosmicMechActive;

        protected bool PreviousMechDefeated => MechIndex == 0
            || MechIndex == 1 && GodsOnlyWorld.DownedTumiriz
            || MechIndex == 2 && GodsOnlyWorld.DownedTomiris
            || MechIndex == 3 && GodsOnlyWorld.DownedThumatoz;

        private static bool AnyCosmicMechActive => NPC.AnyNPCs(ModContent.NPCType<Fr2Tumiriz>())
            || NPC.AnyNPCs(ModContent.NPCType<Ds6Tomiris>())
            || NPC.AnyNPCs(ModContent.NPCType<Zx8Thumatoz>())
            || NPC.AnyNPCs(ModContent.NPCType<Va7Thariz>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: BossType);
            else
                NPC.SpawnOnPlayer(player.whoAmI, BossType);
            return true;
        }
    }

    public sealed class TumirizSigil : CosmicMechSigil
    {
        protected override int MechIndex => 0;
        protected override int BossType => ModContent.NPCType<Fr2Tumiriz>();
        public override string Texture => "GodsOnlyMod/Content/Items/CosmicMechs/TumirizSigil";

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.LunarBar, 12)
            .AddIngredient(ItemID.FragmentVortex, 8)
            .AddIngredient(ItemID.FragmentNebula, 8)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public sealed class TomirisSigil : CosmicMechSigil
    {
        protected override int MechIndex => 1;
        protected override int BossType => ModContent.NPCType<Ds6Tomiris>();
        public override string Texture => "GodsOnlyMod/Content/Items/CosmicMechs/TomirisSigil";

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.LunarBar, 14)
            .AddIngredient(ItemID.FragmentNebula, 12)
            .AddIngredient(ItemID.FragmentStardust, 8)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public sealed class ThumatozSigil : CosmicMechSigil
    {
        protected override int MechIndex => 2;
        protected override int BossType => ModContent.NPCType<Zx8Thumatoz>();
        public override string Texture => "GodsOnlyMod/Content/Items/CosmicMechs/ThumatozSigil";

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.LunarBar, 16)
            .AddIngredient(ItemID.FragmentVortex, 14)
            .AddIngredient(ItemID.FragmentStardust, 10)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public sealed class TharizSigil : CosmicMechSigil
    {
        protected override int MechIndex => 3;
        protected override int BossType => ModContent.NPCType<Va7Thariz>();
        public override string Texture => "GodsOnlyMod/Content/Items/CosmicMechs/TharizSigil";

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.LunarBar, 20)
            .AddIngredient(ItemID.FragmentSolar, 14)
            .AddIngredient(ItemID.FragmentVortex, 14)
            .AddIngredient(ItemID.FragmentNebula, 14)
            .AddIngredient(ItemID.FragmentStardust, 14)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
