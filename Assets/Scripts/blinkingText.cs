using UnityEngine;
using TMPro; // Wajib dimasukkan untuk mengontrol TextMeshPro

public class BlinkingText : MonoBehaviour
{
    private TextMeshProUGUI textComponent;
    public float blinkSpeed = 0.1f; // Kecepatan kedipan teks (bisa diatur di Inspector)

    void Start()
    {
        // Mengambil komponen TextMeshPro yang ada di objek ini
        textComponent = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (textComponent != null)
        {
            // Menggunakan rumus matematika Sinus untuk membuat efek transparansi naik-turun perlahan
            float alpha = Mathf.Abs(Mathf.Sin(Time.time * blinkSpeed * 2));
            textComponent.color = new Color(textComponent.color.r, textComponent.color.g, textComponent.color.b, alpha);
        }
    }
}
