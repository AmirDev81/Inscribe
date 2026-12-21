using UnityEngine;

namespace Inscribe.Core
{
    public class PlayerPrefManager : MonoBehaviour
    {

        void Start()
        {
            print(PlayerPrefs.GetInt("Inscribe_CurrentPhase"));
            print("unlock: " + PlayerPrefs.GetInt("Geomering_UnlockStep"));
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
