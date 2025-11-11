using UnityEngine;
public class Road : Entity
{
    private const float SCALE_DIFFERENCE_RATE = 10;

    public override void Init(float startSize, float minSize, float maxSize)
    {
        base.Init(startSize / SCALE_DIFFERENCE_RATE, minSize / SCALE_DIFFERENCE_RATE, maxSize / SCALE_DIFFERENCE_RATE);
    }

    public override void DecreaseScale(float value)
    {
        float setSize = transform.localScale.x - (value / SCALE_DIFFERENCE_RATE);
        setSize = Mathf.Clamp(setSize, MinSize, StartSize);

        transform.localScale = new Vector3(setSize, transform.localScale.y, transform.localScale.z);
    }

    public override void ResetScale()
    {
        transform.localScale = new Vector3(StartSize, transform.localScale.y, transform.localScale.z);
    }
}
