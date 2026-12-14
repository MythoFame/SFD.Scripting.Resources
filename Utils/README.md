# [BouncingProjectile](BouncingProjectile.cs)

Extends `CustomProjectile` with bouncing behavior on non-destructable surfaces. When the projectile hits a wall or other non-destructable object, it reflects its direction across the hit normal instead of being disabled, consuming one of `Bounces` (defaults to 2). Once `Bounces` reaches 0 the projectile reverts to the default behavior and is disabled on wall contact. Setting `Wallbang` to `true` still causes the projectile to pass through walls without bouncing. The `OnBounce` callback fires on every bounce with the ray-cast hit and the projectile itself.

# [CommandHandler](CommandHandler.cs)

A registry and dispatcher for chat commands. Add `Command` instances to `ActiveCommands` and the handler automatically subscribes to user message events. The subscription is torn down when the last command is removed. Commands are matched case-insensitively, and commands are gated behind a `Permission` check (`All`, `ModeratorOnly` or `HostOnly`). Provides a `DisplayHelp` helper that lists all commands a user is allowed to run, and a public `Dispatch` method so commands can re-enter the normal pipeline with constructed arguments.

Example usage:

```cs
public static void OnStartup()
{
    // Normal command
    CommandHandler.ActiveCommands.Add(new("TEST", Test) {
        Description = "- This is a test command!"
    });

    // Moderator command
    CommandHandler.ActiveCommands.Add(new("MOD", Test) {
        Description = "- This is a moderator only command!",
        Permission = CommandHandler.Permission.ModeratorOnly
    });

    // Host command
    CommandHandler.ActiveCommands.Add(new("HOST", Test) {
        Description = "- This is a host only command!",
        Permission = CommandHandler.Permission.HostOnly
    });

    // Automatic help command
    CommandHandler.ActiveCommands.Add(new("T_HELP", CommandHandler.DisplayHelp) {
        Description = "- Displays command help."
    });
}

private static void Test(UserMessageCallbackArgs args) => Game.WriteToConsoleF("Hello World!");
```

# [CommandWrapper](CommandWrapper.cs)

A strongly-typed wrapper around `Game.RunCommand` for common chat commands — cheats, map rotation, player management, and more. Most commands only work when the script is loaded as a script extension and are silently ignored when run as a map script.

# [Companions](Companions.cs)

Helpers for managing bot companions on the main team, used in official-campaign-style map scripts where missing players are replaced by bots. `Initialize` scopes companion damage and starts a periodic update that syncs incoming damage with the game difficulty and keeps companions guarding a living player; `GetCompanions` and `SetBotName` expose team lookup and renaming. The `CompanionsFollow`/`CompanionsFight`/`GoToSaferoom` methods take `TriggerArgs` and are meant to be invoked directly from map triggers to retask the companions.

# [ColorHelper](ColorHelper.cs)

Helpers for interacting with colors. `GetRandomColor(Random)` returns a `Color` with fully random RGB values and opaque alpha; `GetTeamColor(PlayerTeam)` maps a team to its standard color. `ToHex` formats a color as `#RRGGBB` (optionally `#RRGGBBAA`), while `FromHex` parses both forms back, tolerating an optional leading `#`, case-insensitive digits, and defaulting a missing alpha to opaque.

# [CreateInstance](CreateInstance.cs)

A generic factory helper that instantiates a `Type` by reflecting over its public constructor and casting the result to `T`. Throws `InvalidOperationException` when no matching constructor exists.

# [CustomProjectile](CustomProjectile.cs)

A fully customizable projectile that travels in a straight line, performs its own ray-cast collision each update, and fires a single `OnHit` callback on impact (use `RayCastResult.IsPlayer` to distinguish between players and objects). Supports piercing (multiple hits before disabling), wallbanging through indestructible geometry, a maximum travel distance, a trailing effect, and a copy constructor for easy templating.

# [EffectNamesExtra](EffectNamesExtra.cs)

Undocumented `Game.PlayEffect` effect names exposed as constant strings, following the same pattern as `EffectName`. Each entry documents the expected argument signature for the extra parameters after position.

| Constant | Value | Args | Description |
|---|---|---|---|
| `MuzzleFlash` | `"MZLED"` | `(int objectId, string muzzleFlashType)` | Muzzle flash on any object; types in `MuzzleFlashTypes` |
| `OutOfAmmoRecoil` | `"OOAC"` | `(int playerId)` | Out-of-ammo recoil animation |
| `PickupText` | `"PWT"` | `(string weaponId)` | Weapon pickup text (plain or with `_ammo` suffix) |
| `FireNodeFlamethrowerStart` | `"FNFTST"` | `(float dirX, float dirY)` | FireNode flamethrower start (direction; origin = `PlayEffect` position) |
| `FireListener` | `"FLST"` | `(int objectId)` | Fire listener (purpose unconfirmed) |

# [EffectsWrapper](EffectsWrapper.cs)

Typed wrappers over `Game.PlayEffect` for effects whose extra `object[]` arguments fail silently when given the wrong type. Provides incremental overloads for `CustomFloatText`, `Steam` and `TraceSpawner` — the latter accepting either an `IObject` or a raw `UniqueID` to track — plus `BulletSlowmoTrace`, `CameraShaker` (always applied globally) and `Vector2` overloads for the direction-based effects. Also wraps the undocumented effects from `EffectNamesExtra` (`MuzzleFlash`, `OutOfAmmoRecoil`, `PickupText`, `FireNodeFlamethrowerStart` and `FireListener`).

# [FuzzyMatcher](FuzzyMatcher.cs)

Resolves names with fuzzy matching: exact (case-insensitive), then unique prefix, then unique substring. Returns null when nothing matches unambiguously; the `suggestions` output holds close candidates, formattable via `DidYouMean`.

# [HomingProjectile](HomingProjectile.cs)

Extends `CustomProjectile` with self-steering behavior. Each update it rotates its direction towards a target position — by default the closest living enemy of `Owner` — with `Homing` (0–1) controlling how aggressively it turns. Override `GetHomingTargetPosition` to implement custom targeting.

# [ImageHelper](ImageHelper.cs)

Helpers for loading and rendering Base64 frame-data images as text objects. Reference implementation of the frame data format of https://github.com/MythoFame/SFD.ImageGenerator.

# [NodeProjectile](NodeProjectile.cs)

Extends `CustomProjectile` with FireNode-like physics: forward travel, gravity pull, horizontal friction, and a configurable lifetime. While airborne it casts swept raycasts along its traveled path (like the base class), so it can hit players reliably in flight. Once it settles on a surface, collision detection switches to a vertical raycast segment centered on the projectile. With `Lingering` enabled the projectile settles on non-destructible surfaces instead of being disabled, and keeps sensing nearby targets every 50ms like a proximity mine until `Lifetime` expires.

> [!NOTE]  
> Note that non-destructible objects still "land" by default (decrementing `PiercingTargets`), so to make `Lingering` effective either raise `PiercingTargets` or return `false` from `OnHit` for non-destructible objects.

# [ParseHelper](ParseHelper.cs)

Reusable string parsers for common SFD types, aimed at chat commands. `ParseUsers` resolves a string against active users — by `GameSlotIndex` for numeric input or an inclusive `start..end` slot range, or by `AccountName`/`Name`, with `"me"` (the invoking user), `"*"` (all users) and `"?"` (one random user) shortcuts. `ParsePlayers` does the same for players, resolving numeric input and inclusive `start..end` ranges by associated-user slot when available and falling back to array positions for players without a user, matching real players first via the user parser and falling back to `IObject.Name` to also catch externally spawned bots, with `"*"` resolving to all players and `"?"` resolving to one random player. Each method takes a `ParseFlags` bitmask to select which operations to attempt (default `Everything`), evaluated in a fixed secure order — index, account name, name, then special tokens — so a literal collision like a user named `"me"` is still matched by user data first. Both return an empty collection when nothing matches and use a configurable `StringComparison` (default case-insensitive).

# [PathGridHelper](PathGridHelper.cs)

Helpers for the map's pathfinding grid. `GetRandomPathGridPosition` returns a random point along a random valid path node connection — enabled `Default` connections between enabled `Ground`/`Platform` nodes — or `Vector2.Zero` when the map contains no valid connections. Useful for spawning objects or effects at plausible walkable positions. `GetRandomSpawnPosition` returns the position of a random `SpawnPlayer` marker, or `Vector2.Zero` when the map contains none.

# [PlayerHelper](PlayerHelper.cs)

Generic utilities for `IPlayer`, such as unsticking players from geometry, querying firing state and reviving dead players.

# [ProjectileHelper](ProjectileHelper.cs)

General-purpose utilities for `IProjectile`. `GetPowerup` reports the active powerup of a projectile; `GetProjectilesInArea` returns the projectiles whose position falls inside a given area.

# [PointShape](PointShape.cs)

Static helpers that generate collections of `Vector2` points along common shapes — trails, circles, squares/polygons, swirls and waves — plus a random-in-area generator. Each method invokes a callback for every produced point, so they can be used to drive effects, spawns, or any point-wise operation. Includes a `DegreesToRadians` conversion helper.

<img alt="PointShape" src="../.github/assets/Shape.gif" />

# [ShowChatMessages](ShowChatMessages.cs)

Batch wrapper around `Game.ShowChatMessage` that accepts an `IEnumerable<string>` of messages and displays each one as its own line in the chat. Mirrors the four overloads of the underlying API: bare, colored, user-targeted, and colored-user-targeted.

# [SoundsDatabase](Sounds.generated.cs)

Auto-generated database of every in-game sound effect name as constant strings (e.g. `Jump` = `"Jump"`, `MachineGun` = `"MachineGun"`). Each constant's value is the literal sound name passed to the game. Regenerated from the game's sound data by the project generator (see `Generator/README.md`).

# [TilesDatabase](Tiles.generated.cs)

Auto-generated database of every in-game tile and object name as constant strings (e.g. `Tile01` = `"Tile01"`). Each constant's value is the literal tile name passed to the game when creating tiles or objects. Regenerated from the game's tile data by the project generator (see `Generator/README.md`).

# [Vector2Helper](Vector2Helper.cs)

A math utility class for `Vector2` offering operations not built into the SFD API: angles, dot/cross products, reflection and bouncing, projection, rotation, clamping, length limiting, move-toward, and more. Also exposes the `Up`/`Down`/`Left`/`Right` unit vectors.

# [WeaponHelper](WeaponHelper.cs)

Helpers for working with `WeaponItem` and `WeaponItemType`. `GetRandomWeaponFromType` draws random weapons via `Game.GetRandomWeaponItem` (excluding `STREETSWEEPER`), transiently spawning each with a near-zero despawn time to inspect its `WeaponItemType` until one matches. `GetDefaultAmmo` spawns a weapon transiently to query its default ammo amount, then removes it.
