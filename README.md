# Unity Gameplay Tags

## What this package is

A generic, ScriptableObject-based tagging system for Unity GameObjects. Developers and designers create GameplayTag assets, which can then be associated with Unity GameObjects via the GameplayTagContainer component. 

**Note the prior existence of the `tag` field on Unity GameObjects can make the nomenclature in this document confusing. Unless otherwise stated, use of the word "Tag" in the context of this package will always refer to a GameplayTag ScriptableObject instance.**

GameplayTags provide a convenient, performant framework for maintaining real-time state in a game or simulation. Whereas a Unity GameObject's native `tag` field supports a single value, any number of different GameplayTags can be associated with a GameObject, and duplicate GameplayTags can be stacked on each other. 

GameplayTagContainers can store both *permanent* and regular, transient Tags.

- Permanent Tags are intended to convey things like permanent state or categorization. An enemy prefab, for example, might have a permanent `Entity.Enemy` Tag, distinguished from the player GameObject's permanent `Entity.Player` Tag. 

- Standard GameplayTags are, by contrast, temporary in nature. They can be added and removed in real time, and thus should encode temporary state. A gameplay effect which immobilizes the player could add the Tag `State.Immobilized` to the player's GameplayTagContainer for the duration of the effect so that other pieces of code can respond.

Additionally, GameplayTags can be used as a data type independently of GameplayTagContainers. One general use-case is as a more designer-friendly alternative to C# enums. When building a game that features an elemental damage system, for example, one might encode the elemental type of a damage instance using a `DamageElement` enum with values like `FIRE` and `WATER`. Instead, a damage instance could include a GameplayTag field to convey this data, allowing designers to create tags like `Damage.Element.Fire` and easily add new damage elements without touching C# code.

## What this package is NOT

A save/persistence system. While GameplayTagContainers can store "permanent" Tags, this system is in no way intended to persist player data across sessions. If you can find a way to use this package as a save system, congratulations, and God have mercy on your twisted soul.

## Additional package features

- Local and global GameplayTagContainer callbacks when adding/removing Tags, allowing components to easily respond to Tag operations

- GameObject extension methods to allow easy addition, removal, and retrieval of Tags; for example, to check whether an object has a given Tag: `gameObject.HasTag(gameplayTag)` 

- Sample components that toggle a component or GameObject active/inactive based on the presence or absence of a GameplayTag: `TagBasedComponentToggle` and `TagBasedGameObjectToggle`

## Installation

The package can be added from the git URL, cloned locally from git and imported from disk, or added to your assets via the Unity Asset Store (WIP).

## Dependencies

None - this package is fully self-contained.

***GameplayTags was built with Unity version 2022.3.10f1***.

## Quick start and basic usage

- Add the GameplayTagContainer component to any GameObject that should hold Tags

- Create Tag assets via the menu: `Assets -> Create -> Gameplay Tags -> Tag` 

See the attached sample scene and scripts (found in `/Sample~/`), which illustrates the basics of working with Tags and responding to their presence or absence. Here are some of the most common operations:

#### Add and remove a Tag

```csharp
// GameObject extension methods allow you to easily add, remove, and query tags without direct
// GameplayTagContainer access
this.gameObject.AddTag(myGameplayTag);
this.gameObject.RemoveTag(myGameplayTag);
```

#### Check for the presence of one or more Tags

```csharp
if(myGameObject.HasTag(tagToFind)) {
    // do something here
}
```

```csharp
GameplayTagScriptableObject tag1;
GameplayTagScriptableObject tag2;
GameplayTagScriptableObject[] allTags = new[] { tag1, tag2 };

if(myGameObject.HasEveryTag(allTags)) {
    // do something here
}
```

#### Check for a specific number of Tag instances

```csharp
if(myGameObject.HasTagInstances(tagToFind, (t => t < 5))) {
    // do something here
} 
```

#### Access a GameObject's tag container

```csharp
if(myGameObject.HasGameplayTagContainer()) {
    var container = myGameObject.GetGameplayTagContainer();
    // do something here
}
```

## Licensing and credit

This package is built upon code from the NeatoTags repository : https://github.com/KingRecycle/NeatoTags

See `THIRD_PARTY_NOTICES.md` for further licensing information.
