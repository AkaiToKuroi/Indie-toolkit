using UnityEngine;

namespace Akaitokuroi.Indietoolkit
{
    public class CustomLight : MonoBehaviour
    {
        //General
        [SerializeField] private LightType lightType = LightType.Point;
        [SerializeField] private Mode mode = Mode.Realtime; //If lightType is Area, mode is always Baked

        //Shape: Point and Area only
        [SerializeField] private float innerSpotAngle = 21.80208f; //Spot only
        [SerializeField] private float outerSpotAngle = 30f; //Spot only
        [SerializeField] private Shape shape = Shape.Rectangle; //Area only
        [SerializeField] private float width = 1f; //Area only
        [SerializeField] private float height = 1f; //Area only

        //Emission
        [SerializeField] private LightAppearence lightAppearence = LightAppearence.Color;
        [SerializeField] private Color color = Color.white; //LightAppearence.Color only
        [SerializeField] private Color filter = Color.white; //LightAppearence.FilterAndTemperature only
        [SerializeField] private float temperature = 6500f; //LightAppearence.FilterAndTemperature only
        public static readonly float minTemperature = 1500f;
        public static readonly float maxTemperature = 20000f;
        [SerializeField] private float intensity = 1f;
        [SerializeField] private float indirectMultiplier = 1f;
        [SerializeField] private float range = 10f; //Point and Spot only
        [SerializeField] private Texture2D cookie; //Spot and Directionsal only

        //Rendering
        [SerializeField] private RenderingLayerMask renderingLayers; //Mode.Realtime and Mode.Mixed only
        [SerializeField] private LayerMask cullingMask;

        //Shadows
        [SerializeField] private ShadowType shadowType; //LightType.Spot, LightType.Directional and LightType.Point only
        [SerializeField] private float bakedShadowRadius; //ShadowType.Soft only, with ShadowType.Hard bakedShadowRadius is always 0 (not editable)
        //Realtime Shadows: No Baked
        [SerializeField] private ShadowResolutionType shadowResolution;
        [SerializeField] private int customResolution = 128; //ShadowResolutionType.Custom only
        [SerializeField] private float shadowStrength = 1f; //Between 0 and 1, ShadowType.Hard and ShadowType.Soft only
        [SerializeField] private ShadowBiasType shadowBiasType; //ShadowType.Hard and ShadowType.Soft only
        [SerializeField] private float depth = 0.05f; //ShadowBiasType.Custom only; Between 0 and 1, ShadowType.Hard and ShadowType.Soft only
        [SerializeField] private float normal = 0.4f; //ShadowBiasType.Custom only; Between 0 and 1, ShadowType.Hard and ShadowType.Soft only
        [SerializeField] private float nearPlane = 0.2f; //ShadowBiasType.Custom only; ShadowType.Hard and ShadowType.Soft only
        [SerializeField] private float softShadowQuality = 1f; //ShadowType.Soft only
        [SerializeField] private bool customShadowLayers; //ShadowType.Hard and ShadowType.Soft only
        [SerializeField] private RenderingLayerMask shadowLayers; //ShadowType.Hard and ShadowType.Soft only, customShadowLayers must be true


        public enum LightType
        {
            Spot,
            Directional,
            Point,
            Area
        }
        public enum Mode
        {
            Realtime,
            Mixed,
            Baked
        }
        public enum LightAppearence
        {
            Color,
            FilterAndTemperature
        }
        public enum Shape
        {
            Rectangle,
            Disc
        }
        public enum ShadowType
        {
            NoShadows,
            HardShadows,
            SoftShadows
        }
        public enum ShadowResolutionType
        {
            Custom,
            Low,
            Medium,
            High
        }
        public enum ShadowBiasType
        {
            Custom,
            SettingsFromRenderPipelineAsset,
        }
        public enum SoftShadowQuality
        {
            Custom,
            Low,
            Medium,
            High
        }
    }
}

