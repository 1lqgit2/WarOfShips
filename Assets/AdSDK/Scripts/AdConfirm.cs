using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 激励广告弹窗
/// </summary>
public class AdConfirm : MonoBehaviour
{
    private static AdConfirm instance;

    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnConfirm;

    [Header("文案")]
    [SerializeField] private Text txtTips;
    [SerializeField] private Text txtTips2;
    [SerializeField] private Text txtValue;
    [SerializeField] private Text txtBtnClose;
    [SerializeField] private Text txtBtnConfirm;

    private Action onCompleted;
    private Action onCancel;
    private bool adCompleted;

    /// <summary>
    /// 弹出激励广告确认框。
    /// </summary>
    /// <param name="callBack">看完广告后的奖励回调</param>
    /// <param name="onCancel">点返回/播放失败时的回调（复活这类场景需要它兜底）</param>
    /// <param name="tips">主文案</param>
    /// <param name="tips2">副文案</param>
    /// <param name="value">奖励数值文案，传空字符串隐藏</param>
    public static void Show(Action callBack, Action onCancel = null,
        string tips = null, string tips2 = null, string value = null,
        string btnCloseText = null, string btnConfirmText = null)
    {
        if (instance == null)
        {
            // 加载 AdConfirm 预制体
            GameObject prefab = Resources.Load<GameObject>("AdConfirm");
            if (prefab == null)
            {
                Debug.LogError("AdConfirm 预制体未找到，请确保其位于 Resources 文件夹中。");
                onCancel?.Invoke();
                return;
            }

            // 实例化 AdConfirm
            GameObject adConfirmInstance = Instantiate(prefab);
            instance = adConfirmInstance.GetComponent<AdConfirm>();

            if (instance == null)
            {
                Debug.LogError("AdConfirm 脚本未附加到预制体上，请检查预制体设置。");
                Destroy(adConfirmInstance);
                onCancel?.Invoke();
                return;
            }
        }

        // 设置回调并显示弹窗
        instance.onCompleted = callBack;
        instance.onCancel = onCancel;
        instance.adCompleted = false;
        instance.ApplyText(tips, tips2, value, btnCloseText, btnConfirmText);
        instance.gameObject.SetActive(true);
    }

    private void ApplyText(string tips, string tips2, string value, string btnCloseText, string btnConfirmText)
    {
        if (this.txtTips != null && !string.IsNullOrEmpty(tips)) this.txtTips.text = tips;
        if (this.txtTips2 != null && tips2 != null) this.txtTips2.text = tips2;
        if (this.txtValue != null && value != null) this.txtValue.text = value;
        if (this.txtBtnClose != null && !string.IsNullOrEmpty(btnCloseText)) this.txtBtnClose.text = btnCloseText;
        if (this.txtBtnConfirm != null && !string.IsNullOrEmpty(btnConfirmText)) this.txtBtnConfirm.text = btnConfirmText;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        gameObject.SetActive(false);
        btnClose?.onClick.AddListener(this.OnClose);
        btnConfirm?.onClick.AddListener(this.OnConfirm);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void OnClose()
    {
        this.gameObject.SetActive(false);

        // 没看完广告就关掉 -> 走取消回调（复活、双倍这类需要知道玩家放弃了）
        Action cancel = this.onCancel;
        this.onCancel = null;
        this.onCompleted = null;
        bool completed = this.adCompleted;
        this.adCompleted = false;

        if (!completed) cancel?.Invoke();
    }

    void OnConfirm()
    {
#if UNITY_EDITOR
        Action cb = this.onCompleted;
        this.onCompleted = null;
        this.onCancel = null;
        this.adCompleted = false;
        this.gameObject.SetActive(false);
        cb?.Invoke();
#else
        if (AdManager.Instance == null)
        {
            Debug.LogError("[广告] 场景里没有 AdManager，无法播放广告");
            OnAdError("广告服务未初始化");
            return;
        }
        AdManager.Instance.ShowRewardedVideoAd(OnAdWatched, OnAdError);
#endif
    }

    private void OnAdWatched()
    {
        Debug.Log("广告观看完成");
        Action cb = this.onCompleted;
        this.onCompleted = null;
        this.onCancel = null;
        this.adCompleted = true;
        cb?.Invoke();
        this.gameObject.SetActive(false);
        this.adCompleted = false;
    }

    private void OnAdError(string errorMessage)
    {
        Debug.LogError($"广告播放失败: {errorMessage}");
        // 加载 AdError 预制体
        GameObject adErrorPrefab = Resources.Load<GameObject>("AdError");
        if (adErrorPrefab != null)
        {
            // 实例化 AdError
            GameObject adErrorInstance = Instantiate(adErrorPrefab, transform.position, Quaternion.identity);
            // 1 秒后销毁实例
            Destroy(adErrorInstance, 1.5f);
        }
        else
        {
            Debug.LogError("AdError 预制体未找到，请确保其位于 Resources 文件夹中。");
        }

        // 广告失败按取消处理，避免复活/双倍流程卡死
        Action cancel = this.onCancel;
        this.onCompleted = null;
        this.onCancel = null;
        this.adCompleted = false;
        this.gameObject.SetActive(false);
        cancel?.Invoke();
    }
}
