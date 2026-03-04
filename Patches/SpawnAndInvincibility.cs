using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace BetterFreeplayPlugin.Patches
{
    [HarmonyPatch(typeof(Character), "StartInvincibleTimer")]
    public static class InvincibilityTogglePatch
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            return BetterFreeplayPlugin.EnableInvincibility.Value;
        }
    }

    [HarmonyPatch(typeof(FreePlayControl), "SetupStart")]
    public static class SpawnSetupPatch
    {
        [HarmonyPostfix]
        static void Postfix(MonoBehaviour __instance)
        {
            if (__instance.gameObject.GetComponent<SpawnPointMover>() == null)
                __instance.gameObject.AddComponent<SpawnPointMover>();
        }
    }

    public class SpawnPointMover : MonoBehaviour
    {
        private List<Vector3> _checkpoints = new List<Vector3>();
        private int _currentIndex = 0;
        private Vector3 _platformOffset; // The "Golden Offset"

        void Start()
        {
            var level = GameObject.FindObjectOfType<Level>();
            if (level?.StartPoint != null)
            {
                _platformOffset = level.StartPoint.localPosition;

                _checkpoints.Add(level.StartPoint.position);
            }
        }

        void Update()
        {
            var level = GameObject.FindObjectOfType<Level>();
            if (level?.StartPoint == null) return;

            if (Input.GetKeyDown(BetterFreeplayPlugin.SetSpawnKey.Value))
            {
                Character localChar = GetLocalCharacter();
                if (localChar != null)
                {
                    Vector3 newPos = localChar.transform.position - Level.GetSpawnFeetOffset();
                    _checkpoints.Add(newPos);
                    _currentIndex = _checkpoints.Count - 1;

                    level.StartPoint.position = newPos;
                    SpawnPoof(newPos);
                }
            }

            if (Input.GetKeyDown(BetterFreeplayPlugin.CycleSpawnKey.Value))
            {
                if (_checkpoints.Count > 1)
                    _currentIndex = (_currentIndex + 1) % _checkpoints.Count;
                else
                    _currentIndex = 0;

                if (_currentIndex == 0)
                {
                    level.StartPoint.localPosition = _platformOffset;
                }
                else
                {
                    level.StartPoint.position = _checkpoints[_currentIndex];
                }

                RespawnLocalPlayer(level.StartPoint.position);
                SpawnPoof(level.StartPoint.position);
            }

            if (Input.GetKeyDown(BetterFreeplayPlugin.ResetSpawnKey.Value))
            {
                if (_currentIndex > 0)
                {
                    _checkpoints.RemoveAt(_currentIndex);
                    _currentIndex = Mathf.Max(0, _currentIndex - 1);

                    if (_currentIndex == 0)
                        level.StartPoint.localPosition = _platformOffset;
                    else
                        level.StartPoint.position = _checkpoints[_currentIndex];

                    SpawnPoof(level.StartPoint.position);
                }
            }
        }

        private void RespawnLocalPlayer(Vector3 targetPos)
        {
            Character localChar = GetLocalCharacter();
            if (localChar != null)
            {
                localChar.transform.position = targetPos + Level.GetSpawnFeetOffset();

                var rb = localChar.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.velocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                }
            }
        }

        private Character GetLocalCharacter()
        {
            foreach (Character c in GameObject.FindObjectsOfType<Character>())
            {
                if (c != null && c.hasAuthority) return c;
            }
            return null;
        }

        private void SpawnPoof(Vector3 pos)
        {
            if (SmokePool.Instance != null)
                SmokePool.Instance.SpawnSmoke(SmokePool.SmokeType.POOF, pos, 0.4f);
        }
    }
}