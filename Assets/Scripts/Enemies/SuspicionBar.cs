using UnityEngine;
using UnityEngine.UI;


public class SuspicionBar : MonoBehaviour
{
    [Header("Suspicion")]
    public float maxSus = 100f;
    public float fillRate = 50f;
    public float drainRate = 25f;

    [Header("SusBar")]
    public GameObject bar;
    public Image fill;
    public Vector3 barOffset = new Vector3(0f, 1.2f, 0f);


    private EnemyVision vision;
    private float sus;


    void Start()
    {
        vision = GetComponentInChildren<EnemyVision>();
        bar.SetActive(false);
    }

    void Update()
    {

        if (vision != null && GameManager.instance.isGameRunning)
        {
            if (vision.CanSeePlayer)
            {
                sus += fillRate * Time.deltaTime;
                if (sus >= maxSus)
                {
                    GameManager.instance.gameOver();
                }
            }
            else
            {
                sus -= drainRate * Time.deltaTime;
                // if (sus <= 0f) sus = 0f;
            }
            sus = Mathf.Clamp(sus, 0f, maxSus);
            fill.fillAmount = sus / maxSus;
            bar.SetActive(sus > 0f);
        }
    }

    void LateUpdate()
    {
        bar.transform.position = transform.position + barOffset;
        bar.transform.rotation = Quaternion.identity;
    }
}
