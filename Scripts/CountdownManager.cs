using System.Collections;
using UnityEngine;
using TMPro;

public class CountdownManager : MonoBehaviour
{
    public TMP_Text countdownText;
    public GameObject[] players;
    public bool countdownFinished { get; private set; }

    private void Start()
    {
        StartCoroutine(CountdownCoroutine());
    }

    IEnumerator CountdownCoroutine()
    {
        Time.timeScale = 0;
        string[] numbers = { "3", "2", "1", "Start!" };

        foreach (string n in numbers)
        {
            countdownText.text = n;
            yield return new WaitForSecondsRealtime(1f);
        }

        countdownText.text = "";
        countdownFinished = true;
        Time.timeScale = 1;
        countdownText.gameObject.SetActive(false); 
    }
}
