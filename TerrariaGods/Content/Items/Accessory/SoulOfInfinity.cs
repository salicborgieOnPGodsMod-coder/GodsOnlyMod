using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Players;
using GodsOnlyMod.TerrariaGods.Content.Buffs;
using GodsOnlyMod.TerrariaGods.Content.Items.Material;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;
using GodsOnlyMod.TerrariaGods.Content.Items.Accessories;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Accessory
{
    public class SoulOfInfinity : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Accessory/SoulOfInfinity";

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.accessory = true;
            Item.defense = 75;
            Item.value = Item.sellPrice(platinum: 99);
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(180, 125, 255);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<SoulOfInfinityPlayer>().HasSoulOfInfinity = true;
            player.GetDamage(DamageClass.Generic) += 0.75f;
            player.GetCritChance(DamageClass.Generic) += 45f;
            player.GetAttackSpeed(DamageClass.Generic) += 0.45f;
            player.statLifeMax2 += 700;
            player.statManaMax2 += 400;
            player.lifeRegen += 40;
            player.endurance += 0.40f;
            player.moveSpeed += 0.70f;
            player.wingTimeMax = 999999;
            player.noFallDmg = true;
            player.noKnockback = true;
            player.fireWalk = true;
            player.lavaImmune = true;
            player.magmaStone = true;
            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.OnFire3] = true;
            player.buffImmune[BuffID.ShadowFlame] = true;
            player.buffImmune[BuffID.CursedInferno] = true;
            player.buffImmune[BuffID.Frostburn] = true;
            player.buffImmune[BuffID.Venom] = true;
            player.buffImmune[BuffID.Poisoned] = true;
            player.buffImmune[BuffID.BrokenArmor] = true;
            player.buffImmune[BuffID.Ichor] = true;
            player.buffImmune[BuffID.Confused] = true;
            player.AddBuff(ModContent.BuffType<SovereignAscensionBuff>(), 2);
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Texture2D texture = TextureAssets.Item[Type].Value;
            float time = Main.GlobalTimeWrappedHourly * 4f;
            for (int i = 0; i < 6; i++)
            {
                float angle = time + i * MathHelper.TwoPi / 6f;
                Vector2 offset = angle.ToRotationVector2() * 2.5f;
                spriteBatch.Draw(texture, position + offset, frame, new Color(185, 105, 255, 0) * 0.45f, angle * 0.12f, origin, scale * 1.08f, SpriteEffects.None, 0f);
            }

            spriteBatch.Draw(texture, position, frame, drawColor, 0f, origin, scale, SpriteEffects.None, 0f);
            return false;
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D texture = TextureAssets.Item[Type].Value;
            Vector2 drawPosition = Item.Center - Main.screenPosition;
            Vector2 origin = texture.Size() * 0.5f;
            float time = Main.GlobalTimeWrappedHourly * 3f;
            for (int i = 0; i < 4; i++)
            {
                float angle = time + i * MathHelper.PiOver2;
                spriteBatch.Draw(texture, drawPosition + angle.ToRotationVector2() * 3f, null, new Color(185, 105, 255, 0) * 0.55f, rotation + angle * 0.1f, origin, scale * 1.12f, SpriteEffects.None, 0f);
            }

            return true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient<SoulOfGods>()
                .AddIngredient<SoulOfWorthy>()
                .AddIngredient<NexusOath>()
                .AddIngredient<AbyssalSeraphWings>()
                .AddIngredient<PrimordialAbyssAegis>()
                .AddIngredient<CosmicShield>()
                .AddIngredient<CosmicGauntlet>()
                .AddIngredient<CelesticTracers>()
                .AddIngredient<CinderheartCharm>()
                .AddIngredient<AstralConduit>()
                .AddIngredient<AbyssalSoulCore>()
                .AddIngredient<CosmicSingularityCore>()
                .AddIngredient<ThanatosReactor>()
                .AddIngredient<InfiniteEmber>()
                .AddIngredient<InfiniteStar>()
                .AddIngredient<InfiniteVoid>()
                .AddIngredient<InfiniteGod>()
                .AddIngredient<UltimateSingularityCore>()
                .AddIngredient(ItemID.Zenith)
                .AddIngredient(ItemID.CelestialShell)
                .AddIngredient(ItemID.FragmentSolar, 25)
                .AddIngredient(ItemID.FragmentVortex, 25)
                .AddIngredient(ItemID.FragmentNebula, 25)
                .AddIngredient(ItemID.FragmentStardust, 25)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
