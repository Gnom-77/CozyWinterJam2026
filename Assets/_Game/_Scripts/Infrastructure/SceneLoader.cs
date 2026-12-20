using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Game._Scripts.Infrastructure
{
    public class SceneLoader
    {
        private readonly ICoroutineRunner _runner;
        
        public SceneLoader(ICoroutineRunner runner) => _runner = runner;

        public void Load(string sceneName, Action onLoaded = null)
        {
            _runner.StartCoroutine(LoadRoutine(sceneName, onLoaded));
        }

        private IEnumerator LoadRoutine(string sceneName, Action onLoaded)
        {
            if (SceneManager.GetActiveScene().name == sceneName)
            {
                onLoaded?.Invoke();
                yield break;
            }

            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
            while (!asyncOperation!.isDone)
                yield return null;

            onLoaded?.Invoke();
        }
    }
}