using UnityEngine;
using UnityEngine.UI;

public class PlayerCollision : MonoBehaviour
{
    #region inputs

    public Animator shieldAnim;
    public Collider2D hitBox;
    [SerializeField] public GameObject spn1;
    [SerializeField] public GameObject spn2;
    [SerializeField] public GameObject spn3;
    [SerializeField] public GameObject spn4;
    [SerializeField] public GameObject spn5;
    [SerializeField] public GameObject sanctuarySpn;
    [SerializeField] public GameObject maskJustice;
    [SerializeField] public GameObject maskJudgement;
    [SerializeField] public GameObject shield;
    [SerializeField] public GameObject gameFinish;
    [SerializeField] public GameObject gameOver;
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    private Animator animator;
    [SerializeField] float gameTimer = 60;
    [SerializeField] float shieldTime = 7;
    [SerializeField] float justiceTime = 4;
    [SerializeField] int Health = 3;
    private bool isTimerRunning;
    private bool isShieldsUp;
    private bool isJusticeUp;

    #endregion

    void Start()
    {
        isTimerRunning = true;
        Time.timeScale = 1f;
        isShieldsUp = false;
        animator = GetComponent<Animator>();
        hitBox.enabled = true;
        gameOver.SetActive(false);
        spn1.SetActive(true);
        spn2.SetActive(true);   
        spn3.SetActive(true);   
        spn4.SetActive(true);   
        spn5.SetActive(true);   
        sanctuarySpn.SetActive(false);   
    }

    void Update()
    {
        Health = Mathf.Clamp(Health, 0, 3);
        // Game Timer
        if (isTimerRunning == true)
        {
            if (gameTimer > 0)
            {
                gameTimer -= Time.deltaTime;
            }
            if (gameTimer < 8)
            {
                spn1.SetActive(false);
                spn2.SetActive(false);   
                spn3.SetActive(false);   
                spn4.SetActive(false);   
                spn5.SetActive(false);   
            }

            if (gameTimer < 2)
            { 
                sanctuarySpn.SetActive(true);  
            }

            if (gameTimer < 0)
            {
                gameTimer = 0;
                isTimerRunning = false;
                gameFinish.SetActive(true);
                Time.timeScale = 0f;
            }
        }

        // Shield Update
        if (isShieldsUp == true)
        {
            if (shieldTime > 0)
            {
                hitBox.enabled = false;
                shieldTime -= Time.deltaTime;
            }
            if (shieldTime < 2)
            {
                shieldAnim.SetTrigger("ShieldFlicker");
            }
            if (shieldTime < 0)
            {
                isShieldsUp = false;
                hitBox.enabled = true;
                maskJudgement.SetActive(false);
                shield.SetActive(false);
                shieldTime = 8;
            }
        }

        // Justice Mask
        if (isJusticeUp == true)
        {
            if (justiceTime > 0)
            {
                justiceTime -= Time.deltaTime;
            }

            else
            {
                maskJustice.SetActive(false);
                justiceTime = 5;
                isJusticeUp = false;
            }
        }

        // Health
        for(int i = 0; i < hearts.Length; i++)
        {
            if(i < Health)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }

        if(Health == 0)
        {
            gameOver.SetActive(true);
            Time.timeScale = 0f;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D other) 
    {
        if(other.transform.tag == "Obstacle")
        {
            animator.SetTrigger("Hurt");
            Health--;
        }

        /*if(other.transform.tag == "InstaDeathObstacle")
        {
            animator.SetTrigger("Ded");
            Health -= 9;
        }*/

          if(other.transform.tag == "MaskJustice")
        {
            isJusticeUp = true;
            maskJustice.SetActive(true);
            Destroy(other.gameObject);
            Health++;
        }

        if(other.transform.tag == "MaskJudge")
        {
            isShieldsUp = true;
            maskJudgement.SetActive(true);
            Destroy(other.gameObject);
            shield.SetActive(true);
        }
       
    }

    public void Hitbox_Enabled()
    {
        hitBox.enabled = true;
    }
    public void Hitbox_Disabled()
    {
        hitBox.enabled = false;
    }


}
