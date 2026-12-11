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
        "I’m out of tokens",
        "The AI said it was fine.",
        "ChatGPT, fix this.",
        "I'm not a programmer. I'm a visionary. ",
        "I have seventeen startups. ",
        "Your network is your net worth.",
        "Being unemployed is a mindset.",
        "Monday is my favourite day.",
        "Comment GROWTH for my free PDF.",
        "My AI wrapper is revolutionary.",
        "Let's circle back.",
        "Can we synergize that?",
        "Git reset hard. Trust me.",
        "I deleted the database.",
        "What's a merge conflict?",
        "Who is Json?",
        "My API key is on GitHub.",
        "It compiled. Ship it.",
        "Git push --force. Trust the process."
    };
    private int listLength;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        listLength = listPrompts.Count;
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
    }

    void speechIndex()
    {
        index = Random.Range(0, listLength);
    }
}
