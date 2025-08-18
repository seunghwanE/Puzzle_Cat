using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Common
{
    public static class Constants
    {
        public const float LASER_MAX_DISTANCE = 50f;
        public const float LASER_MAX_WIDTH = 0.5f;
    }

    /// <summary>
    /// 레이저 충돌 정보를 담는 구조체
    /// </summary>
    public struct LaserHitInfo
    {
        public Vector3 hitPoint;
        public Vector3 incomingDirection;
        public Color laserColor;

        public LaserHitInfo(Vector3 point, Vector3 dir, Color color)
        {
            hitPoint = point;
            incomingDirection = dir;
            laserColor = color;
        }
    }
}