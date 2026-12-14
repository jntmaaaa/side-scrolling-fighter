using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public TMP_Text healthBarText;
    public TMP_Text experience;
    public Slider healthSlider;


    public Knight knight;
    Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        knight.damageable.healthChanged.AddListener(OnknightHealthChanged);
        rb = GetComponent<Rigidbody2D>();
        healthSlider.value = Cal(knight.damageable .Health, knight.damageable.MaxHealth);
        healthBarText.text = "Health:  " + knight.damageable.Health + "/" + knight.damageable.MaxHealth ;
        experience.text = "Experience:" + knight.experience;
    }
    private float Cal(float currentHealth, float maxHealth)
    {
        return currentHealth / maxHealth;
    }
    private void OnEnable()
    {

    }
    private void OnDisable()
    {
        knight.damageable.healthChanged.RemoveListener(OnknightHealthChanged);
    }
    public void OnknightHealthChanged(int newHealth, int maxhealth)
    {
        healthSlider.value = Cal(newHealth, maxhealth);
        healthBarText.text = "Health:  " + newHealth + "/" + maxhealth  ;
        experience.text = "Experience:" + knight.experience;
    }

    // Update is called once per frame
    void Update()
    {
        if (knight.damageable.Health > 0)
        {
            rb.velocity = new Vector2(knight.rb.velocity.x, knight.rb.velocity.y);
        }
        else
        {
            Destroy(gameObject);
        }

    }
}
