using UnityEditor;
using UnityEngine;

namespace BFG.Apollo.EditorTools
{
    /// <summary>
    /// What <c>ApolloIosBuildProcessor</c> and <c>ApolloAndroidBuildProcessor</c> share: the gate that
    /// decides whether Apollo drives Firebase Analytics in this project, and the log wording around it.
    /// </summary>
    /// <remarks>
    /// Each processor compiles only under its own platform define, so anything they both need lives here,
    /// unguarded, where the compiler sees it on every build target. Ships inside the Apollo package with
    /// the processors (copy-apollo-dlls.sh), so it must use only Unity/editor/.NET types — no SDK internals.
    ///
    /// The gate reads the settings asset and nothing else. The <c>APOLLO_FIREBASE</c> scripting define is
    /// deliberately not consulted: a game consumes Apollo as a precompiled DLL that already has Firebase
    /// compiled in, and does not set that define itself. A game that runs Firebase Analytics on its own
    /// opts out by turning <c>enableAnalytics</c> off (see <see cref="OptOutHint"/>).
    /// </remarks>
    public static class ApolloFirebaseBuildSettings
    {
        /// <summary>Resources path of Apollo's Firebase settings asset (BfgFirebaseSettings.asset).</summary>
        public const string FirebaseSettingsResource = "BfgFirebaseSettings";

        public const string LogPrefix = "[Apollo Build] ";

        /// <summary>Appended to the warning logged when an active kill switch is removed.</summary>
        public const string OptOutHint =
            " If this game runs Firebase Analytics itself, turn enableAnalytics off in Resources/" +
            FirebaseSettingsResource + " and Apollo will leave this entry alone.";

        /// <summary>Whether Apollo drives Firebase Analytics, read from the project's settings asset.</summary>
        public static bool IsApolloAnalyticsEnabled() =>
            IsApolloAnalyticsEnabled(Resources.Load(FirebaseSettingsResource));

        /// <summary>
        /// Whether Apollo drives Firebase Analytics in this project: the settings asset exists and has
        /// both <c>enableFirebase</c> and <c>enableAnalytics</c> on. Read through
        /// <see cref="SerializedObject"/> because this file cannot reference SDK types.
        /// </summary>
        /// <param name="firebaseSettings">The loaded BfgFirebaseSettings asset, or null when absent.</param>
        public static bool IsApolloAnalyticsEnabled(Object firebaseSettings)
        {
            if (firebaseSettings == null) return false;

            var serialized = new SerializedObject(firebaseSettings);
            var enableFirebase = serialized.FindProperty("enableFirebase");
            var enableAnalytics = serialized.FindProperty("enableAnalytics");
            return enableFirebase != null && enableFirebase.boolValue
                && enableAnalytics != null && enableAnalytics.boolValue;
        }

        /// <summary>The log line for an export the processors skip.</summary>
        /// <param name="target">What was left alone, e.g. "Info.plist".</param>
        public static string NotEnabledMessage(string target) =>
            $"{LogPrefix}Apollo Firebase Analytics is not enabled (no Resources/{FirebaseSettingsResource} asset, " +
            $"or enableFirebase / enableAnalytics is off); {target} left untouched.";
    }
}
