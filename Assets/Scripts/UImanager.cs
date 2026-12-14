using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class UImanager : MonoBehaviour
{
    public GameObject PlayerdamageText;
    public GameObject EnemydamageText;
    public GameObject healthText;
    public GameObject LevelText;
    public Canvas gameCanvas;
    GameObject levelMessage;
    public  Camera mainCamera;

   public void PlayerTookDamage(GameObject character,int damageRecived)
    {
        Vector3 spawnPosition=Camera .main .WorldToScreenPoint(character.transform.position);
        TMP_Text tmptext = Instantiate(PlayerdamageText, spawnPosition, Quaternion.identity, gameCanvas.transform).GetComponent <TMP_Text>();
        tmptext .text=damageRecived.ToString();
    }
    public void EnemyTookDamage(GameObject character, int damageRecived)
    {
        Vector3 spawnPosition = Camera.main.WorldToScreenPoint(character.transform.position);
        TMP_Text tmptext = Instantiate(EnemydamageText , spawnPosition, Quaternion.identity, gameCanvas.transform).GetComponent<TMP_Text>();
        tmptext.text = damageRecived.ToString();
    }
    public void CharacterHealea(GameObject character,int healthRestord)
    {
        Vector3 spawnPosition = Camera.main.WorldToScreenPoint(character.transform.position);
        TMP_Text tmptext = Instantiate(healthText , spawnPosition, Quaternion.identity, gameCanvas.transform).GetComponent<TMP_Text>();
        tmptext.text = healthRestord.ToString();
    }

    GameObject[] gameObjects;
    string[] strings;
    private int length = 1;
    private int realLength = 1;

 
    public void ImproveLevel(GameObject character,string message)
    {
        levelMessage = GameObject.FindGameObjectWithTag("LevelMessage");
        if (levelMessage ==null )
        {
                Vector3 spawnPosition = mainCamera.WorldToScreenPoint(character.transform.position);
                TMP_Text tmptext = Instantiate(LevelText, spawnPosition, Quaternion.identity, gameCanvas.transform).GetComponent<TMP_Text>();
                tmptext.text = message;
         
            

        }
        else
        {
            realLength++;
            Array.Resize(ref gameObjects, realLength );
            Array.Resize(ref strings, realLength);
            gameObjects[realLength -2] = character;
            strings[realLength -2] = message;
        }
 



    }
    private float waitTime = 0;
    private void Update()
    {
        levelMessage = GameObject.FindGameObjectWithTag("LevelMessage");
        if (levelMessage ==null )
        {
            waitTime += Time.deltaTime;
            if(waitTime >0.1f)
            {
                waitTime = 0;
                if (realLength > 1 && gameObjects[0] != null && strings[0]!=null )
                {

                    ImproveLevel(gameObjects[0], strings[0]);
                    for (int i = 0; i < realLength - 2; i++)
                    {
                        gameObjects[i] = gameObjects[i + 1];
                        strings[i] = strings[i + 1];

                    }
                    realLength --;
                    Array.Resize(ref gameObjects, realLength);
                    Array.Resize(ref strings, realLength);

                }
            }
            
        }
 
    }
    private void Awake()
    {
        gameObjects = new GameObject[length];
        strings = new string[length];
    }
    private void OnEnable()
    {
        CharacterEvents.PlayerDamaged += PlayerTookDamage;
        CharacterEvents.EnemyDamaged += EnemyTookDamage;
        CharacterEvents.characterHealed+=CharacterHealea;
        CharacterEvents.GetLevel += ImproveLevel;
    }
    private void OnDisable()
    {
        CharacterEvents.PlayerDamaged -= PlayerTookDamage;
        CharacterEvents.EnemyDamaged -= EnemyTookDamage;
        CharacterEvents.characterHealed-=CharacterHealea;
        CharacterEvents .GetLevel -= ImproveLevel;
    }
    public void OnExit(InputAction.CallbackContext context)
    {
        if(context .started )
        {
            PlayerPrefs.SetString("final", "Defeat");
            SceneManager.LoadScene("QuitScene");



        }
    }
}

