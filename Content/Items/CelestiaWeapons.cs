using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class CelestiaStarblade : ModItem
    {
        public override string Texture => "GodsOnlyMod/Content/Items/AetheriumBlade";

        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 620;
            Item.DamageType = ModContent.GetInstance<CelestiaDamageClass>();
            Item.mana = 8;
            Item.knockBack = 10f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.autoReuse = true;
            Item.noMelee = false;
            Item.noUseGraphic = false;
            Item.shoot = ModContent.ProjectileType<CelestiaStarProjectile>();
            Item.shootSpeed = 13f;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(platinum: 1);
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SovereignGreatblade>()
                .AddIngredient<StarforgedScale>(20)
                .AddIngredient(ItemID.FragmentStardust, 12)
                .AddIngredient(ItemID.FragmentNebula, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
