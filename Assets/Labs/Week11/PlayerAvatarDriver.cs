using UnityEngine;
using Unity.Netcode;
 
public class PlayerAvatarDriver : NetworkBehaviour
{
    public Transform headTarget;
 
    void Update()
    {
        if (!IsOwner) return;
 
        if (headTarget == null)
        {
            var cam = Camera.main;
            if (cam == null) return;
            headTarget = cam.transform;
        }
 
        transform.position = headTarget.position;
        transform.rotation = headTarget.rotation;
    }
}
