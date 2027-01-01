using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class AstralDeusSigil : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Consumables/AstralDeusSigil";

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
            Item.value = Item.sellPrice(gold: 20);
            Item.color = new Color(160, 100, 255);
        }

        public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<AstralDeus>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                _ = SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<AstralDeus>();
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }

            return true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.FallenStar, 10)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
