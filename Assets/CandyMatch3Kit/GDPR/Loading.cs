using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Globalization;
using GameVanilla.Core;
using GameVanilla.Game.Popups;
using GameVanilla.Game.Scenes;

public class Loading : MonoBehaviour
{
    public Image loadingFill;
    public GameObject MainScreen;
    [SerializeField] GameObject GDPR_Popup;

    private void Start()
    {
        loadingFill.fillAmount = 0f;
        Invoke("Delay", 0.2f);
        
    }
    void Delay()
    {
        StartCoroutine(loading());
    }
    IEnumerator loading()
    {
        while (loadingFill.fillAmount < 1) {
            loadingFill.fillAmount += (0.01f/0.9f);
        yield return null;
        }
       
        StartGame();
        yield return 0;
    }

    void StartGame()
    {
        Invoke("CheckForGDPR", 0.01f);
        MainScreen.SetActive(true);
        this.gameObject.SetActive(false);
       

    }

    void CheckForGDPR()
    {
        if (PlayerPrefs.GetInt("npa", 1) == 1)
        {
            //show gdpr popup
            GDPR_Popup.SetActive(true);
            //pause the game
            Time.timeScale = 0;
        }
        Advertisements.Instance.ShowInterstitial();
    }

    //Popup events
    public void OnUserClickAccept()
    {
        Advertisements.Instance.SetUserConsent(true);
        PlayerPrefs.SetInt("npa", 0);
        //hide gdpr popup
        GDPR_Popup.SetActive(false);
        //play the game
        Time.timeScale = 1;
    }

    public void OnUserClickCancel()
    {
        Advertisements.Instance.SetUserConsent(false);
        PlayerPrefs.SetInt("npa", 1);
        //hide gdpr popup
        GDPR_Popup.SetActive(false);
        //play the game
        Time.timeScale = 1;
    }
}
