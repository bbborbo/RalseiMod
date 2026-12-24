using EntityStates;
using RalseiMod.Survivors.Ralsei.Components;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace RalseiMod.States.Ralsei
{
    class RecallMinionState : EntityState
    {
        public static float maxHealthFractionToRestore = 0.1f;
        public static float flatHealthToRestore = 20f;
        public static float flatHealthToRestorePerLevel = 15f;

        public override void OnEnter()
        {
            if(NetworkServer.active)
                TeleportAllies();
            base.OnEnter();
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            outer.SetNextStateToMain();
        }

        public void TeleportAllies()
        {
            List<RalseiRecallComponent> allyList = RalseiRecallComponent.GetAllWarpTargets();

            Vector3 pos = transform.position;
            int i = 0;
            int count = allyList.Count;

            foreach (RalseiRecallComponent ally in allyList)
            {
                if (ally)
                {
                    if (!ally.master || !ally.master.minionOwnership || ally.master.minionOwnership.ownerMaster != characterBody.master)
                        continue;

                    CharacterBody allyBody = ally.master.GetBody();
                    if (!allyBody || !allyBody.healthComponent.alive)
                        continue;
                    
                    // 7.5 is the magic number to have all turrets on the teleporter platform
                    // needs to be slightly larger for the primordial telepot
                    float Radius = 25f;
                    float radianInc = Mathf.Deg2Rad * 360f / count;
                    Vector3 point1 = new Vector3(Mathf.Cos(radianInc * i) * Radius, 0.25f, Mathf.Sin(radianInc * i) * Radius);

                    float flatIncreasePerLevel = flatHealthToRestorePerLevel * allyBody.level;
                    float healPerStack = (allyBody.maxHealth * maxHealthFractionToRestore) + (flatHealthToRestore + flatIncreasePerLevel);

                    float totalHeal = healPerStack * skillLocator.secondary.stock;

                    allyBody.healthComponent.Heal(totalHeal, new ProcChainMask(), true);

                    i++;

                    var targetFootPos = pos + point1;

                    TeleportHelper.TeleportBody(allyBody, targetFootPos, true);
                }
            }

            skillLocator.secondary.stock = 0;
        }
    }
}
