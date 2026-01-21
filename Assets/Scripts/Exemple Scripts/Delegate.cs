using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void OnDead();
public delegate void OnDamage(float amount);
public delegate void OnHeal(float amount);

public delegate int OnBlock(float amount);

public delegate bool Predicate<T, K>(T a, K b);

public class Delegate : MonoBehaviour
{

    public Predicate<string, string> loginCondition;
    public Action<int> someAction;
    public void Start()
    {
        //loginCondition += CanLogin;
        ////Login(() =>
        ////{
        ////    Debug.Log("Login Success");
        ////},
        ////(errorCode) =>
        ////{
        ////    Debug.Log($"Login Failed: {errorCode}");
        ////});

        //if (loginCondition?.Invoke("admin", "1234") ?? false)
        //{
        //    Login(OnSuccessLogin, OnFailedLogin);
        //}
    }

    public bool CanLogin(string username, string password)
    {
        return false;
    }

    public void OnSuccessLogin()
    {

    }

    public void OnFailedLogin(uint codeError)
    {

    }
    public void Login(Action OnLoginSuccess, Action<uint> OnLoginFailed)
    {

    }
}
