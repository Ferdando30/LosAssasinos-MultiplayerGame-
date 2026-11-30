using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class PlayerMask : NetworkBehaviour
{
    public NetworkVariable<bool> HasMask = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public TaskManager taskManager;

    private Coroutine maskCoroutine;


    public void GetMask()
    {
        if (!IsServer)
            return;

        HasMask.Value = true;

        if (maskCoroutine != null)
        {
            StopCoroutine(maskCoroutine);
        }

        maskCoroutine = StartCoroutine(MaskTimer());
    }

    IEnumerator MaskTimer()
    {
        yield return new WaitForSeconds(10f);

        HasMask.Value = false;

        taskManager = FindFirstObjectByType<TaskManager>();

        if (taskManager != null)
        {
            taskManager.ResetTasks();
        }
        else
        {
            Debug.LogError("TaskManager could not be found when resetting tasks!");
        }

        maskCoroutine = null;
    }
}
