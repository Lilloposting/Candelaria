// Imitaciones mínimas de URP 17.7 (firmas copiadas de Unity-Technologies/Graphics, rama 6000.7/staging) para compilar la vista sin el editor. No van al juego.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.Rendering
{
    public abstract class VolumeParameter { public virtual bool overrideState { get; set; } }
    public class VolumeParameter<T> : VolumeParameter { protected T m_Value; public virtual T value { get { return m_Value; } set { m_Value = value; } } public VolumeParameter() { } protected VolumeParameter(T v, bool o = false) { m_Value = v; overrideState = o; } public void Override(T x) { overrideState = true; m_Value = x; } }
    public class BoolParameter : VolumeParameter<bool> { public BoolParameter(bool v, bool o = false) : base(v, o) { } }
    public class FloatParameter : VolumeParameter<float> { public FloatParameter(float v, bool o = false) : base(v, o) { } }
    public class MinFloatParameter : FloatParameter { public float min; public MinFloatParameter(float v, float min, bool o = false) : base(v, o) { this.min = min; } }
    public class ClampedFloatParameter : FloatParameter { public float min, max; public ClampedFloatParameter(float v, float min, float max, bool o = false) : base(v, o) { this.min = min; this.max = max; } }
    public class ClampedIntParameter : VolumeParameter<int> { public ClampedIntParameter(int v, int min, int max, bool o = false) : base(v, o) { } }
    public class ColorParameter : VolumeParameter<Color> { public ColorParameter(Color v, bool o = false) : base(v, o) { } public ColorParameter(Color v, bool hdr, bool showAlpha, bool showEyeDropper, bool o = false) : base(v, o) { } }
    public class Vector2Parameter : VolumeParameter<Vector2> { public Vector2Parameter(Vector2 v, bool o = false) : base(v, o) { } }
    public class VolumeComponent : ScriptableObject { public bool active = true; public string displayName { get; protected set; } }
    public sealed class VolumeProfile : ScriptableObject { public List<VolumeComponent> components = new List<VolumeComponent>(); public T Add<T>(bool overrides = false) where T : VolumeComponent { return null; } public bool Has<T>() where T : VolumeComponent { return false; } public bool TryGet<T>(out T component) where T : VolumeComponent { component = null; return false; } }
    public class Volume : MonoBehaviour { public bool isGlobal { get; set; } public float priority, blendDistance, weight = 1f; public VolumeProfile sharedProfile; public VolumeProfile profile { get { return sharedProfile; } set { sharedProfile = value; } } }
}

namespace UnityEngine.Rendering.Universal
{
    public enum TonemappingMode { None, Neutral, ACES, AgX }
    public enum CameraOverrideOption { Off, On, UsePipelineSettings }
    public enum AntialiasingMode { None, FastApproximateAntialiasing, SubpixelMorphologicalAntiAliasing, TemporalAntiAliasing }
    public enum AntialiasingQuality { Low, Medium, High }
    public sealed class TonemappingModeParameter : VolumeParameter<TonemappingMode> { public TonemappingModeParameter(TonemappingMode v, bool o = false) : base(v, o) { } }
    public sealed class Bloom : VolumeComponent { public MinFloatParameter threshold = new MinFloatParameter(0.9f, 0f), intensity = new MinFloatParameter(0f, 0f); public ClampedFloatParameter scatter = new ClampedFloatParameter(0.7f, 0f, 1f); public MinFloatParameter clamp = new MinFloatParameter(65472f, 0f); public ColorParameter tint = new ColorParameter(Color.white, false, false, true); public BoolParameter highQualityFiltering = new BoolParameter(false); public ClampedIntParameter maxIterations = new ClampedIntParameter(6, 2, 8); }
    public sealed class ColorAdjustments : VolumeComponent { public FloatParameter postExposure = new FloatParameter(0f); public ClampedFloatParameter contrast = new ClampedFloatParameter(0f, -100f, 100f); public ColorParameter colorFilter = new ColorParameter(Color.white, true, false, true); public ClampedFloatParameter hueShift = new ClampedFloatParameter(0f, -180f, 180f), saturation = new ClampedFloatParameter(0f, -100f, 100f); }
    public sealed class Vignette : VolumeComponent { public ColorParameter color = new ColorParameter(Color.black, false, false, true); public Vector2Parameter center = new Vector2Parameter(new Vector2(0.5f, 0.5f)); public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f), smoothness = new ClampedFloatParameter(0.2f, 0.01f, 1f); public BoolParameter rounded = new BoolParameter(false); }
    public sealed class LensDistortion : VolumeComponent { public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, -1f, 1f), xMultiplier = new ClampedFloatParameter(1f, 0f, 1f), yMultiplier = new ClampedFloatParameter(1f, 0f, 1f); public Vector2Parameter center = new Vector2Parameter(new Vector2(0.5f, 0.5f)); public ClampedFloatParameter scale = new ClampedFloatParameter(1f, 0.01f, 5f); }
    public sealed class ChromaticAberration : VolumeComponent { public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f); }
    public sealed class Tonemapping : VolumeComponent { public TonemappingModeParameter mode = new TonemappingModeParameter(TonemappingMode.None); }
    public class UniversalAdditionalCameraData : MonoBehaviour { public CameraOverrideOption requiresDepthOption { get; set; } public CameraOverrideOption requiresColorOption { get; set; } public LayerMask volumeLayerMask { get; set; } public bool renderPostProcessing { get; set; } public AntialiasingMode antialiasing { get; set; } public AntialiasingQuality antialiasingQuality { get; set; } public bool dithering { get; set; } public bool renderShadows { get; set; } }
    public static class CameraExtensions { public static UniversalAdditionalCameraData GetUniversalAdditionalCameraData(this Camera camera) { return null; } }
}
