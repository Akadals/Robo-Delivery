using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SceneManager : MonoBehaviour
{
    [SerializeField] private Image pade         = null;
    [SerializeField] private float padeSpeed    = 1.0f;


    public void Initialize()
    {
        pade.material.SetFloat("_Value", 5.0f);
    }
    private async UniTask PadeIO(bool activation)
    {
        pade.gameObject.SetActive(true);
        while (true)
        {
            await UniTask.WaitForEndOfFrame();
            var result = Mathf.MoveTowards(
                pade.material.GetFloat("_Value"),
                activation ? 0.0f : 5.0f,
                padeSpeed * Time.deltaTime);
            pade.material.SetFloat("_Value", result);
            if (pade.material.GetFloat("_Value") == (activation ? 0.0f : 5.0f)) break;
        }
        if (!activation) pade.gameObject.SetActive(false);
        await UniTask.WaitForSeconds(0.5f);
    }

    public async void ChangeScene(int sceneIndex)
    {
        Shared.instance.Popup.PopAll();
        Shared.instance.Sound.PadeBGM(true, 2f).Forget();
        await PadeIO(true);
        var op = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneIndex);
        while (!op.isDone) await UniTask.Yield();
        Shared.instance.Sound.PadeBGM(false, 2f).Forget();
        await PadeIO(false);
    }
}