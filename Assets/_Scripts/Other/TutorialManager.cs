using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CnControls;

public class TutorialManager : MonoBehaviour
{
    public GameObject STEP1;
    public GameObject STEP2;
    public GameObject STEP3;
    public GameObject EnemyShip;
    private int stage;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        STEP2.active = false;
        STEP3.active = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (stage == 0){
          EnemyShip.active = false;
          stage = 1;
            GetComponent<AudioSource>().Play();

            Dictionary<string, object> parameters = new Dictionary<string, object>();
              parameters.Add("step_name", "01_start_tutorial" );
            Metrica.ReportEvent ("tutorial", parameters);
            Metrica.SendEventsBuffer();
        }

        if (stage == 1){
          if (CnInputManager.GetAxis("Horizontal") != 0 || CnInputManager.GetAxis("Vertical") != 0)
          {
            GetComponent<AudioSource>().Play();
              Destroy(STEP1);
              stage = 2;
              STEP2.active = true;
              EnemyShip.active = true;

              Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add("step_name", "02_movement_completed" );
              Metrica.ReportEvent ("tutorial", parameters);
              Metrica.SendEventsBuffer();
          }
        }

        if ( stage == 2){
          if (!EnemyShip){
            GetComponent<AudioSource>().Play();
            stage = 3;
            STEP2.active = false;
            STEP3.active = true;

            Dictionary<string, object> parameters = new Dictionary<string, object>();
              parameters.Add("step_name", "03_attack_completed" );
            Metrica.ReportEvent ("tutorial", parameters);
            Metrica.SendEventsBuffer();
          }
        }

        if (stage == 3){
          timer += Time.deltaTime;
          if (timer > 2f){
             GameObject.Find("GameManager").GetComponent<GameManager>().LevelFinish("EndTutorial");
             stage = 4;
           }
        }
    }
}
