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
    public class AbyssalGodslayer : ModItem
    {
        // Directly borrows a Devourer of Gods (Calamity) or Fargo's Souls weapon sprite -> falls back to Zenith
		public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Weapons/AbyssalGodslayer";

        public override void SetDefaults()
        {
            Item.damage = 890;
            Item.DamageType = DamageClass.Melee;
            Item.width = 76;
            Item.height = 76;
            Item.scale = 1.2f;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 9.5f;
            Item.value = Item.sellPrice(gold: 45);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(215, 70, 255); // Devourer of Gods cosmic magenta-violet tint

            Item.shoot = ProjectileID.NebulaBlaze2;
            Item.shootSpeed = 20f;
        }

        // Swaps to a Devourer of Gods / Cosmic projectile at runtime
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
            {
                if (calamity.TryFind("ExcelsusMain", out ModProjectile excelsusProj))
                    type = excelsusProj.Type;
                else if (calamity.TryFind("NebulaShot", out ModProjectile nebulaProj))
                    type = nebulaProj.Type;
                else if (calamity.TryFind("BrimlashProj", out ModProjectile brimProj))
                    type = brimProj.Type;
            }
        }

        // Fires a 5-projectile cosmic fan on every swing
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -2; i <= 2; i++)
            {
                Vector2 spread = velocity.RotatedBy(MathHelper.ToRadians(6 * i));
#pragma warning disable IDE0058 // Expression value is never used
                Projectile.NewProjectile(source, position, spread, type, damage, knockback, player.whoAmI);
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
                .AddIngredient(ModContent.ItemType<BrimstoneCataclysm>())
                .AddIngredient(ItemID.Zenith)
                .AddIngredient(ItemID.ChlorophyteBar, 30)
                .AddIngredient(ItemID.LunarBar, 30)
                .AddIngredient(ItemID.FragmentSolar, 15)
                .AddIngredient(ItemID.FragmentStardust, 20)
                .AddIngredient(ModContent.ItemType<OvergrowthPetals>(), 25)
                .AddIngredient(ModContent.ItemType<SoulOfNature>(), 20)
                .AddIngredient(ModContent.ItemType<AuricTeslaBar>(), 30)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 30)
                .AddTile(TileID.LunarCraftingStation);
            _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.YharonDefeated"), () => DownedBossSystem.downedYharonBlazingDragon));

            // Also adds Calamity's Cosmilite Bar (Devourer of Gods drop) if Calamity is enabled
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) && calamity.TryFind("CosmiliteBar", out ModItem cosmiliteBar))
            {
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(cosmiliteBar.Type, 10);
#pragma warning restore IDE0058 // Expression value is never used
            }

#pragma warning disable IDE0058 // Expression value is never used
            recipe.Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
