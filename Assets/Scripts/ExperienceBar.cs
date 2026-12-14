using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;
public class ExperienceBar : MonoBehaviour
{
    public TMP_Text healthBarText;
    public Slider healthSlider;
    public PlayerController player1;
    // Start is called before the first frame update
    void Start()
    {

        healthSlider.value = Cal(player1.Experience, player1.MaxExperience);
        healthBarText.text = "Experience:  " + player1.Experience + "/" + player1.MaxExperience;

    }
    private float Cal(float currentExperience, float maxExperience)
    {
        return currentExperience / maxExperience;
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnEnable()
    {
        player1.ExperienceChanged.AddListener(OnplayerExperienceChanged);


    }



    private void OnDisable()
    {
        player1.ExperienceChanged.RemoveListener(OnplayerExperienceChanged);
    }
    public void OnplayerExperienceChanged(int newExperience, int maxExperience)
    {
        healthSlider.value = Cal(newExperience, maxExperience);
        healthBarText.text = "Experience:  " + newExperience + "/" + maxExperience;
    }
}
