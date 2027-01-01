using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class StarforgedScale : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(silver: 80);
        }
    }

    public class StarforgedBroodcallerStaff : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 46;
            Item.damage = 620;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 18;
            Item.knockBack = 5f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<StarforgedBroodMinion>();
            Item.shootSpeed = 0f;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 45);
            Item.UseSound = SoundID.Item44;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<StarforgedBroodMinion>()] == 0;
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(ModContent.BuffType<StarforgedBroodcallerBuff>(), 2);
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarforgedScale>(18)
                .AddIngredient(ItemID.LunarBar, 18)
                .AddIngredient(ItemID.FragmentStardust, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class StarforgedBroodcallerAccessory : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 32);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.maxMinions++;
            player.GetDamage(DamageClass.Summon) += 0.12f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarforgedScale>(12)
                .AddIngredient(ItemID.SummonerEmblem)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class StarforgedBroodcallerBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<StarforgedBroodMinion>()] > 0)
                player.buffTime[buffIndex] = 18000;
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }

    public class StarforgedGlaive : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 108;
            Item.height = 108;
            Item.scale = 1.1f;
            Item.damage = 880;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 14f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 38;
            Item.useAnimation = 38;
            Item.autoReuse = false;
            Item.noMelee = false;
            Item.noUseGraphic = false;
            Item.shoot = ProjectileID.None;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 38);
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarforgedScale>(22)
                .AddIngredient(ItemID.LunarBar, 20)
                .AddIngredient(ItemID.FragmentSolar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class StarforgedRecurve : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 66;
            Item.height = 66;
            Item.damage = 540;
            Item.DamageType = DamageClass.Ranged;
            Item.useAmmo = AmmoID.Arrow;
            Item.knockBack = 7f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 18f;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 34);
            Item.UseSound = SoundID.Item5;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarforgedScale>(18)
                .AddIngredient(ItemID.LunarBar, 16)
                .AddIngredient(ItemID.FragmentVortex, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class StarforgedHeartguard : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 38;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 30);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 16;
            player.endurance += 0.05f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarforgedScale>(14)
                .AddIngredient(ItemID.AnkhShield)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    }
}
