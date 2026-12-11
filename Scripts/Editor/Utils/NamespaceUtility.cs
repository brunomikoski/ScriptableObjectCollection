using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace BrunoMikoski.ScriptableObjectCollections
{
    #if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
    #endif
    public static class NamespaceUtility
    {
        public const char Separator = '.';

        /// <summary>
        /// First directory is the Assets folder so we can skip that one.
        /// </summary>
        private const int FoldersToAlwaysSkipCount = 1;

        private static readonly List<string> FoldersToIgnore = new List<string> { "Scripts" };

        private static readonly string[] CharactersToRemove =
        {
            "[", "]", " ", "_", "-", "/", "\\",
        };

        private static string GetNamespaceForDirectoryName(string name)
        {
            for (int i = 0; i < CharactersToRemove.Length; i++)
            {
                name = name.Replace(CharactersToRemove[i], string.Empty);
            }
            return name;
        }

        public static string GetNamespaceForPath(string path, int depth = 2)
        {
            path = path.ToPathWithConsistentSeparators();
            string[] folders = path.Split(Path.AltDirectorySeparatorChar);

            string @namespace = "";
            int namespacesAddedCount = 0;
            for (int i = FoldersToAlwaysSkipCount; i < folders.Length; i++)
            {
                if (FoldersToIgnore.Contains(folders[i]))
                    continue;

                if (namespacesAddedCount != 0)
                    @namespace += Separator;

                @namespace += GetNamespaceForDirectoryName(folders[i]);
                namespacesAddedCount++;

                if (namespacesAddedCount > depth)
                    return @namespace;
            }

            return @namespace;
        }

        public static string Sanitize(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            string validCharsOnly = Regex.Replace(value, @"[^A-Za-z0-9_\.]", string.Empty);
            string singleSeparators = Regex.Replace(validCharsOnly, @"\.{2,}", Separator.ToString());
            string trimmed = singleSeparators.Trim(Separator);
            return Regex.Replace(trimmed, @"(?<=^|\.)(\d)", "_$1");
        }
    }
}
