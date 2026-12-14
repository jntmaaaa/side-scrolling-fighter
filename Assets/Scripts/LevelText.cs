using TMPro;
using UnityEngine;

public class LevelText : MonoBehaviour
{
    public TMP_Text text;
    public PlayerController player;
    Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        text.text = "LV1";
    }

    // Update is called once per frame
    void Update()
    {
        if(player .damageable.Health> 0)
        {
            //rb.velocity =new Vector2 (player .rb.velocity.x, player .rb.velocity.y);
            gameObject .transform.position=new Vector3 (player .transform .position .x+4,player .transform .position .y+2 ,player .transform .position .z);
        }
        else
        {
            Destroy(gameObject);
        }
        text.text = "LV" + player.level;
    }
}
