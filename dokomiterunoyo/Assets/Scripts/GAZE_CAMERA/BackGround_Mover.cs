using UnityEngine;
using UnityEngine.InputSystem;

public class BackGround_Mover : MonoBehaviour
{
    [SerializeField] private float step = 50f;    // ホイール1回で動く量
    [SerializeField] private float maxY = 600f;   // 一番下まで見たときの位置
    [SerializeField] private float speed = 10f;   // 追いつく速さ。大きいほど速い

    private float targetY;   // ホイールで決まる「行きたい位置」

    void Start()
    {
         RectTransform rt = GetComponent<RectTransform>();
        targetY = Mathf.Clamp(rt.anchoredPosition.y, 0f, maxY);
        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, targetY);
    }

    void Update()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;
        RectTransform rt = GetComponent<RectTransform>();
        Vector2 pos = rt.anchoredPosition;

        if (scroll < 0)
        {
            targetY += step;
        }

        if (scroll > 0)
        {
            targetY -= step;
        }

        targetY = Mathf.Clamp(targetY, 0f, maxY);

        pos.y = Mathf.Lerp(pos.y, targetY, speed * Time.deltaTime);
        rt.anchoredPosition = pos;
    }
}