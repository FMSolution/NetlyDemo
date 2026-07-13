/*         INFINITY CODE         */
/*   https://infinity-code.com   */

using System.Diagnostics;
using System.Linq;
using InfinityCode.RealWorldTerrain.OSM;
using UnityEditor;
using UnityEngine;

namespace InfinityCode.RealWorldTerrain.Editors
{
    [CustomEditor(typeof(RealWorldTerrainOSMMeta))]
    public class RealWorldTerrainMetaEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            RealWorldTerrainOSMMeta meta = (RealWorldTerrainOSMMeta)target;
            if (meta.metaInfo == null) return;

            if (meta.center != Vector2.zero && GUILayout.Button("Open Street View"))
            {
                Process.Start($"https://maps.google.com?layer=c&cbll={meta.center.y},{meta.center.x}");
            }

            if (meta.hasURL && GUILayout.Button("Open URL")) Process.Start(meta.metaInfo.Where(m => m.title == "url").ToArray()[0].info);
            if (meta.hasWebsite && GUILayout.Button("Open website")) Process.Start(meta.metaInfo.Where(m => m.title == "website").ToArray()[0].info);
            if (meta.hasWikipedia && GUILayout.Button("Open wikipedia"))
            {
                string[] wiki = meta.metaInfo.Where(m => m.title == "wikipedia").ToArray()[0].info.Split(new[] { ':' });
                string url = $"https://{wiki[0]}.wikipedia.org/wiki/{wiki[1]}";
                Process.Start(url);
            }

            EditorGUILayout.LabelField("Count: " + meta.metaInfo.Length);
            EditorGUILayout.Space();

            foreach (RealWorldTerrainOSMMetaTag item in meta.metaInfo)
                EditorGUILayout.TextField(item.title, item.info);
        }
    }
}
