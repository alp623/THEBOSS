using UnityEngine;

public class PROJECTILE : MonoBehaviour
{
    public bool Right = true, Hit = false;
    public float speed = 5f;

    // Update is called once per frame
    void Update()
    {
        if (Hit == false)
        {
            if (Right == true)
                transform.Translate(Vector2.right * speed * Time.deltaTime);
            else
                transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall") && Hit == false)
        {
            Hit = true;
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
            Invoke(nameof(DestroyFireball), 0);
        }
        if (collision.gameObject.CompareTag("Hero") && Hit == false)
        {
            Hit = true;
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
            collision.gameObject.GetComponent<PLAYER>().Hurt();
            Invoke(nameof(DestroyFireball), 0);
        }
    }
    void DestroyFireball()
    {
        Destroy(gameObject);
    }
}
