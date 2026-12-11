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
    private EnemyAI enemy;
    private float sus;


    void Start()
    {
        enemy = GetComponent<EnemyAI>();
        vision = GetComponentInChildren<EnemyVision>();
        bar.SetActive(false);
    }

    void Update()
    {

        if (vision != null && GameManager.instance.isGameRunning)
        {
            bool isProtected = CaughtManager.Instance != null && CaughtManager.Instance.isProtected;
            if (vision.CanSeePlayer && !isProtected)
            {
                sus += fillRate * Time.deltaTime;
                if (sus >= maxSus)
                {
                    if (CaughtManager.Instance != null)
                    {
                        CaughtManager.Instance.PlayerCaught(enemy);
                    }
                    else GameManager.instance.gameOver();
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


    public void ResetSus()
    {
        sus = 0f;
        fill.fillAmount = 0f;
        bar.SetActive(false);
    }
}
