using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Accessories;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class CosmosHarbingerBag : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/TreasureBags/DevourerofGodsBag"))
                    return "CalamityMod/Items/TreasureBags/DevourerofGodsBag";

                if (ModContent.HasAsset("ThoriumMod/Items/BossThePrimordials/PrimordialsTreasureBag"))
                    return "ThoriumMod/Items/BossThePrimordials/PrimordialsTreasureBag";

                return "Terraria/Images/Item_" + ItemID.MoonLordBossBag;
            }
        }

        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 28;
            Item.height = 28;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.color = new Color(220, 70, 255);
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 50, 85));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            itemLoot.Add(ItemDropRule.OneFromOptions(1,
                ModContent.ItemType<AbyssalGodslayer>(),
                ModContent.ItemType<AbyssalInfernoStaff>(),
                ModContent.ItemType<AbyssalHellbow>()
            ));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrimordialAbyssAegis>(), 1));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSeraphWings>(), 1));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCID.MoonLordCore));
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
