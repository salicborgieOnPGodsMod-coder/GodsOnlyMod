using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Buffs;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Accessories
{
    public class SoulOfGods : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModLoader.TryGetMod("FargowiltasSouls", out Mod fargo))
                {
                    if (fargo.TryFind("SoulofEternity", out ModItem eternity) && ModContent.HasAsset(eternity.Texture))
                        return eternity.Texture;

                    if (fargo.TryFind("UniverseSoul", out ModItem universe) && ModContent.HasAsset(universe.Texture))
                        return universe.Texture;
                }

                if (ModContent.HasAsset("CalamityMod/Items/Accessories/TheSponge"))
                    return "CalamityMod/Items/Accessories/TheSponge";

                return "Terraria/Images/Item_" + ItemID.CelestialShell;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.accessory = true;
            Item.defense = 35;
            Item.value = Item.sellPrice(platinum: 25);
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(255, 190, 85);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Ultimate multi-class god stats
            player.GetDamage(DamageClass.Generic) += 0.45f;
            player.GetCritChance(DamageClass.Generic) += 25f;
            player.GetAttackSpeed(DamageClass.Generic) += 0.25f;
            player.statLifeMax2 += 250;
            player.statManaMax2 += 200;
            player.endurance += 0.20f;
            player.lifeRegen += 12;

            // Movement & Total Immunity
            player.moveSpeed += 0.40f;
            player.wingTimeMax = 999999;
            player.noFallDmg = true;
            player.noKnockback = true;
            player.fireWalk = true;
            player.lavaImmune = true;
            player.magmaStone = true;

            // Debuff Immunities
            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.OnFire3] = true;
            player.buffImmune[BuffID.ShadowFlame] = true;
            player.buffImmune[BuffID.CursedInferno] = true;
            player.buffImmune[BuffID.Frostburn] = true;
            player.buffImmune[BuffID.Venom] = true;

            // Permanent Sovereign Ascension Buff
            player.AddBuff(ModContent.BuffType<SovereignAscensionBuff>(), 2);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ModContent.ItemType<PrimordialAbyssAegis>())
                .AddIngredient(ModContent.ItemType<AbyssalSeraphWings>())
                .AddIngredient(ModContent.ItemType<AbyssalGodslayer>())
                .AddIngredient(ModContent.ItemType<BrimstoneGoddessApocalypse>())
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 150)
                .AddTile(TileID.LunarCraftingStation);

            // Integrates Fargo's Souls Abominable Energy or Calamity Shadowspec Bar if active
            if (ModLoader.TryGetMod("FargowiltasSouls", out Mod fargo) && fargo.TryFind("EternalEnergy", out ModItem eternal))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(eternal.Type, 15);
#pragma warning restore IDE0058 // Expression value is never used
            else if (ModLoader.TryGetMod("CalamityMod", out Mod cal) && cal.TryFind("ShadowspecBar", out ModItem shadowspec))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(shadowspec.Type, 15);
#pragma warning restore IDE0058 // Expression value is never used

#pragma warning disable IDE0058 // Expression value is never used
            recipe.Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
