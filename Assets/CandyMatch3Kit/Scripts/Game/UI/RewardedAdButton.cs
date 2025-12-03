using UnityEngine;
using UnityEngine.Advertisements;

using GameVanilla.Game.Common;
using GameVanilla.Game.Popups;
using GameVanilla.Game.Scenes;

namespace GameVanilla.Game.UI
{
    /// <summary>
    /// The rewarded advertisement button that is present in the level screen.
    /// </summary>
    public class RewardedAdButton : MonoBehaviour
    {
        private void Start()
        {
            if (Advertisements.Instance.UserConsentWasSet())
            {
                Advertisements.Instance.Initialize();
            }
            gameObject.SetActive(Advertisements.Instance.IsRewardVideoAvailable());
            //Advertisements.Instance.OnViewedAds += rewarduser;


        }
        //void rewarduser()
        //{
        //    var gameManager = PuzzleMatchManager.instance;
        //    var gameConfig = gameManager.gameConfig;
        //    var rewardCoins = gameConfig.rewardedAdCoins;
        //    gameManager.coinsSystem.BuyCoins(rewardCoins);
        //    var levelScene = GameObject.Find("LevelScene");
        //    if (levelScene != null)
        //    {
        //        levelScene.GetComponent<LevelScene>().OpenPopup<AlertPopup>("Popups/AlertPopup", popup =>
        //        {
        //            popup.SetTitle("Reward");
        //            popup.SetText(string.Format("You earned {0} coins!", rewardCoins));
        //        }, false);
        //    }
        //}
        public void ShowRewardedAd()
        {
            Advertisements.Instance.ShowRewardedVideo(delegate (bool value)
            {
                if (value)
                {
                    var gameManager = PuzzleMatchManager.instance;
                    var gameConfig = gameManager.gameConfig;
                    var rewardCoins = gameConfig.rewardedAdCoins;
                    gameManager.coinsSystem.BuyCoins(rewardCoins);
                    var levelScene = GameObject.Find("LevelScene");
                    if (levelScene != null)
                    {
                        levelScene.GetComponent<LevelScene>().OpenPopup<AlertPopup>("Popups/AlertPopup", popup =>
                        {
                            popup.SetTitle("Reward");
                            popup.SetText(string.Format("You earned {0} coins!", rewardCoins));
                        }, false);
                    }
                }
            });
        }

    }
}
