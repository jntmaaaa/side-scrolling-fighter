using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class overtext : MonoBehaviour
{
    public TMP_Text text;
    int score ;
    string final;
    // Start is called before the first frame update
    void Start()
    {
        score = PlayerPrefs.GetInt("score");
        final =PlayerPrefs.GetString ("final");
    }

    // Update is called once per frame
    void Update()
    {
        text.text = final +" \n score:" + score;
    }
}
