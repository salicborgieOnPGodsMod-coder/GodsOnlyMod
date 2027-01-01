using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Town
{
    [AutoloadHead]
    public class Nexus : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Town/Nexus";
        public override string HeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Town/Nexus_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 30;
            NPCID.Sets.AttackAverageChance[Type] = 15;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 70;
            NPC.defense = 45;
            NPC.lifeMax = 750;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.3f;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => DownedBossSystem.downedBrimstoneGoddessCalamitas;

        public override List<string> SetNPCNameList() => new List<string> { "Nexus" };

        public override string GetChat()
        {
            WeightedRandom<string> dialogue = new WeightedRandom<string>();
            dialogue.Add("I lost my home, my friends, and everything I thought mattered. I won't let you face the end alone.");
            dialogue.Add("Take what you need from my shop. We can still make something useful from what remains.");
            dialogue.Add("The jungle's gifts are strong. Combine them with your Slayer and we can forge a weapon worthy of the final battle.");
            dialogue.Add("Whatever waits beyond this, I'll stand beside you until the very end.");
            return dialogue;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Lang.inter[28].Value;
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shop)
        {
            if (firstButton)
                shop = "Shop";
        }

        public override void AddShops()
        {
            new NPCShop(Type, "Shop")
                .Add<OvergrowthPetals>()
                .Add<SoulOfNature>()
                .Add<OmnipotentSlayer>()
                .Add(ItemID.SuperHealingPotion)
                .Register();
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 70;
            knockback = 6f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 30;
            randExtraCooldown = 15;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ProjectileID.ShadowBeamFriendly;
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 14f;
        }
    }
}
