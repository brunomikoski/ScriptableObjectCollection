using UnityEditor;
using UnityEngine;

#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace BrunoMikoski.ScriptableObjectCollections
{
    #if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
    #endif
    public static class CopyCollectionItemUtility
    {
        private static ScriptableObject source;

        public static void SetSource(ScriptableObject targetSource)
        {
            source = targetSource;
        }

        public static bool CanPasteToTarget(ScriptableObject target)
        {
            if (source == null)
                return false;

            return target.GetType() == source.GetType();
        }

        public static void ApplySourceToTarget(ScriptableObject target)
        {
            if (source == null)
                return;

            Undo.RecordObject(target, "Paste Changes");
            EditorUtility.CopySerializedManagedFieldsOnly(source, target);
            EditorUtility.SetDirty(target);
        }

    }
}
