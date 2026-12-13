using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    CinemachineOrbitalFollow orbitalFollow;

    [SerializeField] float smoothTime = 0.25f; // makin kecil = makin cepat

    float target;   
    float angle;  
    float velocity;

    void Start()
    {
        orbitalFollow = GetComponent<CinemachineOrbitalFollow>();

        
        angle = orbitalFollow.HorizontalAxis.Value;
        target = angle;
    }

    void Update()
    {
        
        angle = Mathf.SmoothDampAngle(angle, target, ref velocity, smoothTime);

        
        orbitalFollow.HorizontalAxis.Value = Mathf.DeltaAngle(0f, angle);
    }

    public void CameraChangeRotation(float rotation)
    {
        target = rotation;
    }
}