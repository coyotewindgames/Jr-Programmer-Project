using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;


#if UNITY_EDITOR
using UnityEditor;
#endif
// Sets the script to be executed later than all default scripts
// This is helpful for UI, since other things may need to be initialized before setting the UI
[DefaultExecutionOrder(1000)]
public class MenuUIHandler : MonoBehaviour
{
    public ColorPicker ColorPicker;

    public void NewColorSelected(UnityEngine.Color color)
    {
        MainManager.Instance.TeamColor = color;
    }
    
    private void Start()
    {
        ColorPicker.Init();
        //this will call the NewColorSelected function when the color picker have a color button clicked.
        ColorPicker.onColorChanged += NewColorSelected;
        ColorPicker.SelectColor(MainManager.Instance.TeamColor);
    }
    
    public void SaveColorPicked()
    {
        MainManager.Instance.saveData.Save();
    }
    public void LoadColorPicked()
    {
        MainManager.Instance.saveData.Load();
        ColorPicker.SelectColor(MainManager.Instance.TeamColor);
    }
    public void StartNew()
    {   
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        MainManager.Instance?.saveData.Save();
        #if UNITY_EDITOR
            // Use isPlaying = false for compatibility across Unity versions
            EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
