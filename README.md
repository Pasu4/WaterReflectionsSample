# Water Reflections Sample

This sample projects implements water reflections without render cameras or shaders by placing an inverted copy of a sprite below the original sprite.

## How to use

The component you will mainly want to use is `Reflectable`.
You can put it on an object with a `SpriteRenderer` component (either on itself or its children).
All `SpriteRenderers` on that object will then be mirrored along the y axis.

By default, reflections will be placed on a layer called "Reflection".
If you do not have this layer, you have to create it.
You can also change the name of the layer reflections are placed on by changing the `REFLECTION_LAYER` constant.

For the reflections to become visible, place a Sprite Mask in the scene.
Configure the Sprite Mask as follows:

![Configuration values](readme-1.png)

This Sprite Mask now acts as a reflective surface for any objects with a `Reflectable` component.

See `Assets/Scenes/SampleScene.unity` for an example scene with reflection.

### Fields

| Field                 | Default       | Description
|:----------------------|:--------------|:------------
| `spriteRenderers`     | `[]`          | The `SpriteRenderer` components to generate reflections for. If no entries are specified, the script will use all `SpriteRenderer` components in the object and its children.
| `offset`              | `0f`          | The vertical offset from the sprite's pivot. The offset is marked by a horizontal white line gizmo and can be moved using the cone-shaped handle when selected. An object with zero `height` will be mirrored over this line. The offset should be placed at the sprite's "lowest point" (e.g. the feet of the player), which is not necessarily the bottom edge of the sprite (for flat objects it is usually near the center). When in doubt, just experiment with this value a bit.
| `height`              | `0f`          | The simulated height off the ground of the object. This will place the reflection further down by double the specified value. This can be used when objects that are at the same horizontal position for the camera are supposed to be at a different height off the ground. An example of this can be seen in the sample scene.
| `reverseOrderInLayer` | `false`       | If true, reverses the sprite order. Useful if you have a stack of objects. An example of this can be seen in the sample scene.
| `syncChildTransforms` | `false`       | If true, synchronize child transforms every frame. If false, child transforms are only synchronized once when the reflection is generated. This is only necessary if the sprites inside the reflectable move around.
| `tintColor`           | `Color.white` | The color to tint the reflection. Useful if you have blood pools or something, I guess. If you make this transparent, it will cause overlapping sprites to blend together.
| `flipY`               | `true`        | For simple shapes like prisms or cylinders, it sometimes looks better not to flip them. An example of this can be seen in the sample scene (all cogwheels have `flipY` set to `false`).

## Licenses

Source code in `Assets/Scripts` and its subfolders is licensed under [CC0 1.0](LICENSE-CC0-1.0).
All other assets (such as image files) are licensed under [MIT](LICENSE-MIT) unless otherwise noted.
