using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class PostMoonLordBalance : GlobalNPC
    {
        public override void SetDefaults(NPC npc)
        {
            if (!NPC.downedMoonlord || npc.ModNPC is TheHollowSovereign || npc.friendly || npc.townNPC || npc.lifeMax <= 5)
                return;

            npc.lifeMax = (int)(npc.lifeMax * 1.35f);
            npc.damage = (int)(npc.damage * 1.20f);
            npc.defense = (int)(npc.defense * 1.15f);
        }
    }

    public class PostMoonLordBossProjectiles : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        private bool spawnedByBossAfterMoonLord;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (!NPC.downedMoonlord || source is not EntitySource_Parent parent || parent.Entity is not NPC npc)
                return;

            spawnedByBossAfterMoonLord = npc.boss;
        }

        public override void ModifyHitPlayer(Projectile projectile, Player target, ref Player.HurtModifiers modifiers)
        {
            if (spawnedByBossAfterMoonLord)
                modifiers.SourceDamage *= 1.20f;
        }
    }
}
