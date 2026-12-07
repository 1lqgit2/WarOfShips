using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏流程与埋点入口。
/// 原 AppMetrica / AppsFlyer 等第三方统计 SDK 已移除，这里保留同名方法作为空实现，
/// 后续如需上报到抖音开放平台，可在 ReportEvent 内接入 TT.ReportAnalytics。
/// </summary>
public class Metrica : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        if ( PlayerPrefs.GetInt("payss") == 1){
          GameObject.Find("WWWblock").transform.position = Vector3.zero;
        }else{
          Application.LoadLevel("Menu");
        }

    }

    /// <summary>
    /// 通用埋点入口（当前为空实现，不依赖任何第三方统计 SDK）。
    /// </summary>
    public static void ReportEvent(string eventName, Dictionary<string, object> parameters)
    {
        // 抖音小游戏接入后，可在这里调用 TT.ReportAnalytics 上报。
    }

    /// <summary>
    /// 兼容旧调用点的空实现。
    /// </summary>
    public static void SendEventsBuffer()
    {
    }

    // Update is called once per frame
    public  void level_start(int level_number,
                            string level_name,
                            int level_count)
    {
      Dictionary<string, object> parameters = new Dictionary<string, object>();
      parameters.Add("level_name", level_name );
      parameters.Add("level_count", level_count );
      parameters.Add("level_diff", "easy" );
      parameters.Add("level_loop", 1 );
      parameters.Add("level_random", 1 );
      parameters.Add("level_type", "normal" );
      parameters.Add("game_mode", "classic" );

      ReportEvent("level_start", parameters);
      SendEventsBuffer();
    }

    public  void level_finish(int level_number,
                             string level_name,
                             int level_count,
                             string winlose,
                             int progress,
                             int timer,
                             int continues )
    {

      if (winlose == "win") progress = 100;

      Dictionary<string, object> parameters = new Dictionary<string, object>();
      parameters.Add("level_name", level_name );
      parameters.Add("level_count", level_count );
      parameters.Add("level_diff", "easy" );
      parameters.Add("level_loop", 1 );
      parameters.Add("level_random", 1 );
      parameters.Add("level_type", "normal" );
      parameters.Add("game_mode", "classic" );

      parameters.Add("result", winlose );
      parameters.Add("progress",  progress);
      parameters.Add("time", timer );
      parameters.Add("continue", continues );

      ReportEvent("level_finish", parameters);
      SendEventsBuffer();
    }


    public  void skin_unlock(string skin_type,
                             string skin_name,
                             string skin_rarity,
                             string unlock_type )
    {

            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("skin_type", skin_type );  //// weapon, armor, hero etc.
            parameters.Add("skin_name", skin_name );
            parameters.Add("skin_rarity", skin_rarity );  //// 稀有度 - common, epic etc.
            parameters.Add("unlock_type", unlock_type );  //// random_ads, specific_ads, random_currency, specific_achievement.
            ReportEvent("skin_unlock", parameters);
    }
}
