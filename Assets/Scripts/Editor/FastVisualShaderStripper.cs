#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackLedger.Editor
{
    public sealed class FastVisualShaderStripper : IPreprocessShaders
    {
        private static readonly string[] HeavyShaderPrefixes =
        {
            "Universal Render Pipeline/Lit",
            "Universal Render Pipeline/Simple Lit",
            "Universal Render Pipeline/Complex Lit",
            "Universal Render Pipeline/Terrain/",
            "Universal Render Pipeline/Nature/",
            "Universal Render Pipeline/Particles/",
        };

        private static readonly string[] HeavyShaderContains =
        {
            "SpeedTree",
            "TerrainLit",
            "Grass",
            "ScreenSpaceAmbientOcclusion",
            "TemporalAA",
            "MotionBlur",
        };

        public int callbackOrder => 0;

        public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
        {
            if (!VisualBuildContext.FastModeEnabled || data == null || data.Count == 0 || shader == null)
            {
                return;
            }

            string shaderName = shader.name ?? string.Empty;

            if (ShouldStripHeavyShader(shaderName))
            {
                data.Clear();
                return;
            }

            // Cap variants aggressively in fast mode to reduce first-run build times.
            const int maxVariantsPerShader = 8;
            for (int i = data.Count - 1; i >= maxVariantsPerShader; i--)
            {
                data.RemoveAt(i);
            }
        }

        private static bool ShouldStripHeavyShader(string shaderName)
        {
            for (int i = 0; i < HeavyShaderPrefixes.Length; i++)
            {
                if (shaderName.StartsWith(HeavyShaderPrefixes[i], System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            for (int i = 0; i < HeavyShaderContains.Length; i++)
            {
                if (shaderName.IndexOf(HeavyShaderContains[i], System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
#endif
