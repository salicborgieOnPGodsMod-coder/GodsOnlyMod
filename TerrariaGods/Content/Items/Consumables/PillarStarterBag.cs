using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Consumables
{
    public class PillarStarterBag : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Consumables/PillarStarterBag";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.buyPrice(gold: 10);
            Item.color = new Color(210, 78, 160);
        }

        public override bool CanUseItem(Player player)
        {
            return DownedBossSystem.downedBrimstoneHerald
                && !DownedBossSystem.AllHeraldPillarsDefeated
                && !AnyPillarActive();
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                int pillarType = ModContent.NPCType<TrueMeleePillar>();
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, pillarType);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: pillarType);
            }

            return true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 30)
                .AddIngredient(ItemID.HellstoneBar, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }

        private static bool AnyPillarActive()
        {
            return NPC.AnyNPCs(ModContent.NPCType<TrueMeleePillar>())
                || NPC.AnyNPCs(ModContent.NPCType<CelestiaPillar>())
                || NPC.AnyNPCs(ModContent.NPCType<CosmicPillar>())
                || NPC.AnyNPCs(ModContent.NPCType<SymphoniaPillar>())
                || NPC.AnyNPCs(ModContent.NPCType<RadiantPillar>())
                || NPC.AnyNPCs(ModContent.NPCType<NecromancerPillar>());
        }
    }
}
