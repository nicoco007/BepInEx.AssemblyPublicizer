# BepInEx.AssemblyPublicizer

[![GitHub Packages](https://img.shields.io/github/v/tag/nicoco007/BepInEx.AssemblyPublicizer?sort=semver&label=BSIPA.AssemblyPublicizer&logo=GitHub&style=flat-square)](https://github.com/nicoco007/BepInEx.AssemblyPublicizer/pkgs/nuget/BSIPA.AssemblyPublicizer)
[![GitHub Packages](https://img.shields.io/github/v/tag/nicoco007/BepInEx.AssemblyPublicizer?sort=semver&label=BSIPA.AssemblyPublicizer.MSBuild&logo=GitHub&style=flat-square)](https://github.com/nicoco007/BepInEx.AssemblyPublicizer/pkgs/nuget/BSIPA.AssemblyPublicizer.MSBuild)
[![GitHub Packages](https://img.shields.io/github/v/tag/nicoco007/BepInEx.AssemblyPublicizer?sort=semver&label=BSIPA.AssemblyPublicizer.Cli&logo=GitHub&style=flat-square)](https://github.com/nicoco007/BepInEx.AssemblyPublicizer/pkgs/nuget/BSIPA.AssemblyPublicizer.Cli)

Yet another assembly publicizer/stripper

## Using

### from code
```cs
AssemblyPublicizer.Publicize("./Test.dll", "./Test-publicized.dll");
```

### from console
`dotnet tool install -g BSIPA.AssemblyPublicizer.Cli`  
`assembly-publicizer ./Test.dll` - publicizes  
`assembly-publicizer ./Test.dll --strip` - publicizes and strips method bodies  
`assembly-publicizer ./Test.dll --strip-only` - strips without publicizing  
`assembly-publicizer ./Test.dll --remove-readonly` - publicizes and removes `readonly` from instance fields  

### from msbuild
```xml
<ItemGroup>
    <PackageReference Include="BSIPA.AssemblyPublicizer.MSBuild" Version="0.6.0" PrivateAssets="all" />

    <!-- Publicize directly when referencing -->
    <Reference Include=".../TestProject.dll" Publicize="true" />
    <ProjectReference Include="../TestProject/TestProject.csproj" Publicize="true" />
    <PackageReference Include="TestProject" Publicize="true" />

    <!-- Also remove readonly from instance fields (off by default) -->
    <Reference Include=".../OtherProject.dll" Publicize="true" RemoveReadonly="true" />

    <!-- Publicize by assembly name -->
    <Publicize Include="TestProject" />
</ItemGroup>
```

works with both .NET (generates IgnoresAccessChecksTo attributes) and Mono (AllowUnsafeBlocks)
