using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.Localization;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class ElectriciteForgeTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/ElectriciteForge";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(45, 165, 245), CreateMapEntryName());
            DustType = DustID.Electric;
            HitSound = SoundID.Tink;
            AdjTiles = new int[] { TileID.Hellforge };
        }
    }

    public class ElectriciteForgeItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/ElectriciteForge";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ElectriciteForgeTile>());
            Item.width = 48;
            Item.height = 32;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 3);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<ElectricOre>(12)
                .AddIngredient(ItemID.HellstoneBar, 15)
                .AddTile(TileID.Hellforge);
            _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.TyrantWarriorDefeated"), () => DownedBossSystem.downedTyrantWarrior));
            _ = recipe.Register();
        }
    }
}
