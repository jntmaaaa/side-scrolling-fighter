using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    public Vector3 movespeed = Vector3.up;
    public float timeToFade = 1f;
    RectTransform textTransform;
    TextMeshProUGUI textMeshPro;
    private float timeElapsed = 0f;
    private Color startColor;
    private void Awake()
    {
        textTransform = GetComponent<RectTransform>();
        textMeshPro= GetComponent<TextMeshProUGUI>();
        startColor = textMeshPro.color;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textTransform.position += movespeed * Time.deltaTime;
        timeElapsed += Time.deltaTime;
        if(timeElapsed < timeToFade)
        {
            float fade=startColor .a*(1-(timeElapsed /timeToFade));
            textMeshPro.color = new Color(startColor.r, startColor.g, startColor.b,fade );
        }
        else
        {
            Destroy(gameObject );
        }

    }

}
