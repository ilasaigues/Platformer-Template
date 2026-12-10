using UnityEngine;
using LDtkUnity;

public class CameraDirectionLockPlaceholder : MonoBehaviour, ILDtkImportedFields
{
    public enum axisEnum
    {
        X, 
        Y,  
    }
    public enum directionEnum
    {
        Positive, 
        Negative,  
    }
    public axisEnum affectedAxis = axisEnum.X;
    public directionEnum movementDirection = directionEnum.Positive;
    public void OnLDtkImportFields(LDtkFields fields)
    {
        affectedAxis = fields.GetEnum<LDtkAxis>("axis") == LDtkAxis.X ? axisEnum.X : axisEnum.Y;
        movementDirection = fields.GetEnum<LDtkValue>("value") == LDtkValue.Positive ? directionEnum.Positive : directionEnum.Negative;
    }
}

