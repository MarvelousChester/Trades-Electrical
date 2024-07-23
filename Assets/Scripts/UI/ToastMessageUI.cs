using System;
using System.Runtime.CompilerServices;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ToastMessageUI : MonoBehaviour
{
    [field: SerializeField]
    public UnityEvent<VisualElement> ToastInitialized { get; private set; } = new();
    public enum ToastMessageType
    {
        Error,
        Succsess,
        Info
    }
    private VisualElement rootElement;
    private Label msgLabel;
    private VisualElement InfoIcon;
    private VisualElement SuccsessIcon;
    private VisualElement ErrorIcon;
    private VisualElement MessageContainer;

    
    private void Start()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        ToastInitialized?.Invoke(rootElement);
        msgLabel = rootElement.Q<Label>("Message");
        InfoIcon = rootElement.Q<VisualElement>("InfoIcon");
        ErrorIcon = rootElement.Q<VisualElement>("ErrorIcon");
        SuccsessIcon = rootElement.Q<VisualElement>("SuccsessIcon");
        MessageContainer = rootElement.Q<VisualElement>("Container");
        HideVisualComponents();
    }

    //used by other controllers in events
    public void Display(bool display, string message, ToastMessageType MsgType)
    {
        HideVisualComponents();

        if(display) 
        {
            msgLabel.text = message;
            if (MsgType == ToastMessageType.Error)
            {
                rootElement.style.color = Color.red;
                MessageContainer.style.color = Color.red;
                ErrorIcon.style.display = DisplayStyle.Flex;
                
            }
            else if (MsgType == ToastMessageType.Succsess)
            {
                rootElement.style.color = Color.green;
                MessageContainer.style.color = Color.green;
                SuccsessIcon.style.display = DisplayStyle.Flex;
            }
            else if (MsgType == ToastMessageType.Info)
            {
                rootElement.style.color = Color.blue;
                MessageContainer.style.color = Color.blue;
                InfoIcon.style.display = DisplayStyle.Flex;
            }
            else
            {
                return;
            }
            msgLabel.style.display = DisplayStyle.Flex;
            MessageContainer.style.display = DisplayStyle.Flex;
        }
       
    }

    private void HideVisualComponents()
    {
        //set all icons to not display
        InfoIcon.style.display = DisplayStyle.None;
        SuccsessIcon.style.display = DisplayStyle.None;
        ErrorIcon.style.display = DisplayStyle.None;

        //set text to not display
        msgLabel.style.display = DisplayStyle.None;

        //set container to not display
        rootElement.style.display = DisplayStyle.None;
        MessageContainer.style.display = DisplayStyle.None;
    }
    
}
