using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InputFieldHandler : MonoBehaviour
{
    private TMP_InputField inputField; // If using TextMeshPro, otherwise use InputField
    private InputField legacyInputField;

    void Start()
    {
#if UNITY_WEBGL
        inputField = GetComponent<TMP_InputField>();
        legacyInputField = GetComponent<InputField>();
        if (inputField)
        {
            inputField.onSelect.AddListener(OnInputFieldFocus);
            // inputField.onEndEdit.AddListener(OnInputFieldUnfocus);
        }
        if (legacyInputField)
        {
            //legacyInputField..AddListener(OnInputFieldFocus);
            //   legacyInputField.onEndEdit.AddListener(OnInputFieldUnfocus);
        }
#endif
    }

    void OnInputFieldFocus(string text)
    {
        Debug.Log("OnInputFieldFocus" + text);

#if UNITY_WEBGL
        Application.ExternalCall("exitFullScreen"); // Calls JavaScript function to exit fullscreen
#endif
    }

    void OnInputFieldUnfocus(string text)
    {
        Debug.Log("OnInputFieldFocus OnInputFieldUnfocus" + text);
#if UNITY_WEBGL
        Application.ExternalCall("reEnterFullScreen"); // Calls JavaScript function to re-enter fullscreen
#endif
    }
    //     void Update()
    //     {
    // #if UNITY_WEBGL
    //         if (legacyInputField != null && EventSystem.current.currentSelectedGameObject == legacyInputField.gameObject)
    //         {
    //             OnInputFieldFocus("");
    //         }
    // #endif
    //     }
}
