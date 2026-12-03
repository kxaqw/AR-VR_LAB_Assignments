using System.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

// Second-player helper for the desktop test build: in a built player (not the Editor) it
// connects to the host at 127.0.0.1:7777 automatically and retries until the host is up.
public class Lab11AutoClient : MonoBehaviour
{
    IEnumerator Start()
    {
        if (Application.isEditor) yield break;
        Screen.SetResolution(960, 600, FullScreenMode.Windowed);
        var nm = NetworkManager.Singleton;
        while (!nm.IsConnectedClient)
        {
            if (!nm.IsClient)
            {
                nm.GetComponent<UnityTransport>().SetConnectionData("127.0.0.1", 7777);
                nm.StartClient();
            }
            yield return new WaitForSeconds(3f);
            if (!nm.IsConnectedClient && nm.IsClient) nm.Shutdown();
            yield return new WaitForSeconds(0.5f);
        }
    }
}
