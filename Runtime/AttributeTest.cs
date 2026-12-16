using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Attributes
{
    public class AttributeTest : MonoBehaviour
    {
        #region("ShowIf / HideIf")
        [Header("ShowIf / HideIf attributes")]
        public UnityEngine.Object SomeObject;

        public MessageType SomeEnum;

        public bool IsToggled;

        [ShowIf("SomeEnum", MessageType.Info)]
        public Vector3 Info;

        [ShowIf("SomeEnum", MessageType.Warning)]
        public Vector2 Warning;

        [ShowIf("SomeEnum", MessageType.Error)]
        public Vector3 Error;

        [ShowIf("IsToggled")]
        public Vector2 VisibleWhenToggled;

        [HideIf("IsToggled")]
        public Vector3 HiddenWhenToggled;

        [HideIf("SomeObject")]
        public Vector3 ShowWhenNull;

        [ShowIf("SomeObject")]
        public Vector3 HideWhenNull;

        #endregion

        #region ("Required")
        [Header("Required Attributes")]
        [Required]
        public GameObject MyGameObject;

        [Required("Custom error message.")]
        public Rigidbody MyRigidbody;

        [InfoBox("Use $ to indicate a member string as message.")]
        [Required("$DynamicMessage")]
        public GameObject GameObject;

        public string DynamicMessage = "Dynamic error message";

        #endregion

        #region("MinMaxSlider")
        [Header("MinMaxSlider Attributes")]
        [MinMaxSlider(-10, 10)]
        public Vector2 MinMaxValueSlider = new Vector2(-7, -2);

        [MinMaxSlider(-10, 10, true)]
        public Vector2 WithFields = new Vector2(-3, 4);

        [InfoBox("You can also assign the min max values dynamically by referring to members.")]
        [MinMaxSlider("DynamicRange", true)]
        public Vector2 DynamicMinMax = new Vector2(25, 50);

        [MinMaxSlider("Min", 10f, true)]
        public Vector2 DynamicMin = new Vector2(2, 7);
        /*
        [InfoBox("You can also use attribute expressions with the @ symbol.")]
        [MinMaxSlider("@DynamicRange.x", "@DynamicRange.y * 10f", true)]
        public Vector2 Expressive = new Vector2(0, 450);
                */
        public Vector2 DynamicRange = new Vector2(0, 50);

        public float Min { get { return this.DynamicRange.x; } }

        public float Max { get { return this.DynamicRange.y; } }

        #endregion

        #region("ReadOnly")
        [Header("ReadOnly Attributes")]
        [ReadOnly]
        public string MyString = "This is displayed as text";

        [ReadOnly]
        public int MyInt = 9001;

        [ReadOnly]
        public int[] MyIntList = new int[] { 1, 2, 3, 4, 5, 6, 7, };
        #endregion

        #region("InfoBox")
        [Header("InfoBox message types")]
        [InfoBox("Default info box.")]
        public int A;

        [InfoBox("Warning info box.", MessageType.Warning)]
        public int B;

        [InfoBox("Error info box.", MessageType.Error)]
        public int C;

        [InfoBox("Info box without an icon.", MessageType.None)]
        public int D;

        [Header("Conditional info boxes")]
        public bool ToggleInfoBoxes;
        /*
        [InfoBox("This info box is only shown while in editor mode.", MessageType.Error, "IsInEditMode")]
        public float G;
        */
        [InfoBox("This info box is hideable by a static field.", "ToggleInfoBoxes")]
        public float E;

        [InfoBox("This info box is hideable by a static field.", "ToggleInfoBoxes")]
        public float F;

        [Header("Info box member reference and attribute expressions")]
        [InfoBox("$InfoBoxMessage")]
        public string InfoBoxMessage = "My dynamic info box message";

        private static bool IsInEditMode()
        {
            return !Application.isPlaying;
        }

        #endregion
        #region("Button")
        [Header("Buttons")]
        public string ButtonName = "Dynamic button name";

        public bool Toggle;

        [Button("$ButtonName")]
        private void DefaultSizedButton()
        {
            this.Toggle = !this.Toggle;
        }

        [Button("@\"Expression label: \" + DateTime.Now.ToString(\"HH:mm:ss\")")]
        public void ExpressionLabel()
        {
            this.Toggle = !this.Toggle;
        }

        [Button("Name of button")]
        private void NamedButton()
        {
            this.Toggle = !this.Toggle;
        }

        [Button(ButtonSizes.Small)]
        private void SmallButton()
        {
            this.Toggle = !this.Toggle;
        }

        [Button(ButtonSizes.Medium)]
        private void MediumSizedButton()
        {
            this.Toggle = !this.Toggle;
        }

        [DisableIf("Toggle")]
        [HorizontalGroup("Split", 0.5f)]
        [Button(ButtonSizes.Large), GUIColor(0.4f, 0.8f, 1)]
        private void FanzyButton1()
        {
            this.Toggle = !this.Toggle;
        }

        [VerticalGroup("Split/right")]
        [Button(ButtonSizes.Large), GUIColor(0, 1, 0)]
        private void FanzyButton2()
        {
            this.Toggle = !this.Toggle;
        }

        [VerticalGroup("Split/right")]
        [Button(ButtonSizes.Large), GUIColor(1, 0.2f, 0)]
        private void FanzyButton3()
        {
            this.Toggle = !this.Toggle;
        }

        [Button(ButtonSizes.Gigantic)]
        private void GiganticButton()
        {
            this.Toggle = !this.Toggle;
        }

        [Button(90)]
        private void CustomSizedButton()
        {
            this.Toggle = !this.Toggle;
        }

        [Button(Icon = SdfIconType.Dice1Fill, IconAlignment = IconAlignment.LeftOfText)]
        private void IconButton01()
        {
            this.Toggle = !this.Toggle;
        }

        [Button(Icon = SdfIconType.Dice2Fill, IconAlignment = IconAlignment.LeftOfText)]
        private void IconButton02()
        {
            this.Toggle = !this.Toggle;
        }
        #endregion
    }
}
