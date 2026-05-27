using Menbers.Wst._01.Code.Maps;
using Menbers.Wst._01.Code.WagonAndStone.Stones;
using Menbers.Wst._01.Code.WagonAndStone.Wagons;
using System.Collections;
using UnityEngine;

namespace Menbers.Wst._01.Code
{
    public class GameController : MonoBehaviour
    {
        [field: SerializeField] public Wagon wagon { get; private set; }
        [field: SerializeField] public Stone stone { get; private set; }
        [field: SerializeField] public MapVisual map { get; private set; }
        [field: SerializeField] public DistanceUI distanceUI { get; private set; }

        public GameOverUI overUI { get; private set; }
        public PlayerSpeedUI speedUI { get; private set; }

        private float firstDistance;

        private void Awake()
        {
            overUI = distanceUI.GetComponentInChildren<GameOverUI>();
            speedUI = distanceUI.GetComponentInChildren<PlayerSpeedUI>();
        }

        private void OnEnable()
        {
            wagon.wagonSpeed.OnSpeedChanged += map.MapScrollSpeed;
            wagon.wagonSpeed.OnSpeedChanged += speedUI.SpeedUI;
            wagon.wagonDie.OnDie += overUI.PanelMove;
        }

        private void OnDisable()
        {
            wagon.wagonSpeed.OnSpeedChanged -= map.MapScrollSpeed;
            wagon.wagonSpeed.OnSpeedChanged -= speedUI.SpeedUI;
            wagon.wagonDie.OnDie -= overUI.PanelMove;
        }
          
        private void Update()
        {
            float stoneMove = stone.stoneSpeed.currentSpeed - wagon.wagonSpeed.currentSpeed;
            stone.transform.position += transform.right * stoneMove * Time.deltaTime;
            firstDistance = Vector2.Distance(wagon.transform.position, stone.transform.position);
            distanceUI.DistanceCheck(firstDistance);
        }

    }
}
