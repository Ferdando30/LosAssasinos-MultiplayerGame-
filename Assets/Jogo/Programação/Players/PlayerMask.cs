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

    AudioManager AudioManagerObj;
    private void Awake()
    {
        AudioManagerObj = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void GetMask()
    {
        if (!IsServer)
            return;

        HasMask.Value = true;
        AudioManagerObj.MusicSource.clip = AudioManagerObj.musicassasino;
        AudioManagerObj.MusicSource.Play();

        if (maskCoroutine != null)
        {
            StopCoroutine(maskCoroutine);
        }

        maskCoroutine = StartCoroutine(MaskTimer());
    }

    IEnumerator MaskTimer()
    {
        yield return new WaitForSeconds(40f);

        HasMask.Value = false;
        AudioManagerObj.MusicSource.clip = AudioManagerObj.musicafesta;
        AudioManagerObj.MusicSource.Play();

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
