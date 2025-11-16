# Unity C# Development Standards

## Description
Comprehensive Unity C# coding standards and best practices. This skill provides guidelines for writing high-quality, performant Unity code following industry standards.

## Documentation Standards

### Class Documentation
**CRITICAL: Always write `<summary>` documentation for classes and public methods.**

Before modifying any class, read its `<summary>` documentation to understand its intended purpose and ensure all changes adhere to the Single Responsibility Principle.

```csharp
/// <summary>
/// Manages vehicle physics and input handling for the racing game.
/// Handles acceleration, braking, steering, and drift mechanics.
/// </summary>
public class VehicleController : MonoBehaviour
{
    /// <summary>
    /// Apply forward acceleration based on input and current speed.
    /// </summary>
    /// <param name="inputValue">Throttle input from 0 to 1</param>
    public void Accelerate(float inputValue)
    {
        // Implementation
    }
}
```

### Single Responsibility Principle
Each class should have one clear, well-defined purpose. If a class is doing too much, split it into focused components.

## Component Organization

### Required Components
Use the `[RequireComponent]` attribute to explicitly declare dependencies:

```csharp
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class VehicleController : MonoBehaviour
{
    // Component references cached in Awake
}
```

### Inspector Configuration
- Use `public` fields for values that should be configured in Inspector
- Use `private` or `[SerializeField] private` for internal state
- Add `[Header]` attributes to organize Inspector sections
- Add `[Tooltip]` attributes for designer guidance

```csharp
[Header("Movement Settings")]
[Tooltip("Maximum speed in meters per second")]
public float maxSpeed = 20f;

[Header("Audio")]
[SerializeField] private AudioClip engineSound;

private float currentSpeed; // Internal state, not serialized
```

## MonoBehaviour Usage

**Don't overuse MonoBehaviour - prefer simple C# classes when appropriate.**

Use MonoBehaviour only when you need:
- Unity lifecycle methods (Awake, Start, Update, etc.)
- To attach the script to a GameObject
- Access to Unity component methods (GetComponent, Instantiate, etc.)

For data containers, utility classes, services, and business logic that don't need Unity-specific features, use plain C# classes (POCOs):

```csharp
// ❌ Don't do this - doesn't need MonoBehaviour
public class MathUtils : MonoBehaviour
{
    public float Add(float a, float b) => a + b;
}

// ✅ Do this instead
public static class MathUtils
{
    public static float Add(float a, float b) => a + b;
}

// ✅ Or for data containers
[System.Serializable]
public class GameConfig
{
    public int maxPlayers;
    public float roundDuration;
}
```

This improves performance, testability, and code organization.

## Performance Optimization

### Cache Components Used in Update/FixedUpdate
**Always cache component references that will be accessed every frame.**

Initialize cached references once in `Awake()` or `Start()`, then use those cached references in `Update()` or `FixedUpdate()` methods.

```csharp
public class VehicleController : MonoBehaviour
{
    // Cached references
    private Rigidbody rb;
    private AudioSource audioSource;
    private Transform cameraTransform;

    private void Awake()
    {
        // Cache components once
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        cameraTransform = Camera.main.transform;
    }

    private void FixedUpdate()
    {
        // Use cached references (fast)
        rb.AddForce(transform.forward * acceleration);

        // ❌ Never do this in Update/FixedUpdate (slow)
        // GetComponent<Rigidbody>().AddForce(...);
    }
}
```

### Avoid Reflection
**Reflection is extremely expensive in Unity and should be avoided in performance-critical code.**

Do not use `Type.GetType()`, `GetMethod()`, `Invoke()`, or similar reflection APIs unless absolutely necessary. Prefer direct method calls, interfaces, or delegates instead.

```csharp
// ❌ Avoid reflection
Type type = Type.GetType("VehicleController");
MethodInfo method = type.GetMethod("Accelerate");
method.Invoke(instance, new object[] { 1.0f });

// ✅ Use direct calls
vehicleController.Accelerate(1.0f);

// ✅ Or use interfaces
IControllable controller = GetComponent<IControllable>();
controller.HandleInput(1.0f);

// ✅ Or use delegates
Action<float> onAccelerate = vehicleController.Accelerate;
onAccelerate(1.0f);
```

### Check for Existing Utilities
**CRITICAL: Always search for existing utility classes before implementing new functionality.**

Look for classes with names like `*Utils`, `*Service`, `*Helper`, or `*Manager` that may already provide the functionality you need. Avoid duplicating functionality across multiple classes.

```bash
# Search for utility classes
find Assets -name "*Utils.cs" -o -name "*Service.cs" -o -name "*Helper.cs"
```

## Logging and Debugging

### Console Logging Best Practices
**Prefer single log statements with line breaks over multiple consecutive logs.**

Combine related Debug.Log calls into a single statement with `\n` line breaks for cleaner console output. Use colors to distinguish log types - Unity supports rich text formatting.

```csharp
// ❌ Avoid multiple logs
Debug.Log("Vehicle initialized");
Debug.Log($"Speed: {currentSpeed}");
Debug.Log($"Position: {transform.position}");

// ✅ Combine into one log
Debug.Log($"<color=cyan>Vehicle initialized</color>\n" +
          $"Speed: {currentSpeed}\n" +
          $"Position: {transform.position}");
```

### Visual Debugging Tools
**Use for spatial and geometric debugging:**

```csharp
private void Update()
{
    // Draw ray in Scene view
    Debug.DrawRay(transform.position, transform.forward * 10f, Color.red);
}

private void OnDrawGizmos()
{
    // Always visible in Scene view
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(transform.position, detectionRadius);
}

private void OnDrawGizmosSelected()
{
    // Only visible when GameObject is selected
    Gizmos.color = Color.green;
    Gizmos.DrawLine(startPoint, endPoint);
}
```

Invaluable for debugging raycasts, pathfinding, AI behavior, physics, and spatial relationships.

### Logging Guidelines for AI Services
**ALWAYS Log:**
- **Full LLM requests and responses** - Critical for debugging AI behavior
  - Log the complete prompt/system message sent to the LLM
  - Log the raw response received from the LLM (before parsing)
  - Use appropriate log levels (Info for normal, Verbose for detailed)

```csharp
Debug.Log($"<color=blue>[LLM Request]</color>\n{JsonConvert.SerializeObject(request, Formatting.Indented)}");
Debug.Log($"<color=green>[LLM Response]</color>\n{rawResponse}");
```

**SPARINGLY Log:**
- **Operational/flow commentary** - Avoid logging obvious state transitions
  - ❌ BAD: "Starting to process response", "Returning empty list", "Handling failure gracefully"
  - ✅ GOOD: Actual errors with context, unexpected conditions, critical state changes

- **Parsed/processed results** - Only log if they provide diagnostic value
  - ❌ BAD: "Generated 3 actions" (if this is obvious from context)
  - ✅ GOOD: "Filtered 8 adjustments to 3 by confidence threshold 0.7"

**Guidelines:**
1. Every LLM interaction MUST log request + response
2. Parsing errors MUST log the raw content that failed to parse
3. Avoid redundant logs that just describe what the code is doing
4. Errors should include context (what was being attempted, relevant values)
5. Use conditional logging (EnableDebugLogs, EnableVerboseLogging) appropriately

### Code Comment Guidelines
**Don't add comments about things you've removed from the code unless it's critical to the flow.**

When refactoring or cleaning up code, avoid leaving comments like "Removed old implementation" or "This used to do X". Only add comments about removed functionality if it's critical for understanding why something was removed.

Keep code comments focused on explaining complex logic, non-obvious decisions, or important context.

## Serialization

### JSON Serialization
**Always use Newtonsoft.Json for JSON serialization in Unity projects.**

```csharp
using Newtonsoft.Json;

// ✅ Serialize with Newtonsoft.Json
string json = JsonConvert.SerializeObject(data, Formatting.Indented);

// ✅ Deserialize with Newtonsoft.Json
MyData data = JsonConvert.DeserializeObject<MyData>(json);

// ❌ Never use Unity's JsonUtility
// string json = JsonUtility.ToJson(data);
// MyData data = JsonUtility.FromJson<MyData>(json);
```

**Why Newtonsoft.Json:**
- Supports dictionaries and complex types
- Better error messages
- Industry standard
- More flexible serialization options

**Installation:**
Download via NuGet for Unity: https://github.com/GlitchEnzo/NuGetForUnity.git?path=/src/NuGetForUnity

## Asset Management

### ScriptableObjects for Data Storage
**Use ScriptableObjects to store configuration data and static game content.**

ScriptableObjects are ideal for:
- Game configuration (difficulty settings, balance parameters)
- Static data containers (weapon stats, enemy definitions, item databases)
- Shared data across multiple objects (global settings, player stats)
- Designer-friendly data editing in the Inspector

```csharp
using UnityEngine;

[CreateAssetMenu(fileName = "NewVehicleConfig", menuName = "Game/Vehicle Config")]
public class VehicleConfig : ScriptableObject
{
    [Header("Performance")]
    public float maxSpeed = 20f;
    public float acceleration = 10f;
    public float handling = 5f;

    [Header("Audio")]
    public AudioClip engineSound;
    public AudioClip driftSound;
}
```

### Prefab Creation and Usage
**Create prefabs for any reusable objects.**

Create and configure the GameObject completely in the scene first, then save as prefab to `Assets/Prefabs/`.

### Editor Assignment vs. Programmatic Loading
**PREFER: Assign prefabs and components in the Unity Inspector when possible.**

```csharp
public class GameManager : MonoBehaviour
{
    // ✅ Assign in Inspector
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private VehicleConfig vehicleConfig;

    private void Start()
    {
        // Just use the assigned references
        Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
    }
}
```

Editor assignment is more reliable, faster, and creates explicit dependencies Unity can track.

Only use `Resources.Load()` or `AssetDatabase` methods for runtime generation scenarios where content is created dynamically. Avoid unnecessarily complex asset loading patterns like `AssetDatabase.FindAssets()` when simple Inspector assignment would work.

## Common Patterns

### Singleton Pattern
Use for managers that should have only one instance:

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
```

### Object Pooling
For frequently spawned/destroyed objects:

```csharp
public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int poolSize = 10;

    private Queue<GameObject> pool = new Queue<GameObject>();

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject Get()
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }
        return Instantiate(prefab);
    }

    public void Return(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}
```

### Event System
For decoupled communication between systems:

```csharp
using UnityEngine.Events;

public class GameEvents : MonoBehaviour
{
    public static UnityEvent<int> OnScoreChanged = new UnityEvent<int>();
    public static UnityEvent OnGameOver = new UnityEvent();
}

// Raise event
GameEvents.OnScoreChanged.Invoke(newScore);

// Listen to event
void OnEnable() => GameEvents.OnScoreChanged.AddListener(HandleScoreChange);
void OnDisable() => GameEvents.OnScoreChanged.RemoveListener(HandleScoreChange);
```

## File Organization

### Text-based Files
**Text-based files (.md, .txt) should live OUTSIDE of the Assets folder.**

- Place documentation, prompts, and text files in project root or dedicated folders
- Keep Unity Assets folder clean of non-Unity assets
- Use folders like `/DevMate/`, `/Prompts/`, `/Documentation/` at project root level
- This prevents Unity from importing and processing text files unnecessarily

### Asset Organization
- Keep assets organized in appropriate folders (Scripts, Prefabs, Materials, etc.)
- Use descriptive names for assets
- Delete unused assets regularly
- Use Asset Store packages judiciously

## Testing

### Testing Code Policy
**Don't add testing tools or test code without explicit consent.**

Do not proactively add unit tests, test frameworks, test scripts, or testing infrastructure unless the user specifically requests it. Focus on production code and implementation.

## Summary Checklist

When writing Unity C# code, ensure:
- [ ] Classes have `<summary>` documentation
- [ ] Single Responsibility Principle followed
- [ ] Components cached if used in Update/FixedUpdate
- [ ] Newtonsoft.Json used for JSON (not JsonUtility)
- [ ] MonoBehaviour only used when Unity lifecycle needed
- [ ] No reflection in performance-critical code
- [ ] Inspector assignment preferred over Resources.Load()
- [ ] Related logs combined with line breaks
- [ ] LLM requests/responses fully logged (for AI services)
- [ ] Existing utilities checked before implementing new functionality
