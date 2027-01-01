using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion
{
    public abstract class CosmicExpansionWeapon : ModItem
    {
        protected abstract int BaseItem { get; }
        protected abstract int BaseDamage { get; }
        protected abstract DamageClass ItemDamageClass { get; }

        public override string Texture => $"Terraria/Images/Item_{BaseItem}";

        public override void SetDefaults()
        {
            Item.CloneDefaults(BaseItem);
            Item.damage = BaseDamage;
            Item.DamageType = ItemDamageClass;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 40);
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class CosmicStarbreaker : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.StarWrath;
        protected override int BaseDamage => 260;
        protected override DamageClass ItemDamageClass => DamageClass.Melee;
    }

    public class CosmicRepeater : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.SDMG;
        protected override int BaseDamage => 170;
        protected override DamageClass ItemDamageClass => DamageClass.Ranged;
    }

    public class CosmicHalberd : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.DayBreak;
        protected override int BaseDamage => 230;
        protected override DamageClass ItemDamageClass => DamageClass.Melee;
    }

    public class CosmicPrism : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.LastPrism;
        protected override int BaseDamage => 155;
        protected override DamageClass ItemDamageClass => DamageClass.Magic;
    }

    public class CosmicNebulaCannon : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.NebulaBlaze;
        protected override int BaseDamage => 190;
        protected override DamageClass ItemDamageClass => DamageClass.Magic;
    }

    public class CosmicSolarEruption : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.SolarEruption;
        protected override int BaseDamage => 240;
        protected override DamageClass ItemDamageClass => DamageClass.Melee;
    }

    public class CosmicPhantasm : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.Phantasm;
        protected override int BaseDamage => 185;
        protected override DamageClass ItemDamageClass => DamageClass.Ranged;
    }

    public class CosmicStardustStaff : CosmicExpansionWeapon
    {
        protected override int BaseItem => ItemID.StardustDragonStaff;
        protected override int BaseDamage => 170;
        protected override DamageClass ItemDamageClass => DamageClass.Summon;
    }

    public class CosmicSingularityCore : ModItem
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.CelestialShell}";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.defense = 8;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 50);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.10f;
            player.GetCritChance(DamageClass.Generic) += 8f;
            player.moveSpeed += 0.15f;
            player.statLifeMax2 += 50;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentNebula, 10)
                .AddIngredient(ItemID.FragmentSolar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class ThanatosReactor : ModItem
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.WormScarf}";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.defense = 14;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 50);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.endurance += 0.08f;
            player.lifeRegen += 3;
            player.noKnockback = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentVortex, 10)
                .AddIngredient(ItemID.FragmentStardust, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
