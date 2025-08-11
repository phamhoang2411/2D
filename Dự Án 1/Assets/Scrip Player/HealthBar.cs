using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public Image fillImage; // Thêm biến này để đổi màu fill của Slider
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    private float displayedHealth;
    public float smoothSpeed = 5f;

    void Start()
    {
        displayedHealth = currentHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = maxHealth;
    }

    void Update()
    {
        displayedHealth = Mathf.MoveTowards(displayedHealth, currentHealth, smoothSpeed * Time.deltaTime);
        healthSlider.value = displayedHealth;

        float percent = displayedHealth / maxHealth;
        if (percent > 0.5f)
        {
            fillImage.color = Color.green;
        }
        else if (percent > 0.2f)
        {
            fillImage.color = Color.yellow;
        }
        else
        {
            fillImage.color = Color.red;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }
}
