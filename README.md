# Final-Project-INFR-1350U

Chris Mugford:
- Toon Shading
- Normal & Bump Mapping
- Rim Lighting
- PBR

Owen Miller:
- Toon Shading
- Implementing Scene Objects
- Handling Multiple UVs
- Transparency

Marc Montagnese:
- Toon Shading
- Water
- Glass
- Decal

# Proposal
Link to proposal:
[https://docs.google.com/document/d/1m8I7wIQMOZIZPgxBiW34AmUMOmYRjqXG2g7gvlsrP-0/edit?usp=sharing](url)

# Progression
Explanation:
So far, we've implemented and shipped shaders for water and rim lighting in the build, and have more for toon lighting and PBR in the works.
The water shader is a heavily modified version of that which was demonstrated in one of the first tutorials, accounting for things like very low sine values, adjustable wave heights and slopes, as well as noise scaling and tiling parameters to produce more wave-like movements. For instance, the noise used to determine vertex height has functions for both standard tiling and dynamic scaling (both of which can be changed per-material), giving a greater impression of waves moving with the wind.

<img width="2911" height="1319" alt="image" src="https://github.com/user-attachments/assets/ee0b5cae-b56e-48c7-bd9a-a9da192fb85c" />
Additionally, we do plan to add foam around object edges (or some other Stencil Buffer and/or Z-Buffer related effect), so long as it works well with the low-poly visual style.

As for the rim lighting, we modified the rim color to be HDR, allowing for direct intensity control while leaving the fresnel effect power untouched. This will be especially important for fine-tuning it once we finalize our game project genre, and can be easily extended by, for instance, scaling said color value.

Progression Video:
[https://youtu.be/V-njmRiyM_s](url)

Reflection Document:
[https://docs.google.com/document/d/1yLqOTqad9ZAc6U67J6ddWtjOBF9d4Oyz-1ty_vcrWvc/edit?usp=sharing](url)

# Final Explanations
<div align="justify">
**Lighting**: 

For better control over what lighting features could be toggled, we opted to write a custom lit shader to satisfy our lighting needs while also getting experience in ShaderLab/HLSL. Using the in-class examples as a base, we researched and experimented with various formulas and Unity features to achieve our stylized look, modifying the course implementation for ambient lighting, specular reflections, and shadow casting and receiving. Furthermore, we added support for fog and additional lights that follow said toggles. Specific changes for each can be found below.

**Ambient**:

The course implementation for ambient lighting simply multiplied each fragment’s final color by the sampled spherical harmonics, leading to complete darkness in shadowed areas (which is where it matters most!). After researching additional light shadows, we found that changing the formula to instead add the color sample multiplied by the base albedo yielded the desired look. This resulted in fragments not being hit by light to have some color, and could easily be changed in the Lighting panel in Unity.

**Specular**:

We made a minor adjustment to the specular formula so it considers the light’s color as well as a per-material tint. This tint is also set to be HDR, allowing more artistic flexibility when it comes to reflection intensity, especially paired with the specular exponent parameter (shininess) to control reflection size. We also multiplied the specular output by main and additional light sources’ shadow and distance attenuation values so reflections were less intense/invisible when in shadow or if the light is too far.

**Shadows**:

Still unsure why, but the shadow receiving code in the course slides resulted in shadow circles appearing on surfaces relative to the camera’s position. Researching solutions online demonstrated solutions calculating shadow coordinates in the fragment shader (rather than per-vertex), which worked perfectly with a few adjustments. For instance, manually using the Light struct’s shadow and distance attenuation values was more intuitive and led us into finding functions for calculating distant shadow fade based on the render pipeline settings. It also entailed an excessive amount of trial-and-error, research, and logical reasoning regarding the operations for applying Lambert lighting and shadow information to the fragment cohesively in most scenarios. While Unity’s URP makes combining them very simple (just multiply albedo, N݀݀·L, light color, distance, and shadow factors for each light), calculating only one or the other based on the lighting toggles proved difficult. Particularly additional lights with only shadows enabled, for which we interpolate between each fragment’s shadow attenuation based on its distance to the light source, then multiply it by the final color. This has not been tested extensively and may not even work with overlapping lights should the final color be multiplied by zero. However, it suits the purpose of providing appealing and versatile lighting to our scene.
</div>
<img width="1016" height="784" alt="ShadowIssue_01" src="https://github.com/user-attachments/assets/6f5114fc-066c-4117-9186-d6a26cf7f72e" />
<img width="1149" height="391" alt="ShadowIssue_02" src="https://github.com/user-attachments/assets/cb6352a9-9f2f-4586-aba9-0df289fad012" />

(Examples of shadow-only distance issue in our scene)

<div align="justify">
Throughout this process, we also learned about some helpful shadow caster functions, specifically ApplyShadowBias and ApplyShadowClamping to easily configure light biases and clipping planes in Unity and have them reflected in fragments. These are especially helpful with the terrain and shadows cast onto it due to using a minimal heightmap resolution to aid our low-poly visual style, which has contributed toward issues with shadow acne as it’s not the intended use case.

**Fog**:

Our implementation relies on several Unity functions and shader includes, and follows a standard procedure for applying fog using the Lighting window’s configuration. We found this to be a simple, effective, and well-documented approach to make distant objects appear more natural and provide a better sense of depth to the image output. This was more of a secondary addition rather than a main feature, otherwise we would have at least attempted a custom solution.

**Additional Lights**:

This was particularly difficult to implement due to how obscure and foreign it felt from regular programming. As alluded to in the shadows section, the actual math being calculating lighting and shadows was also difficult to wrap our heads around, but we’re proud of what we were able to accomplish. For reference, our additional light implementation only supports lambert-style illumination, shadows, and specular highlights, which we believe was sufficient for our scene while being a considerable technical feat at this stage.
* Note that our implementation likely only works with Forward rendering

**Terrain**:

After adding the lighting toggles, terrain was the only object that it seemingly could not work for. However, research revealed a viable workaround after a bit of trial-and-error that allowed us to create a custom unlit terrain shader using Shader Graph. While not recommended, setting the terrain shader to be unlit circumvented Unity’s default lighting implementation, but also removed access to useful nodes such as Terrain Texture. Thus, the workaround suggested we create variables with identical names to those used by terrain shaders under the hood which will be populated when rendering. This worked surprisingly well once we found the correct reference names and data types, namely _Control for the splatmap, _DiffuseX for the base texture, _DiffuseRemapScaleX for the color tint and so on, where X represents the terrain layer index. We had already made a custom HLSL lighting function for the grass Shader Graph, so most of the work was from texture sampling and calculating inputs, which we would have needed to do for a lit terrain shader anyway.

<img width="2048" height="996" alt="TerrainShaderGraph" src="https://github.com/user-attachments/assets/93edfd35-628a-48ac-8a06-74bda1b09b4f" />

**Toggles**:

Implementing toggles for various lighting features was fairly straightforward once we understood how toggles are handled in shaders. Our original plan was to create several shader features to easily and efficiently switch between at runtime. By the fifth toggle, however, we quickly identified the scalability problems associated with them, and thus switched to standard toggles. While running around a dozen ‘if’ statements per-fragment is less than ideal, we thought it would be preferred and better practice given we did not know how many toggles were going to be added at the time, which could easily turn into hundreds or thousands of shader variants if left unchecked. We are still unsure whether 256 shader variants would have been more optimal for our purposes instead of computing ~25 million comparisons per frame, but we conceptually understand the pros and cons of both approaches regardless.

**Clouds**:

The clouds in our project use a modified version of an online tutorial (linked in References) demonstrating how to make Genshin Impact-like clouds based on public information of the developer’s workflow. While the effect we came up with is much simpler, we believe it evokes a similar sense of wonder that is not lifelike yet feels realistic and immersive for our game world. They consist of a real-world cloud texture for color and shape, and use basic Lambertian lighting techniques to calculate main light shadows based on a normal map made from noise. We take the absolute value of N⋅L so the effect is visible from the opposite direction, serving as a stylistic choice rather than being physically accurate. The alpha clipping threshold feature for transparent shaders is also being utilized to animate clouds appearing and disappearing at runtime alongside the alpha value itself, which are both determined by particle lifetime (VFX graph) but only ever used by the shader.

It is also important to note that we set cloud particles to render a quad instead of a mesh for ease of use and improved baseline performance. Our decision to make planar clouds locked facing the negative Y-axis was primarily due to concerns regarding how billboard and ‘look at’ particles behave in Unity. We quickly noticed how they appear to rotate on the local Z-axis based on camera rotation, which would be fine if clouds rotated more in the real world. However, even when set to only look at the camera’s position, camera rotation still plays a noticeable role in how it is calculated. While this decision somewhat jeopardizes the lighting aspect of our clouds, we believe the trade-off was worth it for consistent, slow-moving clouds that feel grounded in the game world rather than being blatantly ‘fake’.

<img width="2048" height="935" alt="CloudsShaderGraph" src="https://github.com/user-attachments/assets/6504c966-254b-4b5f-9ee8-55534d50c1ae" />
<img width="1089" height="2048" alt="CloudsVFXGraph" src="https://github.com/user-attachments/assets/418168fd-8e1c-4ea9-b8d4-8a1d708ef83a" />


**Water**:

We are quite pleased with our water shader after weeks of debating visual styles, contemplating and researching techniques, and generally continuing to iterate on it. While time-consuming, the results mostly speak for themselves - it features noise-based ripples, vertex manipulation for wave-like motion, custom normals, distortion, transparency, and even depth-based coloring (depth fade). As shown below, these are achieved from a combination of procedural noise generation with time, color and depth buffer sampling, and even bump mapping via noise. While using realistic normal maps, higher reflection intensity, and color gradient detail would look more lifelike, the intention behind using such primitive sources was to ensure cohesion with the rest of the stylized scene.

<img width="956" height="524" alt="Screenshot 2026-12-04 122315" src="https://github.com/user-attachments/assets/031e56ca-c4d4-4fa5-9b52-d834e714b921" />


**Glass + Decal**:

Surprisingly, our glass shader was one of the longest to make due to evolving opinions, thoughts, and ideas. Unlike the water shader which progressed smoothly, we essentially scrapped one of our glass shaders and started from scratch. This new shader in question was built with decals in mind from its inception as we wanted windows to be partially broken for worldbuilding purposes. While some of its features were not fully utilized in our scene, the shader itself supports varying levels of procedural normal generation and refraction.

<img width="1904" height="908" alt="image" src="https://github.com/user-attachments/assets/4b9be785-8901-404f-ade3-cad4c3061a6b" />


**Outline**:

We have used the hull inversion technique for this due to its simplicity and easy to experiment with. Little did we know it does not look the best with cylinders, which is the only mesh we wanted to use it for. In terms of technical complexity, it is identical to the custom lit shader we made but with an additional pass to extrude vertices for the outline. We also included the ability for outlines to be affected by fog, though this is obviously pretty niche and is not needed in our game (mostly created for fun/practice).


**Transparency**:

Our transparency shader is based on that shown in class, but altered to suit our purpose as a tree LOD. More specifically, we added environmental fog and the ability to receive necessary lighting toggles. Fog was a priority for this shader due to its use as primarily a background element, which fog enhances. One of the main affordances of LODs is their ability to blend in with elements at far distances, thus making it a worthy endeavor despite the small performance cost. In conjunction with Unity’s LOD system, we were able to heavily optimize the rendering load with ease while not compromising noticeable visual fidelity (in theory - we have not consulted the profiler yet, but 86 triangles filled with lit fragments seems an awful lot more than two unlit triangles, especially if we added more detailed meshes).

<img width="1897" height="892" alt="image" src="https://github.com/user-attachments/assets/87765eab-a1c5-4d61-afe0-9f3fe84f7ffb" />


**Grass**:

The grass in our scene uses a custom shader to facilitate specific vertex manipulation on a semi-transparent quad to give the illusion of grass waving in the wind. Like many similar effects, we utilized procedural noise for randomness while maintaining a high degree of control over wind speed and intensity. Additionally, grass color is also fully determined by the shader. We started with the base albedo coloring, which is determined by the vertex position calculated earlier in the pipeline, lerping between two flat colors to suit our low-poly visuals, but added our custom lighting solution later, as well. Doing so used the same custom function as our custom terrain lit shader, allowing grass to support toggleable shadows, Lambertian lighting, additional lights, specular reflections (although they are disabled for stylistic purposes), and more while keeping the desired wind and coloring intact. We did have to make a few adjustments to account for the main lighting contribution, namely how much the N⋅L calculation played a factor in determining illumination, but solved this using basic interpolation blending, which is also customizable on a per-material basis.

<img width="1885" height="892" alt="image" src="https://github.com/user-attachments/assets/cdffa884-8c45-40f3-8b80-89536069c150" />


**Torch Fire**:

There are three primary components to creating the torch effect seen above: ember particles, translucency, and a light source. We had originally intended to create two separate particle types representing the flame and embers individually, but replaced it with a light source for simplicity in terms of both visual aesthetic and implementation (i.e. instead of making/finding textures). Said light also flickers in intensity based on noise through gameplay code as well as real-time shadows which are supported by the custom shaders of surrounding objects. Conversely, the embers and translucency/heat effects were both created with a combination of VFX Graph and Shader Graph. The former essentially raises the particle performance as it runs on the GPU, while we use the latter to enhance these particles. Specifically, the ember shader samples the color buffer at each fragment’s position with a hint of noise so it looks slightly warped. Combine that with an intense red-orange color, a simple oval-like alpha mask, and basic upward gravity movements in VFX Graph, and it begins to look convincing for our visual style. Another benefit comes from easily changing shader variables based on particle state, namely increasing transparency over time to give the impression they are fading out. In a similar vein, we created separate shader and VFX graphs for translucent particles to convey the immense heat being emitted. They function identically to the embers aside from redundant features such as tint being omitted, thus rendering them as see-through distortions (fake translucency). Our rationale for this stemmed from individualized customization to ensure it suits En-Tree-Preneur stylistically while remaining relatively quick and easy to iterate upon. Little did we know at the time they could have shared most, if not all, functionality in a single shader and VFX graph pair. The only problem to our knowledge is that clouds do not appear distorted when looking through translucent areas, but this is only slightly noticeable when standing directly beside the torch. It still looks better than clouds not being included in the color buffer sample, which we fixed by decreasing the render queue of these particles.

</div>

<img width="2048" height="943" alt="EmberShaderGraph" src="https://github.com/user-attachments/assets/23445826-c0cd-4364-aa05-329b28db02dd" />
(Ember Shader Graph)


<img width="1245" height="2048" alt="EmberVFXGraph" src="https://github.com/user-attachments/assets/2bf0fe76-7c12-44f4-a6f7-97a095b96134" />
(Ember VFX Graph)


<img width="2048" height="941" alt="TranslucencyShaderGraph" src="https://github.com/user-attachments/assets/8d096f95-4600-411d-8407-8f8d952017fb" />
(Translucency Shader Graph)


<img width="1152" height="2048" alt="TranslucencyVFXGraph" src="https://github.com/user-attachments/assets/2978bb56-dd59-4902-9420-d9405fdc1f7e" />
(Translucency VFX Graph)

<div align="justify">

**Underwater Filter**:

This one is pretty simple - just a basic procedural noise overlay with parameters for coloring and noise configuration. It uses Shader Graph’s Voronoi node with a continually moving angle offset, giving the impression of being underwater. While not the most influential, we believe it serves as a nice touch of polish should users choose to venture outside the village. What is unique would be that it is one of our only custom screen-space effects.

<img width="1909" height="719" alt="image" src="https://github.com/user-attachments/assets/3a58bc7a-fbce-41d8-bb8c-7e42b4124f24" />


**Colour Grading**:

We initially implemented color grading following that which was taught in class, but with our own lookup textures. However, after some research and trial-and-error, we came to understand that the example approach is specific to the built-in render pipeline, hence why we were not getting the desired result. Finding a replacement method for the OnRenderImage method from BRP was pretty simple with some research as we were already familiar with renderer feature basics using Shader Graph. Actually replicating logic from the example into URPs API is a completely different story. As such, we settled with the color grading post processing feature built into URP, which may have been the intended approach anyway. We still included one of our three custom LUTs (monochrome) using the shader and camera script approach as it was the best looking of the three with that implementation, and we were unsure whether to prioritize accurate and appealing looks or custom shaders for this feature in particular.

# Third Party
</div>
UsefulUtils (by Digital Opus/Ian Deane at [https://digitalopus.ca/site/controlling-objects-with-forces-and-torques-part-2/](url) and [https://github.com/Phong13/UsefulUtils](url))

<div align="justify">
  
From this library, we specifically only leveraged the “SPDControllerV2.cs” ([https://github.com/Phong13/UsefulUtils/blob/main/digitalopus/Physics/Kinematics/SPDControllerV2.cs](url)) file to make gameplay feel smoother and more polished than our original clunky implementation. Not that it was a seamless ‘plug-and-play’ solution - it took a bit of ingenuity to get it working as intended, namely in regards to this tool outputting force and torque instead of direct velocities. The example video from Digital Opus and our replication of it feels heavily reminiscent of Boneworks physics, which set a benchmark for the kind of fun we aimed to achieve in our interactive scene. Due to the mathematical nature of the code used, we were unable to create direct contributions to it. However, we did create a separate script that takes their functions and applies it to a general rigidbody-and-target setup with several algorithmic physics parameters, helping determine what values are needed for the desired result. For instance, this script could even be used to replicate the example quaternion example shown in the article without touching a single line of code.

</div>
Noise Generator (by Bubblebird Studio at [https://noisegen.bubblebirdstudio.com/](url))

<div align="justify">

We used this program to generate high quality, pre-processed noise textures for our clouds in particular. It appeared to be the most straightforward while having sufficient configuration parameters, namely resolution and octaves, which could degrade performance if being calculated at runtime with higher values.

</div>
Normal Map Online (by Christian Petry at [https://cpetry.github.io/NormalMap-Online/](url))
<div align="justify">

This online normal map generator was used to convert a generated noise texture to a full normal map. In hindsight, we likely could have used the noise as a bump map instead of creating a somewhat inaccurate normal map, but it made more sense at the time due to how often we considered normals when writing shaders.

</div>
Cloud large resolution 3159x1717 PNG picture ([https://pngimg.com/image/112271](url))

<div align="justify">

Simply put, our main reason for using a third-party cloud texture is the additional effects we could perform with a more detailed texture than we could create. Prior to finding this, we had already made several primitive cloud textures consisting of semi-transparent ellipses and, while the results were appealing for our stylized graphics, they did not use custom shaders in any meaningful fashion. With a realistic cloud texture we were able to tone down the realism via exaggerated lighting and bloom, transparency, and alpha clipping, which would have been incredibly difficult to replicate ourselves considering none of us are dedicated 2D artists.

In terms of legal usage, this texture was founded under the CC BY-NC 4.0 license, which can be accessed via [https://creativecommons.org/licenses/by-nc/4.0/deed.en](url). The website domain also seemed to be reputable in terms of website lifetime, albeit infested with ads. Unfortunately, their search feature does not filter based on file names, but rather keywords. That being said, at least searching the title on Google immediately brings the correct result, so it should suffice.

</div>
# Documents and Videos

Google Doc - Contains proposal, progression reflection, explanations, and references

[https://docs.google.com/document/d/1m8I7wIQMOZIZPgxBiW34AmUMOmYRjqXG2g7gvlsrP-0/edit?usp=sharing](url)

Presentation Video:

[https://youtu.be/XrDimksG_FI](url)

OneDrive Folder (if anything else is inaccessible):

https://ontariotechu-my.sharepoint.com/:f:/g/personal/christopher_mugford1_ontariotechu_net/IgDYd9wMWqjHQLv5sj_axGhBAfvMykpxrT0pV2jx7i-f_VQ?e=uJ2ZQ3

# References
Game Dev Box. (2022, October 2). Glass in Unity URP | Shader Graph [Video]. YouTube. [https://www.youtube.com/watch?v=Y_7I1xvfQn8 ](url)
W9 Tut - SHADERGRAPH! (n.d.). Google Docs. [https://docs.google.com/presentation/d/18TXogZp4Kz0vvmxLBtuhBNH3p3UvzTPuFD99ZzTEODQ/edit?slide=id.p&pli=1#slide=id.p ](url)
Josiah Cabral. (2026, November 20). Grass grass grass - Tutorial 10 - 2345U 2026 [Video]. YouTube. [https://www.youtube.com/watch?v=tOH3hWK_a_o ](url)
Daniel Ilett. (2022, April 3). 10 shaders in 10 minutes - Unity Shader Graph [Video]. YouTube. [https://www.youtube.com/watch?v=vje0x1BNpp8 ](url)
Unity Technologies. (2026). Render additional lights in a shader in URP. Unity Documentation. [https://docs.unity.com/en-us/engine/6000.0/manual/lighting-overview/lighting/custom-lighting/use-built-in-shader-methods-additional-lights-fplus](url)
Unity Technologies. (2026, November 17). Shading models in URP. Unity Documentation.
[https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/built-in/shaders-in-universalrp/shading-model](url)
Unity Technologies. (2026). Use shadows in a custom URP shader. Unity Documentation.
[https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/use-built-in-shader-methods/shadows](url)
Unity Technologies. (2026). Unity Graphics - Including Scriptable Render Pipeline (Commit 09e812d) [Computer software]. GitHub.
[https://github.com/Unity-Technologies/Graphics](url)
StayThirsty. (2025, September 25). How to get point light shadows working in custom URP HLSL shader? 6000.2.0f1 [Online forum post]. Unity Discussions. [https://discussions.unity.com/t/how-to-get-point-light-shadows-working-in-custom-urp-hlsl-shader-6000-2-0f1/1685050/1](url)
Phantom_X. (2024, July 23). How to compute fog in HLSL on URP? [Online forum post]. Unity Discussions.
[https://discussions.unity.com/t/how-to-compute-fog-in-hlsl-on-urp/943637/4](url)
PylonCrow. (2026, May 3). URP Custom Lighting Shadows not working with cascades [Online forum post]. Unity Discussions. [https://discussions.unity.com/t/urp-custom-lighting-shadows-not-working-with-cascades/1718739](url)
M21K. (2025, November 21). Vfx not spawning when set lifetime component is active with shader graph output [Online forum post]. Unity Discussions.
[https://discussions.unity.com/t/vfx-not-spawning-when-set-lifetime-component-is-active-with-shader-graph-output/1696402](url)
PaulDemeulenaere. (2025, January 2). Visual Effect Graph Shader Graph missing from Output 
particle Unlit mesh [Online forum post]. Unity Discussions. [https://discussions.unity.com/t/visual-effect-graph-shader-graph-missing-from-output-particle-unlit-mesh/1577091/2](url)
votizlov. (2023, June 16). Clouds from Genshin in Unity [Video]. YouTube. [https://www.youtube.com/watch?v=MqIJDxJVxTE](url)
Bronson Zgeb. (2021, October 4). Custom Lighting in URP with Shader Graph. Bronson Zgeb. [https://www.bronsonzgeb.com/2021/10/04/custom-lighting-in-urp-with-shader-graph/](url)
Warwlock. (2026, October 26). How to create an unlit terrain URP Shader [Online forum post]. Unity Discussions.
[https://discussions.unity.com/t/how-to-create-an-unlit-terrain-urp-shader/1730870/5](url)
Daniel Ilett. (2021, September 26). Decals & Stickers in Unity Shader Graph and URP [Video]. YouTube. [https://www.youtube.com/watch?v=f7iO9ernEmM ](url)
Noise Generator - Bubblebird Studio. (n.d.). [https://noisegen.bubblebirdstudio.com/](url)
Petry, C. (2014, June 28). NormalMap-Online. [https://cpetry.github.io/NormalMap-Online/](url)
Controlling Objects with Forces and Torques II – Digital opus. (n.d.). [https://digitalopus.ca/site/controlling-objects-with-forces-and-torques-part-2/](url)
Transparent PNG of Cloud large resolution 3159x1717 #112271 | PNGimg. (n.d.). [pngimg.com](url).
[https://pngimg.com/image/112271](url)
