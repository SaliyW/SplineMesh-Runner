using UnityEngine;
using SplineMesh;

public class SplineFollower : MonoBehaviour
{
    [SerializeField] private Spline _spline;
    [SerializeField] private float _speed;
    [SerializeField] private float _sensitivity;

    private float _splineRate = 0;
    private float _input = 0;
    private float _lastMousePosition;

    private void Start()
    {
        Disable();
        Place();
    }

    private void Update()
    {
        _input += (Input.mousePosition.x - _lastMousePosition) * _sensitivity;
        _lastMousePosition = Input.mousePosition.x;
        _input = Mathf.Clamp(_input, -1, 1);

        _splineRate += _speed * Time.deltaTime;

        if (_splineRate <= _spline.nodes.Count - 1)
        {
            Place();
        }
    }

    public void Enable()
    {
        _lastMousePosition = Input.mousePosition.x;
        enabled = true;
    }

    public void Disable()
    {
        enabled = false;
    }

    private void Place()
    {
        CurveSample sample = _spline.GetSample(_splineRate);

        transform.localPosition = sample.location + Vector3.right * _input;
        transform.localRotation = sample.Rotation;
    }
}
