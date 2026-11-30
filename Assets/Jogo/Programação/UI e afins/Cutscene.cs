using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class Cutscene : MonoBehaviour
{
    public GameObject VideoPlayer;
    public GameObject JoyStick;
    AudioManager AudioManagerObj;
    public Image TaskScreen;
    public TMP_Text TaskTxt;

    private void Awake()
    {
        AudioManagerObj = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

        VideoPlayer.SetActive(true);
        JoyStick.SetActive(false);
        AudioManagerObj.MusicSource.clip = AudioManagerObj.musicafesta;
        AudioManagerObj.MusicSource.Stop();
        TaskScreen.enabled = false;
        TaskTxt.enabled = false;

        StartCoroutine(FinishCinematic());
    }

    IEnumerator FinishCinematic()
    {
        yield return new WaitForSeconds(7f);
        VideoPlayer.SetActive(false);
        JoyStick.SetActive(true);
        AudioManagerObj.MusicSource.clip = AudioManagerObj.musicafesta;
        AudioManagerObj.MusicSource.Play();
        TaskScreen.enabled = true;
        TaskTxt.enabled = true;
    }
}
