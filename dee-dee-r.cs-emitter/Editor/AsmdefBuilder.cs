using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DeeDeeR.CsEmitter
{
    /// <summary>
    /// Fluent builder for generating Unity assembly definition (.asmdef) files programmatically.
    /// </summary>
    public sealed class AsmdefBuilder
    {
        private string _name;
        private readonly List<string> _references = new();
        private readonly List<string> _includePlatforms = new();
        private readonly List<string> _excludePlatforms = new();
        private bool _allowUnsafeCode;
        private bool _overrideReferences;
        private bool _autoReferenced = true;
        private readonly List<string> _defineConstraints = new();
        private readonly List<(string Name, string Expression, string Define)> _versionDefines = new();
        private bool _noEngineReferences;

        /// <summary>
        /// Creates a new <see cref="AsmdefBuilder"/> with the specified assembly name.
        /// </summary>
        /// <param name="name">The name of the assembly definition.</param>
        /// <returns>A new <see cref="AsmdefBuilder"/> instance.</returns>
        public static AsmdefBuilder Build(string name)
        {
            var builder = new AsmdefBuilder();
            builder._name = name;
            return builder;
        }

        /// <summary>
        /// Adds a reference to another assembly.
        /// </summary>
        /// <param name="reference">The name of the assembly to reference.</param>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithReference(string reference)
        {
            if (!_references.Contains(reference))
                _references.Add(reference);
            return this;
        }

        /// <summary>
        /// Restricts the assembly to a specific platform.
        /// </summary>
        /// <param name="platform">The platform name (e.g., "Editor", "StandaloneWindows64").</param>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithIncludePlatform(string platform)
        {
            if (!_includePlatforms.Contains(platform))
                _includePlatforms.Add(platform);
            return this;
        }

        /// <summary>
        /// Restricts the assembly to the Editor platform only.
        /// Convenience method equivalent to <c>WithIncludePlatform("Editor")</c>.
        /// </summary>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithEditorOnly()
        {
            return WithIncludePlatform("Editor");
        }

        /// <summary>
        /// Enables or disables unsafe code compilation for this assembly.
        /// </summary>
        /// <param name="allow">Whether to allow unsafe code. Defaults to <c>true</c>.</param>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithAllowUnsafeCode(bool allow = true)
        {
            _allowUnsafeCode = allow;
            return this;
        }

        /// <summary>
        /// Controls whether this assembly is automatically referenced by other assemblies.
        /// When <c>false</c>, the assembly must be explicitly referenced.
        /// </summary>
        /// <param name="autoReferenced">Whether to auto-reference this assembly. Defaults to <c>true</c>.</param>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithAutoReferenced(bool autoReferenced = true)
        {
            _autoReferenced = autoReferenced;
            return this;
        }

        /// <summary>
        /// Adds a preprocessor symbol constraint. The assembly only compiles when the specified symbol is defined.
        /// </summary>
        /// <param name="constraint">The preprocessor symbol name (e.g., "UNITY_INCLUDE_TESTS").</param>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithDefineConstraint(string constraint)
        {
            if (!_defineConstraints.Contains(constraint))
                _defineConstraints.Add(constraint);
            return this;
        }

        /// <summary>
        /// Adds a version define that creates a preprocessor symbol based on package version.
        /// </summary>
        /// <param name="assemblyName">The name of the assembly or package to check.</param>
        /// <param name="expression">The version expression in SemVer syntax (e.g., "[1.0,2.0)"). Use empty string for any version.</param>
        /// <param name="define">The preprocessor symbol to define when the condition is met.</param>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithVersionDefine(string assemblyName, string expression, string define)
        {
            _versionDefines.Add((assemblyName, expression, define));
            return this;
        }

        /// <summary>
        /// Prevents Unity from automatically adding references to UnityEngine and UnityEditor.
        /// </summary>
        /// <param name="noEngineReferences">Whether to exclude engine references. Defaults to <c>true</c>.</param>
        /// <returns>This builder instance for chaining.</returns>
        public AsmdefBuilder WithNoEngineReferences(bool noEngineReferences = true)
        {
            _noEngineReferences = noEngineReferences;
            return this;
        }

        /// <summary>
        /// Generates the JSON content of the assembly definition file.
        /// </summary>
        /// <returns>The generated JSON content as a string.</returns>
        public string Emit()
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");

            var lines = new List<string>();

            lines.Add($"  \"name\": \"{_name}\"");

            if (_references.Count > 0)
                lines.Add($"  \"references\": [{JoinStrings(_references)}]");

            if (_includePlatforms.Count > 0)
                lines.Add($"  \"includePlatforms\": [{JoinStrings(_includePlatforms)}]");

            if (_excludePlatforms.Count > 0)
                lines.Add($"  \"excludePlatforms\": [{JoinStrings(_excludePlatforms)}]");

            if (_allowUnsafeCode)
                lines.Add($"  \"allowUnsafeCode\": true");

            if (_overrideReferences)
                lines.Add($"  \"overrideReferences\": true");

            lines.Add($"  \"autoReferenced\": {(_autoReferenced ? "true" : "false")}");

            if (_defineConstraints.Count > 0)
                lines.Add($"  \"defineConstraints\": [{JoinStrings(_defineConstraints)}]");

            if (_versionDefines.Count > 0)
            {
                var vdSb = new StringBuilder();
                vdSb.AppendLine("  \"versionDefines\": [");
                for (var i = 0; i < _versionDefines.Count; i++)
                {
                    var (name, expression, define) = _versionDefines[i];
                    vdSb.AppendLine("    {");
                    vdSb.AppendLine($"      \"name\": \"{name}\",");
                    vdSb.AppendLine($"      \"expression\": \"{expression}\",");
                    vdSb.AppendLine($"      \"define\": \"{define}\"");
                    vdSb.Append(i < _versionDefines.Count - 1 ? "    }," : "    }");
                    vdSb.AppendLine();
                }
                vdSb.Append("  ]");
                lines.Add(vdSb.ToString());
            }

            if (_noEngineReferences)
                lines.Add($"  \"noEngineReferences\": true");

            sb.Append(string.Join(",\n", lines));
            sb.AppendLine();
            sb.AppendLine("}");

            return sb.ToString();
        }

        /// <summary>
        /// Generates and saves the assembly definition file to the specified path.
        /// Creates parent directories if they don't exist.
        /// </summary>
        /// <param name="filePath">The file path where the .asmdef file should be saved.</param>
        public void SaveTo(string filePath)
        {
            var content = Emit();
            var directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(filePath, content, Encoding.UTF8);
        }

        private static string JoinStrings(IEnumerable<string> values)
            => string.Join(", ", System.Linq.Enumerable.Select(values, v => $"\"{v}\""));
    }
}
