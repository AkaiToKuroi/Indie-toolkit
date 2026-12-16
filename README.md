# Indie Toolkit

A small collection of Unity utilities, including Inspector attributes that reduce the need for custom editors.

## Requirements

- Unity 6000.3 or later
- Core Render Pipeline (`com.unity.render-pipelines.core`)

## Installation

In Unity, open **Window > Package Manager**, click **+**, choose **Install package from git URL** and paste the repository URL:

```
<repository-url>.git#v0.2.0
```

## Usage

Add the namespace to your script:

```csharp
using AkaitoKuroi.IndieToolkit;
using UnityEngine;

public class Example : MonoBehaviour
{
    [ReadOnly] public int id;

    public bool useSpeed;

    [ShowIf(nameof(useSpeed))]
    public float speed;

    [HideIf(nameof(useSpeed))]
    public float defaultSpeed;

    [Required]
    public GameObject target;

    [MinMaxSlider(0f, 100f)]
    public Vector2 damageRange;

    [InfoBox("Resets the speed to zero.")]
    public bool showHelp;

    [Button("Reset speed")]
    private void ResetSpeed() => speed = 0f;
}
```

| Attribute | Target | Description |
| --- | --- | --- |
| `[ReadOnly]` | Serialized field | Shows the value without allowing edits. |
| `[ShowIf]` | Serialized field | Shows the field only when the condition is true. |
| `[HideIf]` | Serialized field | Hides the field when the condition is true. |
| `[Required]` | Serialized reference field | Warns when no value is assigned. |
| `[MinMaxSlider]` | `Vector2` field | Edits a range with a two-handle slider. |
| `[InfoBox]` | Serialized field | Displays a help message next to the field. |
| `[Button]` | Method | Draws a button that invokes the method. |

## Known limitations

- `[Button]` only supports instance methods without parameters, on `MonoBehaviour` components.
- Button placement relies on reading the script source. Fields declared on multiple lines, or several per statement, may cause a button to appear lower than expected.
- A more specific custom editor takes precedence, so buttons are not drawn for that component.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).
