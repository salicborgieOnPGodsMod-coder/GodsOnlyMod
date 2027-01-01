using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class CosmosSlimeSigil : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.SlimeCrown;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(silver: 50);
        }

        public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<CosmosSlime>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                int bossType = ModContent.NPCType<CosmosSlime>();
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
                .AddIngredient(ItemID.Gel, 30)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}
