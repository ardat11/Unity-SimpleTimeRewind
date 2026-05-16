using System.Collections.Generic;
using UnityEngine;
public static class Vector3Extensions
{

    /// <summary>
    /// Returns true if the vector is approximately equal to another vector within a specified tolerance.
    /// </summary>
    /// <returns></returns>
    public static bool IsApproximately(this Vector3 vector, Vector3 other, float tolerance = 0.0001f)
    {
        return Vector3.SqrMagnitude(vector - other) < tolerance * tolerance;
    }
    /// <summary>
    /// Clamps the vector to the specified minimum and maximum values.
    /// </summary>
    /// <returns></returns>
    public static Vector3 Clamp(this Vector3 vector, Vector3 min, Vector3 max)
    {
        return new Vector3(
            Mathf.Clamp(vector.x, min.x, max.x),
            Mathf.Clamp(vector.y, min.y, max.y),
            Mathf.Clamp(vector.z, min.z, max.z)
        );
    }
    /// <summary>
    /// Rotates the vector around the Y-axis by the specified degree.(write your own extension method if other axes are needed)
    /// </summary>
    /// <returns></returns>
    public static Vector3 TurnDegree(this Vector3 vector, float degree)
    {
        float radians = degree * Mathf.Deg2Rad;
        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);
        return new Vector3(
            vector.x * cos - vector.z * sin,
            vector.y,
            vector.x * sin + vector.z * cos
        );
    }
    /// <summary>
    /// returns a new Vector3 with the specified components replaced.
    /// </summary>
    /// <returns></returns>
    public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        return new Vector3(
            x ?? vector.x,
            y ?? vector.y,
            z ?? vector.z
        );
    }
    /// <summary>
    /// Adds the specified components to the vector and returns a new Vector3.
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    /// <returns></returns>
    public static Vector3 Add(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        return new Vector3(
            vector.x + (x ?? 0),
            vector.y + (y ?? 0),
            vector.z + (z ?? 0)
        );
    }
    /// <summary>
    /// Adds the specified vector to the current vector and returns a new Vector3.
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="addVector"></param>
    /// <returns></returns>
    public static Vector3 AddVector(this Vector3 vector, Vector3 addVector)
    {
        return new Vector3(
            vector.x + addVector.x,
            vector.y + addVector.y,
            vector.z + addVector.z
        );
    }
    /// <summary>
    /// returns a new Vector3 with the specified components replaced, or the original vector if no components are specified.
    /// </summary>
    /// <returns></returns>
    public static Vector3 SetVal(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        return new Vector3(
            x ?? vector.x,
            y ?? vector.y,
            z ?? vector.z
        );
    }


}
public static class QuaternionExtensions
{
    /// <summary>
    /// Rotates the quaternion by the specified Euler angles (in degrees) and returns a new Quaternion.
    /// </summary>
    /// <param name="quaternion"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    /// <returns></returns>
    public static Quaternion Turn(this Quaternion quaternion, float x = 0, float y = 0, float z = 0)
    {
        return Quaternion.Euler(x, y, z) * quaternion;
    }
}
public static class ListExtensions
{
    /// <summary>
    /// Shuffles the list using the Fisher-Yates algorithm.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    public static void Shuffle<T>(this List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
    #region Stack-like Methods
    public static void Push<T>(this List<T> list, T item)
    {
        list.Add(item);
    }

    public static T Pop<T>(this List<T> list)
    {
        if (list.Count == 0)
        {
            Debug.LogWarning("Tried to pop from an empty list.");
            return default;
        }

        int lastIndex = list.Count - 1;
        T item = list[lastIndex];
        list.RemoveAt(lastIndex);
        return item;
    }

    public static T Peek<T>(this List<T> list)
    {
        if (list.Count == 0)
        {
            Debug.LogWarning("Tried to peek an empty list.");
            return default;
        }

        return list[^1];
    }
    #endregion 
    #region Queue-like Methods
    public static T PeekFront<T>(this List<T> list)
    {
        if (list.Count == 0)
        {
            Debug.LogWarning("Tried to peek an empty list.");
            return default;
        }

        return list[0];
    }
    

    #endregion
}