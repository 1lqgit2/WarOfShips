using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RewardScene : MonoBehaviour
{
    // Start is called before the first frame update
    private int goldRew = 1;

    void Start()
    {
        GameObject.Find("t_kills").GetComponent<Text>().text = PlayerPrefs.GetInt("kills") + "";

        var pl = PlayerPrefs.GetInt("place");

        if (pl > 1){
          Destroy (GameObject.Find("b_next"));
          goldRew = 5+(9-pl)*15;
          GameObject.Find("t_status").GetComponent<Text>().text = "你输了";
        }else{
          Destroy (GameObject.Find("b_tryagain"));
          goldRew = 160;
        }

        PlayerPrefs.SetInt("Gold", PlayerPrefs.GetInt("Gold")+goldRew);
        PlayerPrefs.Save();
        GameObject.Find("t_place").GetComponent<Text>().text = pl + "";
        GameObject.Find("t_gold").GetComponent<Text>().text = goldRew + "";

        // 赢了才给「看广告双倍」；广告结束后再放插屏，避免两个广告叠在一起
        if (this.goldRew > 0 && pl <= 1 && AdManager.Instance != null){
          AdConfirm.Show(GrantDoubleReward, ScheduleInterstitial,
            "看广告双倍奖励", "金币翻倍", "x2", "放弃", "看广告");
        }else{
          ScheduleInterstitial();
        }
    }

    /// <summary>看完激励视频，把本局金币再发一遍（即双倍）</summary>
    private void GrantDoubleReward(){
      PlayerPrefs.SetInt("Gold", PlayerPrefs.GetInt("Gold") + goldRew);
      PlayerPrefs.Save();
      if (GameObject.Find("t_gold") != null){
        GameObject.Find("t_gold").GetComponent<Text>().text = (goldRew * 2) + "";
      }
      ScheduleInterstitial();
    }

    /// <summary>结算页停留 2 秒后展示一次抖音插屏；AdManager 内部有启动保护和 60 秒间隔限制</summary>
    private void ScheduleInterstitial(){
      if (AdManager.Instance == null) return;
      var interAd = gameObject.AddComponent<DelayShowInterAd>();
      interAd.delayTime = 2f;
    }

    // Update is called once per frame
    public void ButtonMainMenu()
    {
      GetComponent<AudioSource>().Play();
        Application.LoadLevel("Menu");
    }

    public void ButtonNext()
    {
      if (PlayerPrefs.GetInt("TutorMenu") == 0){
        Application.LoadLevel("Menu");
      }else{
        GetComponent<AudioSource>().Play();
        PlayerPrefs.SetInt("StartCounts", PlayerPrefs.GetInt("StartCounts")+1);
        if (PlayerPrefs.GetInt("StartCounts") > 3) PlayerPrefs.SetInt("StartCounts", 1);
        Application.LoadLevel(PlayerPrefs.GetInt("StartCounts") + "");
      }
    }
}
