/*         INFINITY CODE         */
/*   https://infinity-code.com   */

using UnityEngine;

namespace InfinityCode.RealWorldTerrain
{
    public static class RealWorldTerrainCompatibility
    {
        public static int GetInstanceID(Object obj)
        {
#if UNITY_6000_4_OR_NEWER
#pragma warning disable CS0618 // Type or member is obsolete
            return obj.GetEntityId();
#pragma warning restore CS0618 // Type or member is obsolete
#else
            return obj.GetInstanceID();
#endif
        }

#if UNITY_6000_3_OR_NEWER
        public static int EntityToInstance(EntityId id)
        {
#pragma warning disable CS0618 // Type or member is obsolete
            return (int)id;
#pragma warning restore CS0618 // Type or member is obsolete
        }

        public static EntityId InstanceToEntity(int id)
        {
#pragma warning disable CS0618 // Type or member is obsolete
            return (EntityId)id;
#pragma warning restore CS0618 // Type or member is obsolete
        }
#endif

        public static Object EntityIdToObject(int id)
        {
#if UNITY_EDITOR
#if UNITY_6000_3_OR_NEWER
            return UnityEditor.EditorUtility.EntityIdToObject(InstanceToEntity(id));
#else
            return UnityEditor.EditorUtility.InstanceIDToObject(id);
#endif
#else
            return null;
#endif
        }
        
        /// <summary>
        /// Finds an object of type T in the scene.
        /// </summary>
        /// <typeparam name="T">The type of the object to find. This type parameter should be a subclass of UnityEngine.Object.</typeparam>
        /// <returns>The object of type T found in the scene, or null if no such object exists.</returns>
        public static T FindObjectOfType<T>() where T : Object
        {
#if UNITY_6000_4_OR_NEWER
            return Object.FindAnyObjectByType<T>();
#elif UNITY_2023_1_OR_NEWER
            return Object.FindFirstObjectByType<T>();
#else
            return Object.FindObjectOfType<T>();
#endif
        }
        
        /// <summary>
        /// Finds all objects of type T in the scene.
        /// </summary>
        /// <typeparam name="T">The type of the objects to find. This type parameter should be a subclass of UnityEngine.Object.</typeparam>
        /// <returns>An array of objects of type T found in the scene. If no such objects exist, an empty array is returned.</returns>
        public static T[] FindObjectsOfType<T>(bool includeInactive = false) where T : Object
        {
#if UNITY_6000_4_OR_NEWER
            FindObjectsInactive inactive = includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude;
            return Object.FindObjectsByType<T>(inactive);
#elif UNITY_2023_1_OR_NEWER
            FindObjectsInactive inactive = includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude;
            return Object.FindObjectsByType<T>(inactive, FindObjectsSortMode.None);
#else
            return Object.FindObjectsOfType<T>(includeInactive);
#endif
        }
    }
}
