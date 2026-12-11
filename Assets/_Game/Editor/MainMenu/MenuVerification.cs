using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace Willowhaven.MainMenu.Editor
{
    [InitializeOnLoad]
    internal static class MenuVerification
    {
        const string SessionKey = "Willowhaven.MainMenu.Verifying";
        static TestRunnerApi runner;

        static MenuVerification()
        {
            if (SessionState.GetBool(SessionKey,false))
                EditorApplication.delayCall += Register;
        }

        [MenuItem("Tools/Willowhaven/Run Main Menu Verification")]
        static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            SessionState.SetBool(SessionKey,true);
            Register();
            var filter = new Filter { testMode = TestMode.PlayMode,
                assemblyNames = new[] {"Willowhaven.MainMenu.PlayModeTests"} };
            runner.Execute(new ExecutionSettings(filter));
        }

        static void Register()
        {
            if (runner)
                return;
            runner = ScriptableObject.CreateInstance<TestRunnerApi>();
            runner.RegisterCallbacks(new Results());
        }

        sealed class Results : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun) { }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }

            public void RunFinished(ITestResultAdaptor result)
            {
                if (!SessionState.GetBool(SessionKey,false))
                    return;
                SessionState.SetBool(SessionKey,false);
                string folder = Path.GetFullPath("Temp/WillowhavenQA");
                Directory.CreateDirectory(folder);
                TestRunnerApi.SaveResultToFile(result,Path.Combine(folder,"PlayModeResults.xml"));
                Debug.Log($"Willowhaven Main Menu QA: {result.PassCount} passed, {result.FailCount} failed, {result.SkipCount} skipped.");
            }
        }
    }
}
