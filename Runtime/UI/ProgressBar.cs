using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    public Slider slider;
    
    public UnityEvent<float> onProgressChanged;

    private void Start()
    {
        if (!SingletonManager.CreateSingleton(this))
        {
            return;
        }
        
        onProgressChanged.AddListener(OnProgressChanged);
    }

    private void OnProgressChanged(float arg0)
    {
        slider.value = arg0;
    }

    private void OnDisable()
    {
        onProgressChanged.RemoveListener(OnProgressChanged);
    }
}
