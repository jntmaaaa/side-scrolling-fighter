using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class FlyeyeHealthBar : MonoBehaviour
{
    public TMP_Text healthBarText;
    public TMP_Text experience;
    public Slider healthSlider;
    public flyingEye flyingEye;
    Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        flyingEye.dam.healthChanged.AddListener(OnknightHealthChanged);
        rb = GetComponent<Rigidbody2D>();
        healthSlider.value = Cal(flyingEye .dam .Health, flyingEye.dam.MaxHealth);
        healthBarText.text = "Health:  " + flyingEye.dam.Health + "/" + flyingEye.dam.MaxHealth;
        experience.text = "Experience:" + flyingEye.experience;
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
        flyingEye.dam.healthChanged.RemoveListener(OnknightHealthChanged);
    }
    public void OnknightHealthChanged(int newHealth, int maxhealth)
    {
        healthSlider.value = Cal(newHealth, maxhealth);
        healthBarText.text = "Health:  " + newHealth + "/" + maxhealth;
        experience.text = "Experience:" + flyingEye.experience;
    }


    // Update is called once per frame
    void Update()
    {
        if (flyingEye.dam.Health > 0)
        {
            rb.velocity = new Vector2(flyingEye.rb.velocity.x, flyingEye.rb.velocity.y);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
