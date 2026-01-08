using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FadeUI : MonoBehaviour {
    private List<Text> childrenText;
    private List<Image> childrenImage;
    // private List<Graphic> childrenUIGraphics;
    float currentAlpha;
    // bool isFading;

    void Awake() {
        childrenText = new List<Text>();
        childrenImage = new List<Image>();
        // DebugUtility.Log(childrenText, childrenImage, name);
        // childrenUIGraphics = new List<Graphic>();
        GetUIFromChildren(transform);
        // isFading = false;
    }

    private void GetUIFromChildren(Transform currentObject) {
        Text text = currentObject.GetComponent<Text>();
        if (text != null) childrenText.Add(text);
        Image image = currentObject.GetComponent<Image>();
        if (image != null) childrenImage.Add(image);
        // Graphic graphic = currentObject.GetComponent<Graphic>();
        // if (graphic != null) childrenUIGraphics.Add(graphic);
        for (int i = 0; i < currentObject.childCount; i++) {
            GetUIFromChildren(currentObject.GetChild(i));
        }
    }

    public void SetUIAlpha(float textAlpha, float imageAlpha) {
        // DebugUtility.Log(childrenText, childrenImage, name, textAlpha, imageAlpha);
        foreach (Image image in childrenImage) {
            image.color = new Color(image.color.r, image.color.g, image.color.b, imageAlpha);
        }
        foreach (Text text in childrenText) {
            text.color = new Color(text.color.r, text.color.g, text.color.b, textAlpha);
        }
    }

    public void UIFade(float textEndAlpha, float imageEndAlpha, float duration) {
        // DebugUtility.Log(childrenText, childrenImage, name, textEndAlpha, textEndAlpha);
        foreach (Image image in childrenImage) {
            // image.CrossFadeAlpha(imageEndAlpha, duration, true);
            image.DOFade(imageEndAlpha, duration);
        }
        foreach (Text text in childrenText) {
            // text.CrossFadeAlpha(textEndAlpha, duration, true);
            text.DOFade(textEndAlpha, duration);
        }
    }
}
