using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomeSC : MonoBehaviour
{
    [HideInInspector] GeneralSC genControl;
    [HideInInspector] DataSC data;
    [SerializeField] ShopSC shop;
    [SerializeField] PatrolSC patrol;
    [SerializeField] LeaderSC leader;
    [SerializeField] GameObject promotionPnl, achievementPnl;
    [SerializeField] Text overalScoreTxt,maxLevlTxt;
    public int totalScore, maxLvl;
    private void Awake()
    {
        genControl = GameObject.Find("GenGameControlMN").GetComponent<GeneralSC>();
        data = GameObject.Find("OBJ_Data").GetComponent<DataSC>();
    }
    void Start()
    {
        genControl.AssistGameplayElements(1);
        UpdateUI();
        OnHideAllPanels();
    }
    private void OnHideAllPanels()
    {
        shop.gameObject.SetActive(false);
        patrol.gameObject.SetActive(false);
        leader.gameObject.SetActive(false);
        promotionPnl.gameObject.SetActive(false);
        achievementPnl.gameObject.SetActive(false);
    }

    #region Scene redirect
    public void OnPlayChallenge() => genControl.ToChallengeScene(false);
    public void OnPlayArcade() => genControl.ToArcadeScene(false);
    #endregion

    public void UpdateUI()
    {
        totalScore = data.pTotalScore;
        maxLvl = data.pHighLv;

        maxLevlTxt.text = maxLvl.ToString();
        overalScoreTxt.text = totalScore.ToString();
    }

    #region Panel Controller
    public void OnSetting() => genControl.ShowSetting();
    public void OnInfor() => genControl.ShowPlayerInfo();
    #endregion
}
