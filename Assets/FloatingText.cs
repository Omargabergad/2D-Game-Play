using UnityEngine;
using TMPro; // لازم تكون موجودة

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float destroyTime = 1f;

    // تغيير النوع لـ TextMeshProUGUI لأنك شغال جوه Canvas
    private TextMeshProUGUI tmp;
    private Color originalColor;
    private float timer;

    void Start()
    {
        // البحث عن المكون في الكائن نفسه أو الأبناء
        tmp = GetComponent<TextMeshProUGUI>();
        if (tmp == null) tmp = GetComponentInChildren<TextMeshProUGUI>();

        if (tmp != null)
        {
            originalColor = tmp.color;
        }
        else
        {
            Debug.LogError("❌ لم يتم العثور على TextMeshProUGUI على الـ Prefab!");
        }

        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        // التحرك لفوق
        transform.Translate(Vector2.up * moveSpeed * Time.deltaTime);

        if (tmp != null)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / destroyTime);
            tmp.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
        }
    }

    public void SetText(string text)
    {
        // التأكد من مسك المكون قبل تغيير النص
        if (tmp == null) tmp = GetComponent<TextMeshProUGUI>();

        if (tmp != null)
        {
            tmp.text = text;
        }
    }
}