using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Weapons
{
    public class NexusOath : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Weapons/NexusOath";

        public override void SetDefaults()
        {
            Item.damage = 1450;
            Item.DamageType = DamageClass.Melee;
            Item.width = 72;
            Item.height = 72;
            Item.scale = 1.15f;
            Item.useTime = 9;
            Item.useAnimation = 9;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 12f;
            Item.value = Item.sellPrice(platinum: 8);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.NebulaBlaze2;
            Item.shootSpeed = 20f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -2; i <= 2; i++)
            {
                Vector2 shotVelocity = velocity.RotatedBy(MathHelper.ToRadians(i * 7));
#pragma warning disable IDE0058 // Expression value is never used
                Projectile.NewProjectile(source, position, shotVelocity, type, damage, knockback, player.whoAmI);
#pragma warning restore IDE0058 // Expression value is never used
            }

            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Daybreak, 300);
            target.AddBuff(BuffID.ShadowFlame, 300);
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient<OmnipotentSlayer>()
                .AddIngredient<OvergrowthPetals>(15)
                .AddIngredient<SoulOfNature>(10)
                .AddIngredient(ItemID.LunarBar, 25)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
