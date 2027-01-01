using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Weapons
{
    public abstract class InfinitySword : ModItem
    {
        protected abstract string AssetName { get; }
        protected abstract int Damage { get; }
        protected abstract int SwingTime { get; }
        protected abstract int ProjectileType { get; }

        public override string Texture => $"GodsOnlyMod/TerrariaGods/Content/Items/Weapons/{AssetName}";

        public override void SetDefaults()
        {
            Item.damage = Damage;
            Item.DamageType = DamageClass.Melee;
            Item.width = 82;
            Item.height = 82;
            Item.scale = 1.15f;
            Item.useTime = SwingTime;
            Item.useAnimation = SwingTime;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 12f;
            Item.value = Item.sellPrice(platinum: 5);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.shoot = ProjectileType;
            Item.shootSpeed = 22f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -2; i <= 2; i++)
            {
                Vector2 shotVelocity = velocity.RotatedBy(MathHelper.ToRadians(i * 7));
                _ = Projectile.NewProjectile(source, position, shotVelocity, type, damage, knockback, player.whoAmI);
            }

            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Daybreak, 300);
            target.AddBuff(BuffID.ShadowFlame, 240);
        }
    }

    public class GalaxiaDestroyer : InfinitySword
    {
        protected override string AssetName => "GalaxiaDestroyer";
        protected override int Damage => 4200;
        protected override int SwingTime => 9;
        protected override int ProjectileType => ProjectileID.StarWrath;

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.Zenith)
                .AddIngredient<OmnipotentSlayer>()
                .AddIngredient<AuricTeslaBar>(40)
                .AddIngredient(ItemID.FragmentStardust, 35)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class Annihilator : InfinitySword
    {
        protected override string AssetName => "Annihilator";
        protected override int Damage => 3700;
        protected override int SwingTime => 10;
        protected override int ProjectileType => ProjectileID.NebulaBlaze2;

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient<AbyssalGodslayer>()
                .AddIngredient<AuricTeslaBar>(30)
                .AddIngredient<AbyssalCinder>(60)
                .AddIngredient<SoulOfNature>(20)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class Obliterator : InfinitySword
    {
        protected override string AssetName => "Obliterator";
        protected override int Damage => 4000;
        protected override int SwingTime => 11;
        protected override int ProjectileType => ProjectileID.TerraBeam;

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient<NexusOath>()
                .AddIngredient(ItemID.Zenith)
                .AddIngredient(ItemID.LunarBar, 50)
                .AddIngredient(ItemID.FragmentVortex, 30)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class Murakatana : InfinitySword
    {
        protected override string AssetName => "Murakatana";
        protected override int Damage => 3600;
        protected override int SwingTime => 7;
        protected override int ProjectileType => ProjectileID.DeathSickle;

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.TerraBlade)
                .AddIngredient<AbyssalGodslayer>()
                .AddIngredient<AuricTeslaBar>(25)
                .AddIngredient(ItemID.FragmentSolar, 25)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class ArchOfTheCosmos : InfinitySword
    {
        protected override string AssetName => "ArchOfTheCosmos";
        protected override int Damage => 7200;
        protected override int SwingTime => 8;
        protected override int ProjectileType => ModContent.ProjectileType<CosmicArcProjectile>();

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<GalaxiaDestroyer>()
                .AddIngredient<AuricTeslaBar>(60)
                .AddIngredient<HeraldPillarFragment>(12)
                .AddIngredient(ItemID.FragmentNebula, 30)
                .AddTile(ModContent.TileType<AuricTeslaAnvilTile>());
#pragma warning disable IDE0058 // Expression value is never used
            recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.CosmosSovereignDefeated"), () => DownedBossSystem.downedCosmosSovereign));
            recipe.Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
