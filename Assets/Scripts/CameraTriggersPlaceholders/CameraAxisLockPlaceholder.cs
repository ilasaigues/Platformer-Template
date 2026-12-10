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
    public axisEnum affectedAxis = axisEnum.X;
    private Transform _anchorPoint = null;
    public void OnLDtkImportFields(LDtkFields fields)
    {
        affectedAxis = fields.GetEnum<LDtkAxis>("axis") == LDtkAxis.X ? axisEnum.X : axisEnum.Y;
        _anchorPoint = fields.GetPointTransform("anchorPoint");
    }
}


