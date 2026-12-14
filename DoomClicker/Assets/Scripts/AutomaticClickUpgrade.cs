using UnityEngine;
using System.Collections;
using System;

public class AutomaticClickUpgrade : MonoBehaviour
{
    public DoomClicker doomClicker;
    public GameObject autoclicker;
    public Transform Parent;

    public void Start()
    {

    }

    IEnumerator DoSomething()
    {

        doomClicker.clicked();

        yield return new WaitForSeconds(1);

        StartCoroutine(DoSomething());

    }

    public void EnableAutoClicker()
    {
        StartCoroutine(CallMultipleTimes());

    }

    IEnumerator CallMultipleTimes()
    {
        StartCoroutine(DoSomething());


        yield return new WaitForSeconds(2);


        StartCoroutine(CallMultipleTimes());

    }
}