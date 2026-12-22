<p align="center">
<img src="build/Icons/glTF2Sharp.png" height=128 />
</p>

![GitHub](https://img.shields.io/github/license/vpenades/SharpGLTF)
[![Nuget (with prereleases)](https://img.shields.io/nuget/vpre/SharpGLTF.Core)](https://www.nuget.org/packages?q=sharpgltf)
[![Join the chat at https://discord.gg/ecGAbsUDbB](https://img.shields.io/discord/750776153681166467?color=%237289DA&label=SharpGLTF&logo=discord&logoColor=white)](https://discord.gg/ecGAbsUDbB)
---

### Methodox's fork

This is [Methodox](https://github.com/Methodox-Technologies)'s fork of [vpenades/SharpGLTF](https://github.com/vpenades/SharpGLTF), which Parcel NExT builds from source so that programs reading glTF publish with NativeAOT without warnings. The `methodox` branch is upstream's 1.0.6 release with the changes below, versioned 1.0.6.1; the other branches are as upstream left them. The license is upstream's, MIT.

- The `DynamicDependency` attributes asking for every member of `System.Text.Json`'s `JsonArray`, `JsonObject` and `JsonValue` are gone from `UnknownNode`, `ExtraProperties` and `XmpPackets`. They kept generic members the library never calls, which the NativeAOT compiler warns of (IL2026, IL3050), and nothing the library does needs them.
- `ModelException` and `ValueLocation` name an object by its index through a new interface, `IChildOfList`, the part of `IChildOfList<TParent>` that does not depend on the parent, rather than by reflecting on its `LogicalIndex` property, which trimming can remove (IL2075).
- The net10.0 builds are marked and analyzed as AOT compatible, as the net8.0 builds were.
- The .NET Standard builds take System.Text.Json 10.0.16, since 10.0.1 has known vulnerabilities.
- Every analyzer rule runs only when `SharpGLTF.slnx` is built, not when another repository builds these projects from source.

`tests/SharpGLTF.Core.Tests/Validation/NativeAotTests.cs` holds the first two. To move to a later upstream release, rebase `methodox` onto its tag and set `Version` in `src/Directory.Build.props`.

### Overview

__SharpGLTF__ is a 100% .NET Standard library designed to support [Khronos Group glTF 2.0](https://github.com/KhronosGroup/glTF) file format.

The library is divided into these main packages:

|Library|Nuget|Function|
|-|-|-|
|[__SharpGLTF.Core__](src/SharpGLTF.Core/README.md)|[![Nuget (with prereleases)](https://img.shields.io/nuget/vpre/SharpGLTF.Core)](https://www.nuget.org/packages/SharpGLTF.Core)|Read/Write file support, and low level access to the glTF models.|
|[__SharpGLTF.Runtime__](src/SharpGLTF.Runtime/README.md)|[![Nuget (with prereleases)](https://img.shields.io/nuget/vpre/SharpGLTF.Runtime)](https://www.nuget.org/packages/SharpGLTF.Runtime)|Helper classes to simplify gltf model rendering.|
|[__SharpGLTF.Toolkit__](src/SharpGLTF.Toolkit/README.md)|[![Nuget (with prereleases)](https://img.shields.io/nuget/vpre/SharpGLTF.Toolkit)](https://www.nuget.org/packages/SharpGLTF.Toolkit)|Convenience utilities to help create, manipulate and evaluate glTF models.|


Additionally, there's some optional extension libraries available:

- __SharpGLTF.Ext.Agi__
- [__SharpGLTF.Ext.3DTiles__](src/SharpGLTF.Ext.3DTiles/README.md)


#### Quickstart

A simple example of loading a glTF file and saving it as GLB:

```c#
var model = SharpGLTF.Schema2.ModelRoot.Load("model.gltf");
model.SaveGLB("model.glb");
```

More examples can be found [here](examples) and in the Test project.

#### Appendix

- [Khronos Group glTF-CSharp-Loader](https://github.com/KhronosGroup/glTF-CSharp-Loader)
- [Khronos Group UnityGLTF](https://github.com/KhronosGroup/UnityGLTF)
