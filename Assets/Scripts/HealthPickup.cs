using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int health = 20;
    public Vector3 spin=new Vector3 (0,100,0);
    AudioSource pickupSource;
    private void Awake()
    {
        pickupSource = GetComponent<AudioSource>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.eulerAngles += spin * Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable= collision.GetComponent<Damageable>();
        if(damageable&&damageable .Health<damageable .MaxHealth  )
        {
           bool des=damageable.Heal(health);
            if (des)
            {
                if(pickupSource )
                {
                    AudioSource.PlayClipAtPoint(pickupSource.clip, gameObject.transform.position, pickupSource.volume);
                }
                Destroy(gameObject);
            }
        }
    }
}
