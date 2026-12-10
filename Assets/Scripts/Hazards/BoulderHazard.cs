using System;
using System.Collections.Generic;
using System.Drawing;
using LDtkUnity;
using UnityEngine;
using Zenject;
namespace Game.Hazards
{
    [RequireComponent(typeof(ObjectMovementComponent))]
    public class BoulderHazard : MonoBehaviour, ILDtkImportedFields
    {

        public Vector2[] Velocities;
        private int _currentVelocityIndex = 0;
        ObjectMovementComponent _movementComponent;
        [Inject]
        private TimeContext _timeContext;

        public float StopTime = 1;
        private float _stopTimer = 0;
        private SoundEffectPlayer _SFXPlayer;
        public HazardSoundList SoundList;
        private Vector2 _size;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _SFXPlayer = gameObject.GetOrAddComponent<SoundEffectPlayer>();
            _timeContext.CreateContextModules(gameObject);
            _movementComponent = GetComponent<ObjectMovementComponent>();
            _movementComponent.OnSqueeze += PlayerSqueezed;
            _movementComponent.OnObstacleHit += ObstacleHit;
        }

        void OnValidate()
        {

        }

        private void ObstacleHit()
        {
            _SFXPlayer.PlaySFXReference(SoundList.BoulderHitSFX);
            _currentVelocityIndex = (_currentVelocityIndex + 1) % Velocities.Length;
            _movementComponent.SetVelocity(Vector2.zero);
            _stopTimer = StopTime;
        }

        private void PlayerSqueezed(ISqueezable controller)
        {
            controller.Squeeze();
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            if (_stopTimer > 0)
            {
                _movementComponent.SetVelocity(Vector2.zero);
                _stopTimer -= _timeContext.FixedDeltaTime;
            }
            else
            {
                _movementComponent.SetVelocity(Velocities[_currentVelocityIndex]);
            }
        }

        public void OnLDtkImportFields(LDtkFields fields)
        {
            Dictionary<LDtkOrientation, Vector2> convertedValue = new()
        {
            { LDtkOrientation.Up, Vector2.up },
            { LDtkOrientation.Down, -Vector2.up },
            { LDtkOrientation.Left, -Vector2.right },
            { LDtkOrientation.Right, Vector2.right }
        };
            Velocities = new Vector2[fields.GetArraySize("boulderDirections")];
            for (int i = 0; i < Velocities.Length; i++)
            {
                Velocities[i] = convertedValue[fields.GetEnumArray<LDtkOrientation>("boulderDirections")[i]] * fields.GetFloat("speed");
            }
            StopTime = fields.GetFloat("stopTime");
            transform.localScale = Vector3.one;
            GetComponent<SpriteRenderer>().size = GetComponent<LDtkComponentEntity>().Size;
        }
    }
}