using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Weapons
{
    public class OmnipotentSlayer : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Weapons/OmnipotentSlayer";

        public override void SetDefaults()
        {
            Item.damage = 1250;
            Item.DamageType = DamageClass.Melee;
            Item.width = 76;
            Item.height = 76;
            Item.scale = 1.15f;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 10f;
            Item.value = Item.sellPrice(platinum: 5);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.NebulaBlaze2;
            Item.shootSpeed = 18f;
            Item.noMelee = false;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -1; i <= 1; i++)
            {
                Vector2 shotVelocity = velocity.RotatedBy(MathHelper.ToRadians(i * 9));
#pragma warning disable IDE0058 // Expression value is never used
                Projectile.NewProjectile(source, position, shotVelocity, type, damage, knockback, player.whoAmI);
#pragma warning restore IDE0058 // Expression value is never used
            }

            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 300);
            target.AddBuff(BuffID.ShadowFlame, 300);
            target.AddBuff(BuffID.Daybreak, 240);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ItemID.Zenith)
                .AddIngredient(ModContent.ItemType<OvergrowthPetals>(), 20)
                .AddIngredient(ModContent.ItemType<SoulOfNature>(), 20)
                .AddIngredient(ItemID.ChlorophyteBar, 30)
                .AddIngredient(ItemID.LunarBar, 30)
                .AddIngredient(ItemID.FragmentStardust, 20)
                .AddIngredient(ModContent.ItemType<AuricTeslaBar>(), 30)
                .AddTile(TileID.LunarCraftingStation);
            _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.YharonDefeated"), () => DownedBossSystem.downedYharonBlazingDragon));
            _ = recipe.Register();
        }
    }
}
