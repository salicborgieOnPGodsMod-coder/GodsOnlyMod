using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public abstract class OceanDepthCreature : ModNPC
    {
        protected abstract string SpriteName { get; }
        protected abstract Color Tint { get; }
        protected abstract int Life { get; }
        protected abstract int ContactDamage { get; }
        protected abstract int Defense { get; }
        protected abstract float Speed { get; }
        protected abstract bool IsMiniboss { get; }
        protected abstract bool IsInBiome(Player player);
        protected abstract void AddDrops(NPCLoot npcLoot);

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Ocean/" + SpriteName;

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void SetDefaults()
        {
            NPC.width = IsMiniboss ? 86 : 48;
            NPC.height = IsMiniboss ? 86 : 48;
            NPC.damage = ContactDamage;
            NPC.defense = Defense;
            NPC.lifeMax = Life;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = IsMiniboss ? 0f : 0.25f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.npcSlots = IsMiniboss ? 6f : 1f;
            NPC.value = IsMiniboss ? Item.buyPrice(gold: 25) : Item.buyPrice(silver: 50);
            NPC.color = Tint;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!NPC.downedPlantBoss || !IsInBiome(spawnInfo.Player))
                return 0f;

            return IsMiniboss ? (!NPC.AnyNPCs(Type) && Main.rand.NextBool(3) ? 0.012f : 0f) : 0.18f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.3f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            float orbit = (float)System.Math.Sin(NPC.ai[0] * 0.025f) * (IsMiniboss ? 180f : 85f);
            Vector2 destination = target.Center + new Vector2(orbit, IsMiniboss ? -100f : -35f);
            BossAIHelper.HoverTo(NPC, destination, Speed, IsMiniboss ? 18f : 24f);
            NPC.rotation = NPC.velocity.X * 0.025f;

            if (IsMiniboss && Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 210f == 0f)
                BossAIHelper.DashAt(NPC, target.Center, Speed * 1.7f, playSound: false);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => AddDrops(npcLoot);
    }

    public class MarianaTrenchStalker : OceanDepthCreature
    {
        protected override string SpriteName => "MarianaTrenchStalker";
        protected override Color Tint => new Color(58, 176, 214);
        protected override int Life => 5600;
        protected override int ContactDamage => 88;
        protected override int Defense => 34;
        protected override float Speed => 8f;
        protected override bool IsMiniboss => false;
        protected override bool IsInBiome(Player player) => player.InModBiome<MarianaTrenchBiome>();
        protected override void AddDrops(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MarianaScale>(), 1, 2, 5));
    }

    public class MarianaTrenchLeviathan : OceanDepthCreature
    {
        protected override string SpriteName => "MarianaTrenchLeviathan";
        protected override Color Tint => new Color(39, 125, 186);
        protected override int Life => 68000;
        protected override int ContactDamage => 172;
        protected override int Defense => 70;
        protected override float Speed => 15f;
        protected override bool IsMiniboss => true;
        protected override bool IsInBiome(Player player) => player.InModBiome<MarianaTrenchBiome>();

        protected override void AddDrops(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MarianaScale>(), 1, 18, 28));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MarianaTrident>()));
        }
    }

    public class VoidDepthCrawler : OceanDepthCreature
    {
        protected override string SpriteName => "VoidDepthCrawler";
        protected override Color Tint => new Color(137, 84, 208);
        protected override int Life => 9200;
        protected override int ContactDamage => 124;
        protected override int Defense => 48;
        protected override float Speed => 10f;
        protected override bool IsMiniboss => false;
        protected override bool IsInBiome(Player player) => player.InModBiome<VoidDepthsBiome>();

        protected override void AddDrops(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidScale>(), 1, 2, 5));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidOre>(), 2, 1, 2));
        }
    }

    public class VoidDepthsSentinel : OceanDepthCreature
    {
        protected override string SpriteName => "VoidDepthsSentinel";
        protected override Color Tint => new Color(94, 46, 164);
        protected override int Life => 116000;
        protected override int ContactDamage => 220;
        protected override int Defense => 105;
        protected override float Speed => 17f;
        protected override bool IsMiniboss => true;
        protected override bool IsInBiome(Player player) => player.InModBiome<VoidDepthsBiome>();

        protected override void AddDrops(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidScale>(), 1, 24, 36));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidOre>(), 1, 10, 18));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidDepthSpear>()));
        }
    }
}
