# AsmdefBuilder

**AsmdefBuilder** generates Unity assembly definition (`.asmdef`) files programmatically using a fluent builder API. Assembly definitions control how Unity compiles your scripts into separate assemblies and manages dependencies between them.

**Namespace:** `DeeDeeR.CsEmitter`

---

## Quick example

```csharp
using DeeDeeR.CsEmitter;

AsmdefBuilder.Build("com.deedeer.messagebus.tests")
    .WithEditorOnly()
    .WithReference("com.deedeer.messagebus")
    .WithReference("com.deedeer.messagebus.generated")
    .WithReference("UnityEngine.TestRunner")
    .WithReference("UnityEditor.TestRunner")
    .WithAutoReferenced(false)
    .WithDefineConstraint("UNITY_INCLUDE_TESTS")
    .WithVersionDefine(
        "com.deedeer.messagebus.generated",
        "",
        "DEEDEER_MESSAGEBUS_GENERATED")
    .SaveTo("Assets/Tests/Editor/com.deedeer.messagebus.tests.asmdef");
```

**Produces:**

```json
{
  "name": "com.deedeer.messagebus.tests",
  "references": [
    "com.deedeer.messagebus",
    "com.deedeer.messagebus.generated",
    "UnityEngine.TestRunner",
    "UnityEditor.TestRunner"
  ],
  "includePlatforms": ["Editor"],
  "autoReferenced": false,
  "defineConstraints": ["UNITY_INCLUDE_TESTS"],
  "versionDefines": [
    {
      "name": "com.deedeer.messagebus.generated",
      "expression": "",
      "define": "DEEDEER_MESSAGEBUS_GENERATED"
    }
  ]
}
```

---

## API reference

### `Build(string name)`

Creates a new `AsmdefBuilder` with the specified assembly name.

```csharp
AsmdefBuilder.Build("com.example.myassembly")
```

---

### `WithReference(string reference)`

Adds a reference to another assembly. Call multiple times to add multiple references.

```csharp
.WithReference("UnityEngine.TestRunner")
.WithReference("com.example.core")
```

---

### `WithIncludePlatform(string platform)`

Restricts the assembly to specific platforms. Call multiple times to add multiple platforms.

```csharp
.WithIncludePlatform("Editor")
.WithIncludePlatform("StandaloneWindows64")
```

---

### `WithEditorOnly()`

Convenience method that adds `"Editor"` to `includePlatforms`.

```csharp
.WithEditorOnly()
```

Equivalent to `.WithIncludePlatform("Editor")`.

---

### `WithAllowUnsafeCode(bool allow = true)`

Enables unsafe code compilation for this assembly.

```csharp
.WithAllowUnsafeCode()
```

---

### `WithAutoReferenced(bool autoReferenced = true)`

Controls whether this assembly is automatically referenced by other assemblies. When `false`, the assembly must be explicitly referenced.

```csharp
.WithAutoReferenced(false)
```

**Default:** `true`

---

### `WithDefineConstraint(string constraint)`

Adds a preprocessor symbol constraint. The assembly only compiles when the specified symbol is defined. Call multiple times to add multiple constraints.

```csharp
.WithDefineConstraint("UNITY_INCLUDE_TESTS")
.WithDefineConstraint("MY_FEATURE_ENABLED")
```

---

### `WithVersionDefine(string assemblyName, string expression, string define)`

Adds a version define that creates a preprocessor symbol based on package version. The `expression` parameter uses [SemVer syntax](https://docs.unity3d.com/Manual/ScriptCompilationAssemblyDefinitionFiles.html#version-defines) (e.g., `"[1.0,2.0)"` for versions 1.0 to 2.0).

```csharp
.WithVersionDefine("com.unity.inputsystem", "[1.0,2.0)", "USE_INPUT_SYSTEM_V1")
```

Pass an empty string for `expression` to define the symbol when the package exists at any version:

```csharp
.WithVersionDefine("com.deedeer.messagebus.generated", "", "DEEDEER_MESSAGEBUS_GENERATED")
```

---

### `WithNoEngineReferences(bool noEngineReferences = true)`

Prevents Unity from automatically adding references to UnityEngine and UnityEditor.

```csharp
.WithNoEngineReferences()
```

---

### `Emit()`

Generates the JSON content as a string without saving to disk.

```csharp
string json = AsmdefBuilder.Build("com.example.myassembly")
    .WithEditorOnly()
    .Emit();
```

---

### `SaveTo(string filePath)`

Generates and saves the `.asmdef` file to the specified path. Creates parent directories if they don't exist.

```csharp
.SaveTo("Assets/Scripts/Editor/com.example.editor.asmdef")
```

---

## Common patterns

### Editor-only test assembly

```csharp
AsmdefBuilder.Build("com.mycompany.tests")
    .WithEditorOnly()
    .WithReference("UnityEngine.TestRunner")
    .WithReference("UnityEditor.TestRunner")
    .WithReference("com.mycompany.runtime")
    .WithAutoReferenced(false)
    .WithDefineConstraint("UNITY_INCLUDE_TESTS")
    .SaveTo("Assets/Tests/Editor/com.mycompany.tests.asmdef");
```

### Runtime assembly with package dependency

```csharp
AsmdefBuilder.Build("com.mycompany.integration")
    .WithReference("Unity.InputSystem")
    .WithVersionDefine("com.unity.inputsystem", "[1.0,2.0)", "USE_INPUT_SYSTEM")
    .SaveTo("Assets/Scripts/Integration/com.mycompany.integration.asmdef");
```

### Unsafe code assembly

```csharp
AsmdefBuilder.Build("com.mycompany.nativeutils")
    .WithAllowUnsafeCode()
    .SaveTo("Assets/Scripts/NativeUtils/com.mycompany.nativeutils.asmdef");
```

---

## Notes

- All fields are optional except `name`, which is set via `Build(string name)`.
- The `autoReferenced` field defaults to `true` and is always included in output.
- Directories are created automatically if they don't exist when calling `SaveTo()`.
- Output is formatted with 2-space indentation to match Unity's standard `.asmdef` format.
