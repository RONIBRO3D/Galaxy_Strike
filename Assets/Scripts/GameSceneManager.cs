using System.Collections;
using UnityEngine;

public class GameSceneManager : MonoBehaviour
{
    public void ReloadGameScene()
    {
        StartCoroutine(ReloadLevelRoutine());
    }

    IEnumerator ReloadLevelRoutine()
    {
        yield return new WaitForSeconds(1f);
        int CurrentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene(CurrentSceneIndex);
    }
}
