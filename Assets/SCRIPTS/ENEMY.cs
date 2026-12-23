using TMPro;
using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections;

public class ENEMY : MonoBehaviour
{
    public UIMANAGER uimanager;
    public int health = 200;
    public bool onTheGround = true, stillLiving = true;
    public TextMeshProUGUI healthText, winScreen;
    public float damageValue = 15f;
    public GameObject FIRE;
    public PLAYER Player;
    public Animator mcAni;
    public Transform Place;
    private void Start()
    {
        healthText.text = "Enemy Health: " + health.ToString();
        winScreen.text = " ";
        StartCoroutine(ThrowFire());
    }

    IEnumerator ThrowFire()
    {
        yield return new WaitForSeconds(4f);
        mcAni.SetBool("ATTACK", true);
        GameObject Fire = Instantiate(FIRE, Place.position, Quaternion.identity);
        if (Player.stillLiving == true)
        {
            StartCoroutine(ThrowFire());
        }
        if (Player.stillLiving == false)
        {
            StopCoroutine(ThrowFire());
        }
    }
    public void Hurt()
    {
        health -= 10;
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
        uimanager.inGame.SetActive(false);
        uimanager.endGameWIN.SetActive(true);
        winScreen.text = "YOU WIN";
        StartCoroutine(Stop());
    }
    IEnumerator Stop()
    {
        StopCoroutine(ThrowFire());
        yield return new WaitForSeconds(0f);
        mcAni.SetBool("DEAD", true);
        yield return new WaitForSeconds(2f);
        Time.timeScale = 0.00f;
    }
}