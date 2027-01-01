using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public abstract class HarbingerSigil : ModItem
    {
        protected abstract int BossType { get; }
        protected abstract bool ProgressionUnlocked { get; }

        public override string Texture => "Terraria/Images/Item_" + ItemID.CelestialSigil;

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

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.FallenStar, 10)
                .AddRecipeGroup("TerrariaGodsMod:EvilFossils", 5)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }

    public class HarbingerOfSeerSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfSeer>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedCosmosSlime;
    }

    public class HarbingerOfSoulSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfSoul>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfSeer;
    }

    public class HarbingerOfSpiritSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfSpirit>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfSoul;
    }

    public class HarbingerOfDecaySigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfDecay>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfSpirit;
    }

    public class HarbingerOfDeathSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfDeath>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfDecay;
    }

    public class HarbingerOfLiesSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfLies>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfDeath;
    }

    public class HarbingerOfTruthSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfTruth>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfLies;
    }

    public class HarbingerOfCosmosSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfCosmos>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfTruth;
    }

    public class HarbingerOfLifeSigil : HarbingerSigil
    {
        protected override int BossType => ModContent.NPCType<HarbingerOfLife>();
        protected override bool ProgressionUnlocked => DownedBossSystem.downedHarbingerOfCosmos;
    }
}
