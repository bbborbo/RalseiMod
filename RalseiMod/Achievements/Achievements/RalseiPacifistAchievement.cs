using RalseiMod.States.Ralsei.Weapon;
using RalseiMod.Survivors.Ralsei;
using RoR2;
using RoR2.Achievements;
using System;
using System.Collections.Generic;
using System.Text;

namespace RalseiMod.Achievements
{
    [RegisterAchievement(identifier, unlockableIdentifier, null, 50, null)]
    public class RalseiPacifistAchievement : BaseAchievement
    {
        public const string identifier = RalseiSurvivor.RALSEI_PREFIX + "pacifistAchievement";
        public const string unlockableIdentifier = RalseiSurvivor.RALSEI_PREFIX + "pacifistUnlockable";

        private int killCount = 0;
        //public override BodyIndex LookUpRequiredBodyIndex() => BodyCatalog.FindBodyIndex("RalseiBody");
        public override BodyIndex LookUpRequiredBodyIndex() => BodyCatalog.FindBodyIndex(RalseiSurvivor.instance.bodyName);
        public override void OnInstall()
        {
            base.OnInstall();
            Run.onRunStartGlobal += ResetKillCount;
        }

        public override void OnUninstall()
        {
            Run.onRunStartGlobal -= ResetKillCount;
            base.OnUninstall();
        }

        public override void OnBodyRequirementMet()
        {
            base.OnBodyRequirementMet();
            Run.onClientGameOverGlobal += ClearCheck;
            On.RoR2.GlobalEventManager.OnCharacterDeath += KillCheck;
        }

        public override void OnBodyRequirementBroken()
        {
            Run.onClientGameOverGlobal -= ClearCheck;
            On.RoR2.GlobalEventManager.OnCharacterDeath -= KillCheck;
            base.OnBodyRequirementBroken();
        }

        private void KillCheck(On.RoR2.GlobalEventManager.orig_OnCharacterDeath orig, GlobalEventManager self, DamageReport damageReport)
        {
            if (damageReport.attackerBodyIndex == LookUpRequiredBodyIndex() && damageReport.attackerTeamIndex == TeamIndex.Player 
                && CastPacifySpell.IsCharacterPacifiableAndSparable(damageReport.victimBody) && !damageReport.damageInfo.damageType.damageType.HasFlag(DamageType.OutOfBounds))
            {
                if (killCount == 0)
                {
                    Log.Warning("DEBUG: Pacifist challenge failed.");
                    /*if (Base.AnnounceWhenFail.Value)*/
                    Chat.AddMessage("Pacifist challenge failed!");
                }
                ++killCount;
            }
            orig(self, damageReport);
        }

        private void ResetKillCount(Run obj) => killCount = 0;

        public void ClearCheck(Run run, RunReport runReport)
        {
            
            bool flag = killCount == 0 && meetsBodyRequirement;
            killCount = 0;

            if (!flag || !run || runReport == null || !runReport.gameEnding || !runReport.gameEnding.isWin)
                return;
            if (runReport.FindFirstPlayerInfo()?.bodyIndex != LookUpRequiredBodyIndex())
                return;
            Grant();
        }
    }
}
