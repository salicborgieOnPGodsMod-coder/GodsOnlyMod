using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.Content.Items;

namespace GodsOnlyMod.Core
{
    public class CopilotNoxanStarterPlayer : ModPlayer
    {
        private bool receivedStarterBag;

        public override void OnEnterWorld()
        {
            if (receivedStarterBag || Player.whoAmI != Main.myPlayer)
                return;

            Player.QuickSpawnItem(Player.GetSource_GiftOrReward(), ModContent.ItemType<CopilotNoxanStarterBag>());
            receivedStarterBag = true;
        }

        public override void SaveData(TagCompound tag)
        {
            if (receivedStarterBag)
                tag["ReceivedCopilotNoxanStarterBag"] = true;
        }

        public override void LoadData(TagCompound tag)
        {
            receivedStarterBag = tag.ContainsKey("ReceivedCopilotNoxanStarterBag") && tag.GetBool("ReceivedCopilotNoxanStarterBag");
        }
    }
}
