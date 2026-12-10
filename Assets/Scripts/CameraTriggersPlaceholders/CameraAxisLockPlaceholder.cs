using UnityEngine;
using LDtkUnity;
using Unity.VisualScripting;
using System;

public class CameraAxisLockPlaceholder : MonoBehaviour, ILDtkImportedFields
{
    public enum axisEnum
    {
        X, 
        Y,  
    }
    public axisEnum affectedAxis; //{ get; private set; }
    public Vector2 anchorPoint;
    public void OnLDtkImportFields(LDtkFields fields)
    {
        affectedAxis = fields.GetEnum<LDtkAxis>("axis") == LDtkAxis.X ? axisEnum.X : axisEnum.Y;
        anchorPoint = fields.GetPoint("anchorPoint");
    }
    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(anchorPoint,1);
    }
}


