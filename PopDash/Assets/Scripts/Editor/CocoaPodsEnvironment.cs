#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;

namespace PopDash.Editor
{
    /// <summary>
    /// Unity often picks /usr/local/bin/pod (broken x86_64 ffi on Apple Silicon).
    /// Prepend rbenv/Homebrew paths so EDM iOS Resolver and post-build scripts use a working pod.
    /// </summary>
    [InitializeOnLoad]
    public static class CocoaPodsEnvironment
    {
        static CocoaPodsEnvironment()
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            PrependPath(Path.Combine(home, ".rbenv", "shims"));
            PrependPath(Path.Combine(home, ".rbenv", "bin"));
            PrependPath("/opt/homebrew/bin");
            ApplyUtf8LocaleToCurrentProcess();
        }

        /// <summary>
        /// CocoaPods needs UTF-8 when the Xcode export path contains non-ASCII characters (e.g. Chinese).
        /// Unity's post-build shell often runs with ASCII-8BIT and pod install crashes.
        /// </summary>
        public static void ApplyUtf8LocaleToCurrentProcess()
        {
            Environment.SetEnvironmentVariable("LANG", "en_US.UTF-8");
            Environment.SetEnvironmentVariable("LC_ALL", "en_US.UTF-8");
            Environment.SetEnvironmentVariable("LC_CTYPE", "en_US.UTF-8");
        }

        public static void ApplyPodProcessEnvironment(System.Diagnostics.ProcessStartInfo startInfo)
        {
            startInfo.Environment["PATH"] = BuildPodPathEnv();
            startInfo.Environment["LANG"] = "en_US.UTF-8";
            startInfo.Environment["LC_ALL"] = "en_US.UTF-8";
            startInfo.Environment["LC_CTYPE"] = "en_US.UTF-8";
        }

        public static string FormatPodInstallFailureHint(string projectPath, string podExe, string error)
        {
            var isUtf8 = !string.IsNullOrEmpty(error) &&
                (error.Contains("ASCII-8BIT", StringComparison.Ordinal) ||
                 error.Contains("Encoding::CompatibilityError", StringComparison.Ordinal) ||
                 error.Contains("Unicode Normalization", StringComparison.Ordinal));

            if (isUtf8)
            {
                return
                    "[PopDash Ads] pod install failed (UTF-8 locale).\n\n" +
                    "CocoaPods cannot handle non-ASCII paths (e.g. 中文 folder names) without UTF-8.\n" +
                    "Run in Terminal:\n" +
                    "  export LANG=en_US.UTF-8\n" +
                    "  export LC_ALL=en_US.UTF-8\n" +
                    $"  cd \"{projectPath}\"\n" +
                    $"  {podExe} install\n\n" +
                    "Tip: export to an ASCII-only path (e.g. ~/Desktop/PopDash-iOS) to avoid this.\n" +
                    "Open Unity-iPhone.xcworkspace in Xcode (NOT .xcodeproj).\n\n" +
                    error;
            }

            return
                "[PopDash Ads] pod install failed.\n\n" +
                "Your Mac may be using a broken CocoaPods (x86_64 ffi on Apple Silicon).\n" +
                "Fix in Terminal:\n" +
                "  brew install cocoapods\n\n" +
                "Then run manually:\n" +
                "  export LANG=en_US.UTF-8\n" +
                "  export LC_ALL=en_US.UTF-8\n" +
                $"  cd \"{projectPath}\"\n" +
                $"  {podExe} install\n\n" +
                "Open Unity-iPhone.xcworkspace in Xcode (NOT .xcodeproj).\n\n" +
                error;
        }

        public static string ResolvePodExecutable()
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var candidates = new[]
            {
                Environment.GetEnvironmentVariable("POPDASH_POD_EXECUTABLE"),
                Path.Combine(home, ".rbenv", "shims", "pod"),
                Path.Combine(home, ".rbenv", "versions", "3.2.2", "bin", "pod"),
                "/opt/homebrew/bin/pod",
                "/usr/local/bin/pod"
            };

            foreach (var candidate in candidates)
            {
                if (string.IsNullOrEmpty(candidate) || !File.Exists(candidate))
                    continue;

                return candidate;
            }

            return "pod";
        }

        public static string BuildPodPathEnv()
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var extra = string.Join(Path.PathSeparator, new[]
            {
                Path.Combine(home, ".rbenv", "shims"),
                Path.Combine(home, ".rbenv", "bin"),
                "/opt/homebrew/bin"
            });

            var current = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            return string.IsNullOrEmpty(current) ? extra : extra + Path.PathSeparator + current;
        }

        private static void PrependPath(string directory)
        {
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                return;

            var path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            if (path.Contains(directory))
                return;

            Environment.SetEnvironmentVariable("PATH", directory + Path.PathSeparator + path);
        }

        public static bool RunPodInstall(string workingDirectory, out string stdout, out string stderr)
        {
            stdout = string.Empty;
            stderr = string.Empty;

            try
            {
                var podExe = ResolvePodExecutable();
                var startInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = podExe,
                    Arguments = "install",
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                ApplyPodProcessEnvironment(startInfo);

                using var process = System.Diagnostics.Process.Start(startInfo);
                if (process == null)
                {
                    stderr = $"Could not start `{podExe}` — is CocoaPods installed?";
                    return false;
                }

                stdout = process.StandardOutput.ReadToEnd();
                stderr = process.StandardError.ReadToEnd();
                process.WaitForExit();
                return process.ExitCode == 0;
            }
            catch (System.Exception ex)
            {
                stderr = ex.Message;
                return false;
            }
        }
    }
}
#endif
