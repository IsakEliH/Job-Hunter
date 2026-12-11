using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEditor;
public class FloorTransition : MonoBehaviour
{

    [SerializeField] private CanvasGroup screen;
    [SerializeField] private TMP_Text floorText;

    [SerializeField] private float fadeSeconds = 0.8f;

    //How long the floor number text is on screen for
    [SerializeField] private float floorDisplaySeconds = 2f;


    //The next level uses this to know it should come in
    private static string arrivingScene;
    public static FloorTransition Instance {get; private set;}


    //LevelIntro uses this to know ehn to start keycard intro
    public bool isFading {get; private set;}

    private bool leaving;

    private void Awake()
    {
        Instance = this;

        string currentScene = SceneManager.GetActiveScene().name;

        isFading = arrivingScene == currentScene;

        if (isFading)
        {
            // Arrived by elevator. Start black and block clicks during the fade.
            screen.alpha = 1f;
            screen.blocksRaycasts = true;
        }
        else
        {
            // Opened the level directly. Show the game and let buttons work.
            screen.alpha = 0f;
            screen.blocksRaycasts = false;
        }

        floorText.text = floorLabel(currentScene);

    }


    private IEnumerator Start()
    {

        //If arrived by elevator, fade from black into the new level
        if (isFading)
        {
            yield return fadeTo(0f);

            //Player can now see lvevel --> start keycard intro
            screen.blocksRaycasts = false;
            isFading = false;
        }
    }

    public void goToLevel(string nextScene)
    {
        if (leaving || isFading)
        {
            return;
        }


        //Check if the next scene can be loaded
        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogError("Cannot load scene: " + nextScene);
            return;            
        }

        leaving = true;
        StartCoroutine(showNextFloor(nextScene));
    }

    private IEnumerator showNextFloor(string nextScene)
    {
        //Save the game speed so we can restore it before loading the next scene
        float gameSpeed = Time.timeScale;

        //Freeze gameplay while fading
        Time.timeScale = 0f;
        screen.blocksRaycasts = true;

        //First show the floor we are leaving, then the next leve
        string currentScene = SceneManager.GetActiveScene().name;
        floorText.text = floorLabel(currentScene) + "<space=0.35em><voffset=0.1em><size=125%><scale=2><b>↑</b></scale></size></voffset>";
        yield return fadeTo(1f);

        //Use real time because game is paused
        yield return new WaitForSecondsRealtime(floorDisplaySeconds);

        //While the screen is black --> change tthe text to next floor number
        floorText.text = floorLabel(nextScene);
        yield return new WaitForSecondsRealtime(floorDisplaySeconds);

        //Tell the the next scene to start black and fade in
        arrivingScene = nextScene;

        Time.timeScale = gameSpeed;
        SceneManager.LoadScene(nextScene);    
    }


    // 1 = fade to black and 0 = reveal the game
    private IEnumerator fadeTo(float target)
    {
        float startingAlpha = screen.alpha;
        float elapsed = 0f;

        while (elapsed < fadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;

            //Half way trhough fade --> change floor number
            float progress = elapsed / fadeSeconds;
            screen.alpha = Mathf.Lerp(startingAlpha, target, progress);

            yield return null;
        }
        screen.alpha = target;
    }

        //Get the text that says "Floor" then + floor number
    private string floorLabel(string sceneName)
    {
        //Get the floor number
        string number = System.Text.RegularExpressions.Regex.Match(sceneName, @"\d+").Value;
        
        return "FLOOR " + number;
    }
    private void OnDestroy()
    {
        //Clear the references if it still point to a old transition
        if (Instance = this)
        {
            Instance = null;
        }
    }

}
