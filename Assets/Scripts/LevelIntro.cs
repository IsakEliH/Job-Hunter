using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System.Threading;

public class LevelIntro : MonoBehaviour
{

    [SerializeField] private Transform[] keycards;
    [SerializeField] private float playerHoldSeconds = 1f;

    //how many seconds the camera takes to reach each keycard
    [SerializeField] private float travelSeconds = 0.8f;

    //How many seconds the camera stays at each keycard
    [SerializeField] private float holdSeconds = 0.7f;
    [SerializeField] private Behaviour cameraFollow;

    //The text "Space to skip"
    [SerializeField] private GameObject skipIntro;

    private bool gameIsPaused =>
    GameManager.instance != null && GameManager.instance.isPaused;
    public bool IsPlaying => introPlaying;

    private Vector3 startingPosition;
    private float previousTimeScale;
    private bool followWasEnabled;
    private bool introPlaying;


    //Can use yield return to pause and continue later
    //Camera moves to a keycard, waits then moves to the next one
    private IEnumerator Start()
    {
        if (skipIntro != null)
        {
            skipIntro.SetActive(false);
        }
    
        yield return new WaitForEndOfFrame();


        //Skip if there are no keycards
        if (keycards == null || keycards.Length == 0)
        {
            yield break;
        }

        startingPosition = transform.position;
        previousTimeScale = Time.timeScale;
        introPlaying = true;

        if (cameraFollow != null)
        {
            followWasEnabled = cameraFollow.enabled;
            cameraFollow.enabled = false;
            
        }

        //Freeze time, Camera uses real time so it can still move
        Time.timeScale = 0f;

        // Keep the player frozen until the new floor is visible.
        while (FloorTransition.Instance != null && FloorTransition.Instance.isFading)
        {
            yield return null;
        }



        if (skipIntro != null)
        {
            skipIntro.SetActive(true);
        }


        //Keep the camera on the player before showing the first keycard
        float timeOnPlayer = 0f;
        while (timeOnPlayer < playerHoldSeconds)
        {
            yield return null;

            if (!gameIsPaused)
            {
                timeOnPlayer += Time.unscaledDeltaTime;
            }
        }

        //Visit each keycard
        foreach (Transform keycard in keycards)
        {
            if (keycard == null)
            {
                continue;
            }

            Vector3 target = keycard.position;
            target.z = startingPosition.z;


            //Wait until the camera reaches this keycard
            yield return moveCamera(target);

            float timeAtKeycard = 0f;

            while (timeAtKeycard < holdSeconds)
            {
                yield return null;

                if (!gameIsPaused)
                {
                    timeAtKeycard += Time.unscaledDeltaTime;
                }
            }
        }

        yield return moveCamera(startingPosition);
        FinishInto();    
    }


    void Update()
    {

        if (FloorTransition.Instance != null && FloorTransition.Instance.isFading)
        {
            return;
        }

        if (!introPlaying || gameIsPaused || Keyboard.current == null)
        {
            return;
        }     

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StopAllCoroutines();
            FinishInto();
        }
    }


    private IEnumerator moveCamera(Vector3 target)
    {
        //Start this from where camera is now
        Vector3 from = transform.position;
        float elapsed = 0f;

        while (elapsed < travelSeconds)
        {

            if (gameIsPaused)
            {
                yield return null;
                continue;
            }


            elapsed += Time.unscaledDeltaTime;

            //Progress goes from 0 at the start t o1 at the target
            //SmoothStep makes thecamera start and stop gently
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / travelSeconds);

            //Place the camera between the 2 positions.
            transform.position = Vector3.Lerp(from, target, progress);

            yield return null;
        }

        //Land exactly on the target
        transform.position = target;
    }


    private void FinishInto()
    {
        if (!introPlaying)
        {
            return;
        }

        introPlaying = false;

        transform.position = startingPosition;

        if (cameraFollow != null)
        {
            //turn on the camerafollow
            cameraFollow.enabled = followWasEnabled;
        }

        if (skipIntro != null)
        {
            skipIntro.SetActive(false);
        }

        Time.timeScale = previousTimeScale;
    }

    private void OnDisable()
    {
        //If this script is turned off during the intro, clean up and restore game speed
        StopAllCoroutines();
        FinishInto();
    }


}
