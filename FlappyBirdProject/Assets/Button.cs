using UnityEngine;
using UnityEngine.SceneManagement;
public class Button : MonoBehaviour
{
    public void LoadScene(string SampleScene)
    {
        SceneManager.LoadScene(SampleScene);
    }

}
