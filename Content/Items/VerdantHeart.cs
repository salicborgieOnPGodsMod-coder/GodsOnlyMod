using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Items
{
    public class VerdantHeart : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.buyPrice(gold: 2);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMechBoss1
                && NPC.downedMechBoss2
                && NPC.downedMechBoss3
                && player.ZoneJungle
                && !NPC.AnyNPCs(NPCID.Plantera);
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, NPCID.Plantera);

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddIngredient(ItemID.SoulofSight, 5)
                .AddIngredient(ItemID.SoulofFright, 5)
                .AddIngredient(ItemID.JungleSpores, 15)
                .AddIngredient(ItemID.JungleGrassSeeds, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
