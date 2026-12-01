
using System.Collections.Generic;
using UnityEngine;

public class CameraCullingSystem
{
    private readonly Camera targetCamera;
    private readonly float maxViewDistance;

    // Separate matrices used only for rendering.
    private readonly List<Matrix4x4> culledMatrices =
        new List<Matrix4x4>();

    public CameraCullingSystem(
        Camera targetCamera,
        float maxViewDistance = 60f)
    {
        this.targetCamera = targetCamera;
        this.maxViewDistance = maxViewDistance;
    }

    public List<Matrix4x4> GetCulledMatrices(
        List<Matrix4x4> originalMatrices)
    {
        if (targetCamera == null)
            return originalMatrices;

        culledMatrices.Clear();

        Vector3 cameraPosition =
            targetCamera.transform.position;

        Vector3 cameraForward =
            targetCamera.transform.forward;

        float horizontalFOV =
            2f * Mathf.Atan(
                Mathf.Tan(
                    targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad
                ) * targetCamera.aspect
            ) * Mathf.Rad2Deg;

        float halfAngle = Mathf.Max(
            horizontalFOV * 0.5f,
            targetCamera.fieldOfView * 0.5f
        );

        for (int i = 0; i < originalMatrices.Count; i++)
        {
            // Copy the original matrix without modifying it.
            Matrix4x4 matrix = originalMatrices[i];

            Vector3 originalScale = matrix.lossyScale;

            // Preserve objects intentionally removed by other systems.
            if (originalScale.sqrMagnitude < 0.000001f)
            {
                culledMatrices.Add(matrix);
                continue;
            }

            Vector3 objectPosition = matrix.GetPosition();

            Vector3 direction =
                objectPosition - cameraPosition;

            float distance = direction.magnitude;

            bool isVisible = false;

            if (distance <= maxViewDistance)
            {
                if (distance < 0.001f)
                {
                    isVisible = true;
                }
                else
                {
                    Vector3 normalizedDirection =
                        direction / distance;

                    // Applied Mathematics: DOT PRODUCT
                    float dotProduct = Vector3.Dot(
                        cameraForward,
                        normalizedDirection
                    );

                    float objectRadius =
                        originalScale.magnitude * 0.5f;

                    float extraAngle = 0f;

                    if (objectRadius < distance)
                    {
                        extraAngle = Mathf.Asin(
                            objectRadius / distance
                        ) * Mathf.Rad2Deg;
                    }
                    else
                    {
                        extraAngle = 90f;
                    }

                    float adjustedAngle =
                        halfAngle + extraAngle;

                    float threshold = Mathf.Cos(
                        adjustedAngle * Mathf.Deg2Rad
                    );

                    isVisible =
                        dotProduct >= threshold;
                }
            }

            if (!isVisible)
            {
                // Zero the three basis columns.
                // Keep the original object's position.
                matrix.SetColumn(0, Vector4.zero);
                matrix.SetColumn(1, Vector4.zero);
                matrix.SetColumn(2, Vector4.zero);
            }

            culledMatrices.Add(matrix);
        }

        return culledMatrices;
    }
}
