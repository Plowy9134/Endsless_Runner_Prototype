using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
public class MenuButtons : MonoBehaviour
{
    [SerializeField] private GameObject[] menuObjs;
    [SerializeField] private GameObject CoinTextObj;
    public static Action StartGame;
    private void Start()
    {
        Time.timeScale = 1f;
    }
    public void PlayButton()
    {
        StartGame?.Invoke();
        foreach(GameObject obj in menuObjs)
        {
            obj.SetActive(false);
        }
        CoinTextObj.SetActive(true);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitButton()
    {
        Application.Quit();
    }
}