# Fluid Frenzy Documentation

## Table of contents

1. [About](#about)
    1. [Key Features](#key-features)
    2. [Contents](#contents)
    3. [Requirements](#requirements)
    4. [Limitations](#limitations)
    5. [Pipeline Support](#pipeline-support)
    6. [Platform Support](#platform-support)
2. [Installation](#installation)
    1. [Package Manager](#installation-packagemanager)
    2. [Unity Package File](#installation-unitypackage)
3. [Samples](#samples)
    1. [Importing Samples](#samples-import)
    2. [Running Samples](#samples-running)
    3. [Render Pipelines](#samples-pipelines)
    4. [Controls](#samples-controls)
    5. [River](#samples-river)
    6. [Grand Canyon](#samples-grandcanyon)
    7. [Water Modifiers](#samples-watermodifiers)
    8. [Volcano](#samples-volcano)
    9. [Terraform](#samples-terraform)
4. [Setup](#setup)
    1. [Water Simulation](#setup-water-simulation)
    2. [Terraform Simulation](#setup-terraform-simulation)
    3. [Simulation Regions](#setup-simulation-regions)
    4. [Universal Render Pipeline](#setup-urp)
5. [Fluid Simulation Components](#fluid-simulation-components)
    1. [Fluid Simulation](#fluid-simulation)
    2. [Flux Fluid Simulation Settings](#flux-fluid-simulation-settings)
    3. [Flow Fluid Simulation Settings](#flow-fluid-simulation-settings)
    4. [Foam Layer](#foam-layer)
    5. [Foam Layer Settings](#foam-settings)
    6. [Flow Mapping](#flowmapping)
    7. [Flow Mapping Settings](#flowmap-settings)
    8. [Erosion Layer](#erosion-layer)
    9. [Terraform Layer](#terraform-layer)
    11. [Fluid Particle Generator](#particle-generator)
    13. [Fluid Rigidbody](#fluid-rigidbody)
    14. [Fluid Rigidbody Lite](#fluid-rigidbody-lite)
    15. [Fluid Simulation Obstacle](#fluid-simulation-obstacle)
    16. [Fluid Event Trigger](#fluid-simulation-event)
6. [Fluid Rendering Components](#fluid-rendering-components)
    1. [Water](#water)
    2. [Lava](#lava)
    3. [Shadows](#shadow-grabber)
    4. [Particles](#particle-shaders)
    5. [HDRP Water System](#hdrp-water-system)
7. [Terrain](#terrain)
8. [Fluid Modifiers](#fluid-modifiers)
    1. [Fluid Modifier Volume](#fluid-modifier-volume)
    2. [Fluid Modifier Waves](#fluid-modifier-waves)
    3. [Fluid Modifier Pressure](#fluid-modifier-pressure)
9. [C# Interaction & Scripting ](#interaction-scripting)
10. [Using ShaderGraph](#using-shadergraph)
11. [Tiled Simulation](#tiled-simulation)
12. [Physics Colliders](#physics-colliders)
13. [Simulation Debugger](#simulation-debug-editor)
14. [Third-party Support](#tiled-simulation)
15. [Future Updates & Roadmap](#future-updates-roadmap)

<div style="page-break-after: always;"></div>

<a name="about"></a>
## 1. About Fluid Frenzy

Fluid Frenzy is an interactive GPU-accelerated fluid simulation and renderer designed specifically for use with Unity Terrain and Custom terrains. This project aims to provide developers with a powerful toolset to create realistic, fun, interactive and immersive fluid dynamics in their Unity projects.

<a name="key-features"></a>
### Key Features

- Real-time fluid simulation: Utilizing GPU acceleration for fast and interactive fluids.
- Seamless integration with Unity Terrain: Easily add fluid elements to your Unity Terrain for a more immersive environment.
- Custom terrain support: Compatible with custom terrains to give developers more flexibility in their projects.
- Advanced rendering capabilities: Create stunning visual effects with the built-in renderer and Universal Render Pipeline.
- Multiple fluid layers: Create complex interactions between different types of fluids, such as water and lava, that can mix and solidify into terrain surfaces like rock.
- Terrain erosion: Simulate erosion effects on terrain surfaces as fluids flow over them, creating realistic effects over time.
- Dynamic object interaction: Objects in the fluid can interact realistically, with buoyancy effects and advection as they move through the fluid simulation.
- Fluid modifiers: Customize the behavior of the fluid simulation with modifiers like waves, pressure fields, and whirlpools to create dynamic and visually interesting effects in your project.
- Universal Render Pipeline: Supports Universal Render Pipeline with minimal extra setup as all features, components, and shaders are useable in both Built-in and URP.

<a name="contents"></a>
### Contents

1. Fluid Simulation Scripts & Resources
    ```Runtime\Simulation```
2. Fluid Rendering Scripts & Resources
    ```Runtime\Rendering```
3. <a name="keyfeatures-samples">Sample Scenes</a>
    1. River ```Samples~\River\River.unity```
    2. Grand Canyon ```Samples~\GrandCanyon\GrandCanyon.unity```
    3. Water Modifiers ```Samples~\WaterModifiers\WaterModifiers.unity```
    4. Volcano ```Samples~\Volcano\Volcano.unity```
    5. Terraform ```Samples~\Terraform\Terraform.unity```
4. Documentation
    ```DOCUMENTATION.pdf```
    ```DOCUMENTATION.html```
    ```Documentation~\DOCUMENTATION.md```

<a name="requirements"></a>
### Requirements

| Hardware/Software | Version |
| ---- | ---- |
| Unity | 2021.3 or newer |
| OS | Windows 10 or newer |
| GPU | Nvidia GTX 1050 equivalent or higher |
| Graphics API | DirectX 11. DirectX 12. Vulkan. WebGL 2(Beta). |
| Shader Model | Recommended: 5.0. Minimum: 3.0 |
| Renderpipeline | Built-in. Universal Render Pipeline |

<a name="limitations"></a>
### Limitations

- Fluid Frenzy is a [2.5D/*Shallow Water Equation*](https://en.wikipedia.org/wiki/Shallow_water_equations) fluid simulation that is achieved by storing the height of the fluid in a 2D texture (X, Z). This method restricts the simulation to having only one height per pixel, thereby preventing the fluid from flowing both under and over objects simultaneously.
- The fluid simulation has a maximum speed limit determined by the 2.5D implementation used. In this simulation, the fluid is represented in a 2D texture where each pixel corresponds to a specific size in the world. The fluid can only move one pixel per step, resulting in a maximum speed limit based on the pixel's world units per frame. The simulation attempts to adjust automatically when the dimensions are scaled, but there is a limit to how fast or slow the fluid can move.
- Multiplayer is not supported in Fluid Frenzy since syncing the data over the network takes too much bandwidth and there is no guarantee simulations run in sync and stay in sync due to latency.
- Fluid Frenzy's WebGL 2 support is currently in beta. There is the possibility of bugs when running in WebGL 2. Please report them if you encounter them.
- WebGL 2 does not support Compute Shaders, for this reason, the GPU particle system used for steam when water/lava interact does not work on WebGL 2. In the future, WebGPU should support this but there are still some bugs within Unity that cause instability with Fluid Frenzy.
- Older Unity versions below Unity 2021.3 are not officially supported. Unity 2020.3 is functional as of 01-04-2025 but may not have feature parity and constant support. Support may be added on request depending on the amount of work.

<a name="pipeline-support"></a>
### Pipeline Support

Fluid Frenzy supports all pipelines. Please refer to the table below for each version and the corresponding supported pipeline features. There are some differences between pipelines; for example, HDRP recommends using ShaderGraph to create shaders instead of writing custom shaders.

As a result, all shaders have HDRP-specific versions created in ShaderGraph, which should be used in place of custom shaders. The exception is the FluidFrenzy/Water shader, which remains a custom shader. To minimize compatibility issues across different Unity versions, support is limited to Unity 6000.0 and above for HDRP.

| Unity Version | Built-in Render Pipeline | Universal Render Pipeline | High Definition Render Pipeline |
|----------------|--------------------------|---------------------------|---------------------------------|
| 2021.3         | ✅ **<span style="color:green;">Supported</span>** | ✅ **<span style="color:green;">Supported</span>** | ❌ **<span style="color:red;">Not Supported</span>** |
| 2022.3         | ✅ **<span style="color:green;">Supported</span>** | ✅ **<span style="color:green;">Supported</span>** | ❌ **<span style="color:red;">Not Supported</span>** |
| 6000.0         | ✅ **<span style="color:green;">Supported</span>** | ✅ **<span style="color:green;">Supported</span>** | 🟠 **<span style="color:orange;">Beta</span>** |
| 6000.1         | ✅ **<span style="color:green;">Supported</span>** | ✅ **<span style="color:green;">Supported</span>** | 🟠 **<span style="color:orange;">Beta</span>** |

<a name="platform-support"></a>
### Platform Support

| Platform        | State       | Comments                                                |
|-----------------|-----------------|---------------------------------------------------------|
| Windows         | **<span style="color:green;">Supported</span>**             | Fully supported.                                       |
| macOS           | **<span style="color:red;">Unknown</span>**           | Untested, no device to develop or test                |
| Linux           | **<span style="color:green;">Supported</span>**             | Supported through Vulkan                              |
| Android         | **<span style="color:green;">Supported</span>**             | Supported, performance varies per device              |
| iOS             | **<span style="color:red;">Unknown</span>**           | Untested, no device to develop or test                |
| WebGL           | **<span style="color:green;">Supported</span>**             | Supported, except GPU Particles (steam/splash) and FluidRigidBody. Use FluidRigidBodyLite instead      |
| WebGPU          | **<span style="color:orange;">Experimental</span>**   | Experimental due to Unity bugs                        |
| VR              | **<span style="color:green;">Supported</span>**             | Tested on Quest 1, performance varies per device     |

<a name="installation"></a>
## 2. Installation

<a name="installation-packagemanager"></a>
### Package Manager
1. Open your Unity Project
2. Open the ```Package Manager```
<br>![Package Manager Open](images/packagemanager_open.png)<br>
3. In the Package Manager select ```My Assets```
4. Select the ```Fluid Frenzy``` package.
5. Click the ```Download``` button in the top right.
<br>![Package Manager Download](images/packagemanager_download.png)<br>
6. After the download has finished click the ```Import #VERSION to project``` button.
7. This will open the Import Unity Package window. Click Import.
8. The core package should now be imported. The samples are not automatically imported to reduce the package bloating your project. If you want to import the sample scenes please follow the steps [here](#samples).

<a name="installation-unitypackage"></a>
### Unity Package File

If you have previously downloaded the package you can add the project by importing the ```Fluid Frenzy.unitypackage``` manually.

1. Add the package through *Assets > Import Package > Custom Package*.
2. Select the *.unitypackage* file for Fluid Frenzy. The previously downloaded package is generally stored in: 
    - windows: ```C:\Users\USERNAME\AppData\Roaming\Unity\Asset Store-5.x\Frenzy Byte\Shaders``` where USERNAME windows account user name.
    - macos: ```~/Library/Unity/Asset Store-5.x/Frenzy Byte/Shaders```
    - linux: ```~/.local/share/unity3d/Asset Store-5.x/Frenzy Byte/Shaders```
3. This will add the package to the ```Package Manager```.
4. The core package should now be imported. If you want to import the sample scenes please follow the steps [here](#samples).

<div style="page-break-after: always;"></div>

<a name="samples"></a>
## 3. Samples

**Important Info! To prevent project bloat the samples are not imported into your Assets folder by default. Follow the instructions below to import them.**

Fluid Frenzy contains five sample scenes to showcase the functionality and help with understanding how to work with the fluid simulation. You can import the samples using the *Package Manager*. 

<a name="samples-import"></a>
### Importing Samples

1. Open the ```Package Manager```.
<br>![Package Manager Open](images/packagemanager_open.png)<br>
2. Select ```In Project```.
3. Select ```Fluid Frenzy``` in the list under **```Packages - Frenzy Byte```**.
4. Go to the ```Samples``` tab.
5. Click the ```Import``` button.
<br>![Package Manager Import Scenes](images/packagemanager_importscenes.png)<br>

<a name="samples-pipelines"></a>
### Universal Render Pipeline

All samples withing the package are designed for the Built-in Render Pipeline but are functional with all Render Pipelines. 
When opening the samples with the Universal or High-Definition Render Pipeline active the sample materials are automatically upgraded when opening the sample scene.

<a name="samples-running"></a>
### Running Samples

To run the samples, open any of the scenes in the ```Assets/Samples/Fluid Frenzy/1.0.7/Samples``` folder and click play. Scenes can be loaded at run-time in the **Scenes** tab in the UI. There are several options in the UI *Input Tab* to select from. Control the fluid input type, fluid rigid body spawning, boat driving and "FlyCam". 

![Samples UI](images/samples_ui.png)

*Note: The samples optionally use the [Unity Post-Processing package](https://docs.unity3d.com/Packages/com.unity.postprocessing@3.4/manual/Installation.html) for higher-quality visuals. It will be automatically enabled if the Post-Processing package is imported into the project.*  

<a name="samples-controls"></a>
### Controls

- F1 - select the *Fly Cam* to fly around the scene using the *'WASD'* keys and mouse.
- F2 - select the *Offset Cam* which follows around the *Player Boat*.
- F3 - select the *Third Person Cam* which follows around the *Player Boat*.
- F4 - select the *Smooth Third Person Cam* which follows around the *Player Boat*.
- F5 - select the *Orbit Cam* which orbits around the *Player Boat* and can be controlled with the mouse.
- F6 - enables the *RTS Cam* which can be used to pan over the scene using the *'WASD'* keys.
- 1-5 - select the simulation input mode depending on the scene loaded. 1 Is always water.
- 'WASD' - controls the *Fly Cam*, *RTS Cam*, and the *Player Boat*, allowing you to move forward.
- Arrows - rotates the *Fly Cam* and *RTS Cam*.
- Mouse Left - when held rotates *Fly Cam* and *RTS Cam* when moving the mouse.
- Mouse Right - when held adds the selected fluid/terrain to the simulation at the mouse location.

<a name="samples-river"></a>
### River

![River Sample](images/sample_river.png)

The River sample shows the use of [Fluid Modifier Volume](#fluid-modifier-volume) adding water from multiple sources to create three river branches. The camera starts at the end of one of these branches with a boat that can be driven across the scene. Water flows out of the scene due to the *Open Borders* functionality of the fluid simulation to prevent flooding of the scene. This scene makes use of the Unity Terrain so modifying the terrain in realtime- is not possible.

<div style="page-break-after: always;"></div>

<a name="samples-grandcanyon"></a>
### Grand Canyon

![Grand Canyon Sample](images/sample_grandcanyon.png)

The Grand Canyon sample shows the use of [Fluid Modifier Volume](#fluid-modifier-volume) adding water from multiple sources on top of the canyon filling the canyon below. The camera starts a boat that can be driven across the scene. Water stays in the scene due to the *Open Borders* functionality of the fluid simulation being disabled causing the scene to eventually flood. This scene makes use of the Unity Terrain so modifying the terrain in real-time is not possible.

<a name="samples-watermodifers"></a>
### Water Modifiers

![Water Modifiers Sample](images/sample_watermodifiers.png)

The Water Modifiers sample shows the use of [Fluid Modifier Waves](#fluid-modifier-waves) to create different types of waves, [Fluid Modifier Volume](#fluid-modifier-volume) to create a vortex, and [Fluid Rigidbody](#fluid-rigidbody) showcasing buoyancy and advection of objects. The camera starts overlooking the vortex, you can add water and spawn [Fluid Rigid Bodies](#fluid-rigidbody) using the mouse. 

<a name="samples-volcano"></a>
### Volcano

![Volcano Sample](images/sample_volcano.png)

The Volcano scene showcases that different fluids can be rendered like lava. This scene uses the [Lava Surface](#lava) [Fluid Renderer](#fluid-rendering-components) to create an erupting volcano. This scene makes use of the Unity Terrain so modifying the terrain in real-time is not possible.

<a name="samples-terraform"></a>
### Terraform

![Terraform Sample](images/sample_terraform.png)

The Terraform scene showcases God Game simulation with two types of fluid interacting with each other and erosion of the top sand layer. Water and Lava are automatically added to the scene from different locations and when they touch they turn into rocky terrain and steam. Fluid and Terrain can be added using the mouse input as described in the controls section. This scene makes use of a custom terrain allowing modifications to be made to it in real-time by adding erodible sand, or non-erodible rock and vegetation.

<a name="samples-simpleterraform"></a>
### Simple Terraform

![Terraform Sample](images/sample_terraform.png)

The Simple Terraform scene a minimal version of the terraform simulation, it has a simpler UI so that it's scripts be be easily copied to other scenes.
*Note: The scripts, scene and UI components in this sample are setup with specific type of terrain layers and fluids. If you wish to reuse the scripts make sure your scene is setup the same or modify your layers accordingly

<a name="samples-tiledsimulation"></a>
### Tiled Simulation

Demonstrates multiple simulations that neighbour each other on different **Terrain** tiles interacting with each other. In this sample fluid from each tile can flow into it's neighbouring tile. Allowing the creation of larger and non-square scenes.
More information can be found [here](#8-tiled-simulations-beta) 

<a name="samples-runtimesetup"></a>
### Runtime Setup

Demonstrates how to setup a fluid simulation at runtime. This can be useful for when a game makes use of procedurally generated terrain that does not exist before entering playmode.

<div style="page-break-after: always;"></div>

<a name="setup"></a>
## 4. Setup

Fluid Frenzy is easy and quick to set up ready for use with just a few clicks. To set up a scene to use Fluid Frenzy follow the steps below:
<sub>*Note that Fluid Frenzy has two Fluid Simulation methods called **Flux** and **Flow** and the is the users choice which version they wish to use.</sub>
<a name="setup-water-simulation"></a>
### Water Simulation

These steps will describe how to set up a fluid simulation that will simulate and render water.

![Water Simulation Setup](images/gameobject_fluidfrenzy_watersimulation.png)

1. *(Optional)* Select the Terrain you want to fluid simulation to interact with.
2. Add a [Fluid Simulation](#fluid-simulation) by clicking the GameObject menu and selecting *`Fluid Frenzy > Flux > Create Water Simulation`* or *`Fluid Frenzy > Flow > Create Water Simulation`*.
3. You should now have a GameObject in your Scene Hierarchy named WaterSimulation with 4 Components:
    - Fluid Simulation
    - Foam Layer
    - Fluid Flow Mapping
    - Water Surface
4. If you followed step 1 go to step 5. The Terrain and its settings have been automatically assigned to the Fluid Simulation Component. If you did not follow step 1 you will have to assign the following fields:
    - Dimension: The size of your simulation/terrain domain.
    - Terrain Type: **Unity Terrain**, **Heightmap**, **Simple Terrain** which specifies the type of terrain you wish to use.
    - Terrain/[Simple Terrain](#terrain)/Heightmap: The object you want the Fluid Simulation to interact with.
5. Fluid settings, assets, and materials are automatically created in the folder of your scene. You can tweak these values to your liking.
6. Add a [Fluid Modifier Volume](#fluid-modifier-volume) by clicking the GameObject menu and selecting *`Fluid Frenzy > Fluid Source`*.
7. Setup the new Fluid Modifier by placing it in the desired location in the scene and setting up the settings in the Inspector

You now have a functional Fluid Simulation using Fluid Frenzy. Hit Play and see your Terrain being flooded by water!

<a name="setup-terraform-simulation"></a>
### Terraform Simulation

![Terraform Simulation Setup](images/gameobject_fluidfrenzy_terraform.png)

These steps will describe how to set up a fluid simulation that will simulate god game-like terraforming. The simulation supports fluids of water and lava, erosion and fluid mixing to turn water and lava into rock. In the current version of **Fluid Frenzy** terraforming only works the [Terraform Terrain](#terraform-terrain).
1. Add a [Terraform Terrain](#terraform-terrain) to your scene by clicking the GameObject menu and selecting *`Fluid Frenzy > Terraform Terrain`*.
2. Set up your [Terraform Terrain](#terraform-terrain) by assigning all required settings.
2. Set up the newly created [Terraform Terrain](#terraform-terrain) to your liking.
3. Select your [Terraform Terrain](#terraform-terrain) and add a Terraform Simulation by clicking *`Fluid Frenzy > Flux > Terraform Simulation`* or *`Fluid Frenzy > Flow > Terraform Simulation`*.
5. Fluid settings, assets, and materials are automatically created in the folder of your scene. You can tweak these values to your liking.
6. Add a [Fluid Modifier Volume](#fluid-modifier-volume) by clicking the GameObject menu and selecting *`Fluid Frenzy > Fluid Source`*.
7. Set up the new Fluid Modifier by placing it in the desired location in the scene and setting up the settings in the Inspector. You can change the layer to control which fluid the modifier should add to. Layer 1 is Water while Layer 2 is Lava.

You now have a functional Terraform Simulation using Fluid Frenzy. Hit Play and see your Terrain being filled with water and lava!

<a name="setup-simulation-regions"></a>
### Simulation Regions
As of version 1.2.1 a simulation does not need to match the exact size of the **Unity Terrain** and can be smaller to cover only a select region by setting a smaller **Dimension** and moving the simulation to the desired location.

The simulation can also be non-square by setting the **Number Of Cells** of the [Fluid Simulation Settings](#flux-fluid-simulation-settings) to a non-square size. 
It is recommended to set the **Dimension Mode** to *CellSize* and scale the **dimensions** of the fluid simulation using **World Space Cell Size** of the [Fluid Simulation](#fluid-simulation). This will help the simulation run at a constant speed in both directions as it will maintain the correct aspect ratio. 

<sub> Note: Mixing square and non-square dimensions and **Number Of Cells** 
is possible but not recommended as the aspect ratio correction code might not match at all configurations.</sub>

<sub> Note: Non square simulation regions are currently only officially supported on the **Unity Terrain** mode of the fluid simulation, support for other modes is not guaranteed but will be added in the future.</sub>

<a name="setup-urp"></a>
### Universal Render Pipeline

Fluid Frenzy supports seamless integrating with Unity's [Universal Render Pipeline](https://unity.com/srp/universal-render-pipeline).
Almost all simulation and rendering components are interchangeable between Built-in and URP without having to assign new shaders or materials.
The following features require configuration changes of the [Universal Render Pipeline Asset](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/universalrp-asset.html).

- #### Screenspace Refraction
    When **Screenspace Refraction** is enabled on the FluidFrenzy/Water shader/material URP requires the following setting to be enabled:
    ![URP Opaque Texture](images/urp_opaque_texture.png)

<a name="setup-hdrp"></a>
### High-Definition Render Pipeline

Fluid Frenzy support for HDRP requires different shaders on most materials. This is due to Unity recommending the use of ShaderGraph to create custom shaders for future compatibility with newer features. The one exception for this is the **FluidFrenzy/Water** shader, which is interchangeable with URP and Built-in. The table below will show which shader to use for which rendering feature.

| Feature                   | Built-in                                  | Universal Render Pipeline (URP)           | High Definition Render Pipeline (HDRP)         |
|---------------------------|-------------------------------------------|-------------------------------------------|------------------------------------------------|
| WaterSurface              | FluidFrenzy/Water                         | FluidFrenzy/Water                         | FluidFrenzy/Water                              |
| WaterSurfaceHDRP          | N/A                                       | N/A                                       | FluidFrenzy/HDRP/WaterSurfaceHDRP              |
| LavaSurface               | FluidFrenzy/Lava                          | FluidFrenzy/Lava                          | FluidFrenzy/HDRP/Lava                          |
| TerraformTerrain          | Fluidfrenzy/TerraformTerrain              | Fluidfrenzy/TerraformTerrain              | FluidFrenzy/HDRP/TerraformTerrain              |
| FluidParticleGenerator    | FluidFrenzy/ProceduralParticle (or Unlit) | FluidFrenzy/ProceduralParticle (or Unlit) | FluidFrenzy/HDRP/ProceduralParticle (or Unlit) |


---

<div style="page-break-after: always;"></div>

<a name="fluid-simulation-components"></a>
## 5. Fluid Simulation Components

These are all the components that control and extend the simulation.

<a name="fluid-simulation"></a>
### Flux/Flow Fluid Simulation

**Flux Fluid Simulation** and **Flow Fluid Simulation** are the core components of Fluid Frenzy. Both simulations handle the full simulation and the components attached to it using a different method. The user can choose which to simulation to use in their scene depending on which is more suitable for their needs. 

**Flux Fluid Simulation** makes use a Flux based [algorithm](https://www.researchgate.net/publication/4295561_Fast_Hydraulic_Erosion_Simulation_and_Visualization_on_GPU) where the inflow/outflow from/to each neighbouring sell is calculated. The outflow field is used to modify the height of the fluid field to create waves and can be converted into a velocity field.

| Pros | Cons |
| ---- | ---- |
| Stable at any height| Higher performance cost. |
| Smoother waves. | Higher VRAM usage. |
| Allows for more velocity solving (vortices). | Decoupled Wave/Velocity causing velocity field and [Flow Mapping](#flowmapping) to lag behind abruptly changing waves. |
| Control waves and flow mapping separately. | |

**Flow Fluid Simulation** makes use of a Velocity based [algorithm](https://github.com/matthias-research/pages/blob/master/publications/hfFluid.pdf) where the fluid simulation calculates a velocity field based on the height of the fluid, which in turn is used to modify the height field to create waves.
Due to the lower cost and simplicity of the fluid simulation multiple iterations can run per frame at the same cost as **Flux Fluid Simulation**, allowing for faster moving fluids while remaining stable.

| Pros | Cons |
| ---- | ---- |
| Lower performance cost. | Reduces velocity on height fluids to remain stable. |
| Lower VRAM usages. | Lower quality velocity field. |
| More control over fluid velocity .| Sharper wave edges |
| Slower moving fluids can have even lower cost. | Less stability on fast moving fluids. |
| Waves and velocity field are coupled making [Flow Mapping](#flowmapping) and waves in sync. | |

![Fluid Simulation](images/fluidsimulation.png)

- **Settings** - a [Fluid Simulation Settings](#flux-fluid-simulation-settings) asset that holds the settings to be used for this Fluid Simulation. 
- **Dimension Mode** - select the mode to be used when calculating/setting the dimension of the simulation
    Options:
    - *Bounds* - Allows the user to set custom bounds size which is used to calculate the **world space cell size** based on the **dimension** and **Number Of Cells**. Use this for square simulations to automatically calculate the correct world space cell size.
    - *CellSize* - Allows the user to set the size of each **Number Of Cells** cell to determine the size of dimension, use this method for none square simulations to automatically get the bounds
- **Dimension** - is the size simulation in *world space*. `dimension.x is width(x)` `dimension.y is depth(z)`. 
- **World Space Cell Size** - the size of each cell of the fluid simulation's buffer (**Number Of Cells**)

- **Iterations** - the number of internal iterations to perform in order to increase the stability of the simulation. Lower **Cell Size Scale** required more iterations. Higher iteration counts but increase the cost of the simulation.

- **Fluid Base Height** - specifies a height that can be used to apply a height offset to the fluid. This can be used to reduce/remove clipping with tessellated terrains.
- **Initial Fluid Height** - specifies the fluid height when the simulation starts. This is a *terrain space* height, meaning that any terrain lower than this height will have fluid up to this height and any terrain higher will have no fluid.
- **Initial Fluid Height Texture** - is a texture mask of the fluid height when the simulation starts. This is a *terrain space* height, meaning that any terrain lower than this height will have fluid up to this height and any terrain higher will have no fluid. When combined with the **Initial Fluid Height** value the maximum for that pixel is taken.
- **Terrain type** - specifies which type of terrain to use as the base ground to flow the fluid simulation over.
    Options:
    - *Unity Terrain* - use a **Terrain** assigned to the **Unity Terrain** field.
    - *Simple Terrain* - use a [Simple Terrain](#simple-terrain) or a [Terraform Terrain](#terraform-terrain) assigned to the **Simple Terrain** field.
    - *Heightmap* - use a **Texture2D** as a heightmap. This feature can be used if you are using a custom terrain system.  
    - *MeshCollider* - use a **MeshCollider** assigned to the **meshCollider** field. This feature can be used if you want to use a mesh as the simulation's base ground.
- **Extension Layers** - fluid simulation extension layers like foam, flow mapping, and terraforming so they are executed within this fluid simulation. Assign any extension fluid layer components that should run with this fluid simulation. 

<div style="page-break-after: always;"></div>

<a name="flux-fluid-simulation-settings"></a>
### Flux Fluid Simulation Settings
[Fluid Simulation Settings](#flux-fluid-simulation-settings) are *Scriptable Object* assets that are assigned to a [Fluid Simulation](#fluid-simulation). It is an asset to make it easier to reuse and modify settings on multiple [Fluid Simulations](#fluid-simulation). To create a [Fluid Simulation Settings](#flux-fluid-simulation-settings) asset click *`Assets > Create > Fluid Frenzy > Simulation Settings`*.

#### Update Mode

![Fluid Simulation Settings](images/fluidsimulationsettings_slice_0_0.png)

- **Run in Fixed Update** - choose between simulating in *Update* or *Fixed Update*. It is recommended to run in *Fixed Update* for better stability, as the delta time will not fluctuate and the simulation will be in sync with Unity's physics. If your game is using a very high or low 'Time.fixedDeltaTime' value, it is advised to simulate in Update. The simulation will always run at a fixed timestep of 60hz to maintain stability, even if your framerate is higher or lower. This means that if you have a higher framerate, eventually there will be a frame where the simulation does not have to run. Conversely, with a lower framerate, the simulation will need to run multiple times per frame to catch up. This is because 2.5D Fluid simulations tend to become unstable with high timesteps.

#### Wave Simulation Settings

![Fluid Simulation Settings](images/fluidsimulationsettings_slice_1_0.png)

These settings control the main part of the simulation, how fast fluids move down the terrain and around obstacles, how fast they dissolve and how high they get in certain regions.

- **Number Of Cells** - controls the resolution of the simulation's grid(2D). It is recommended to use a power of 2 value like 512x512 or 1024x1024. The higher the value the more accurate the simulation is, but increase the cost(frame time and memory) of the simulation. 
- **Cell Size** - adjusts the size of each cell to control how fast the fluid flows, a smaller **Cell Size** means less fluid can exist in the cell resulting in faster flowing fluid.
- **Wave Damping** - adjusts how fast the waves in the fluid simulation should dampen down to no waves.
- **Acceleration** - adjusts the speed of the fluid. A higher value means the fluid will move faster.
- **Open Borders** - determines whether to allow the fluid to leave the simulation. When disabled the fluid will bounce off the borders of the simulation and accumulate over time. 

<sub>* Due to the 2.5D nature of the simulation each cell/pixel represents a world space size: `dimension / Number Of Cells`. This means scaling the number of cells up can cause the fluid to move slower in world space. The simulation tries to automatically scale as best as possible, but can only move so fast before becoming unstable. Therefore at some point making the **Cell Size** lower or **Acceleration** higher will have no effect, if you want your simulation to move faster you will have to reduce the **Number Of Cells**.</sub>

#### Rendering Settings

![Fluid Simulation Settings](images/fluidsimulationsettings_slice_2_0.png)

- **Clip Height** - adjusts the height when a cell is treated as having now fluid. Any fluid cell's height below this value will be treated as no fluid. This is to help reduce clipping issues due to floating point impression.

#### CPU>GPU Readback

![Fluid Simulation Settings](images/fluidsimulationsettings_slice_3_0.png)
The simulation fully runs on the GPU but in some cases, interaction with objects that live in the CPU is desired like floating objects. When enabling this the simulation data for height and velocity will be read back to the CPU asynchronously. The reason the simulation data is readback asynchronously is to prevent stalls and improve performance, this does mean that the CPU data is a few frames behind the GPU simulation.

- **Readback Height & Velocity** - enable the readback of the height and velocity data of simulation which can be used for sampling the height and velocity data in C# to create effects like floating objects.
- **Readback Distance Field** - enable the readback of the distance field to make the simulation generated a distance field of the fluid simulation data. This distance field can be used to find the nearest fluid simulation location. This is useful to handle audio by placing a audio source at the nearest fluid location.
- **Distance Field Downsample** - downsample the distance field to a lower resolution to decrease the cost of generating the distance field. Increasing the number of downsamples will reduce the accuracy of distance field.
- **Distance Field Iterations** - set the number of iterations to perform to generate the distance field. lowering this number will increase performance but reduce accuracy of the distance field. Larger the distance fields, require more iterations.

- **Time Slicing** - to improve the performance further time slicing of the *readback* can be enabled. The selected value means how many *readbacks* will need to be done to get the full simulation back to the CPU. The higher this number, the less expensive the *readback* becomes but the longer it takes before the simulation is fully read back. Time slicing happens from top to bottom of the simulation, meaning the 100/N% in the height will be read back. Only one *readback* per simulation is performed at the same time so the next timeslice section will not start until the previous one is finished.

#### Velocity Field Settings

These settings control the behavior of the Velocity Field. The Velocity Field is a 2D texture used for effects like flow mapping, foam advection, erosion, and sediment advection of eroded materials. It is generated from inputs from outputs generated by the Wave Simulation.

![Fluid Simulation Settings](images/fluidsimulationsettings_slice_4_0.png)

- **Velocity Texture Size** - controls the resolution of the Velocity Field
- **Padding Percentage** - the amount of padding borders the velocity flow map. This is used for tiled simulations which are currently disabled. It is recommended to keep this at 0 if you do not use tiling.
- **Velocity Scale** - the amount of the simulation's velocity should be written to the velocity map texture. Higher values mean faster appearing acceleration and flowing fluids. The fluid simulation generated an outflow map for every frame. This outflow turned into a 2D velocity field. The **Velocity Scale** controls how much of this velocity is applied to the final velocity field texture.
- **Velocity Max** - clamps the velocity field to a maximum amount.
- **Advection Scale** - scales the distance the velocity [advects](https://en.wikipedia.org/wiki/Advection)/moves itself and other maps like the **Foam Layer**. The larger this value is the further parts of the fluid simulation like foam, dynamic flow mapping and the velocity itself moves.
- **Additive Velocity** - controls of the current calculated velocity should be added(*enabled*) to the previous velocity or overwritten(*disabled*). 
    - **Enabled**: Accumulates velocity the from the current frame onto the previous frame's velocity. This causes effects like swirls and pressure buildup to create foam. 
    - **Disable**: The velocity field will contain the velocity calculate based on on the fluid's movement on that frame.
- **Velocity Damping** - scales down the velocity of each frame to slow down the velocity when no velocity gets added anymore. Higher values dampen the velocity faster.
- **Pressure** - scales the compressibility of the fluid's velocity. This means it influences/pushes out to neighboring cells more the higher you set this value. Tweaking this value increases/decreases the size of swirls as well as the size of the pressure field when fluid flows into obstacles.

#### Second Layer Settings

A fluid second layer can be enabled within the [Fluid Simulation](#fluid-simulation) to simulate an extra type of fluid. There is a slight decrease in performance and an increase in VRAM usage but it is more performant than adding a separate [Fluid Simulation](#fluid-simulation). By default, this is disabled except for the Terraform Simulation option where the second layer is used for lava. The settings for this are overrides for the settings of the main layer.

![Fluid Simulation Settings](images/fluidsimulationsettings_slice_5_0.png)

- **Second Layer** - enable or disable the second layer.
- **Cell Size** - adjusts the second layer's size of each cell to control how fast the fluid flows, a smaller **Cell Size** means less fluid can exist in the cell resulting in faster flowing fluid.
- **Wave Damping** - adjusts how fast the second layer's waves in the fluid simulation should dampen down to no waves.
- **Acceleration** - adjusts the speed of the fluid's second layer. A higher value means the fluid will move faster.
- **Velocity Scale** - the amount velocity of the FluxFluidSimulation's second layer should be written to the velocity map texture. Higher values mean faster appearing acceleration and flowing fluids. The fluid simulation generated an outflow map for every frame. This outflow turned into a 2D velocity field. The velocityScale controls how much of this velocity is applied to the final velocity field texture.
- **Use Custom Viscosity** - Enables/Disables a custom viscosity control for the second layer to allow the fluid to flow slower on slopes as well as stack up to a height before flowing.
- **Viscosity** - scales the speed of the second layer's fluid flow, the velocity generated in the velocity field will be the same, but the fluid will leave the cells at a slower rate. The higher the value the more viscous the fluid gets resulting in a slower flow.
- **Flow Height** - indicates at which height the fluid second layer should start flowing on flatter surfaces. Fluids like lava have a height thickness to them as they flow, setting this value to a higher value will simulate that effect. There will always be some flow eventually if there is no more fluid left to stack up.


<div style="page-break-after: always;"></div>

<a name="flow-fluid-simulation-settings"></a>
### Flow Fluid Simulation Settings
[Fluid Simulation Settings](#flow-fluid-simulation-settings) are *Scriptable Object* assets that are assigned to a [Fluid Simulation](#fluid-simulation). It is an asset to make it easier to reuse and modify settings on multiple [Fluid Simulations](#fluid-simulation). To create a [Fluid Simulation Settings](#flow-fluid-simulation-settings) asset click *`Assets > Create > Fluid Frenzy > Simulation Settings`*.

#### Update Mode

![Fluid Simulation Settings](images/flow_fluidsimulationsettings_slice_0_0.png)

- **Run in Fixed Update** - choose between simulating in *Update* or *Fixed Update*. It is recommended to run in *Fixed Update* for better stability, as the delta time will not fluctuate and the simulation will be in sync with Unity's physics. If your game is using a very high or low 'Time.fixedDeltaTime' value, it is advised to simulate in Update. The simulation will always run at a fixed timestep of 60hz to maintain stability, even if your framerate is higher or lower. This means that if you have a higher framerate, eventually there will be a frame where the simulation does not have to run. Conversely, with a lower framerate, the simulation will need to run multiple times per frame to catch up. This is because 2.5D Fluid simulations tend to become unstable with high timesteps.

#### Wave Simulation Settings

![Fluid Simulation Settings](images/flow_fluidsimulationsettings_slice_1_0.png)

These settings control the main part of the simulation, how fast fluids move down the terrain and around obstacles, how fast they dissolve and how high they get in certain regions.

- **Number Of Cells** - controls the resolution of the simulation's grid(2D). It is recommended to use a power of 2 value like 512x512 or 1024x1024. The higher the value the more accurate the simulation is, but increase the cost(frame time and memory) of the simulation. 
- **Cell Size Scale** - adjusts the size of each cell to control how fast the fluid flows, a smaller **Cell Size Scale** means less fluid can exist in the cell resulting in faster flowing fluid.
- **Wave Damping** - adjusts how fast the waves in the fluid simulation should dampen down to no waves.
- **Acceleration** - adjusts the speed of the fluid. A higher value means the fluid will move faster.
- **Acceleration Max** - clamps the acceleration of the fluid to a maximum value. Limiting the acceleration helps create different fluid behavior and improves simulation stability by slowing down the fluid.
- **Velocity Max** - clamps the velocity of the fluid to a maximum value. Limiting the velocity helps create different fluid behavior and improves simulation stability by slowing down the fluid.
- **Open Borders** - determines whether to allow the fluid to leave the simulation. When disabled the fluid will bounce off the borders of the simulation and accumulate over time. 

<sub>* Due to the 2.5D nature of the simulation each cell/pixel represents a world space size: `dimension / Number Of Cells`. This means scaling the number of cells up can cause the fluid to move slower in world space. The simulation tries to automatically scale as best as possible, but can only move so fast before becoming unstable. Therefore at some point making the **Cell Size** lower or **Acceleration** higher will have no effect, if you want your simulation to move faster you will have to reduce the **Number Of Cells**.</sub>

![Fluid Simulation Settings](images/flow_fluidsimulationsettings_slice_2_0.png)

#### Overshooting Reduction

- **Overshooting Reduction** - overshooting reduction is a technique used in simulations to mitigate the amplification of wave edges that occur when waves transition from deeper to shallower fluids, preventing spike artifacts in the results. This can come at the cost of mass converservation.
- **Overshooting Edge** - adjusts a threshold that determines the sensitivity to changes in wave height when a wave exits deep fluids and enters shallow fluids.
- **Overshooting Scale** - adjusts a scaling factor that adjusts the magnitude of the correction applied to reduce overshooting at detected edges.

#### Rendering Settings

![Fluid Simulation Settings](images/flow_fluidsimulationsettings_slice_3_0.png)

- **Clip Height** - adjusts the height when a cell is treated as having now fluid. Any fluid cell's height below this value will be treated as no fluid. This is to help reduce clipping issues due to floating point impression.

#### CPU>GPU Readback

![Fluid Simulation Settings](images/fluidsimulationsettings_slice_3_0.png)
The simulation fully runs on the GPU but in some cases, interaction with objects that live in the CPU is desired like floating objects. When enabling this the simulation data for height and velocity will be read back to the CPU asynchronously. The reason the simulation data is readback asynchronously is to prevent stalls and improve performance, this does mean that the CPU data is a few frames behind the GPU simulation.

- **Readback Height & Velocity** - enable the readback of the height and velocity data of simulation which can be used for sampling the height and velocity data in C# to create effects like floating objects.
- **Readback Distance Field** - enable the readback of the distance field to make the simulation generated a distance field of the fluid simulation data. This distance field can be used to find the nearest fluid simulation location. This is useful to handle audio by placing a audio source at the nearest fluid location.
- **Distance Field Downsample** - downsample the distance field to a lower resolution to decrease the cost of generating the distance field. Increasing the number of downsamples will reduce the accuracy of distance field.
- **Distance Field Iterations** - set the number of iterations to perform to generate the distance field. lowering this number will increase performance but reduce accuracy of the distance field. Larger the distance fields, require more iterations.

- **Time Slicing** - to improve the performance further time slicing of the *readback* can be enabled. The selected value means how many *readbacks* will need to be done to get the full simulation back to the CPU. The higher this number, the less expensive the *readback* becomes but the longer it takes before the simulation is fully read back. Time slicing happens from top to bottom of the simulation, meaning the 100/N% in the height will be read back. Only one *readback* per simulation is performed at the same time so the next timeslice section will not start until the previous one is finished.

#### Evaporation Settings

![Evaporation Settings](images/evaporation_settings.png)
- **Linear Evaporation** - the amount of fluid removed from the fluid simulation each second. fluid -= linearEvaporation * dt.
- **Exponential Evaporation**- the amount of fluid removed from the fluid simulation based on the amount currently there. Move fluid means a higher amount will be removed. fluid -= fluid * proportionalEvaporation * dt.

#### Second Layer Settings

A fluid second layer can be enabled within the [Fluid Simulation](#fluid-simulation) to simulate an extra type of fluid. There is a slight decrease in performance and an increase in VRAM usage but it is more performant than adding a separate [Fluid Simulation](#fluid-simulation). By default, this is disabled except for the Terraform Simulation option where the second layer is used for lava. The settings for this are overrides for the settings of the main layer.

![Fluid Simulation Settings](images/flow_fluidsimulationsettings_slice_5_0.png)

- **Second Layer** - enable or disable the second layer.
- **Cell Size** - scales the size of each cell to control how fast the fluid flows, a smaller **Cell Size** means less fluid can exist in the cell resulting in faster flowing fluid.
- **Wave Damping** - controls how fast the waves and fluid should dampen down to no waves.
- **Acceleration** - controls the speed of the fluid. A higher value means the fluid will move faster.
- **Acceleration Max** - clamps the acceleration of the second fluid layer to a maximum value. Limiting the acceleration helps create different fluid behavior and improves simulation stability by slowing down the fluid.
- **Velocity Max** - clamps the velocity of the second fluid layer fluid to a maximum value. Limiting the velocity helps create different fluid behavior and improves simulation stability by slowing down the fluid.

___

<a name="foam-layer"></a>
### Foam Layer

**Foam Layer** is an extension layer that can be attached to the Fluid Simulation. It generates a foam map based on the current state of the simulation. There are several inputs from the [Fluid Simulation](#fluid-simulation) that are used to generate this map (Pressure, Y Velocity, and Slope). The influence of each of these inputs can be controlled by the [Foam Layer Settings](#foam-settings).
*Note: This component lives on a GameObject but also needs to be added to the **Layers** list of the [Fluid Simulation](#fluid-simulation).*  

- **Settings** - a [Foam Layer Settings](#foam-settings) asset which holds the settings to be used for this Foam Layer

<a name="foam-settings"></a>
### Foam Layer Settings

**Foam Layer Settings** are *Scriptable Object* assets that are assigned to a [Foam Layer](#foam-layer). It is an asset to make it easier to reuse and modify settings on multiple [Foam Layers](#foam-layer). To create a **Foam Layer Settings** asset click *`Assets > Create > Fluid Frenzy > Foam Layer Settings`*.

![Foam settings](images/foamsettings.png)

#### Foam Render Settings

- **Foam Texture Size** - is the size of the foam mask.

#### Foam Decay Settings

- **Exponential Decay Rate** - adjusts the rate at which foam decays exponentially in each frame; higher foam levels result in faster decay.
- **Linear Decay Rate** - adjusts the amount of foam to be subtracted from the wave foam mask in each frame.

#### Foam Pressure Settings
*This feature is only available for the FluxFluidSimulation.*
- **Pressure Foam** - toggles the use of the FluxFluidSimulation pressure field as the input for generating foam.
- **Pressure Range** - defines the minimum and maximum pressure values required for foam generation. Pressures below the minimum threshold will not contribute to the foam mask, while pressures exceeding the maximum threshold will add foam at the maximum level. Intermediate values are interpolated using [smoothstep](https://en.wikipedia.org/wiki/Smoothstep).
- **Pressure Increase** - adjusts the amount of foam added in each frame when the pressure exceeds the minimum threshold for contributing to the foam mask.

#### Foam Wave Settings
- **Wave Foam** - toggles the use of the FluidSimulation wave height and angle as the input for generating foam.
- **Angle Range** - defines the minimum and maximum wave angles required for contribution to the foam mask. Angles below the minimum do not add foam, while angles above the maximum contribute the maximum foam value. Intermediate values are interpolated using [smoothstep](https://en.wikipedia.org/wiki/Smoothstep).
- **Angle Increase** - adjusts the amount of foam added to the foam mask in each frame when the wave angle exceeds the minimum threshold for contribution.
- **Height Increase** - adjusts the amount of foam added to the foam mask based on the vertical (Y) velocity of the wave.

#### Shallow Foam Settings
- **Shallow Foam** - toggles the option to apply foam based on the velocity/speed in specified shallow locations.
- **Amount** - adjusts the amount of foam added to the foam mask in each frame when the velocity is within the velocity range and fluid depth.
- **Velocity Range** - adjusts the range when there is enough velocity to apply foam and when to apply the maximum amount of foam. Velocity below the minimum threshold will not contribute to the foam mask, while veocity exceeding the maximum threshold will add foam at the maximum amount. Intermediate values are interpolated using [smoothstep](https://en.wikipedia.org/wiki/Smoothstep).		
- **Depth** - adjusts the depth of the fluid in which foam will be added, any fluid higher than this value will not add any foam.

### Turbulence Foam Settings
- **Turbulence Foam** - toggles the foam based on the velocity difference at a location.
- **Amount** - adjusts the amount of foam to apply based on the difference/turbulence in the velocity field. 

___

<a name="flowmapping"></a>
### Fluid Flow Mapping

**Fluid Flow Mapping** is an extension layer that enables and controls [*flow mapping*](https://catlikecoding.com/unity/tutorials/flow/directional-flow/) functionality in the simulation and rendering side of Fluid Frenzy. The layer generates the *flow map* procedurally using the flow of the fluid simulation. The rendering data is automatically passed to the material assigned to the [Fluid Renderer](#fluid-rendering-components). There are several settings to control the visuals of the flow mapping in the layer which can be set in the [Fluid Flow Mapping Settings](#flowmap-settings) asset assigned to this layer.

- **Settings** - a [Fluid Flow Mapping Settings](#flowmap-settings) asset which holds the settings to be used for this Flow Mapping Layer

<a name="flowmap-settings"></a>
### Fluid Flow Mapping Settings

**Fluid Flow Mapping Settings** are *Scriptable Object* assets that are assigned to a [Fluid Flow Mapping](#fluid-flow-mapping). It is an asset to make it easier to reuse and modify settings on multiple [Fluid Flow Mappings](#fluid-flow-mapping). To create a **Flow Mapping Settings** asset click *`Assets > Create > Fluid Frenzy > Flow Mapping Settings`*.

![Flow mapping settings](images/flowmappingsettings.png)

- **Flow Mapping Mode** - choose the method for flow mapping.
Options:
    - *Off* - no flow mapping applied.
    - *Static* - flow mapping is performed directly in the shader by offsetting UV coordinates based on the velocity field.
    - *Dynamic* - flow mapping utilizes a separate buffer to calculate UV offsets. The UVs are advected in a manner similar to the velocity field and foam mask. In this mode, the offset is used to determine the velocity at the advected UV position, allowing for more intricate swirling effects. However, this can result in increased distortion over time.
- **Flow Speed** - adjusts the speed of the flow mapping, higher values mean faster flow, but also more distortion of the UV.
- **Flow Phase Speed** - adjusts the rate at which UVs reset to their original position (0). Increasing this value reduces the distortion caused by fast-flowing fluids. To hide texture popping on reset the texture gets sampled multiple times and weighted depending on the cycle/phase of the flow mapping.

___

<a name="erosion-layer"></a>
### Erosion Layer

**Erosion Layer** is an extension layer that can be attached to the Fluid Simulation. It makes modifications to the terrain based on the current state of the simulation. Erosion strength depends on the settings, fluid height, and fluid velocity. The modifications made by this layer automatically get applied back to the **SimpleTerrain/TerraformTerrain** and [Fluid Simulation](#fluid-simulation). 

The erosion of terrains is simulated by using 2D textures. The higher the velocity in the velocity field, the more of the terrain is removed/eroded from the heightmap into a sediment map. This sediment map gets updated every frame by adding/removing terrain sediment and then advecting it through the map based on the velocity. The sediment in the sediment map will get deposited back to the terrain heightmap in slower-moving fluids.

![Erosion Layer](images/erosionlayer.png)

- **Slippage** - enables/disables erosion caused by slippage of materials. When enabled the top layer of the terrain smooths over time due to erosion.
- **Slope Angle** - adjusts the angle at which the slippage should happen. Any terrain angle higher than this value will smooth due to slippage.
- **Slope Smoothness** - adjusts how smooth the terrain becomes, higher values make the terrain smoother.
- **Hydraulic Erosion** - enables/disables hydraulic erosion caused by fluids flowing over the top layer of the terrain. Faster-flowing fluids erode the terrain faster.
- **Max Sediment** - adjusts the amount of sediment every cell in the sediment map can contain before the erosion stops in this area.
- **Sediment Dissolve Rate** - adjusts the rate at which the terrain will erode. Higher values mean faster erosion, as long as there is room in the sediment map.
- **Sediment Deposit Rate** - adjusts the rate sediment gets deposited back into the terrain when it settles due to slow velocity or when the maximum amount of sediment in the cell is reached.
- **Min Tilt Angle** - adjusts the rate of hydraulic erosion on slopes. Steeper slopes have stronger hydraulic erosion. Changing the **Min Tilt Angle** causes flat surfaces to have erosion at higher rates. 
    - 0 means no erosion on flatter surfaces, 
    - 1 is full erosion on flatter surfaces.
- **Sediment Advection Speed** - adjusts the advection speed of the sediment in the eroded sediment map. Higher values transport the sediment farther through the world before depositing. 
*Note: higher values transport sediment further, but this may cause sediment to be lost as the erosion simulation is not mass conserving. Sediment may reach areas where there is no fluid, or leave the simulation*

<a name="terraform-layer"></a>
### Terraform Layer

The **Terraform Layer** is an extension of the [Erosion Layer](#erosion-layer) which allows 'god game-like' features to mix fluids into terrain rock, emit particles when fluids mix, and change terrain types using the **Terrain Modifier** by modifying the terrain heightmap and splatmap. The current support of this layer is the mixing of water and lava to create terrain, adding different terrain types by writing to the terrain heightmap and splatmap, and based on user input and the spawning of particles when fluids mix. 

Terraforming is done using 2D textures for modifications. When two fluids occupy the same sell they remove a certain amount from the fluid heightmap and place it into the *Modify textures*. The *Modify texture* then deposits the mixed fluids as terrain into the terrain heightmap and splatmap.

![Terraform Layer](images/terraformlayer.png)

- **Fluid Mixing** - enables/disables fluid mixing of multi-layered fluid simulations. When enabled two fluids occupying the same cell will start mixing together. In the case of this simulation mixing of water and lava occurs by turning the fluids into rocky terrain.
- **Mix Rate** - adjusts the rate at which the fluids mix. Higher values mean faster mixing.
- **Mix Scale** - adjusts the amount of terrain to be added when two fluids mix. You can use this value if you want to have more or less terrain added when fluids mix. **Mix Scale** 1 means for every unit of fluid being mixed, the same amount is added to the terrain. Any **Mix Scale** below 1 causes fewer units of terrain to be added, any **Mix Scale** higher than 1 causes more units of terrain to be added.
- **Deposit Rate** - adjusts the rate at which terrain height from mixed fluids is added to the terrain heightmap.
- **Fluid Particles** - defines the behavior and visual control of the particles that spawn when fluids mix. This can be used to spawn steam particles when lava and water touch. You can tweak the color, lifetime, and movement in these settings.
- **Emission Rate** - sets the spawn rate of particles when fluids mix. A lower emission rate means more particles will be spawned more quickly.

<a name="particle-generator"></a>
### Fluid Particle Generator
<sub>**This functionality is subject to future changes.**</sub>

The **Fluid Particle Generator** is a extension layer that uses data from the fluid simulation to generate particles. There are currently two types of particles, 

1. **Splash particles** which are generated at high turbulence and braking waves. These particles inherit the fluid simulation's velocity at spawn and continue the select trajectory until their life time expires
2. **Surface particles** which are generated at high turbulence. These particles are spawned on top of the fluid and advect/move with the fluid simulation's velocity. They can be rendered to a offscreen buffer to be read in the water shader as a foam mask.

#### Splash Particles

![Splash Particles](images/fluidparticlegenerator_splash.png)

- **Breaking Waves** - emit splash particles when the fluid simulation meets the conditions for a breaking wave.
- **Steepness Threshold** - the steepness of the wave's slope required to be to emit a particle
- **Rise Rate Threshold** - the rising rate the wave requires to emit a particle.
- **Wave Length Threshold** - the length a wave needs to be to a emit a particle.
- **Breaking Wave Grid Stagger** - control the amount of frames between the update of each cell. A different cell will within a grid pattern will be selected each frame. This helps reduce the amount of particles being spawned each frame, requiring less particles while still analyzing the whole simulation.

- **Turbulence Splashes** - emit splashes where the fluid is more turbulent (diverging neighbouring velocities).
- **Splash Turbulence Threshold** - the amount of turbulence required before a splash particle spawns.
- **Turbulence Splash Grid Stagger** - control the amount of frames between the update of each cell. A different cell will within a grid pattern will be selected each frame. This helps reduce the amount of particles being spawned each frame, requiring less particles while still analyzing the whole simulation.

- **Layer** - the culling layer this particle system will be on, this can used for drawing the particles only to a specific camera.
- **Material** - the material use when rendering the particles. This material requires the shader ProceduralParticle or ProceduralParticleUnlit.
- **Max Particles** - The amount of particles to be allocated and can be active at one time. Increasing this number allows for more particles, but decreases performance.
- **Particle Properties** - the properties of the emitted particles. Control the color, velocity, acceleration and life range of the particles.

#### Surface Particles

![Surface Particles](images/fluidparticlegenerator_surface.png)

- **Turbulence Surface** - Emit particles in turbulent fluids, these particles are advected by the fluid simulation's velocity field.
- **Surface Turbulence Threshold** - The amount of turbulence required before a surface particle spawns. 
- **Surface Grid Stagger** - Control the amount of frames between the update of each cell. A different cell will within a grid pattern will be selected each frame. This helps reduce the amount of particles being spawned each frame, requiring less particles while still analyzing the whole simulation.
- **Render Offscreen** - Render the surface particles to a offscreen buffer to be in the Water shader when this is enabled on the material.

- **Layer** - the culling layer this particle system will be on, this can used for drawing the particles only to a specific camera.
- **Material** - the material use when rendering the particles. This material requires the shader ProceduralParticle or ProceduralParticleUnlit.
- **Max Particles** - The amount of particles to be allocated and can be active at one time. Increasing this number allows for more particles, but decreases performance.
- **Particle Properties** - the properties of the emitted particles. Control the color, velocity, acceleration and life range of the particles.

<a name="fluid-rigidbody"></a>
### Fluid RigidBody

![Fluid Rigid Body](images/fluidrigidbody.png)

The **Fluid RigidBody** component enables two-way physics interaction between a GameObject and a `FluidSimulation`. It allows the object's `Rigidbody` to be affected by fluid forces (like buoyancy and drag) and for the object itself to displace the fluid, creating splashes and wakes. This component makes use of compute shaders and therefore does not work in WebGL.

This component requires a `Rigidbody` and a `Collider` (`MeshCollider`, `SphereCollider`, `BoxCollider`, or `CapsuleCollider`) to be present on the same GameObject.

#### Global Physics Settings

-   **Fluid Density** - A global multiplier to calibrate the fluid's density against your project's existing physics scale.

    If you find that objects with high `Rigidbody.mass` values (e.g., a vehicle with a mass of 1500) sink when they should be floating, it is likely because the default fluid density is too low for your project's scale.

    You should adjust `Fluid Density` to match the general magnitude of mass used by your game's Rigidbodies. A good starting point is to set this value to be similar to the mass of an average-sized object that you expect to float.

#### Solid Influence (Solid -> Fluid)

This section controls how this object affects and displaces the fluid simulation.

-   **Apply Fluid Displacement** - A toggle for the solid-to-fluid interaction. If enabled, this object will create splashes and wakes in the water.

-   **Height Influence** - Controls how strongly the object's volume displaces the water's height. Higher values create larger waves and splashes.

-   **Velocity Influence** - Controls how much of the object's velocity is transferred to the water. Higher values create stronger currents and wakes as the object moves.

-   **Velocity Scale** - An overall artistic multiplier for the object's "splashiness." It scales the final height and velocity displacement forces, allowing you to easily exaggerate or dampen the effect.

-   **Subdivision Area Threshold** - (MeshColliders Only) The area threshold used to recursively subdivide the mesh for the displacement effect. Smaller values increase the triangle count, leading to more accurate and detailed splashes at a higher performance cost.

#### Fluid Response (Fluid -> Solid)

This section controls how the fluid simulation applies forces to this object's `Rigidbody`.

-   **Enable Buoyancy & Forces (applyFluidForcesToRigibody)** - A toggle for the fluid-to-solid interaction. If enabled, the fluid will apply buoyancy, drag, and lift forces to this object.

-   **Center of Mass Offset** - The most important setting for controlling stability. By default, a Rigidbody is often "top-heavy" and can easily tip over in turns or rough water. This property allows you to manually lower the center of mass, making the object "bottom-heavy" and much more stable, similar to the keel on a real boat. 
Lower the Y-value to increase stability. A good starting point is between -0.5 and -2.0.

-   **Drag Coefficient** - Controls the resistance the object experiences when moving through the fluid. Higher values will make the object feel like it's moving through a thicker substance, like mud or honey.

-   **Lift Coefficient** - Controls the force generated perpendicular to the direction of fluid flow. This models how a surface can act like a hydrofoil (creating upward force) or a spoiler (creating downward force).

-   **Effective Area Weight** - Blends between using the full surface area (0) and only the area projected against the flow (1) for drag/lift calculations. A value of 1 makes the object's orientation highly sensitive to the flow direction.

-   **Sampling Group Size** - The size of the grid cells used to group the object's surface points for optimization. The fluid simulation is sampled only once per group, instead of once for every triangle or point. Smaller values increase the accuracy of the interaction at a potential performance cost, while larger values increase performance. A good starting value roughly matches the cell size of your fluid simulation.

#### Primitive Collider Settings

These settings control the density of sample points generated for procedural colliders. They are only visible in the Inspector if the corresponding `Collider` component is attached to the GameObject.

-   **Sphere Sample Count** - The total number of sample points to generate on the surface of a `SphereCollider`.

-   **Box Face Sample Count** - The number of sample points to generate along *each axis* of a `BoxCollider`'s face. A value of 8 will create an 8x8 grid of points on each of the 6 faces.

-   **Capsule Sample Count** - The total number of sample points to generate on the surface of a `CapsuleCollider`, distributed proportionally across its body and caps.

<a name="fluid-rigidbody-lite"></a>
### Fluid RigidBody Lite

**Fluid RigidBody Lite** is a component that can be applied to a GameObject to interact with the fluid simulation. It supports physics features like buoyancy, advection and creating waves. To simulate these effects **CPU Height Read** needs to be enabled.

![Fluid Rigidbody Lite](images/fluidrigidbody_lite.png)

#### Waves

- **Create Waves** - enables the object to interact with the fluid simulation by creating waves in the direction the object is moving.
- **Wave Radius** - adjusts the size of the wave.
- **Wave Strength** - adjusts the height of the wave.
- **Wave Falloff** - adjusts the falloff curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. Use this to create sharper/flatter wave/vortex shapes. Higher values mean a faster falloff.

#### Splashes
- **Create Splashes** - enables the object to interact with the fluid simulation by creating splashes when falling into the fluid.
- **Splash Force** - adjusts the force applied to the fluid simulation when the object lands in the fluid. Faster falling objects create bigger splashes.
- **Splash Radius** - adjusts the size of the splash.
- **Splash Time** - adjusts the time of the splash force being applied while surface contact is being made.
- **Splash Particles** - a list of ParticleSystems and overrides that will be spawned when the rigid body makes contacts with the fluid.
    - **System** - [ParticleSystem](https://docs.unity3d.com/ScriptReference/ParticleSystem.html) to be emitted when the [Rigidbody](https://docs.unity3d.com/6000.1/Documentation/Manual/class-Rigidbody.html) hits the fluid.
    - **Override Splash Particles** - Determines if the particle system's start velocity and emission are to be overwritten based on the Rigidbody's impact speed with the fluid.
    - **Splash Emission Rate** - Particle system emission rate when the rigidbody hits the fluid.
    - **Splash Particle Speed Scale** - Adjusts the start speed of the particles.

#### Physics

- **Advection Speed** - adjusts the influence the fluid simulation's velocity field has on the object. Higher values will move the object through the fluid at faster speeds.
- **Drag** - adjusts the amount of linear drag that is applied when the object is in contact with the fluid.
- **Angular Drag** - adjusts the amount of angular/rotational drag that is applied when the object is in contact with the fluid.
- **Buoyancy** - adjusts the buoyancy of the object. Higher values will make the object pushed up by the fluid more, causing it to float. Lower values will make objects float less, or even sink.

<a name="fluid-simulation-obstacle"></a>
### Fluid Simulation Obstacle
**Fluid Simulation Obstacle** is a component that can be added to any object to draw a **Renderer** or a procedural shape into the fluid simulation's heightmap automatically
The fluid will flow around or over this obstacle but cannot flow under it so it is advised to use this on those that are mainly round and do not create a convex shape with the terrain. 

![alt text](images/fluidsimulationobstacle.png)

- **Mode** - select the rendering mode to use for this obstacles
    Options:
    - *Renderer* - automatically grab the attached *Renderer* component from the gameobject.
    - *Shape* - render a procedural shape based on the chosen size.
- **Shape** - the shape of the procedural object.
- **Radius** - the radius of the sphere/cylinder.
- **Length** - the length of the cylinder.
- **Size** - the size of the box.

<a name="fluid-simulation-event"></a>
### Fluid Event Trigger
**FluidEventTrigger** is a component that can be used to see if and when a object is in a region with fluid The most dominant/highest fluid will be reported. 

![alt text](images/fluid_trigger_event.png)

- **onFluidEnter** - the event that will be triggered when fluid enters the trigger.
- **onFluidExit** - the event that will be triggered when fluid has left the trigger.
- **fluidLayer** - the current fluid layer at the location of this trigger.
- **fluidHeight** - the height of the fluid at the location of this trigger.
- **isInFluid** - is the trigger in fluid or not.

Adding the following functions to a script allows the them to be registered to the **OnFluidEnter** and **OnFluidExit** event as shown in the image above.
```c#
public void OnFluidEnter(FluidFrenzy.FluidEventTrigger evt)
{
    Debug.LogFormat("Fluid Layer {0} entered trigger {1} ", evt.name, evt.fluidLayer);
}
public void OnFluidExit(FluidFrenzy.FluidEventTrigger evt)
{
    Debug.LogFormat("Fluid Layer {0} exit trigger {1} ", evt.name, evt.fluidLayer);
}
```

---

<div style="page-break-after: always;"></div>

<a name="fluid-rendering-components"></a>
## 6. Fluid Rendering Components

The **FluidRenderer** component is responsible for rendering the Fluid Simulation. This component is in charge of creating and rendering the necessary meshes and materials needed for displaying the assigned Fluid Simulation. Users can customize the **FluidRenderer** component to create their own rendering effects, similar to **WaterSurface** and **LavaSurface** renderers.

- **Render Mode** - The method used for rendering the surface.

    - **MeshRenderer**: Uses GameObjects with [MeshRenderer](https://docs.unity3d.com/ScriptReference/MeshRenderer.html) components to draw the surface. The surface is a evenly distributed fixed size grid. The grid can be split up into multiple blocks/objects for better culling. GPU instancing is supported when enabled on the assigned material. 

    - **DrawMesh**: Uses [Graphics.RenderMesh](https://docs.unity3d.com/ScriptReference/Graphics.RenderMesh.html) or [Graphics.RenderMeshInstanced](https://docs.unity3d.com/ScriptReference/Graphics.RenderMeshInstanced.html) to render a height field to each camera, it has the same functionality as the MeshRenderer method except it doesn't create any GameObjects and it is rendered manually and can therefore support GPU Instancing on the water shader.

    - **GPULOD**: Draws the surface using a fully [GPU-Accelerated distance based LOD system](https://www.researchgate.net/publication/331761994_Quadtrees_on_the_GPU) for maximum performance. The surfaces will be drawn with higher detail up close, and lower detail in the distance.
    - **HDRP Water System**: Use the [HDRP Water System](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@14.0/manual/WaterSystem-use.html) by combining the **Fluid Simulation** with the input for the water system. More information can be found [here](#hdrp-water-system).
- **Mesh Resolution** - the amount of vertices the mesh is in each axis. It is best to match **Fluid Simulation Settings -** **Number of Cells**.
- **Mesh Blocks** - the amount of blocks the rendering mesh is to be subdivided in to improve GPU performance by culling parts of the renderer.
- **LOD Resolution** - The resolution of each LOD mesh in the terrain.
- **Traverse Iterations** - The number of iterations the GPULOD Quadtree will run when traversing the Quadtree. Higher iterations resolve the quality of the surface faster, but reduces performance.
- **LOD Levels** - The minimum and maximum LOD levels that can be selected.
- **Fluid Material** - is the material the fluid simulation will be rendered with.
- **Simulation** - is the simulation to be rendered.
- **Flow Mapping** - the **Flow Mapping Layer** component whose rendering data will be used to apply flow mapping to the material.
___

<a name="water"></a>
### Water

<a name="water-surface"></a>
#### Water Surface

![Water Surface](images/watersurface.png)

[Water Surface](#water-surface) is an extension of the [FluidRenderer](#fluid-rendering-components) component that specifically deals with rendering water-related elements of the fluid simulation, such as foam. It accomplishes this by assigning the currently active rendering layers to its assigned material.

- **Foam Layer** - assign a [Foam Layer](#foam-layer) component whose foam mask to apply for foam rendering effects on the water material.

<div style="page-break-after: always;"></div>

<a name="water-shader"></a>
#### Water Shader

**FluidFrenzy/Water** is the shader that is applied to the materials on the [Water Surface](#water-surface) **Fluid Material** field.
There are a lot of material properties available for tweaking to create beautiful-looking water.

##### Lighting

Lighting effect rendering properties

![Water Shader](images/watershader_slice_0_0.png)

- **Specular Intensity** - increase/decrease the specular light brightness of the main directional light.
- **Shadows** - enables/disables if the water receives shadows.

##### Reflection

Water's reflection rendering properties.

![Water Shader](images/watershader_slice_1_0.png)

- **Reflectivity Offset** - offset the reflectiveness of the water surface. Use this if the water should be reflective even when at sharp angles.
- **Planar Reflection** - enables/disables if the water should use planar reflections or just reflection probes.
- **Distortion** - scales the distortion applied to the planar reflections.

##### Absorption

Depth-based control of the water's color and refraction rendering properties. 

![Water Shader](images/watershader_slice_2_0.png)

- **Color** 
    - *RGB* - is the color of the water at the maximum depth.
    - *Alpha* - is the base transparency of the water. Any value below 255 will make your water always transparent regardless of depth.
- **Depth Transparency** - scales how transparent the water is based on the depth. Lower values make the water more transparent.
- **Refraction Mode** - 
    - *Screenspace Tint:* uses screenspace refraction by using GrabPass to sample what is behind the water, using this allows you to use distortion. The water color is interpolated from clear to the selected color depending on the depth. Use this feature if you want a single color
    - *Screenspace Absorb:* uses screenspace refraction by using GrabPass to sample what is behind the water, using this allows you to use distortion. The water color used to multiply the scene color. Use this feature if you want the color gradient to change from blue to clear with different tings like green in between, depending on the depth, similar how the water at a beach tropical beach behaves.
    *URP*: Requires rendering features to be enabled as described [here](#setup-urp).
    - *Alpha:* uses alpha blending to simulate water transparency. 
    - *Opaque:* water is rendered as solid. 
- **Distortion** - scales the distortion of the screenspace refraction when enabled.

##### Subsurface scattering

Subsurface scattering rendering effect properties

![Water Shader](images/watershader_slice_3_0.png)

- **Color** - the color the water will become when a condition for subsurface scattering is met.
- **Intensity** - scales the base intensity of the subsurface scattering.
- **Light Contribution** - scales the contribution of subsurface scattering when the water is facing away from the light.
- **View Contribution** - scales the contribution of subsurface scattering when the water is facing toward the observer.
- **Foam Contribution** - scales the contribution of subsurface scattering when there is foam in the water.
- **Ambient** - scales the base contribution that can be used to always have some subsurface scattering no matter the contribution of the previous parameters.

##### Waves

Render quality improvements by applying detail waves using normal mapping and displacement mapping.

![Water Shader](images/watershader_slice_4_0.png)

- **Normal map** - texture, strength, and tiling options to apply extra detail normals to the water surface. 
- **Vertex Displacement** - applies small displacement waves to the vertices based on the velocity within the velocity field of the fluid simulation.
    - *Tiling* - scales the amount of displacement waves.
    - *Wave Amplitude* - scales the height of the displacement waves.
    - *Wave Speed* - scales the movement speed of the displacement waves.
    - *Wave Length* - scales the size/distance between the displacement waves.
    - *Wave Steepness* - scales the sharpness/smoothness of the displacement waves.
    - *Phase Speed* - scales how fast the waves move up and down.

##### Foam

Foam rendering effect properties.

![Water Shader](images/watershader_slice_5_0.png)

- **Screenspace Particles** - enable the use of the [Offscreen Rendered particles](#particle-generator) as a foam mask.
- **Foam Mode** - select the mode the **Foam Map** foam map is used for rendering.
    - *Albedo:* - use the **Foam Map** and the selected color directly as the albedo color. This method gives soft foam.
    - *Clip:* - use the **Foam Map's** red channel and selected color's alpha channel as a clip value, any value in the **Foam Layers** that is lower than this clip value will not be drawn. The color from the color picker is used as the color of the foam. This method gives foam with hard edges.
    - *Mask:* - use the **Foam Map's** RGB channels as a extra mask to be applied to the **Foam Layer Mask**. Any values between 0 and 0.334 will use the blue channel as a mask, 0.334 and 0.667 will use the green channel as a mask, and 0.667 and 1 will use the red channel as a mask. This mask is then used to blend the foam color onto the water. Use this if you want variation in foam intensity.
- **Foam Map** - a texture(RGB) multiplied by the color picker(RGB) is used as the diffuse color of the foam. The texture(A)  multiplied by the color picker(A) is used as a mask on where to apply the foam.
- **Foam Normal Map** - a texture used to add detail to the PBR lighting of the foam.
- **Tiling** - tiles the **Foam Albedo** and **Foam Normal Map** textures.
- **Offset** - offsets the **Foam Albedo** and **Foam Normal Map** textures.
- **Foam Visibility Range** - sets the minimum and maximum values when the foam becomes visible and reaches its maximum strength. The visibility of the foam is determined by the Foam Layer mask multiplied by the Foam Albedo Alpha. Any values below the minimum result in no foam, while values above the maximum apply the full amount of foam. Interpolation between the minimum and maximum values is done using [smoothstep](https://en.wikipedia.org/wiki/Smoothstep).

##### Rendering

General rendering settings.

![Water Shader](images/watershader_slice_6_0.png)

- **Layer** - which layer from the Fluid Simulation to use.
- **Render Queue** - the rendering order of the material.

<a name="water-planar-reflections"></a>
#### Planar Reflections
The PlanarReflections component can be added to the water to enhance the rendering quality by adding reflections. This is achieved by rendering the scene again flipped around the water plane. 
The PlanarReflections script reads the height of the fluid simulation to try and match the height as best as possible and smooths out the height to prevent quick jittering changes due to small waves.  

![planar_reflections](images/planar_reflections.png)

The following settings can be configured to setup the Planar reflections:

- **Culling Mask** - which layers the planar reflections render
- **Clear Flags** - what to display in empty areas of the planar reflection's view.
- **Resolution** - the quality of the planar reflections
- **Clip Plane** - a offset to apply to the sampled simulation's height.
- **Height Sample Transform** - override the location to use for sampling the height of the simulation.
- **Smooth Position** - smooths the sampling height and position over multiple frames to prevent planar reflections jittering as the fluid simulation updates.

___
<div style="page-break-after: always;"></div>

<a name="lava"></a>
### Lava

<a name="lava-surface"></a>
#### Lava Surface
**LavaSurface** is an extension of the [FluidRenderer](#fluid-rendering-components) component. It is modified to allow the generation of a custom heat LUT through its gradient field. This LUT is assigned to the Lava material to determine the emissive color of lava based on factors like the velocity of the lava.

![Lava Surface](images/lavasurface.png)

- **Generate Heat LUT** - when enabled the **Heat Gradient** configured will override the *Heat LUT* applied to the **Fluid Material** with a *procedurally generated texture*.
- **Heat Gradient** - The gradient that will be used to generate a LUT for sampling the heat of the lava. Cold Lava(Left), Hot Lava(Right).

<a name="lava-shader"></a>
#### Lava Shader

**FluidFrenzy/Lava** is the shader that is applied to the materials on the [Lava Surface](#lava-surface) **Fluid Material** field. The *heat* of the lava is the length of the velocity vector in the velocity field.

![Lava Shader](images/lavashader.png)

- **Heat LUT** - is a gradient texture used to determine the color of the lava emission based on the *heat* of the lava.
- **Heat LUT Scale** - is a scale applied to the *heat* when sampling the **Heat LUT** gradient.
- **Albedo** - is the albedo texture of the lava. This is what cold lava will look like.
- **Smoothness Scale** - is the PBR smoothness of the cold lava surface.
- **Normal Map** - this is the normal map for more detailed lighting applied to the cold lava surface.
- **Emission Map** - is a texture used for the emission color of the lava. The sample of this texture is multiplied by the *heat*. 
- **Emission** - is the intensity of the **Heat LUT** sampled based on the **Emission Map** and *heat*.
- **Noise** - a texture used to eliminate tiling from the lava textures.

___

<a name="particle-shaders"></a>
### Particles
The particles in **Fluid Frenzy** are completely GPU accelerated and therefore require a custom shader to be rendered. Currently there is the selection of two shaders *ProceduralParticle* and *ProceduralParticleUnlit*. Both shaders will render the particles as billboards, however the Unlit version will not do any lighting and is therefore cheaper to render.

![Particle Shader](images/particle_shader.png)

- **Color** - is the albedo color and transparency of the particle.
- **Normal Map** - can be used to add extra lighting details to the *ProceduralParticle* shader.
- **Metallic** - the metalness of the material.
- **Smoothness** - the smoothness of the material.
- **Blend Mode** - select which [blend mode](https://en.wikipedia.org/wiki/Blend_modes) to use for the particles.
- **Alpha Threshold** - alpha below this value will be clipped.
- **Billboard Mode** - select which method to use for rendering the particle billboard.
    - *Camera:* the billboard and world normal will face in the direction of the camera.
    - *Camera Normal Up:* the billboard will face the camera and the normal will face in in the world space up direction. This can be useful to have more uniform lighting from every direction.
    - *Up:* the billboard and normal will both face in the world space up direction.
    - *Normal:* not yet implemented. 

<a name="shadow-grabber"></a>
### Shadows
Both the Water and Lava is rendered after any opaque layers to allow for refraction and to prevent sorting issues. This means that in the Built-in Render pipeline shadows are not automatically sampled due to the transparent nature of the rendering. In order to solve this the user can add he **ShadowGrabber** component to the **Main Directional Light** in the scene. This will assign the shadow buffer to global shader property so that the Water and Lava shader can read it. In order for a material to read it the Shadows property on the Material needs to be set to either *Hard* or *Soft*.

<a name="hdrp-water-system"></a>
### HDRP Water System
Fluid Frenzy has the ability to apply the Fluid Simulation's data to the [HDRP Water System](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@14.0/manual/WaterSystem-use.html). This allows the user to enhance their HDRP scene without sacrificing the quality HDRP provides.

To support this the user will have to enable decal support in their HDRP Quality settings:
![alt text](images/hdrp_settings_decal.png)

The displacement and flowmapping of the Fluid Simulation is applied using the [Water Decal](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.1/manual/water-deform-a-water-surface.html) system, which is automatically created when setting the [Water Surface](#water-surface) to the **HDRP Water System** mode.
The Water Decal system uses signed normalized render buffers to apply the displacement, which requires a amplitude to be applied to the decal. This amplitude is the maximum height the simulation will be able to displace the water surface.

![alt text](images/hdrp_watersurface_settings.png)

- **Target Water Surface** - defines the HDRP Water System to which the simulation is to be applied.
- **Amplitude** - is the maximum amplitude of the Fluid Simulation used to encode/decode the height to/from 0-1 range.
- **Large Current** - is the weight that the Fluid Simulation's velocity should be applied to the Large Current waves of the HDRP Water System. 
- **Ripples** - is the weight that the Fluid Simulation's velocity should be applied to the Rupples of the HDRP Water System. 
___

<a name="terrain"></a>
## 7. Terrain

Fluid Frenzy has the capability to render terrain height maps using a custom terrain system. 
Currently features for terrains are limited but consists of the following:

1. LOD
2. Splatmapping
3. Terraforming
4. Collision

<a name="simple-terrain"></a>
#### Simple Terrain

**Simple Terrain** is a terrain rendering component for fluid simulations that makes use of the [Erosion Layer](#erosion-layer). When the [Erosion Layer](#erosion-layer) makes modifications to the terrain height it is applied directly to the **Simple Terrain** in realtime.

![Simple Terrain](images/simpleterrain.png)

##### **Mesh Rendering**
- **Rendering Mode** - The method used for rendering the surface.

    - **MeshRenderer**: Uses GameObjects with [MeshRenderer](https://docs.unity3d.com/ScriptReference/MeshRenderer.html) components to draw the surface. The surface is a evenly distributed fixed size grid. The grid can be split up into multiple blocks/objects for better culling. GPU instancing is supported when enabled on the assigned material. 

    - **DrawMesh**: Uses [Graphics.RenderMesh](https://docs.unity3d.com/ScriptReference/Graphics.RenderMesh.html) or [Graphics.RenderMeshInstanced](https://docs.unity3d.com/ScriptReference/Graphics.RenderMeshInstanced.html) to render a height field to each camera, it has the same functionality as the MeshRenderer method except it doesn't create any GameObjects and it is rendered manually and can therefore support GPU Instancing on the water shader.

    - **GPULOD**: Draws the surface using a fully [GPU-Accelerated distance based LOD system](https://www.researchgate.net/publication/331761994_Quadtrees_on_the_GPU) for maximum performance. The surfaces will be drawn with higher detail up close, and lower detail in the distance.
- **Mesh Resolution** - the amount of vertices the mesh is in each axis. It is best to match **Fluid Simulation Settings -** **Number of Cells**.
- **Mesh Blocks** - the amount of blocks the rendering mesh is to be subdivided in to improve GPU performance by culling parts of the renderer.
- **LOD Resolution** - The resolution of each LOD mesh in the terrain.
- **Traverse Iterations** - The number of iterations the GPULOD Quadtree will run when traversing the Quadtree. Higher iterations resolve the quality of the surface faster, but reduces performance.
- **LOD Levels** - The minimum and maximum LOD levels that can be selected.
- **Dimension** - determines the width and height of the terrain.

##### **Terrain Settings**
- **Height Scale** - adjusts the overall height of the terrain by applying a multiplier to both the red and green channels of the Source Heightmap.
- **Terrain Material** - is the material the terrain will be rendered with. Currently, only the **Simple Terrain** and **Terraform Terrain** shaders are supported. Custom shaders can be written.
- **Terrain Heightmap** - specifies the heightmap applied to the terrain with the red channel representing base height and the green channel showing erodible layers above it. Using a 16-bit per channel texture is recommended to avoid artifacts like stepping or terracing.
- **Shadow Light** - is used to perform a main shadow culling pass on the GPULOD Terrain to accelerated shadow rendering.

##### **Collision**
- **Create Collider** - toggles the generation of a TerrainCollider to use for physics.
- **Resolution** - the quality of the TerrainCollider grid. Higher resolutions means more accurate physics, at the cost of longer generation times. Internally the grids resolution is resolution+1.
- **Update Realtime** - update the collider in real time every Nth frame to match the collider with the rendered data. Updating the collider requires the GPU terrain data to be read back to the CPU and applied to the TerrainData this can be expensive.
- **Frequency** - update the collider in real time every Nth frame to match the collider with the rendered data. Updating the collider requires the GPU terrain data to be read back to the CPU and applied to the TerrainData, which can be resource-intensive.
- **Timeslice** - splits the update of the heightmap in several segments. Each segment will be rendered on a different frame. A full collider update takes this many frames.

##### **Saving and Loading (BETA)**
<sub>**This functionality is subject to future changes.**</sub>

The state of the terrain can both be saved and loaded back in by using the **SaveTerrain** and **LoadTerrain**. The result can be saved and loaded as a [.exr*](https://openexr.com/en/latest/) or [.png](https://en.wikipedia.org/wiki/PNG). The functionality is also exposed in the editor for testing purposes.

Parameters:
- *directory* - the directory where the file will be saved to/loaded from.
- *filename* - the name of the file to save/load.
- *format* - the format to save/load. Currently only exr and png is supported.


<sub>* Loading .exr files is only available from Unity 6 and onward due to no functionality existing in older versions.</sub>

<a name="terraform-terrain"></a>
#### Terraform Terrain
The **Terraform Terrain** component is an extension of the **Simple Terrain** component. It adds an extra [splat map](https://en.wikipedia.org/wiki/Texture_splatting) that the [Terraform Layer](#terraform-layer) makes modifications to. This splat map is used to represent different terrain layers on the base layer of the terrain. It is rendered by the **FluidFrenzy/TerraformTerrain** shader.

![Terraform Terrain](images/terraformterrain.png)

- **Splatmap** - is applied to the Terraformed terrain as a mask to determine which layer of textures and material properties of the assigned **Terrain Material** to use. The splat map is only applied to the base layer since there is only 1 erodible material.
Each channel in the splatmap corresponds to a layer of the **Terrain Material**.
    - Layer 1: red
    - Layer 2: green
    - Layer 3: blue
    - Layer 4: alpha

<a name="terraform-terrain-shader"></a>
#### Terraform Terrain Shader
The Terraform Terrain Shader handles the rendering of the Terraform Terrain. It has layers with texture slots for rendering the layers of the terrain. The layers 1 to 4 are layers that are rendered based of the non-erodible base layer of the terrain. The height of these layers is controlled by the heightmap's red channel. The heightmap and splatmap(RGBA) can be modified manually or by the **Terraform Terrain Layer** due to fluid mixing. Each layer corresponds to a channel in the splatmap as described above. The **Top/Erosion Layer** has a fixed color layer that cannot have its appearance changed as its visibility and height is controlled by the heightmap's green channel.

![alt text](images/terraformterrain_shader.png)

- **Albedo** - albedo texture and color(multiplier) of the layer
- **Normal Map** - normal map of the layer
- **Mask Map** - metallic(R), occlusion(G), smoothness(A) of the layer.

---

<div style="page-break-after: always;"></div>

<a name="fluid-modifiers"></a>
## 8. Fluid Modifiers

**Fluid Modifiers** are *Components* that can be attached to a *GameObject*. They are used to interact with the simulation in multiple ways, ranging from adding/removing fluids and applying forces. There are several **Fluid Modifier** types each with specific behaviors.

<a name="fluid-modifier-volume"></a>
### Fluid Modifier Volume

**Fluid Modifier Volume** has multiple types that can be used simultaneously. The types are:

![Fluid Modifier Volume](images/fluidsource.png)

<a name="fluid-volume-source"></a>
#### Source

Is used to add/remove fluid from the simulation.
- **Mode** - sets the input mode of the modifier.
    Options:
    - *Circle* - the modifier inputs the fluid in a circular shape.
    - *Box* - the modifier inputs fluid in a rectangular shape.
    - *Texture* - the modifier inputs the fluid from a source texture.
 - **BlendMode** - set the blend mode of the modifier
    Options:
    - *Set:* replaces the current fluid height.
    - *Additive:* adds or removes fluid height.   
    - *Minimum*: prevents the fluid from exceeding this height.
    - *Maximum*: prevents the fluid from going below this height.
- **Dynamic** - enables/disables if the modifier can be moved. When disabled the modifier will write to a static texture at the start of the simulation. This is useful if you have many fluid sources and want to improve your performance.
- **Size** - adjusts the size of the volume in world space.
- **Strength** - adjusts the amount of fluids input by the volume
- **Falloff** - Adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. Use this to create large but more focused fluid sources. A higher value means the source strength falls off faster.
- **Texture** - the texture to use as an input. Only the red channel is used.
- **Layer** - the layer to add the fluids to.

<a name="fluid-volume-flow"></a>
#### Flow

is used to add a force to the velocity field of the simulation. An example of this would be a boat's motor pushing away foam or a whirlpool.

- **Mode** - is the input mode of the modifier.
    Options:
    - *Circle* - the modifier inputs the flow in a direction within a circular shape.
    - *Vortex* - the modifier inputs the flow of a vortex. The flow shape will be circular but has control over the radial flow and the inward flow
    - *Texture* - the modifier inputs the flow direction from a flow map texture.
 - **BlendMode** - set the blend mode of the modifier
    Options:
    - *Set:* replaces the current velocity of the velocity field.
    - *Additive:* adds the flow to the current velocity in the velocity field.
    - *Damping:* reduces the velocity in the velocity field." 
- **Direction** - is the 2D direction that the flow force will be applied in simulation space.
- **Size** - adjusts the size of the flow volume in world space.
- **Strength** adjusts the amount of flow applied to the velocity field. For Vortex mode, this is the inward flow to the center.
- **Falloff** - adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. Use this to create sharper/flatter wave/vortex shapes. Higher values mean a faster falloff.
- **Radial Flow Strength** - adjusts the amount of radial flow applied to the velocity field for vortex mode. Higher values make vortices flow faster.
- **BlendMode** - set the mode used to blend in the velocity to the simulation*Set:* replaces the current flow of the velocity field.
    Options:
    - *Set:* replaces the current flow of the velocity field.
    - *Additive:* adds the flow to the current flow in the velocity field. 
- **Texture** -  flow map texture that writes its red & green channels into the velocity field. This texture is unpacked from 0 to 1 range to -1 to 1 range, so anything below 0.5 will be left/down and anything above will be right/up. For more information see: https://catlikecoding.com/unity/tutorials/flow/texture-distortion/

<a name="fluid-volume-force"></a>
#### Force

Is used to add a displacement force to the simulation. There are several types of forces ranging from waves, splashes and whirlpools. This modifier mainly works on the FluxFluidSimulation, some effects might translate to the FlowFluidSimulation, but will do the same as the **Flow** mode.

- **mode** sets the input mode of the modifier.
    Options:
    - *Circle* - creates a force in a direction within a circular shape. This is useful for creating waves and pushing fluids around.
    - *Vortex* - create a force that moves fluids down with a distance-based falloff, creating a vortex/whirlpool-like shape.
    - *Splash* - creates a splash effect on the fluid surface. Pushes fluids in an outward direction from the center so that the simulation can move it back in, causing a splash effect.
    - *Texture* - creates forces from a texture input. The red channel of this texture will be used as a height displacement. This can be used to create multiple fluid effects in one drawcall.
 - **BlendMode** - set the blend mode of the modifier
    Options:
    - *Additive:* adds or removes forces from the outflow field.
    - *Damping:* reduces the force in the outflow field." 
- **Size** - adjusts the size of the modifier in world space.
- **Direction** - is the 2D direction that the flow force will be applied in simulation space.
- **Strength** - the height of the wave/splash, the depth of the vortex, or the strength to apply the supplied texture.
- **Falloff** - adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. Use this to create sharper/flatter wave/vortex shapes. Higher values mean a faster falloff.
- **Texture** - the texture to use as an input into the outflow texture. Only the red channel is as a height used. 

<a name="fluid-modifier-waves"></a>
### Fluid Modifier Waves

**Fluid Modifier Waves** applies a displacement force to the simulation to replicate waves generated by external forces like wind. 

![Fluid Modifier Waves](images/fluidmodifier_waves.png)

- **Strength** - the amount of force to be applied in regions where waves are being generated.
- **Wave Count** - the number of waves/octaves to generate. Each wave will be a value between the following ranges below.
    - *Wavelength* - the range of possibly sizes for the waves
    - *Direction* - the directions the waves should be traveling in in degrees.
    - *Amplitude* - the amplitude/height of the waves.
    - *Speed* - generate waves based on a noise texture to break up repeating patterns. The height of small noise waves.
= **Noise Amplitude** - noiseAmplitude

<a name="fluid-modifier-pressure"></a>
### Fluid Modifier Pressure

**Fluid Modifier Pressure** applies a displacement force to the simulation based on the pressure generated by the velocity field. Areas of high pressure where fluid pushes against an obstacle like terrain or object will become elevated making the fluid field appear like it is accumulating before spreading around the obstacle. 
*Note: for this modifier to function the simulation needs to use additive velocity mode in the [Fluid Simulation Settings](#flux-fluid-simulation-settings)*.

![Fluid Modifier Pressure](images/fluidmodifier_pressure.png)

- **Pressure Range** - is the range at which the pressure is high enough to start applying forces to the fluid simulation. Any pressure below the minimum value will apply no forces, and anything above the maximum will apply the full strength. Anything in between is interpolated using [smoothstep](https://en.wikipedia.org/wiki/Smoothstep).
- **Strength** - is the amount of force to be applied when there is enough pressure built up in the fluid simulation.

<a name="foam-modifier"></a>
### Foam Modifier

The **Foam Modifier** component adds and removes foam to the **Foam Layer** based on settings and transform of the object. 
![foammodifier](images/foammodifier.png)

- **Strength** - adjusts the amount of foam to add or remove.
- **exponent** - the falloff/shape of the foam added.
- **size** - adjusts the size/area that is covered by the modifier to add foam in that region.

---

<div style="page-break-after: always;"></div>

<a name="interaction-scripting"></a>
## 9. C# Interaction & Scripting
Fluid Frenzy offers several methods to interact with the Fluid Simulation on the C# side. It is recommended to use the functions available in FluidSimulationManager.cs
<br>

#### Adding Fluid
Add Fluid to the active Fluid Simulations in the scene at a using the following functions: 

```c#
AddFluid(Vector3 worldPos, Vector2 size, float amount, float falloff, int layer, float timestep)
```
Adds a amount of fluid in at the specified location and size.
<br>

#### Sampling the simulation.
Sample the height and/or velocity data of all Fluid Simulations using the following functions.


##### Height & Velocity
```c#
GetHeight(Vector3 worldPos, out Vector2 heightData)
GetHeightVelocity(Vector3 worldPos, out Vector2 heightData, out Vector3 velocity)
```
*Samples the height and/or velocity at the specified world space position*
- *heightData.x contains the total height in worldspace, including the height of the underlying terrain.*
- *heightData.y contains depth of the fluid in relation to the underlying terrain.*
- *velocity contains the velocity of the fluid.*
<br>

##### Normals

Sample the world space normal vector of the Fluid Simulation using the following functions.

```c#
bool GetNormal(Vector3 worldPos, out Vector3 normal)
```
*Samples the normal at the specified world space position*
<br>
##### Distance Field

Sample the Fluid Simulation distance field using the following functions:


```c#
GetNeartestFluidLocation2D(Vector3 worldPos, out Vector3 fluidLocation)
```
*Samples the fluid distance field to find the nearest fluid location .
Use this function if you want to sample other Fluid Simulation data at the nearest location, for example the velocity to dim the audio of fluid based on the speed of the fluid*

- *fluidLocation The resulting nearest location to worldPos containing fluid in 2D space. The x and z are the location sampled from the distance field. The y is the worldPos.y*

```c#
GetNeartestFluidLocation3D(Vector3 worldPos, out Vector3 fluidLocation)
```
*Samples the fluid distance field to find the nearest fluid location. Unlike **GetNeartestFluidLocation2D** this returns the location of the fluid including the world space height of the fluid. This can be useful for directly positioning objects like an audio source at that location.*

- *fluidLocation The resulting nearest location to worldPos containing fluid.*

##### Example
This script places a GameObject containing a AudioSource at the nearest fluid contained in the Fluid Simulation relative to the object. This could be attached to a camera of player object.
```c#
public class FluidFinder : MonoBehaviour
{
    public GameObject audioSource;

    void Update()
    {
        FluidFrenzy.FluidSimulationManager.GetNeartestFluidLocation3D(transform.position, out Vector3 location);
        audioSource.transform.position = location;
    }
}
```

---

<div style="page-break-after: always;"></div>

<a name="using-shadergraph"></a>
## 10. Using ShaderGraph

Create your own shaders using ShaderGraph and the Fluid Frenzy ShaderGraph nodes. You can create custom shaders for the **Fluid Simulation**, **Terraform Terrain**, and **Procedural particles**. To get started it is recommended to look at the example shader found at `FluidFrenzy\Runtime\Rendering\Shaders\ShaderGraph\SampleFluidSimple`. This example demonstrates how to sample the fluid simulation's data like the height, depth. velocity, layer, normals and how to apply flowmapping.

#### Fluid Simulation Nodes

| Node                                | Description                                  |
|-------------------------------------|--------------------------------------------------|
| ApplyClipSpaceOffset                | Applies a depth offset to the clipspace position |
| ClampVector2                        | Clamps a Vector2 to a given length |
| ClipFluid                           | Calls hlsl clip to discard any invisible fluid layer's pixels. |
| EvaluateWaterFoamMask               | Evaluate the visibly of the foam based on factors like the selected mode, albedo, and foam mask. |
| FluidClipHeight                     | Shader subgraph for fluid clip height       |
| FluidUV0To1                         | Returns the 0 to 1 UV based of the FluidUV from the SampleSimulationData node. |
| FluidUVGrid                         | Returns the Grid UV based of the FluidUV from the SampleSimulationData node. This UV matches the Unity Terrain height sampling UV. |
| LayerToMask                         | Converts the layer data from the SampleSimulationData to a -1 to 1 mask. |
| SampleFoam                          | Samples the fluid simulation's foam mask.|
| SampleHeightVelocity                | Samples the fluid simulation's height and velocity data. |
| SampleNormal                        | Samples the fluid simulation's surface normal.       |
| SampleSimulationData                | Samples all the fluid simulation data at a provided UV coordinate. |
| SampleSimulationDataFromPositionOS  | Samples all the fluid simulation data at a provided object space position. |
| SampleSimulationDataFromPositionWS  | Samples all the fluid simulation data at a provided world space position. |
| SampleTerrain                       | Samples the terrain height used in the fluid simulation. |
| SampleTex2DFlow                     | Samples the provided texture using the selected flow mapping technique. |
| SampleTex2DFlowDynamic              | Samples the provided texture using the dynamic flow mapping technique. |
| SampleTex2DFlowStatic               | Samples the provided texture using the static flow mapping technique. |
| SampleVelocity                      | Samples the fluid simulation's velocity data. |
| UVToBorderMask                      | Convert the UV into a soft border fading to black on the edges. |
| UVToBorderMaskInverted              | Convert the UV into a soft border fading to white on the edges. |

#### Terraform Terrain Nodes

| Node                                  | Description                                      |
|---------------------------------------|--------------------------------------------------|
| SampleHeightMap                    | Samples the Terraform Terrain Heightmap. |
| SampleLayers                      | Samples and blends all the layers of the Terraform Terrain shader based on the splatmap mask. |

#### Particle Nodes

| Node                                  | Description                                      |
|---------------------------------------|--------------------------------------------------|
| SampleParticleData                    | Samples the particle simulation's graphics buffer to retrieve it's data. |
| SampleParticleVertexData              | Sample the vertex position's of the particle. |
| TransformParticleToBillboard          | Transform the particle and particle vertex data into a billboard. |

---

<div style="page-break-after: always;"></div>

<a name="tiled-simulation"></a>
## 11. Tiled Simulations (Beta)

Tiled Simulations have been made available in Fluid Frenzy in version v1.0.6 as a beta feature if there any bugs, issues or suggestions please report them [here](https://github.com/FrenzyByte/fluidfrenzy/issues). 

![Tiled Simulation Gizmos](images/tiled_simulation_playersettings.png)

When requiring multiple terrains to make up a bigger world, Fluid Frenzy can add a simulation to each of these terrains and connect the simulations together. This feature allows neighbouring simulations to interact with each other, Fluid can flow between simulations freely.

Neighbouring simulations can be added using the scene view gizmos similar to how the Unity Terrain system adds terrain tiles. Pressing the gizmo adds a new [Fluid Simulation](#fluid-simulation) and attempts to automatically copy all settings assigned to the original fluid Simulation to the new simulation and connect up any terrain (if available). 

![Tiled Simulation Gizmos](images/tiled_simulation.png)

Alternatively neighbours can be setup manually by dragging a [Fluid Simulation](#fluid-simulation) in the corresponding *Neighbour* field [Fluid Simulation](#fluid-simulation)  in the inspector.

![Tiled Simulation Inspector](images/tiled_simulation_neighbours.png)

When neighbouring tiles use features like flow/foam mapping they require extra padding to simulate the same as their neighbour for optimal performance. The setting for padding can be found on the [Fluid Simulation Settings](#flux-fluid-simulation-settings). 

![alt text](images/tiled_simulation_padding.png)

The amount of padding required depends on the resolution of the texture and defaults to 0%. The padding can be increased by multiple of two increments.

---

<div style="page-break-after: always;"></div>

<a name="physics-colliders"></a>
## 12. Physics Colliders

Fluid Frenzy has optional support for Unity's physics colliders and raycasting by generating a collider for the **SimpleTerrain/TerraformTerrain** and **FluidSimulation**. 
Since Fluid Frenzy simulates entirely on the GPU the data needs to be read back to the CPU to generate a collider. Both the GPU-readback and generation are expensive operations.
To prevent large stalls the update is performed asynchronously and uses timeslicing over multiple frames. The more timesliced frames the higher the update delay, but the lower the per frame cost.

There are several settings to modify the quality and performance of the collider:

![physics collider](images/physics-collider.png)

- **Create Collider** - toggles the generation of a TerrainCollider to use for physics.
- **Resolution** - the quality of the TerrainCollider grid. Higher resolutions means more accurate physics, at the cost of longer generation times. Internally the grids resolution is resolution+1.
- **Update Realtime** - update the collider in real time every Nth frame to match the collider with the rendered data. Updating the collider requires the GPU terrain data to be read back to the CPU and applied to the TerrainData this can be expensive.
- **Frequency** - update the collider in real time every Nth frame to match the collider with the rendered data. Updating the collider requires the GPU terrain data to be read back to the CPU and applied to the TerrainData, which can be resource-intensive.
- **Timeslice** - splits the update of the heightmap in several segments. Each segment will be rendered on a different frame. A full collider update takes this many frames.

---

<div style="page-break-after: always;"></div>

<a name="simulation-debug-editor"></a>
## 13. Simulation Debugger

Fluid Frenzy allows you to visually debug the fluid simulation buffers in a custom debug editor window. The window can be opened by clicking the ![alt text](images/simulation_debugger_bugbutton.png) button in the Fluid Simulation component or by clicking *Window > Fluid Frenzy > Debugger*.

![alt text](images/simulation_debugger.png)

In this editor you can see information about each of the fluid simulation's in your scene and it's buffers. The editor can be quite resource intensive due to it constantly refreshing, you can disable this by turning off the **Live** button.

---

<div style="page-break-after: always;"></div>

<a name="third-party-support"></a>
## 14. Third-party Support

Fluid Frenzy has support for third-party assets, if you make use of a asset and would like it to work with with Fluid Frenzy submit a feature request and we will investigate integration options.
If you are a Unity Asset Store publisher and wish for Fluid Frenzy to support your asset feel free to contact me!.
Currently Fluid Frenzy supports the following assets:

### Enviro 3 Sky and Weather

Fluid Frenzy has support for [Enviro 3 Sky and Weather](https://assetstore.unity.com/packages/tools/particles-effects/enviro-3-sky-and-weather-236601). 
Support is directly integrated in the Water and Lava shader and will automatically be enabled when the Enviro 3 package is installed in your project.
If it does not work automatically by default you may have to run the following command: *Edit > Fluid Frenzy > Generate External Shader Compatibility*. 

If the asset does not exist in the default location it is installedt to by default Fluid Frenzy will attempt to find the asset and automatically patch the shader headers. See *ExternalCompatibilityGenerate.cs* for more information is this does not work as expected.

![alt text](images/thirdparty_enviro3.png)

### Curved World
Fluid Frenzy has support for [Curved World](https://assetstore.unity.com/packages/vfx/shaders/curved-world-173251).
Support is directly integrated in the water and lava shader the same way as any of the shaders included in the Curved World asset.
If it does not work automatically by default you may have to run the following command: *Edit > Fluid Frenzy > Generate External Shader Compatibility*. 

---

<div style="page-break-after: always;"></div>

<a name="future-updates-roadmap"></a>
## 15. Future Updates & Roadmap

These are some future features that are planned to be supported in Fluid Frenzy.

- **Performance optimizations:** Continuously work on improving the performance of the simulation and rendering to allow for larger and more complex fluid simulations without sacrificing speed.
- **Custom shader support:** Enable developers to create and implement custom shaders for the fluid simulation and rendering, providing more options for visual effects. *Feature added in v1.2.18*
- **Tiled Simulations:** [Beta feature added in v1.0.6](#8-tiled-simulations-beta) Allow neighboring simulations to interact with each other. The purpose of tiled simulations is to create bigger simulation areas where simulations that are too far away can be disabled. 
- **Simulation Regions/Domains:** *Feature added in v1.2.1*
Allow only parts of the terrain to interact with the simulation, creating smaller simulations within a terrain instead of the full terrain being used by automatically grabbing the correct area of the source terrains.
- **HDRP Support:** Beta support for HDRP haas been added in v1.2.8. Shaders for HDRP have been added and a special mode for using it with the [HDRP Water System](#hdrp-water-system)
- **Underwater Rendering:** Enable rendering features like underwater rendering when the player/camera goes below the water.