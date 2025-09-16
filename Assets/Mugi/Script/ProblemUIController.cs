using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ProblemUIController : MonoBehaviour
{
    [Header("Slide Area")]
    public RectTransform slideArea;         // SlideArea
    public TMP_Text currentText;            // CurrentProblemText
    public TMP_Text nextText;               // NextProblemText
    public float slideDuration = 0.22f;     // アニメ時間
    public AnimationCurve slideCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("History List")]
    public Transform historyContent;        // ScrollRect の Content
    public GameObject historyItemPrefab;    // 1行の履歴アイテム（TMP_Text）

    private Vector2 slideStartPos;
    private float lineHeight;

    void Awake()
    {
        if (slideArea != null) slideStartPos = slideArea.anchoredPosition;
        // Current と Next の距離を「1スライド量」として使う
        if (currentText != null && nextText != null)
        {
            // 同一親内のローカルY差分
            lineHeight = Mathf.Abs(nextText.rectTransform.anchoredPosition.y - currentText.rectTransform.anchoredPosition.y);
            if (lineHeight <= 0) lineHeight = 200f; // フォールバック
        }
    }

    public void SetCurrent(string text) => currentText.text = text;
    public void SetNext(string text) => nextText.text = text;

    /// <summary>
    /// 正解時：中央を上へスライド → 履歴に追加 → 次を繰り上げ → 新しい次を表示
    /// </summary>
    public void PlayAdvance(
        string solvedDisplay,   // 履歴表示用（例 "7×3=21"）
        string newCurrentDisp,  // 次に繰り上がる表示（例 "8+8=?"）
        string newNextDisp)     // 新しく生成された次の表示
    {
        Debug.Log($"UI ADVANCE solved='{solvedDisplay}' curr='{newCurrentDisp}' next='{newNextDisp}'");

        StartCoroutine(SlideAndSwap(solvedDisplay, newCurrentDisp, newNextDisp));
    }

    private IEnumerator SlideAndSwap(string solved, string curr, string next)
    {
        // 1) スライドアニメ（Current→上へ）
        Vector2 from = slideStartPos;
        Vector2 to = slideStartPos + new Vector2(0f, lineHeight);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / slideDuration; // 計測中でも見た目は滑らかに
            float k = slideCurve.Evaluate(Mathf.Clamp01(t));
            slideArea.anchoredPosition = Vector2.LerpUnclamped(from, to, k);
            yield return null;
        }
        slideArea.anchoredPosition = to;

        // 2) 履歴に追加（先頭）
        if (historyItemPrefab != null && historyContent != null)
        {
            var go = Instantiate(historyItemPrefab, historyContent);
            go.transform.SetAsFirstSibling();
            var tmp = go.GetComponentInChildren<TMP_Text>();
            if (tmp) tmp.text = solved;
            LayoutRebuilder.ForceRebuildLayoutImmediate(historyContent as RectTransform);
        }

        // 3) 文言差し替え（Next→Current、新Nextをセット）
        currentText.text = curr;
        nextText.text = next;

        // 4) スライド位置をリセット
        slideArea.anchoredPosition = slideStartPos;
    }
}
