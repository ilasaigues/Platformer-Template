using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Game.LevelElements;
using Game.Player;
using LDtkUnity;
using Unity.Cinemachine;
using UnityEngine;
using Zenject;

namespace Game.GameManagement
{
    public class GameManager : MonoBehaviour
    {
        /*

        [Inject]
        public SceneTransitionManager SceneTransitionManager;




        public CinemachineCamera cinemachineCamera;


        public enum LevelTransitionState
        {
            BeforeTravelling,
            Travelling,
            AfterTravelling,
        }

        public event Action<LevelTransitionState> OnLevelChanged = delegate { };


        private CinemachineConfiner2D cameraConfiner;

    */
        [Inject]
        public TimeContext timeContext;

        [Inject]
        public GameInputHandler InputHandler;

        public IntReference CurrentWorldIndex;

        public IntReference CurrentLevelIndex;

        public List<LDtkComponentLevel> Levels = new();

        void Start()
        {

            //Get all levels in this world, named "WORLD_X_Y", where X is the world, and Y is the level
            Levels = FindObjectsByType<LDtkComponentLevel>(FindObjectsSortMode.None).OrderBy(l => Convert.ToInt32(l.name.Split('_').Last())).ToList();
            //TODO: Add what world/level each level exit belongs to/leads to.


            //cameraConfiner = cinemachineCamera.GetComponent<CinemachineConfiner2D>();
            SetLevel(CurrentLevelIndex);

            foreach (var levelExit in FindObjectsByType<LevelExit>(FindObjectsSortMode.None))
            {
                levelExit.OnExitTriggered += async traveller =>
                {
                    await LevelEndReached(traveller);
                };
            }


            var worldExit = FindFirstObjectByType<WorldExit>();
            //worldExit.OnWorldExitTriggered += WorldExitTriggered;
        }
        /*
            private void WorldExitTriggered(LevelTraversalComponent component)
            {
                SetWorld(WorldManager.CurrentWorldIndex + 1);
                SceneTransitionManager.TransitionToScene(WorldManager.Worlds[WorldManager.CurrentWorldIndex].SceneReference.SceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
            }

    */
        public void SetLevel(int level)
        {
            /* SetHardRespawn();
             OnLevelChanged(LevelTransitionState.BeforeTravelling);*/
            CurrentLevelIndex.Value = level;
        }


        public void SetWorldIndex(int worldIndex, int levelIndex = 0)
        {
            CurrentLevelIndex.Value = levelIndex;
            CurrentWorldIndex.Value = worldIndex;
        }

        /*
                public void SetWorld(int world)
                {
                    WorldManager.SetWorldIndex(world);
                }

                public void SetWorldAndLevel(int world, int level)
                {
                    WorldManager.SetWorldIndex(world, level);
                }
*/
        public async Task LevelEndReached(PlayerController traveller)
        {
            // before travel starts
            SetLevel(CurrentLevelIndex + 1);
            InputHandler.BlockInputs(true);
            int startDelay = (int)(traveller.BeforeTravelDelay * 1000);
            await Task.Delay(startDelay);
            // during travel

            var playerPos = traveller.transform.position;
            var nextLevelStart = Levels[CurrentLevelIndex].GetComponentInChildren<LevelStart>();
            var targetPos = nextLevelStart.transform.position;


            var transitionTime = traveller.TraveltransitionDuration;

            var tween = LeanTween.move(traveller.gameObject, targetPos, transitionTime).setEaseInOutCubic().setTimeContext(timeContext);
            bool complete = false;
            tween.setOnComplete(_ => complete = true);

            while (!complete)
            {
                await Task.Delay(100);
            }

            var endDelay = (int)(traveller.AfterTravelDelay * 1000);
            traveller.TravellingLevel = false;
            traveller.ForceSetRespawn();
            await Task.Delay(endDelay);
            // after travel ends
            InputHandler.BlockInputs(false);
        }

    }
}