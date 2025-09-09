using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    [SerializeField] private Image IconImage;

    public Sprite HiddenIconSprite;
    public Sprite IconSprite;

    public bool IsSelected;

    public CardController Controller;


    public void OnCardClicked()
    {
        Controller.SetSelected(this);
    }

    public void SetIconSprite(Sprite sp)
    {
        IconSprite = sp;
    }

    public void Show()
    {
        IconImage.sprite = IconSprite;
        IsSelected = true;
    }

    public void Hide() 
    {
        IconImage.sprite = HiddenIconSprite;
        IsSelected = false;
    }


}
