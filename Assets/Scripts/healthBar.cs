using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class healthBar : MonoBehaviour
{
    public TMP_Text healthBarText;
    public Slider healthSlider;
    Damageable playerDamagble;
    public PlayerController player1;
    // Start is called before the first frame update
    public  void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player ==null)
        {
            Debug.Log("no player");
        }
        playerDamagble = player.GetComponent<Damageable>();
    }
    void Start()
    {
       
        healthSlider.value = Cal(playerDamagble.Health, playerDamagble.MaxHealth);
        healthBarText.text = "\nHealth:  " + playerDamagble.Health + "/" + playerDamagble.MaxHealth + "\n" + "Score:  " + player1.score;

    }
    private float Cal(float  currentHealth, float  maxHealth)
    {
        return currentHealth / maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnEnable()
    {
        playerDamagble.healthChanged.AddListener(OnplayerHealthChanged);
       

    }

   

    private void OnDisable()
    {
        playerDamagble .healthChanged .RemoveListener(OnplayerHealthChanged);
    }
    public  void OnplayerHealthChanged(int newHealth,int maxhealth)
    {
        healthSlider.value = Cal(newHealth ,maxhealth );
        healthBarText.text = "\nHealth:  " + newHealth + "/" + maxhealth + "\n" + "Score:  " + player1.score;
    }
}
