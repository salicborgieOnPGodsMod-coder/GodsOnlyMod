using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public abstract class PreHardmodeBossSigil : ModItem
    {
        protected abstract int BossType { get; }
        protected abstract bool ProgressionUnlocked { get; }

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
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 2);
        }

        public override bool CanUseItem(Player player) => ProgressionUnlocked && !NPC.AnyNPCs(BossType);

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

    public class DesertSerpentSigil : PreHardmodeBossSigil
    {
        protected override int BossType => ModContent.NPCType<DesertSerpent>();
        protected override bool ProgressionUnlocked => NPC.downedBoss3;

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.SandBlock, 20)
            .AddIngredient(ItemID.SharkFin, 3)
            .AddIngredient(ItemID.FallenStar, 5)
            .AddTile(TileID.DemonAltar)
            .Register();
    }

    public class DesertMegSigil : PreHardmodeBossSigil
    {
        protected override int BossType => ModContent.NPCType<DesertMeg>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedDesertSerpent;

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.SandBlock, 30)
            .AddIngredient(ItemID.SharkFin, 5)
            .AddIngredient(ItemID.FallenStar, 5)
            .AddTile(TileID.DemonAltar)
            .Register();
    }

    public class TyrantWarriorSigil : PreHardmodeBossSigil
    {
        protected override int BossType => ModContent.NPCType<TyrantWarrior>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedDesertMeg;

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.HellstoneBar, 12)
            .AddIngredient(ItemID.FallenStar, 5)
            .AddTile(TileID.DemonAltar)
            .Register();
    }

    public class CosmicGeneralSigil : PreHardmodeBossSigil
    {
        protected override int BossType => ModContent.NPCType<CosmicGeneral>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedTyrantWarrior;

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.MeteoriteBar, 12)
            .AddIngredient(ItemID.FallenStar, 10)
            .AddIngredient(ItemID.Obsidian, 10)
            .AddTile(TileID.DemonAltar)
            .Register();
    }
}
