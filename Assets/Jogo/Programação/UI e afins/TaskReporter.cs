using Unity.Netcode;
using UnityEngine;

public class TaskReporter : NetworkBehaviour
{
    public void RequestTaskCompletion(int taskIndex)
    {
        if (!IsOwner)
        {
            return;
        }

        Debug.Log("Task request sent by owner: " + OwnerClientId);

        CompleteTaskRpc(taskIndex);
    }

    [Rpc(SendTo.Server)]
    private void CompleteTaskRpc(int taskIndex, RpcParams rpcParams = default)
    {
        ulong senderID = rpcParams.Receive.SenderClientId;

        Debug.Log("Server received task request from: " + senderID);

        TaskManager manager = FindFirstObjectByType<TaskManager>();

        if (manager != null)
            manager.CompleteTask(taskIndex, senderID);
    }
}