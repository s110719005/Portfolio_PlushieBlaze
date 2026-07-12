using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class PlushieBlazeMGUIRegister
{
    [SettingsProvider]
    public static SettingsProvider CreatePlushieBlazeSettingsProvider()
    {
        var settings = new SerializedObject(PlushieBlazeSettings.Instance);

        var provider = new SettingsProvider("PlushieBlaze/PlushieBlazeSettings", SettingsScope.Project)
        {
            label = "Settings",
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
