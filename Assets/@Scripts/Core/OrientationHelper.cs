using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class OrientationHelper : IDisposable
{
    public string idName;

    [field: SerializeField] public Vector3 Forward { get; private set; }
    [field: SerializeField] public Vector3 Right { get; private set; }
    [field: SerializeField] public Vector3 Up { get; private set; }

    public static OrientationHelper Default => new OrientationHelper(Vector3.forward, Vector3.right, Vector3.up);

    private static Dictionary<string, OrientationHelper> existingOrientations = new Dictionary<string, OrientationHelper>();

    public static void AddOrientation(string idName, OrientationHelper orientation)
    {
        if(existingOrientations.ContainsKey(idName))
        {
            Debug.LogError("Can't add orientation. Already exists idName \"" + idName + "\n");
            return;
        }

        existingOrientations.Add(idName, orientation);
    }
    public static OrientationHelper GetOrCreate(string idName)
    {
        if (existingOrientations.ContainsKey(idName)) return GetOrientation(idName);

        return CreateOrientation(idName);
    }
    public static OrientationHelper CreateOrientation(string idName)
    {
        if(existingOrientations.ContainsKey(idName))
        {
            Debug.LogError("Can't create Orientation. Existing name \"" + idName + "\"");
            return null;
        }

        OrientationHelper orientation = new OrientationHelper();
        orientation.idName = idName;

        existingOrientations.Add(idName, orientation);

        return orientation;
    }
    public static OrientationHelper GetOrientation(string idName)
    {
        if(existingOrientations.ContainsKey(idName))
        {
            return existingOrientations[idName];
        }
        return null;
    }
    public static void DisposeOrientation(string idName)
    {
        if (!existingOrientations.ContainsKey(idName)) return;

        OrientationHelper orientation = existingOrientations[idName];

        orientation.Dispose();
    }


    public OrientationHelper()
    {
        Forward = Vector3.forward;
        Right = Vector3.right;
        Up = Vector3.up;
    }

    public OrientationHelper(Transform transform)
    {
        Forward = transform.forward;
        Right = transform.right;
        Up = transform.up;
    }
    public OrientationHelper(Vector3 forward, Vector3 right, Vector3 up)
    {
        Forward = forward;
        Right = right;
        Up = up;
    }

    public void SelfSetup(string idName)
    {
        this.idName = idName;

        AddOrientation(idName, this);
    }


    public void SetOrientation(Transform transform)
    {
        Forward = transform.forward;
        Right = transform.right;
        Up = transform.up;
    }   
    public void SetOrientation(Vector3 forward, Vector3 right, Vector3 up)
    {
        Forward = forward;
        Right = right;
        Up = up;
    }

    public void ResetOrientation()
    {
        Forward = Vector3.forward;
        Right = Vector3.right;
        Up = Vector3.up;
    }


    public void Dispose()
    {
        existingOrientations.Remove(idName);
    }
}