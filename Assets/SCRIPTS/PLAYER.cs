using TMPro;
using UnityEngine.InputSystem;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.InputSystem.Processors;

public class PLAYER : MonoBehaviour
{
    public UIMANAGER uimanager;
    public Animator mcAni;
    public int health = 200;
    public bool onTheGround = true, block = false, stillLiving = true;
    public TextMeshProUGUI healthText, loseScreen;
    public float runValue = 7f, jumpValue = 7f, damageValue = 15f, blockValue = 5f;
    public GameObject littleFire;
    public Transform spawnPoint;
    private void Start()
    {
        healthText.text = "Health: " + health.ToString();
        loseScreen.text = " ";
    }

    void Update()
    {
        if(stillLiving == true)
        {
            if(Keyboard.current.aKey.isPressed)
            {
                Left();
            }
            if (Keyboard.current.dKey.isPressed)
            {
                Right();
            }
            if (Keyboard.current.aKey.wasReleasedThisFrame)
            {
                Noleft();
            }
            if (Keyboard.current.dKey.wasReleasedThisFrame)
            {
                Noright();
            }
            if (Keyboard.current.wKey.wasPressedThisFrame && onTheGround == true)
            {
                Jump();
            }
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                Attack();
            }
        }
        else if (stillLiving == false)
        {
            mcAni.SetBool("RUN", false);
        }
    }
    public void Left()
    {
        mcAni.SetBool("RUN", true);
        transform.GetComponent<SpriteRenderer>().flipX = true;
        transform.Translate(Vector2.left * runValue * Time.deltaTime);
    }
    public void Right()
    {
        mcAni.SetBool("RUN", true);
        transform.GetComponent<SpriteRenderer>().flipX = false;
        transform.Translate(Vector2.right * runValue * Time.deltaTime);
    }
    public void Noleft()
    {
        mcAni.SetBool("RUN", false);
    }
    public void Noright()
    {
        mcAni.SetBool("RUN", false);
    }
    public void Jump()
    {
        mcAni.SetTrigger("JUMP");
        GetComponent<Rigidbody2D>().AddForce(Vector2.up * jumpValue, ForceMode2D.Impulse);
    }
    public void Attack()
    {
        mcAni.SetTrigger("ATTACK");
        GameObject FIRE = Instantiate(littleFire, spawnPoint.position, Quaternion.identity);
    }
    public void Hurt()
    {
        health -= 50;
        healthText.text = "Health: " + health.ToString();
        if (health <= 0)
        {
            Dead();
            return;
        }
        mcAni.SetTrigger("HURT");
    }
    public void Dead()
    {
        stillLiving = false;
        mcAni.SetBool("DEAD", true);
        uimanager.inGame.SetActive(false);
        uimanager.endGameLOSE.SetActive(true);
        loseScreen.text = "GAME OVER";
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onTheGround = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onTheGround = false;
        }
    }
}
