using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class BabyDragonWhistle : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/SummonItems/ExoticPheromones"))
                    return "CalamityMod/Items/SummonItems/ExoticPheromones";

                return "Terraria/Images/Item_" + ItemID.SolarTablet;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Red;
            Item.color = new Color(255, 190, 80);
        }

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMoonlord && !NPC.AnyNPCs(ModContent.NPCType<Yaron>());
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
#pragma warning disable IDE0058 // Expression value is never used
                SoundEngine.PlaySound(SoundID.Roar, player.position);
#pragma warning restore IDE0058 // Expression value is never used
                int type = ModContent.NPCType<Yaron>();

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient(ItemID.FragmentSolar, 10)
                .AddIngredient(ItemID.Feather, 10)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 20)
                .AddIngredient(ItemID.LunarBar, 20)
                .AddIngredient(ItemID.FragmentStardust, 15)
                .AddIngredient(ItemID.FragmentNebula, 10)
                .AddIngredient(ItemID.FragmentVortex, 15)
                .AddIngredient(ItemID.HallowedBar, 20)
                .AddIngredient(ItemID.SoulofMight, 25)
                .AddIngredient(ItemID.SoulofSight, 35)
                .AddIngredient(ItemID.SoulofFright, 35)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
