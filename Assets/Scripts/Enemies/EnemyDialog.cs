using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnemyDialog : MonoBehaviour
{

    [SerializeField] SpeechBubble speechBubble;

    private float timer;
    private int index;
    private string text;

    private float minTime = 5f;
    private float maxTime = 15f;

    List<string> listPrompts = new List<string>
    {
        "Prompt1",
        "Prompt2222",
        "Prompt3333333333",
        "Prompt444444444444444",
        "Prompt5555555555555555555555",
    };
    private int listLength;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Dialog disabled by:\n" + System.Environment.StackTrace);
        listLength = listPrompts.Count - 1;
        setTimer();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            speechIndex();
            text = listPrompts[index];
            speechBubble.Setup(text);
            setTimer();
        }
    }

    void setTimer()
    {
        timer = Random.Range(minTime, maxTime);
        Debug.Log("Time: " + timer);
    }

    void speechIndex()
    {
        index = Random.Range(0, listLength);
    }
}
