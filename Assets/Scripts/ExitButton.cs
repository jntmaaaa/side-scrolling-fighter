using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitButton : MonoBehaviour
{
    private void Start()
    {
        // 获取按钮组件
        Button exitButton = GetComponent<Button>();
        // 添加按钮点击事件监听器
        exitButton.onClick.AddListener(ExitGame);
    }

    private void ExitGame()
    {
        // 退出游戏
        Application.Quit();
    }
}
