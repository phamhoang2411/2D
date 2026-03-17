using UnityEngine;

public class CANVA : MonoBehaviour
{
    public GameObject loginCanvas; // Gán Canvas Đăng ký/Đăng nhập vào đây

    public void ShowCanvas()
    {
        loginCanvas.SetActive(true);
    }
}
