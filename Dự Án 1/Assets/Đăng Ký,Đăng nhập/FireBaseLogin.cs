using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using Firebase.Auth;
using Firebase.Extensions;
using System.Threading.Tasks;
//using UnityEditor.SearchService;
using UnityEngine.SceneManagement;

public class FireBaseLogin : MonoBehaviour
{
    //dki
    [Header ("Register")]
    public InputField ipRegisterEmail;
    public InputField ipRegisterPassword;

    public Button buttonRegister;

    private FirebaseAuth auth;
    //dnhap
    [Header("Sign In")]
    public InputField ipLoginEmail;
    public InputField ipLoginPassword;
    public Button buttonLogin;
    //chuyển qua giua dki dnap
    [Header("Switch Form")]
    public Button buttonMoveToSignIn;
    public Button buttonMoveRegister;
    public GameObject loginForm;
    public GameObject registerForm;
    private void Start()
    {
        auth = FirebaseAuth.DefaultInstance;

        buttonRegister.onClick.AddListener(RegisterAccountWithFirebase);
        buttonLogin.onClick.AddListener(SignInAccountWithFirebase);

        buttonMoveRegister.onClick.AddListener(SwitchForm);
        buttonMoveToSignIn.onClick.AddListener(SwitchForm);
    }
    public void RegisterAccountWithFirebase()
    {
        string email = ipRegisterEmail.text;
        string password = ipRegisterPassword.text;

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task => 
        {
            if (task.IsCanceled)
            {
                Debug.Log("Dang ky bi huy");
                return;
            }
            if (task.IsFaulted) 
            {
                Debug.Log("Dang ky bi that bai");
            }
            if (task.IsCompleted) 
            {
                Debug.Log("Dang ky thanh cong");
            }
        });

    }
    public void SignInAccountWithFirebase()
    {
        string email = ipLoginEmail.text;
        string password = ipLoginPassword.text;

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task => 
        { 
            if (task.IsCanceled)
            {
                Debug.Log("Dang nhap bi huy");
                return ;
            }
            if (task.IsFaulted)
            {
                Debug.Log("Dang nhap that bai");
                return;
            }
            if (task.IsCompleted) 
            {
                Debug.Log("Dang nhap thanh cong");
                FirebaseUser user = task.Result.User;
                //chuyển scene
                SceneManager.LoadScene(1);
            }
        });
    }
    public void SwitchForm()
    {
        loginForm.SetActive(!loginForm.activeSelf);
        registerForm.SetActive(!registerForm.activeSelf);
    }
}
