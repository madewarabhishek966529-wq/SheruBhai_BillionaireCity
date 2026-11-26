using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SheruBhai.Tests.EditMode
{
    public class MilestoneBaselineValidationTests
    {
        [Test]
        public void BuildScenes_ContainBootstrapAndPrototypeCity()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            Assert.GreaterOrEqual(scenes.Length, 2);
            Assert.AreEqual("Assets/Scenes/Bootstrap.unity", scenes[0].path);
            Assert.AreEqual("Assets/Scenes/PrototypeCity.unity", scenes[1].path);
            Assert.IsTrue(scenes[0].enabled);
            Assert.IsTrue(scenes[1].enabled);
        }

        [Test]
        public void QualityLevels_LowMediumHighHaveUrpAssetsAssigned()
        {
            string[] names = QualitySettings.names;
            Assert.AreEqual(new[] { "Low", "Medium", "High" }, names);

            for (int i = 0; i < names.Length; i++)
            {
                RenderPipelineAsset rp = QualitySettings.GetRenderPipelineAssetAt(i);
                Assert.IsNotNull(rp, $"Quality level {names[i]} must assign a URP asset.");
                Assert.IsInstanceOf<UniversalRenderPipelineAsset>(rp);
                var urp = (UniversalRenderPipelineAsset)rp;
                Assert.Greater(urp.rendererDataList.Length, 0);
                Assert.IsNotNull(urp.rendererDataList[0], $"Quality level {names[i]} URP asset must assign a RendererData.");
            }
        }

        [Test]
        public void PlayerSettings_AreConfiguredForLandscapeAndInputSystem()
        {
            Assert.AreEqual(UIOrientation.AutoRotation, PlayerSettings.defaultInterfaceOrientation);
            Assert.IsFalse(PlayerSettings.allowedAutorotateToPortrait);
            Assert.IsFalse(PlayerSettings.allowedAutorotateToPortraitUpsideDown);
            Assert.IsTrue(PlayerSettings.allowedAutorotateToLandscapeLeft);
            Assert.IsTrue(PlayerSettings.allowedAutorotateToLandscapeRight);

            Object[] psAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            Assert.IsNotEmpty(psAssets);
            var so = new SerializedObject(psAssets[0]);
            SerializedProperty prop = so.FindProperty("activeInputHandler");
            Assert.IsNotNull(prop);
            Assert.AreEqual(1, prop.intValue);
        }

        [Test]
        public void InputActionsAsset_ContainsRequiredActionMaps()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Settings/SheruInputActions.inputactions");
            Assert.IsNotNull(asset);
            Assert.IsNotNull(asset.FindActionMap("OnFoot"));
            Assert.IsNotNull(asset.FindActionMap("Vehicle"));
            Assert.IsNotNull(asset.FindActionMap("UI"));
            Assert.IsNotNull(asset.FindActionMap("Menu"));
        }
    }
}
