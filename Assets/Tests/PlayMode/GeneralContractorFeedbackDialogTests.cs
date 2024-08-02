using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class GeneralContractorFeedbackDialogTests
{
        private GameObject objMenu;
        private GeneralContractorFeedbackController uiController;
        private VisualElement rootContainer;

        private bool isMenuOpenedEventInvoked = false;
        private bool isMenuClosedEventInvoked = false;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI Toolkit/Panel Settings.asset");
            VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/ContractorFeedbackWindow.uxml");
            
            objMenu = new("General Contractor Feedback Dialog Test");
            UIDocument uiDoc = objMenu.AddComponent<UIDocument>();
            SerializedObject soUiDoc = new(uiDoc);
            soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
            soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
            soUiDoc.ApplyModifiedProperties();

            uiController = objMenu.AddComponent<GeneralContractorFeedbackController>();
            rootContainer = uiDoc.rootVisualElement;
            uiController.gameObject.SetActive(true);
            yield return null;

            isMenuOpenedEventInvoked = false;
            uiController.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

            isMenuClosedEventInvoked = false;
            uiController.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);
        }

        [TearDown]
        public void TearDown(){
            isMenuOpenedEventInvoked = false;
            isMenuClosedEventInvoked = false;

            Object.Destroy(objMenu);
            objMenu = null;
            uiController = null;
            rootContainer = null;
        }

        [UnityTest]
        [Category("BuildServer")]
        public IEnumerator ShowAndHideMenuTest()
        {
            Assert.IsFalse(isMenuOpenedEventInvoked);
            Assert.IsFalse(isMenuClosedEventInvoked);

            //Show
            uiController.DisplayMenu(true);
            yield return null;
            Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
            Assert.IsTrue(isMenuOpenedEventInvoked);
            Assert.IsFalse(isMenuClosedEventInvoked);

            //Hide
            uiController.DisplayMenu(false);
            yield return null;
            Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
            Assert.IsTrue(isMenuClosedEventInvoked);
        }
}
