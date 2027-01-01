using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class AetherfallSigil : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Consumables/UltimateSingularitySigil";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 25);
        }

        public override bool CanUseItem(Player player) => Main.hardMode && NPC.downedMoonlord && AetherfallSystem.CanStart;

        public override bool? UseItem(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)2);
                packet.Send();
            }
            else
            {
                AetherfallSystem.TryStart(player);
            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 8)
                .AddIngredient(ItemID.FallenStar, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
