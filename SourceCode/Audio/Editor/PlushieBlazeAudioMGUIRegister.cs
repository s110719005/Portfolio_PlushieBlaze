using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class PlushieBlazeAudioMGUIRegister
{
    [SettingsProvider]
    public static SettingsProvider CreatePlushieBlazeSettingsProvider()
    {
        var settings = new SerializedObject(AudioSettings.Instance);

        var provider = new SettingsProvider("PlushieBlaze/AudioSettings", SettingsScope.Project)
        {
            label = "Audio",
            // activateHandler is called when the user clicks on the Settings item in the Settings window.
            activateHandler = (searchContext, rootElement) =>
            {
                UnityEditor.UIElements.InspectorElement inspectorElement = new InspectorElement(settings);

                var scrollView = new ScrollView(ScrollViewMode.Vertical);
                scrollView.Add(inspectorElement);
                rootElement.Add(scrollView);
                
            }
        };

        return provider;
    }
}
