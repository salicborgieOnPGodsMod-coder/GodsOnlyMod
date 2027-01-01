using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Weapons
{
    public class HellfireGreatsword : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Weapons/HellfireGreatsword";

        public override void SetDefaults()
        {
            Item.damage = 72;
            Item.DamageType = DamageClass.Melee;
            Item.width = 60;
            Item.height = 60;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7f;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(255, 85, 60);

            Item.shoot = ModContent.ProjectileType<HellfireAbyssSlash>();
            Item.shootSpeed = 13f;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 240);
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<FieryGreatsword>())
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 12)
                .AddIngredient(ItemID.HellstoneBar, 15)
                .AddTile(TileID.Hellforge)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
