using Terraria;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Buffs;

namespace GodsOnlyMod.TerrariaGods.Content.Mounts
{
    public abstract class HellfireExpansionMount : ModMount
    {
        protected abstract string MountTextureName { get; }
        protected abstract int BuffType { get; }
        protected abstract float RunSpeed { get; }
        protected abstract float DashSpeed { get; }
        protected abstract int FlightTime { get; }

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Mounts/HellfireExpansion/" + MountTextureName;

        public override void SetStaticDefaults()
        {
            MountData.buff = BuffType;
            MountData.heightBoost = 18;
            MountData.fallDamage = 0f;
            MountData.runSpeed = RunSpeed;
            MountData.dashSpeed = DashSpeed;
            MountData.flightTimeMax = FlightTime;
            MountData.fatigueMax = 0;
            MountData.jumpHeight = 13;
            MountData.acceleration = 0.3f;
            MountData.jumpSpeed = 7f;
            MountData.blockExtraJumps = false;
            MountData.totalFrames = 1;
            MountData.constantJump = true;
            MountData.playerYOffsets = new[] { 20 };
            MountData.xOffset = 0;
            MountData.yOffset = 6;
            MountData.bodyFrame = 3;
            MountData.playerHeadOffset = 22;
            MountData.standingFrameCount = 1;
            MountData.standingFrameDelay = 12;
            MountData.standingFrameStart = 0;
            MountData.runningFrameCount = 1;
            MountData.runningFrameDelay = 12;
            MountData.runningFrameStart = 0;
            MountData.flyingFrameCount = 1;
            MountData.flyingFrameDelay = 12;
            MountData.flyingFrameStart = 0;
            MountData.inAirFrameCount = 1;
            MountData.inAirFrameDelay = 12;
            MountData.inAirFrameStart = 0;
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 12;
            MountData.idleFrameStart = 0;
            MountData.swimFrameCount = 1;
            MountData.swimFrameDelay = 12;
            MountData.swimFrameStart = 0;

            if (!Main.dedServ)
            {
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }
    }

    public class AshenStagMount : HellfireExpansionMount
    {
        protected override string MountTextureName => "AshenStagMount";
        protected override int BuffType => ModContent.BuffType<AshenStagMountBuff>();
        protected override float RunSpeed => 12f;
        protected override float DashSpeed => 15f;
        protected override int FlightTime => 0;
    }

    public class RiftDrakeMount : HellfireExpansionMount
    {
        protected override string MountTextureName => "RiftDrakeMount";
        protected override int BuffType => ModContent.BuffType<RiftDrakeMountBuff>();
        protected override float RunSpeed => 10f;
        protected override float DashSpeed => 13f;
        protected override int FlightTime => 90;
    }
}

namespace GodsOnlyMod.TerrariaGods.Content.Buffs
{
    public class AshenStagMountBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/HellfireExpansion/AshenStagMountBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<Content.Mounts.AshenStagMount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }

    public class RiftDrakeMountBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/HellfireExpansion/RiftDrakeMountBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<Content.Mounts.RiftDrakeMount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }

    public class EmberheartBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/HellfireExpansion/EmberheartBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            player.lifeRegen += 4;
            player.GetDamage(DamageClass.Melee) += 0.08f;
        }
    }

    public class VoidguardBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/HellfireExpansion/VoidguardBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 8;
            player.endurance += 0.04f;
        }
    }

    public class StarfallBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/HellfireExpansion/StarfallBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Magic) += 0.12f;
            player.GetCritChance(DamageClass.Magic) += 6f;
            player.manaRegenBonus += 2;
        }
    }
}
