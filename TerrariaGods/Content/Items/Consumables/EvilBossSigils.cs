using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public abstract class EvilBossSigil : ModItem
    {
        protected abstract int BossType { get; }

        public override string Texture => "Terraria/Images/Item_" + ItemID.SuspiciousLookingEye;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.buyPrice(gold: 2);
        }

        public override bool CanUseItem(Player player) => !NPC.AnyNPCs(BossType);

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, BossType);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: BossType);
            }

            return true;
        }
    }

    public class CrimsonicPerforatorsSigil : EvilBossSigil
    {
        protected override int BossType => ModContent.NPCType<CrimsonicPerforators>();

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddRecipeGroup("TerrariaGodsMod:EvilFossils", 15)
                .AddRecipeGroup("TerrariaGodsMod:EvilOres", 10)
                .AddRecipeGroup("TerrariaGodsMod:EvilBars", 10)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }

    public class CorruptedHiveSigil : EvilBossSigil
    {
        protected override int BossType => ModContent.NPCType<CorruptedHive>();

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddRecipeGroup("TerrariaGodsMod:EvilFossils", 15)
                .AddRecipeGroup("TerrariaGodsMod:EvilOres", 10)
                .AddRecipeGroup("TerrariaGodsMod:EvilBars", 10)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}
