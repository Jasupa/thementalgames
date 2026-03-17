using UnityEngine;

public class ButtonAnimation : MonoBehaviour
{
    [SerializeField] private float amplitude = 10f; // how much it moves
    [SerializeField] private float frequency = 1f;  // how fast it moves
    private Vector3 startPos;
    private float offset;

    void Start()
    {
        startPos = transform.localPosition;
        offset = Random.Range(0f, 2f * Mathf.PI); // random phase for out-of-sync motion
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * frequency + offset) * amplitude;
        transform.localPosition = startPos + new Vector3(0f, y, 0f);
    }
}