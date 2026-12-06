using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadSC : MonoBehaviour
{
    [SerializeField] GeneralSC genCtr;
    [SerializeField] Slider loadSlide;
    [SerializeField] Text loadTips, curVersion;
    private float loadSpd1, loadSpd2;
    public float targetAlpha = 1f;
    private int curLoadCOunt;
    void Start()
    {
        curVersion.text = "v." + Application.version;
        curLoadCOunt = 0;
        SetupStart();
        StartCoroutine(RunLoadGameLogo());
        InvokeRepeating(nameof(OnUpdateTips), 0f, 3f);
    }
    void SetupStart()
    {
        loadSlide.value = 0;
        loadSlide.maxValue = 1;
        loadSlide.minValue = loadSlide.value;
    }

    IEnumerator RunLoadGameLogo()
    {
        loadSpd2 = Random.Range(0.01f, 0.5f);
        if (loadSlide.value >= 1)
        {
            StopCoroutine(RunLoadGameLogo());
            SceneManager.LoadScene("01_MainScene");
        }
        yield return new WaitForSeconds(0.1f);
        loadSlide.value += loadSpd2 * Time.deltaTime * 10;
        StartCoroutine(RunLoadGameLogo());
    }
    void OnUpdateTips()
    {
        curLoadCOunt++;
        switch (curLoadCOunt)
        {
            case 0:
                loadTips.text = "Crew Gathering!";
                break;
            case 1:
                loadTips.text = "Prepair Your Cannon";
                break;
            case 2:
                loadTips.text = "Avoid Enemy Warheads!!!";
                break;
            case 3:
                loadTips.text = "Collecting Pilot Datas";
                break;
            case 4:
                loadTips.text = "Checking Updates";
                break;
            case 5:
                loadTips.text = "Entering Warzone!!!";
                curLoadCOunt = 0;
                break;
        }
    }
}
