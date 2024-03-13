using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using VARLab.TradesElectrical;

public class AnimationHandelerTests
{
    // A Test behaves as an ordinary method
    GameObject itemComponentPrefab;

    [SetUp]
    public void Setup()
    {
        itemComponentPrefab = (GameObject)AssetDatabase.LoadAssetAtPath("Assets/Prefab/Item Placement Bathroom.prefab", typeof(GameObject));
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [Test]
    public void AnimatorCheck()
    {
        bool isValid = true;
        foreach (ItemCollection ItemSets in itemComponentPrefab.GetComponentsInChildren<ItemCollection>())
        {
            foreach (Item item in ItemSets.gameObject.GetComponentsInChildren<Item>())
            {
                if (item.gameObject.GetComponent<AnimationHandler>().HasAnim && item.gameObject.GetComponent<Animator>() == null)
                {
                    isValid = false;
                }
            }
        }
        Assert.IsTrue(isValid);
    }
}
