using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class GenericInteractable : MonoBehaviour, IHighlightable
{
    [SerializeField] private SpriteRenderer mainSprite;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material highlightMaterial;


    void Awake()
    {
        mainSprite.material = normalMaterial;
    }

    public void HighlightOn()
    {
        mainSprite.material = highlightMaterial;
    }

    public void HighlightOff()
    {
        mainSprite.material = normalMaterial;
    }
}
