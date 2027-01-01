using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ElectricWeaver;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class ElectricArchWorm : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Consumables/ElectricArchWorm";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(gold: 15);
            Item.color = new Color(55, 220, 255);
        }

        public override bool CanUseItem(Player player) => DownedBossSystem.downedThunderWeaver && !NPC.AnyNPCs(ModContent.NPCType<ElectricWeaver>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<ElectricWeaver>();
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ThunderousCore>()
                .AddIngredient(ItemID.Wire, 20)
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
