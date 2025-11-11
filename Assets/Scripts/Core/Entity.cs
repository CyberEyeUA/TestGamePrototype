using UnityEngine;

public abstract class Entity : MonoBehaviour, IScalable
{
    public float StartSize { get; protected set; }
    public float MinSize { get; protected set; }
    public float MaxSize { get; protected set; }


    public virtual void Init(float startSize, float minSize, float maxSize)
    {
        StartSize = startSize;
        MinSize = minSize;
        MaxSize = maxSize;
    }

    public virtual void IncreaseScale(float value)
    {
        float setSize = transform.localScale.x + value;
        setSize = Mathf.Clamp(setSize, MinSize, MaxSize);

        transform.localScale = new Vector3(setSize, setSize, setSize);
    }

    public virtual void DecreaseScale(float value)
    {
        float setSize = transform.localScale.x - value;
        setSize = Mathf.Clamp(setSize, MinSize, MaxSize);

        transform.localScale = new Vector3(setSize, setSize, setSize);
    }

    public virtual void ResetScale()
    {
        transform.localScale = new Vector3(StartSize, StartSize, StartSize);
    }
}
