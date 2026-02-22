using NUnit.Framework;

namespace DeeDeeR.CsEmitter.Tests.Editor
{
    [TestFixture]
    public sealed class AsmdefBuilderTests
    {
        // -------------------------------------------------------------------------
        // Test helpers
        // -------------------------------------------------------------------------

        private static string Emit(AsmdefBuilder builder) => builder.Emit();

        // -------------------------------------------------------------------------
        // Defaults
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_Defaults_ContainsName()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Contain("\"name\": \"com.deedeer.messagebus.tests\""));
        }

        [Test]
        public void Emit_Defaults_AutoReferencedTrue()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Contain("\"autoReferenced\": true"));
        }

        [Test]
        public void Emit_Defaults_NoReferences()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Not.Contain("\"references\""));
        }

        [Test]
        public void Emit_Defaults_NoIncludePlatforms()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Not.Contain("\"includePlatforms\""));
        }

        [Test]
        public void Emit_Defaults_NoDefineConstraints()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Not.Contain("\"defineConstraints\""));
        }

        [Test]
        public void Emit_Defaults_NoVersionDefines()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Not.Contain("\"versionDefines\""));
        }

        [Test]
        public void Emit_Defaults_NoAllowUnsafeCode()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Not.Contain("\"allowUnsafeCode\""));
        }

        [Test]
        public void Emit_Defaults_NoNoEngineReferences()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result, Does.Not.Contain("\"noEngineReferences\""));
        }

        // -------------------------------------------------------------------------
        // Valid JSON
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_Always_StartsWithOpenBrace()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result.Trim(), Does.StartWith("{"));
        }

        [Test]
        public void Emit_Always_EndsWithCloseBrace()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .Emit();

            Assert.That(result.Trim(), Does.EndWith("}"));
        }

        // -------------------------------------------------------------------------
        // References
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithSingleReference_ContainsReference()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithReference("com.deedeer.messagebus")
                .Emit();

            Assert.That(result, Does.Contain("\"references\""));
            Assert.That(result, Does.Contain("\"com.deedeer.messagebus\""));
        }

        [Test]
        public void Emit_WithMultipleReferences_ContainsAllReferences()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithReference("com.deedeer.messagebus")
                .WithReference("com.deedeer.messagebus.generated")
                .WithReference("UnityEngine.TestRunner")
                .Emit();

            Assert.That(result, Does.Contain("\"com.deedeer.messagebus\""));
            Assert.That(result, Does.Contain("\"com.deedeer.messagebus.generated\""));
            Assert.That(result, Does.Contain("\"UnityEngine.TestRunner\""));
        }

        // -------------------------------------------------------------------------
        // Include platforms
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithEditorOnly_ContainsEditorPlatform()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithEditorOnly()
                .Emit();

            Assert.That(result, Does.Contain("\"includePlatforms\""));
            Assert.That(result, Does.Contain("\"Editor\""));
        }

        [Test]
        public void Emit_WithIncludePlatform_ContainsPlatform()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithIncludePlatform("Android")
                .Emit();

            Assert.That(result, Does.Contain("\"Android\""));
        }

        [Test]
        public void Emit_WithMultipleIncludePlatforms_ContainsAllPlatforms()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithIncludePlatform("Android")
                .WithIncludePlatform("iOS")
                .Emit();

            Assert.That(result, Does.Contain("\"Android\""));
            Assert.That(result, Does.Contain("\"iOS\""));
        }

        // -------------------------------------------------------------------------
        // AutoReferenced
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithAutoReferencedFalse_EmitsFalse()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithAutoReferenced(false)
                .Emit();

            Assert.That(result, Does.Contain("\"autoReferenced\": false"));
        }

        [Test]
        public void Emit_WithAutoReferencedTrue_EmitsTrue()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithAutoReferenced(true)
                .Emit();

            Assert.That(result, Does.Contain("\"autoReferenced\": true"));
        }

        // -------------------------------------------------------------------------
        // AllowUnsafeCode
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithAllowUnsafeCode_ContainsAllowUnsafeCode()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithAllowUnsafeCode()
                .Emit();

            Assert.That(result, Does.Contain("\"allowUnsafeCode\": true"));
        }

        // -------------------------------------------------------------------------
        // DefineConstraints
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithDefineConstraint_ContainsConstraint()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithDefineConstraint("UNITY_INCLUDE_TESTS")
                .Emit();

            Assert.That(result, Does.Contain("\"defineConstraints\""));
            Assert.That(result, Does.Contain("\"UNITY_INCLUDE_TESTS\""));
        }

        [Test]
        public void Emit_WithMultipleDefineConstraints_ContainsAllConstraints()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithDefineConstraint("UNITY_INCLUDE_TESTS")
                .WithDefineConstraint("DEEDEER_MESSAGEBUS_GENERATED")
                .Emit();

            Assert.That(result, Does.Contain("\"UNITY_INCLUDE_TESTS\""));
            Assert.That(result, Does.Contain("\"DEEDEER_MESSAGEBUS_GENERATED\""));
        }

        // -------------------------------------------------------------------------
        // VersionDefines
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithVersionDefine_ContainsVersionDefines()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithVersionDefine("com.deedeer.messagebus.generated", "", "DEEDEER_MESSAGEBUS_GENERATED")
                .Emit();

            Assert.That(result, Does.Contain("\"versionDefines\""));
        }

        [Test]
        public void Emit_WithVersionDefine_ContainsName()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithVersionDefine("com.deedeer.messagebus.generated", "", "DEEDEER_MESSAGEBUS_GENERATED")
                .Emit();

            Assert.That(result, Does.Contain("\"name\": \"com.deedeer.messagebus.generated\""));
        }

        [Test]
        public void Emit_WithVersionDefine_ContainsExpression()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithVersionDefine("com.deedeer.messagebus.generated", "1.0.0", "DEEDEER_MESSAGEBUS_GENERATED")
                .Emit();

            Assert.That(result, Does.Contain("\"expression\": \"1.0.0\""));
        }

        [Test]
        public void Emit_WithVersionDefine_EmptyExpression_ContainsEmptyString()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithVersionDefine("com.deedeer.messagebus.generated", "", "DEEDEER_MESSAGEBUS_GENERATED")
                .Emit();

            Assert.That(result, Does.Contain("\"expression\": \"\""));
        }

        [Test]
        public void Emit_WithVersionDefine_ContainsDefine()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithVersionDefine("com.deedeer.messagebus.generated", "", "DEEDEER_MESSAGEBUS_GENERATED")
                .Emit();

            Assert.That(result, Does.Contain("\"define\": \"DEEDEER_MESSAGEBUS_GENERATED\""));
        }

        [Test]
        public void Emit_WithMultipleVersionDefines_ContainsAll()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithVersionDefine("com.deedeer.messagebus.generated", "", "DEEDEER_MESSAGEBUS_GENERATED")
                .WithVersionDefine("com.deedeer.messagebus.categories", "", "DEEDEER_MESSAGEBUS_CATEGORIES")
                .Emit();

            Assert.That(result, Does.Contain("\"com.deedeer.messagebus.generated\""));
            Assert.That(result, Does.Contain("\"DEEDEER_MESSAGEBUS_GENERATED\""));
            Assert.That(result, Does.Contain("\"com.deedeer.messagebus.categories\""));
            Assert.That(result, Does.Contain("\"DEEDEER_MESSAGEBUS_CATEGORIES\""));
        }

        // -------------------------------------------------------------------------
        // NoEngineReferences
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithNoEngineReferences_ContainsNoEngineReferences()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithNoEngineReferences()
                .Emit();

            Assert.That(result, Does.Contain("\"noEngineReferences\": true"));
        }

        // -------------------------------------------------------------------------
        // Full integration
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_FullAsmdef_ProducesCorrectStructure()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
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
                .Emit();

            Assert.That(result, Does.Contain("\"name\": \"com.deedeer.messagebus.tests\""));
            Assert.That(result, Does.Contain("\"includePlatforms\""));
            Assert.That(result, Does.Contain("\"Editor\""));
            Assert.That(result, Does.Contain("\"com.deedeer.messagebus\""));
            Assert.That(result, Does.Contain("\"com.deedeer.messagebus.generated\""));
            Assert.That(result, Does.Contain("\"UnityEngine.TestRunner\""));
            Assert.That(result, Does.Contain("\"UnityEditor.TestRunner\""));
            Assert.That(result, Does.Contain("\"autoReferenced\": false"));
            Assert.That(result, Does.Contain("\"UNITY_INCLUDE_TESTS\""));
            Assert.That(result, Does.Contain("\"versionDefines\""));
            Assert.That(result, Does.Contain("\"DEEDEER_MESSAGEBUS_GENERATED\""));

            // Ordering
            var nameIndex = result.IndexOf("\"name\"");
            var referencesIndex = result.IndexOf("\"references\"");
            var platformsIndex = result.IndexOf("\"includePlatforms\"");
            var autoReferencedIndex = result.IndexOf("\"autoReferenced\"");
            var defineConstraintsIndex = result.IndexOf("\"defineConstraints\"");
            var versionDefinesIndex = result.IndexOf("\"versionDefines\"");

            Assert.That(nameIndex, Is.LessThan(referencesIndex));
            Assert.That(referencesIndex, Is.LessThan(platformsIndex));
            Assert.That(platformsIndex, Is.LessThan(autoReferencedIndex));
            Assert.That(autoReferencedIndex, Is.LessThan(defineConstraintsIndex));
            Assert.That(defineConstraintsIndex, Is.LessThan(versionDefinesIndex));
        }

        // -------------------------------------------------------------------------
        // Emit is idempotent
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_CalledTwice_ProducesSameOutput()
        {
            var builder = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithEditorOnly()
                .WithReference("com.deedeer.messagebus")
                .WithAutoReferenced(false)
                .WithDefineConstraint("UNITY_INCLUDE_TESTS");

            var first = builder.Emit();
            var second = builder.Emit();

            Assert.That(first, Is.EqualTo(second));
        }
        
        // -------------------------------------------------------------------------
        // Deduplication
        // -------------------------------------------------------------------------

        [Test]
        public void Emit_WithDuplicateReference_EmitsOnlyOnce()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithReference("com.deedeer.messagebus")
                .WithReference("com.deedeer.messagebus")
                .Emit();

            var count = CountOccurrences(result, "\"com.deedeer.messagebus\"");
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public void Emit_WithDuplicateIncludePlatform_EmitsOnlyOnce()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithIncludePlatform("Editor")
                .WithIncludePlatform("Editor")
                .Emit();

            var count = CountOccurrences(result, "\"Editor\"");
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public void Emit_WithEditorOnlyCalledTwice_EmitsOnlyOnce()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithEditorOnly()
                .WithEditorOnly()
                .Emit();

            var count = CountOccurrences(result, "\"Editor\"");
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public void Emit_WithDuplicateDefineConstraint_EmitsOnlyOnce()
        {
            var result = AsmdefBuilder.Build("com.deedeer.messagebus.tests")
                .WithDefineConstraint("UNITY_INCLUDE_TESTS")
                .WithDefineConstraint("UNITY_INCLUDE_TESTS")
                .Emit();

            var count = CountOccurrences(result, "\"UNITY_INCLUDE_TESTS\"");
            Assert.That(count, Is.EqualTo(1));
        }
        
        private static int CountOccurrences(string text, string value)
        {
            var count = 0;
            var index = 0;
            while ((index = text.IndexOf(value, index)) != -1)
            {
                count++;
                index += value.Length;
            }
            return count;
        }
    }
}
