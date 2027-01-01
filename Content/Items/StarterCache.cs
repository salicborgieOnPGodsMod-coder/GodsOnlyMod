using System;
using System.Globalization;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class StarterCache : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Blue;
            Item.consumable = true;
            Item.value = Item.buyPrice(silver: 50);
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            AddOptionalItem(itemLoot, "CalamityMod", "WulfrumScrap", 25);
            AddOptionalItem(itemLoot, "ThoriumMod", "ThoriumOre", 10);
            AddOptionalItem(itemLoot, "MagicStorage", "StorageHeart", 1);
            AddOptionalItem(itemLoot, "MagicStorage", "StorageUnit", 4);
            AddConfiguredItems(itemLoot);
        }

        private static void AddOptionalItem(ItemLoot itemLoot, string modName, string itemName, int stack)
        {
            if (ModLoader.TryGetMod(modName, out Mod mod) && mod.TryFind<ModItem>(itemName, out ModItem item))
                itemLoot.Add(ItemDropRule.Common(item.Type, 1, stack, stack));
        }

        private void AddConfiguredItems(ItemLoot itemLoot)
        {
            string configuredEntries = ModContent.GetInstance<GodsOnlyConfig>().ModdedStarterItems;
            foreach (string entry in configuredEntries.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] fields = entry.Split(':');
                if (fields.Length != 3
                    || string.IsNullOrWhiteSpace(fields[0])
                    || string.IsNullOrWhiteSpace(fields[1])
                    || !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int stack)
                    || stack < 1
                    || stack > 9999)
                {
                    Mod.Logger.Warn($"Ignoring invalid Starter Cache entry '{entry}'. Expected ModName:ItemInternalName:Count with a count from 1 to 9999.");
                    continue;
                }

                string modName = fields[0].Trim();
                string itemName = fields[1].Trim();
                if (!ModLoader.TryGetMod(modName, out Mod mod))
                {
                    Mod.Logger.Warn($"Starter Cache entry '{entry}' was skipped because mod '{modName}' is not enabled.");
                    continue;
                }

                if (!mod.TryFind<ModItem>(itemName, out ModItem item))
                {
                    Mod.Logger.Warn($"Starter Cache entry '{entry}' was skipped because item '{itemName}' was not found in mod '{modName}'.");
                    continue;
                }

                itemLoot.Add(ItemDropRule.Common(item.Type, 1, stack, stack));
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Chest, 1)
                .AddIngredient(ItemID.Wood, 20)
                .AddIngredient(ItemID.Gel, 5)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
