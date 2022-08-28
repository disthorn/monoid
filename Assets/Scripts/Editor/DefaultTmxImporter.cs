using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Assertions;
using SuperTiled2Unity;
using SuperTiled2Unity.Editor;

namespace poxynam
{
    public class DefaultTmxImporter : CustomTmxImporter
    {
        public override void TmxAssetImported(TmxAssetImportedArgs args)
        {
            var map = args.ImportedSuperMap;
            CreateColliderForCameraConfiner(map);
            AddPlayerEntryScript(map);
            CreateRigidbody(map);
            InstantiateDeathTriggers(map);
        }

        private static void CreateColliderForCameraConfiner(SuperMap map)
        {
            var collider = map.gameObject.AddComponent<PolygonCollider2D>();
            collider.points = new[]
            {
                new Vector2(0, 0),
                new Vector2(map.m_Width, 0),
                new Vector2(map.m_Width, -map.m_Height),
                new Vector2(0, -map.m_Height)
            };
            collider.isTrigger = true;
        }

        private static void AddPlayerEntryScript(SuperMap map)
        {
            var entry = map.gameObject.AddComponent<PlayerEntry>();
        }

        private static void CreateRigidbody(SuperMap map)
        {
            var rb = map.gameObject.AddComponent<Rigidbody2D>();

            rb.isKinematic = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }

        private void InstantiateDeathTriggers(SuperMap map)
        {
            var triggers = map.GetComponentsInChildren<SuperObject>()
                .Where(o => o.m_Type == "DeathTrigger");

            foreach (var trigger in triggers)
            {
                trigger.gameObject.AddComponent<DeathTrigger>();
                var rb = trigger.gameObject.AddComponent<Rigidbody2D>();

                rb.isKinematic = true;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
                rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

                trigger.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
            }
        }
    }
}
