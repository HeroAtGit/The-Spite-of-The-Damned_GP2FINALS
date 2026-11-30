using UnityEngine;
using UnityEngine.UI;

public class PlayerCollision : MonoBehaviour
{
    
    public Collider2D hitBox;
    public GameObject gameFinish;
    public GameObject gameOver;
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    private Animator animator;
    [SerializeField] float Timer = 60;
    int Health = 3;
    private bool isTimerRunning = true;
    void Start()
    {
        animator = GetComponent<Animator>();
        hitBox.enabled = true;
        gameOver.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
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
