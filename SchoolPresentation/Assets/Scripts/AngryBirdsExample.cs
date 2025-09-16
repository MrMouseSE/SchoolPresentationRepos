using UnityEngine;

public class AngryBirdsExample : MonoBehaviour
{
    public Transform FromPosition;
        
    public Transform AnimatedBody;
    public MeshRenderer AnimatedBodyRenderer;
        
    public LineRenderer LineRenderer;
    public int LineRendererSteps;

    [Range(0f,90f)]
    public float Angle;

    public float StartSpeed;
    public float VerticalAcceleration;

    private Vector3[] _lineRendererPoints;
    private bool _isAnimate;
    private float _currentShootTime;

    private void Update()
    {
        FromPosition.rotation = Quaternion.AngleAxis(Angle, Vector3.left);

        SetupLineRenderer();

        if (Input.GetMouseButtonDown(0) && !_isAnimate)
        {
            _isAnimate = true;
            AnimatedBodyRenderer.enabled = true;
            _currentShootTime = 0f;
        }

        if (_isAnimate)
        {
            AnimateShoot();
        }
    }

    private void AnimateShoot()
    {
        _currentShootTime += Time.deltaTime;
        Vector3 animatedBodyPosition = CalculatePositionByTime(_currentShootTime);
        AnimatedBody.position = animatedBodyPosition;
        if (!(animatedBodyPosition.y < -3f)) return;
        _isAnimate = false;
        AnimatedBodyRenderer.enabled = false;
    }

    private void SetupLineRenderer()
    {
        _lineRendererPoints = new Vector3[LineRendererSteps];
        for (int i = 0; i < LineRendererSteps; i++)
        {
            _lineRendererPoints[i] = CalculatePositionByTime((float)i/LineRendererSteps);
        }
        LineRenderer.positionCount = _lineRendererPoints.Length;
        LineRenderer.SetPositions(_lineRendererPoints);
    }

    private Vector3 CalculatePositionByTime(float currentTime)
    {
        float verticalStartSpeed = StartSpeed * Mathf.Sin(Angle * Mathf.Deg2Rad);
        float horizontalStartSpeed = StartSpeed * Mathf.Cos(Angle * Mathf.Deg2Rad);
        float yPosition = verticalStartSpeed * currentTime + VerticalAcceleration * currentTime * currentTime / 2;
        float zPosition = horizontalStartSpeed * currentTime;
        return new Vector3(0f, yPosition, zPosition);
    }
}