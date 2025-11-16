# Unity Bridge API Skill

## Description
Interact with Unity Editor through the Unity Agent Bridge web server. This skill teaches you the HTTP protocol for communicating with Unity, not a command reference.

**For available commands: Use the `help` command - it's the source of truth.**

## Prerequisites
- Unity Editor must be open with a Unity project
- Web server must be running on http://localhost:5734

## Starting the Web Server

Before using any Unity commands, ensure the web server is available:

```bash
# Check if server is running
curl -s http://localhost:5734/health

# If not running, start it
cd ~/Unity/AIAgentBridge && \
  python server/unitybridge-server.py --port 5734 &
```

The health check should return `{"status": "ok", "unity_connected": true}`.

## Single Endpoint Pattern

ALL Unity commands use the same endpoint:
- **URL:** `http://localhost:5734/api/command`
- **Method:** POST
- **Content-Type:** application/json
- **Body:** `{"command": "<command-name>", "args": {<optional-args>}}`

**Example:**
```bash
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "play"}'
```

## Command Discovery via Help

**CRITICAL: Never guess or invent command names. Always use `help` to discover available commands.**

The Unity Bridge has a two-level help system:

### Level 1: Overview
Shows all available commands organized by category (custom, CRUD, standalone).

```bash
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help"}'
```

**Returns:**
- **custom_commands**: Project-specific commands (namespace:command-name)
- **crud_commands**: Resource operations (create, read, update, delete, list, execute) with supported types
- **standalone_commands**: Editor control (play, stop, state, console, etc.)

### Level 2: Specific Command Details
Shows parameters, examples, and exact usage for a specific command.

```bash
# For CRUD commands (specify command + resource type)
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help", "args": ["create", "gameobject"]}'

curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help", "args": ["update", "component"]}'

# For standalone commands
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help", "args": ["play"]}'

# For custom commands (use full namespaced name)
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help", "args": ["mm:custom-command"]}'
```

**Returns:**
- Parameter names and types
- Required vs optional parameters
- Example JSON payloads
- Which Unity command it routes to

### Workflow: Discovering and Using Commands

1. **Run help to see overview:**
   ```bash
   curl -X POST http://localhost:5734/api/command \
     -H "Content-Type: application/json" \
     -d '{"command": "help"}'
   ```

2. **Identify command you need** from the overview

3. **Get specific details:**
   ```bash
   curl -X POST http://localhost:5734/api/command \
     -H "Content-Type: application/json" \
     -d '{"command": "help", "args": ["update", "component"]}'
   ```

4. **Use EXACT format from help output:**
   ```bash
   curl -X POST http://localhost:5734/api/command \
     -H "Content-Type: application/json" \
     -d '{
       "command": "update",
       "args": {
         "type": "component",
         "identifier": "Cube",
         "properties": {
           "componentType": "MeshRenderer",
           "properties": {
             "m_Materials.Array.data[0]": "Assets/Materials/MyMaterial.mat"
           }
         }
       }
     }'
   ```

## Response Format

All commands return consistent JSON:
```json
{
  "success": true|false,
  "message": "Human-readable message",
  "data": { /* command-specific data */ },
  "error": "Error message (only on failure)"
}
```

**Always check `success` field before assuming operation worked.**

## Critical Patterns (Not Obvious from Help)

### ObjectReference Properties (Materials, Prefabs, etc.)

When setting properties that reference assets (materials, meshes, prefabs), use **asset paths**:

```bash
# Setting a material on MeshRenderer
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{
    "command": "update",
    "args": {
      "type": "component",
      "identifier": "Cube",
      "properties": {
        "componentType": "MeshRenderer",
        "properties": {
          "m_Materials.Array.data[0]": "Assets/Materials/RainbowMaterial.mat"
        }
      }
    }
  }'
```

**How it works:**
- Unity's `SetSerializedProperty` handles ObjectReference types
- Loads asset from path via `AssetDatabase.LoadAssetAtPath`
- Sets the reference on the component

**Supported asset types:**
- Materials: `"Assets/Materials/MyMaterial.mat"`
- Meshes (primitives): `"Cube"`, `"Sphere"`, `"Cylinder"`, etc.
- Prefabs: `"Assets/Prefabs/MyPrefab.prefab"`
- Textures, AudioClips, etc. (any asset type)

### Serialized Array Syntax

Unity serializes arrays with special property paths:

- **Single element:** `propertyName.Array.data[0]`
- **Array size:** `propertyName.Array.size`
- **Second element:** `propertyName.Array.data[1]`

**Example: Setting first material:**
```json
{
  "properties": {
    "m_Materials.Array.data[0]": "Assets/Materials/Mat1.mat"
  }
}
```

**Example: Setting multiple materials:**
```json
{
  "properties": {
    "m_Materials.Array.size": 2,
    "m_Materials.Array.data[0]": "Assets/Materials/Mat1.mat",
    "m_Materials.Array.data[1]": "Assets/Materials/Mat2.mat"
  }
}
```

## Error Handling

### 1. Server Not Running
```bash
# Check health endpoint
HEALTH=$(curl -s http://localhost:5734/health)
echo $HEALTH

# If server not running, start it
cd ~/Unity/AIAgentBridge && \
  python server/unitybridge-server.py --port 5734 &

# Wait for initialization
sleep 2
```

### 2. Unity Not Connected
Health check returns `"unity_connected": false`:
- Ensure Unity Editor is open with a Unity project
- Check `~/.unity-agent-bridge/` for port registry files
- Unity may be in domain reload - wait and retry

### 3. Command Not Found
```bash
# Use help to see available commands
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help"}'

# For custom commands, may need to refresh
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "refresh"}'
```

**Never guess or invent command names - only use what help shows.**

### 4. Domain Reload in Progress
Unity recompiles after C# changes:
- Wait 2-3 seconds
- Check console logs for compilation errors
- Retry command

### 5. Component Type Not Found
When adding components after code changes:
```bash
# Refresh Unity to compile new scripts
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "refresh"}'

# Wait for compilation
sleep 2

# Check for compilation errors
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "console", "args": {"filter": "Error"}}'
```

## Best Practices

1. **Always check health before operations**
   ```bash
   curl -s http://localhost:5734/health
   ```

2. **Use help to discover commands - never guess**
   ```bash
   curl -X POST http://localhost:5734/api/command \
     -H "Content-Type: application/json" \
     -d '{"command": "help"}'
   ```

3. **Check response.success before assuming it worked**
   ```bash
   RESULT=$(curl -s -X POST http://localhost:5734/api/command \
     -H "Content-Type: application/json" \
     -d '{"command": "play"}')

   # Parse and check success field
   echo $RESULT | jq '.success'
   ```

4. **Read console logs when debugging**
   ```bash
   curl -X POST http://localhost:5734/api/command \
     -H "Content-Type: application/json" \
     -d '{"command": "console", "args": {"filter": "Error", "limit": 10}}'
   ```

5. **Refresh after C# changes to register new commands**
   ```bash
   curl -X POST http://localhost:5734/api/command \
     -H "Content-Type: application/json" \
     -d '{"command": "refresh"}'
   ```

6. **Use exact command format from help output**
   - Copy args structure exactly as shown in Level 2 help
   - Don't modify or guess the format
   - Different commands may use different formats

## Example Workflows

### Workflow 1: Enter Play Mode and Check State

```bash
# 1. Check server health
curl -s http://localhost:5734/health

# 2. Discover available commands
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help"}'

# 3. Get details for play command
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help", "args": ["play"]}'

# 4. Enter play mode
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "play"}'

# 5. Wait for play mode to activate
sleep 2

# 6. Check state
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "state"}'

# 7. Read console for any errors
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "console", "args": {"filter": "Error"}}'
```

### Workflow 2: Modify GameObject Component

```bash
# 1. Discover update command details
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{"command": "help", "args": ["update", "component"]}'

# 2. Read current component state
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{
    "command": "read",
    "args": {
      "type": "component",
      "identifier": "Cube",
      "componentType": "MeshRenderer"
    }
  }'

# 3. Update component property (set material)
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{
    "command": "update",
    "args": {
      "type": "component",
      "identifier": "Cube",
      "properties": {
        "componentType": "MeshRenderer",
        "properties": {
          "m_Materials.Array.data[0]": "Assets/Materials/MyMaterial.mat"
        }
      }
    }
  }'

# 4. Verify the change
curl -X POST http://localhost:5734/api/command \
  -H "Content-Type: application/json" \
  -d '{
    "command": "read",
    "args": {
      "type": "component",
      "identifier": "Cube",
      "componentType": "MeshRenderer"
    }
  }'
```

### Workflow 3: Create Custom Command (If Needed)

If the command you need doesn't exist:

1. **Delegate to unity-bridge-tool-writer agent** to create it
2. **Refresh Unity** to register the new command
3. **Run help** to verify it appears in the command list
4. **Use help <command-name>** to see usage details
5. **Execute the command** using exact format from help

## Summary

**This skill teaches you HOW to talk to Unity Bridge, not WHAT commands exist.**

**For available commands:** Always use `help` command - it's the dynamic, authoritative source of truth.

**Key takeaways:**
- Single POST endpoint for all commands
- Two-level help system for discovery
- Use exact format from help output
- ObjectReference properties use asset paths
- Serialized arrays use `.Array.data[0]` syntax
- Always check response.success field
- Never guess command names
