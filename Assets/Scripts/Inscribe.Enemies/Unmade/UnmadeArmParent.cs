using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Search;
using Inscribe.Player;

namespace Inscribe.Enemies.Unmade
{
    public class UnmadeArmParent : MonoBehaviour
    {
        [SerializeField] private UnmadeArm[] arms;

        private void Start()
        {
            for(int i = 0; i< arms.Length; i++)
            {
                var step = 360 / arms.Length;
                arms[i].transform.rotation = Quaternion.Euler(new Vector3(0, 0, step * i));
            }
        }

        public void ExtendAllArms(float d)
        {
            foreach (var arm in arms)
                arm.NormalExtendArm(d);
        }

        public void ResetAllArms()
        {
            foreach (var arm in arms)
                arm.NormalExtendArm(0.5f);
        }

        public void ExtendArmsTwordsPlayer(float d)
        {
            float min = float.MaxValue;
            UnmadeArm closestArm = arms[0];

            foreach(var arm in arms)
            {
                var distanceToPlayer = Vector3.Distance(arm.TargetPosition, PlayerScript.Instance.transform.position);
                
                if (min > distanceToPlayer)
                {
                    min = distanceToPlayer;
                    closestArm = arm;
                }
            }

            closestArm.ExtendTwordsTarget(d,PlayerScript.Instance.transform.position);
        }
    }
}