using Unity.Netcode;
using UnityEngine;

public class GameStartup : MonoBehaviour
{
    void Update()
    {
        // Numpad 1 = Start Host
        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            if (!NetworkManager.Singleton.IsServer && !NetworkManager.Singleton.IsClient)
            {
                Debug.Log("Starting Host...");
                NetworkManager.Singleton.StartHost();
            }
        }

        // Numpad 2 = Start Client
        if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            if (!NetworkManager.Singleton.IsServer && !NetworkManager.Singleton.IsClient)
            {
                Debug.Log("Starting Client...");
                NetworkManager.Singleton.StartClient();
            }
        }
    }
}
