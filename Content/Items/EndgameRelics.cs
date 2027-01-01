using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class SovereignGreatblade : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 144;
            Item.height = 144;
            Item.scale = 1.25f;
            Item.damage = 940;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 15f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.autoReuse = false;
            Item.noMelee = false;
            Item.noUseGraphic = false;
            Item.shoot = ProjectileID.None;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 60);
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Nullbreaker>()
                .AddIngredient<VerdantFang>()
                .AddIngredient<AetheriumBlade>()
                .AddIngredient(ItemID.LunarBar, 20)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class RedlineSlipcoil : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 18);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.dashType = DashID.ShieldOfCthulhu;
            player.GetDamage(DamageClass.Melee) += 0.04f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Tabi)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class AetheriumCarapace : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 22);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 18;
            player.endurance += 0.06f;
            player.noKnockback = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AnkhShield)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class CloudstepGreaves : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 20);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.18f;
            player.rocketBoots = 3;
            player.rocketTimeMax += 30;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.TerrasparkBoots)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    [AutoloadEquip(EquipType.Wings)]
    public class StarweftWings : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(220, 8.5f, 3.2f);
        }

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 24);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FishronWings)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class AstralHostToken : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 20);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.maxMinions++;
            player.GetDamage(DamageClass.Summon) += 0.08f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SummonerEmblem)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class GloamWispStaff : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 42;
            Item.damage = 115;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 12;
            Item.knockBack = 3f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<GloamWispMinion>();
            Item.shootSpeed = 0f;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 25);
            Item.UseSound = SoundID.Item44;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<GloamWispMinion>()] == 0;
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(ModContent.BuffType<GloamWispBuff>(), 2);
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 16)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class GloamWispBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<GloamWispMinion>()] > 0)
                player.buffTime[buffIndex] = 18000;
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}
