using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items
{
    public class ElectriciteCuirass : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/ElectriciteCuirass";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 8;
            player.GetDamage(DamageClass.Generic) += 0.06f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<ElectricBar>(12)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 8)
                .AddTile(ModContent.TileType<ElectriciteForgeTile>());
            _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.TyrantWarriorDefeated"), () => DownedBossSystem.downedTyrantWarrior));
            _ = recipe.Register();
        }
    }

    public class ElectriciteBlade : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/ElectriciteBlade";

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 42;
            Item.damage = 42;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5.5f;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
                _ = Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.Electric, 0f, 0f, 100, new Color(70, 180, 255), 1.2f);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<ElectricBar>(10)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 5)
                .AddTile(ModContent.TileType<ElectriciteForgeTile>());
            _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.TyrantWarriorDefeated"), () => DownedBossSystem.downedTyrantWarrior));
            _ = recipe.Register();
        }
    }
}
