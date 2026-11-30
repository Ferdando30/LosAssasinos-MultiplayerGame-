using UnityEngine;
using Unity.Netcode;

public class CostumeDebug : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        Debug.Log(
            "Costume spawned! " +
            "IsServer: " + IsServer +
            " | IsClient: " + IsClient +
            " | ClientId: " + NetworkManager.LocalClientId
        );
    }
}