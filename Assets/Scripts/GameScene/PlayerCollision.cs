using UnityEngine;
using UnityEngine.UI;

public class PlayerCollision : MonoBehaviour
{
    
    public Collider2D hitBox;
    [SerializeField] public GameObject maskJustice;
    [SerializeField] public GameObject maskJudgement;
    [SerializeField] public GameObject shield;
    public GameObject gameFinish;
    public GameObject gameOver;
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    private Animator animator;
    [SerializeField] float Timer = 60;
    [SerializeField] float shieldTime = 8;
    [SerializeField] float justiceTime = 5;
    public int Health = 3;
    private bool isTimerRunning = true;
    private bool isShieldsUp = true;
    private bool isJusticeUp = true;

    void Start()
    {
        isShieldsUp = false;
        animator = GetComponent<Animator>();
        hitBox.enabled = true;
        gameOver.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        Health = Mathf.Clamp(Health, 0, 3);
        // Game Timer
        if (isTimerRunning == true)
        {
            if (Timer > 0)
            {
                Timer -= Time.deltaTime;
            }
            else
            {
                Timer = 0;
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

            else
            {
                hitBox.enabled = true;
                maskJudgement.SetActive(false);
                shield.SetActive(false);
                shieldTime = 8;
                isShieldsUp = false;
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

    /*private void OnCollisionDeath(Collision2D insta) 
    {
        if(insta.transform.tag == "InstaDeathObstacle")
        {
            animator.SetTrigger("Ded");
            Health -= 9;
        }
    }*/

    

    public void Hitbox_Enabled()
    {
        hitBox.enabled = true;
    }
     public void Hitbox_Disabled()
    {
        hitBox.enabled = false;
    }


}
