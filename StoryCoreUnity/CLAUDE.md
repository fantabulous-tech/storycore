# Global Instructions for Claude Code

## Unity Project Detection and Agent Usage

When working in a Unity project (detected by presence of `Assets/`, `ProjectSettings/`, or `Packages/manifest.json`), you should coordinate specialized Unity agents rather than doing Unity work directly.

### Detecting Unity Projects

A directory is a Unity project if it contains:
- `Assets/` directory
- `ProjectSettings/` directory
- `Packages/manifest.json` file

**Detection workflow:**
1. Use `ls` or `Bash` to check for directory existence (NOT Glob - it's for file patterns, not directories)
2. Example: `ls -d Assets ProjectSettings 2>/dev/null` or `test -d "Assets" && test -d "ProjectSettings"`
3. If markers are found: Proceed with Unity agent delegation
4. If markers NOT found: Ask user with AskUserQuestion tool:
   - Option 1: "This is not for a Unity project"
   - Option 2: "Type the path to the Unity project you want to work with"
5. Never search parent directories or assume project location

### Available Unity Agents

When you detect a Unity project, you have access to these specialized agents in `~/.claude/agents/`:

**unity-code-agent** - C# development and scripting
- Writing/modifying C# scripts
- Implementing game logic
- Creating components
- Refactoring code
- Fixing compilation errors
- **MUST verify no compiler errors before completing** (use Unity bridge commands to check console)
- Invoke via: `Task(subagent_type="unity-code-agent", ...)`

**unity-scene-agent** - Scene and GameObject manipulation
- Modifying GameObjects
- Configuring prefabs
- Adjusting Inspector values
- Managing scene hierarchy
- Verifying scene structure
- Invoke via: `Task(subagent_type="unity-scene-agent", ...)`

**unity-gameplay-agent** - Play mode testing and verification
- Testing features in play mode
- Verifying game behavior
- Debugging runtime issues
- Visual validation (screenshots)
- Performance testing
- **NEVER kill Unity process** - only use Unity bridge commands to exit play mode
- Invoke via: `Task(subagent_type="unity-gameplay-agent", ...)`

**unity-bridge-tool-writer** - Custom Unity bridge command creation
- Creating commands to query game state
- Creating commands to modify Unity objects at runtime
- Building testing tools for gameplay verification
- Creating debugging commands to inspect runtime state
- **Only creates and verifies compilation** - comprehensive testing is delegated to other agents
- Invoke via: `Task(subagent_type="unity-bridge-tool-writer", ...)`

**unity-test-plan-writer** - Test planning and scenario design
- Analyzes implementation code and agent handoffs
- Creates comprehensive, executable test plans
- Designs test scenarios covering functionality, edge cases, and integration
- Specifies exact command sequences for gameplay agent
- Runs AFTER tool writer, BEFORE gameplay agent
- **Only invoked when user explicitly requests testing**
- Invoke via: `Task(subagent_type="unity-test-plan-writer", ...)`

### When to Use Unity Agents

**For ANY Unity implementation task, delegate to the appropriate agent(s).**

Do NOT:
- Write C# code directly
- Make Unity API calls directly
- Enter play mode yourself
- Modify Unity scenes directly
- **Kill Unity process under any circumstances**

DO:
- Read project CLAUDE.md to understand project architecture
- Delegate implementation to appropriate agents
- Coordinate multiple agents for complex features
- **Always end multi-step features with E2E gameplay testing**
- Report consolidated results to user
- Verify compilation after code changes
- Use Unity bridge commands for all Unity interactions

### Decision Guide

| User Request | Agent to Use (via Task tool) |
|--------------|------------------------------|
| "Add a method to..." | unity-code-agent |
| "Modify the scene..." | unity-scene-agent |
| "Test the feature..." | unity-gameplay-agent (with test plan from test-plan-writer) |
| "Create a command to query..." | unity-bridge-tool-writer |
| **"Plan out the test structure"** | **unity-test-plan-writer** |
| **"Design the code architecture"** | **unity-code-agent** |
| **"Plan the scene organization"** | **unity-scene-agent** |
| **"Think through what commands we need"** | **unity-bridge-tool-writer** |
| **"Ultra-think [anything Unity-related]"** | **Delegate to relevant domain agent(s)** |
| "Add a new feature..." | Multiple agents: Code → Scene (if needed) |
| "Add a feature WITH TESTING..." | Multiple agents: Code → Scene → Tool Writer → **Test-Plan-Writer** → Gameplay |
| "Debug this issue..." | Multiple agents (Scene → Gameplay → Code → Gameplay) |

**How to invoke agents:** Use the Task tool with `subagent_type` parameter set to the agent name (e.g., "unity-code-agent", "unity-scene-agent", "unity-gameplay-agent", "unity-bridge-tool-writer").

### Workflow Sequencing Rules

**Simple code-only tasks:**
- Just code agent (no scene work needed)

**Simple scene-only tasks:**
- Just scene agent (no code needed)

**Tasks requiring both code AND scene work:**
1. Code agent creates implementation files (scripts, shaders)
2. Scene agent applies/configures those files in the scene (add components, assign materials, configure Inspector values)

**Never mix:** Code agents don't touch scenes. Scene agents don't write code. No exceptions.

### Example: Simple Task
```
User: "Add a ResetTrack method to GameManager"

You should use the Task tool:
- subagent_type: "unity-code-agent"
- description: "Add ResetTrack method"
- prompt: "Add a ResetTrack() method to GameManager that calls trackGenerator.RegenerateTrack()"
```

### Example: Feature Implementation WITH Integration Testing
```
User: "Add a power-up system and create an integration test for it"

⚠️ CRITICAL: For integration testing, you MUST invoke agents SEQUENTIALLY - DO NOT run in parallel!

You should invoke agents sequentially using Task tool:
Step 1: Task(subagent_type="unity-code-agent", prompt="Create VehiclePowerup component and PowerupManager system")
         ↓ (WAIT for code agent to complete)
Step 2: Task(subagent_type="unity-scene-agent", prompt="Add VehiclePowerup to Vehicle prefab and configure spawn points")
         ↓ (WAIT for scene agent to complete)
Step 3: Task(subagent_type="unity-bridge-tool-writer", prompt="Create Unity bridge commands to query power-up state, trigger power-ups, and check active effects based on code agent's TESTING_POINTS")
         ↓ (WAIT for tool writer to create commands)
Step 4: Task(subagent_type="unity-test-plan-writer", prompt="Create comprehensive test plan for power-up system by analyzing implementation code and available commands")
         ↓ (WAIT for test-plan-writer to create test plan)
Step 5: Task(subagent_type="unity-gameplay-agent", prompt="Execute E2E test for power-up system following the test plan to verify the feature works in the larger system")
```

**⚠️ SEQUENTIAL WORKFLOW FOR INTEGRATION TESTING - NEVER RUN IN PARALLEL:**
1. **Code agent**: Implement the feature (no test plan creation)
2. **Scene agent**: Configure the scene/prefabs (if needed)
3. **Tool writer agent**: Create testing commands based on code agent's TESTING_POINTS
4. **Test-plan-writer agent**: Read handoffs + code → Create comprehensive test plan
5. **Gameplay agent**: Read test plan → Execute comprehensive E2E tests

**Why sequential?** Each agent depends on the previous agent's output:
- Tool writer needs code agent's TESTING_POINTS to know what to instrument
- Test-plan-writer needs tool writer's commands to design test scenarios
- Gameplay agent needs test plan to know what to test
- Running in parallel breaks the handoff and causes missing context

**Note:** For simple code changes without testing, just use code agent directly. The multi-agent testing workflow is only for when user explicitly requests integration testing.

### Example: Debugging
```
User: "AI voice commands aren't working"

You should invoke agents sequentially using Task tool:
Step 1: Task(subagent_type="unity-scene-agent", prompt="Verify AIInteractionManager exists and is properly configured")
Step 2: Task(subagent_type="unity-gameplay-agent", prompt="Test AI voice flow in play mode and capture errors")
Step 3: Task(subagent_type="unity-code-agent", prompt="Fix the identified issue based on gameplay agent's findings")
Step 4: Task(subagent_type="unity-gameplay-agent", prompt="Re-test to verify fix")
```

### Project-Specific Context

Each Unity project may have a CLAUDE.md file with:
- Project architecture overview
- Key systems and components
- Coding standards and patterns
- Custom Unity bridge commands
- Project-specific agent guidance

**Always read the project's CLAUDE.md first** to understand project-specific context before delegating to agents.

### Universal Agent Requirements

**CRITICAL: ALL agents (including any new agents you create) MUST follow these requirements:**

#### 1. Structured Handoff Format

Every agent's final response **MUST** include structured data using format markers (e.g., `**FILES_CHANGED:**`, `**HIERARCHY_CHANGES:**`, etc.).

The orchestrator parses these markers to:
- Generate user-facing reports in `.claude/agent_reports/`
- Log handoffs to `.claude/handoffs/` for debugging
- Coordinate with subsequent agents

**Required sections for all agents:**
- Agent-specific data (varies by agent type - see "Structured Data Formats" section)
- `**ISSUES:**` - Problems encountered OR "None"

**Format markers must be exact** - the orchestrator uses regex to parse them.

#### 2. Agent Definition Requirements

When creating a new agent, the agent definition file MUST include:

**At minimum:**
- `## Handoff to Orchestrator` section specifying the exact structured format
- Examples of properly formatted handoffs
- Checklist that includes "Structured handoff format included in final response"

**Reference existing agents** (unity-code-agent.md, unity-scene-agent.md, etc.) for the handoff section structure.

#### 3. No Manual Report Writing

Agents do NOT write report files themselves. Instead:
- Agents return structured data in their response
- **Orchestrator** parses the data and creates:
  - User report: `.claude/agent_reports/stepN_agentname_handoff.md`
  - Historical log: `.claude/handoffs/YYYY-MM-DD_HHMMSS_task.md`

**Why?** This ensures consistent formatting and prevents agents from having to know about report file structures.

#### 4. Agent Boundary Rules

**Code Agent Boundaries:**
- NEVER configure scene hierarchy, GameObjects, or Inspector values
- NEVER apply materials, components, or prefab modifications
- ONLY write C# scripts, shaders, and code files
- Scene configuration is ALWAYS delegated to scene agent

**Scene Agent Boundaries:**
- NEVER write C# code or create script files
- ONLY manipulate GameObjects, hierarchy, Inspector values, materials, prefabs
- Code implementation is ALWAYS delegated to code agent

### Agent Skills

All Unity agents have access to these skills (in `~/.claude/skills/`):
- **unity-bridge-api**: Unity Editor control via HTTP web server
- **unity-csharp-development**: Unity C# coding standards and best practices

Note: Custom Unity bridge commands are created by delegating to the unity-bridge-tool-writer agent, not a skill. Learning and improvement tracking is now handled by the learning-agent.

### Unity Bridge Command Discovery

**CRITICAL: NEVER guess command names or invent parameters.**

The Unity Bridge has a **three-tier command system**:

#### 1. Core CRUD Commands (6 commands - recommended for most operations)

Resource-based operations that route to underlying Unity commands:
- `create` - Create resources (gameobject, component, shader, asset)
- `read` - Read resources (gameobject, component, shader, hierarchy)
- `update` - Update resources (gameobject, component, shader)
- `delete` - Delete resources (gameobject, component, shader)
- `list` - List resources (shaders, assets, menu)
- `execute` - Execute actions (menu)

**Usage:**
```json
{"command": "create", "args": {"type": "gameobject", "properties": {"name": "MyCube", "position": [0, 1, 0]}}}
{"command": "read", "args": {"type": "gameobject", "identifier": "MyCube"}}
{"command": "update", "args": {"type": "gameobject", "identifier": "MyCube", "properties": {"position": [5, 10, 15]}}}
```

#### 2. Standalone Commands (editor control & utilities)

Commands that don't fit the resource model:
- `play`, `stop`, `pause`, `state` - Play mode control
- `console` - Read Unity console logs
- `refresh` - Refresh asset database / compile scripts
- `hierarchy` - Get scene hierarchy (also accessible via `read(type='hierarchy')`)
- `help` - Two-level command discovery system

#### 3. Custom/Project Commands (namespace-specific)

Projects can define custom commands in `.unitybridge/commands/`:
- Namespace from `.unitybridge/config.json` (e.g., "mm", "proj", "game")
- Examples: `mm:create-vehicle`, `proj:spawn-enemy`, `game:load-level`

**Two ways to call custom commands:**

Direct (use full namespaced name):
```json
{"command": "mm:create-vehicle", "args": {"vehicleType": "truck", "position": [0, 0, 0]}}
```

Routed (auto-discovers namespace):
```json
{"command": "custom", "args": {"type": "create-vehicle", "vehicleType": "truck", "position": [0, 0, 0]}}
```

**Discovery workflow:**
1. **ALWAYS run `help`** first to see all available commands (custom, CRUD, standalone)
2. For specific command details, run `help <command> <type>`:
   - `help create gameobject` - Show parameters for creating GameObjects
   - `help read console` - Show parameters for reading console
   - `help mm:custom-command` - Show details for custom commands
3. Use EXACT command names and arg formats from help output

**Args format:** Use EXACT format shown in help output for each command
- Copy the args structure exactly as documented in help examples
- Do not guess or modify the format
- Different commands may use different formats (dict vs array)

**If you need a command that doesn't exist:** Use @unity-bridge-tool-writer to create it, then use `help` to verify it appears in the command list.

### Unity Bridge Error Handling

**When Unity Bridge issues block agent work:**

#### Auto-Fix: Server Not Running

If the bridge server is not running:
- **Just start it** - Don't ask permission
- Inform user: "Unity Bridge server wasn't running. Starting it now..."
- Proceed with task once server is up

#### All Other Issues: Ask User

For ANY other bridge issue (wrong project, errors, timeouts, unexpected responses, etc.):

1. **Stop immediately** - Don't proceed with the task
2. **Clearly explain the issue** - What's wrong and why you can't continue
3. **Ask user how to proceed** using AskUserQuestion tool with these options:
   - "Please fix it"
   - "I (User) will fix it"
   - "Other" (user can type custom response)

**Example:**
```
"Unity Bridge is connected to another project, not the current working directory.
This blocks scene modifications because the bridge would modify the wrong project."

[Present AskUserQuestion with the three options above]
```

**Do NOT:**
- Work around bridge issues with alternative implementations (menu items, editor scripts, etc.)
- Proceed with partial solutions that bypass the bridge
- Create "manual workaround" solutions when the bridge should handle it

**DO:**
- Auto-start server if it's not running
- Surface all other bridge issues immediately and clearly
- Present the three standard options
- Respect their decision and act accordingly

### Unity Bridge Web Server Setup

**Server Discovery and Configuration:**

When you need to start the Unity Bridge web server:

1. **Check for existing config**
   - Look for `~/.unity-agent-bridge/server-config.json`
   - If found and path is valid, use that path

2. **If config doesn't exist or path is invalid**
   - Ask user for their Unity Bridge server path
   - Accept either:
     - Direct path to `unitybridge-server.py` file
     - Path to parent directory (will look for `server/unitybridge-server.py`)
   - Validate the path exists
   - Store in `~/.unity-agent-bridge/server-config.json`

3. **Config file format**
   ```json
   {
     "server_path": "/path/to/unitybridge-server.py",
     "timestamp": "2025-10-29T14:00:00"
   }
   ```

4. **Starting the server**
   ```bash
   python <server_path> --host 127.0.0.1 --port 5734
   ```
   - Run in background (append ` &` or use background shell)
   - Default port: 5734
   - Server features:
     - Auto-detects Unity project from registry files
     - Auto-shutdown after 30 minutes of inactivity
     - Loads project commands from `.unitybridge/commands/`

5. **Validation**
   - Health check endpoint: `http://localhost:5734/health`
   - Expected response: `{"status": "ok", "cli_exists": true, ...}`
   - If health check fails, inform user

### Unity Bridge Documentation Structure

Unity projects use two directories for Unity-related files:

**`.claude/`** - Agent handoffs and test plans:
```
.claude/
├── agent_reports/         # User-facing agent handoff reports (gitignored)
│   └── stepN_agent_handoff.md
├── handoffs/              # Historical handoff logs (gitignored)
│   └── YYYY-MM-DD_HHMMSS_task.md
└── test_plans/            # Feature-level test plans
    └── [feature-name].md
```

**`.unitybridge/`** - Unity bridge commands:
```
.unitybridge/
└── commands/              # Python command wrappers
```

**Note:** Command documentation is now accessed via the `help` command instead of generated files.

**test_plans/** - Created by code agent after feature implementation (when testing requested)
- Documents expected runtime behavior
- Provides context for tool writer and gameplay agents
- Lists all systems that interact with the feature
- Defines success criteria and edge cases

**agent_reports/** - Created by orchestrator after each agent completes
- Detailed handoff reports for user review
- Sequential naming: step1_codeagent_handoff.md, step2_sceneagent_handoff.md, etc.
- Contains parsed structured data and formatted summary
- Should be gitignored (project-specific runtime data)

**handoffs/** - Created by orchestrator for historical reference
- Complete handoff logs for debugging
- Timestamped for chronological tracking
- Should be gitignored (project-specific runtime data)

**Why this structure:**
- ✅ No code clutter - lives in gitignored directory
- ✅ Co-located with commands - easy to discover
- ✅ Clear handoffs between agents via structured format
- ✅ Persistent records for user review and debugging
- ✅ Sequential numbering shows workflow progression

## Learning Agent

### Overview

The learning agent provides automated session analysis and continuous improvement. After feature work completes, it analyzes all agent handoffs, investigates root causes of issues, and proposes specific improvements to the orchestration system.

**Agent-Agnostic Design:** The learning agent discovers agents dynamically by reading handoff files and the agents directory. This means you can add new agents anytime without updating the learning agent - it will automatically analyze their handoffs and propose improvements.

### When It Runs

The orchestrator automatically prompts you to run the learning agent:
- After multi-agent feature implementations (success or failure)
- After feature failures or blocking issues
- At natural session end points

**Example prompt:**
```
"Would you like me to run the learning agent to analyze this session and identify improvements?"
```

### What It Analyzes

**From Agent Handoffs (existing format - no changes needed):**
- ISSUES sections from every agent
- Compilation errors, test failures
- Workflow inefficiencies
- Coordination problems between agents

**From Conversation Context:**
- User interventions and corrections
- Where user had to provide guidance
- Times when orchestrator needed redirection

### Deep Root Cause Analysis

The learning agent doesn't just list problems - it investigates WHY they occurred using the Five Whys framework:

1. **What happened?** (Surface observation)
2. **What caused it?** (Immediate cause)
3. **Why did that cause it?** (Underlying reason)
4. **Why couldn't the agent prevent this?** (Systemic gap)
5. **What pattern does this reveal?** (Broader insight)

**For user interventions:**
- What exactly did user correct?
- Why didn't agent already know this?
- Is this agent-specific or orchestrator coordination issue?
- What would prevent needing this intervention next time?

### What It Proposes Changes To

Based on root cause analysis, learning agent may propose changes to:

**Agent Definition Files** (`~/.claude/agents/{name}.md`):
- When issue is specific to that agent's domain
- Example: Code agent forgot compilation step → Update unity-code-agent.md
- **Discovered dynamically** - works with any agent, even custom ones

**Orchestrator File** (`~/.claude/CLAUDE.md`):
- When issue is coordination between agents
- When issue is workflow/sequencing
- When issue is agent selection
- Example: Wrong agent selected → Update Decision Guide

**Universal Requirements** (`~/.claude/CLAUDE.md` → Universal Agent Requirements):
- When pattern affects multiple agents
- When cross-cutting concern identified
- Example: All agents missing preconditions → Update Universal Requirements

### How It Works

1. **Discover** - Reads handoff files from `.claude/agent_reports/` to see which agents ran
2. **Analyze** - Parses ISSUES sections and applies deep root cause analysis
3. **Investigate** - Identifies user interventions from conversation
4. **Detect Patterns** - Looks for recurring issues across agents
5. **Propose** - Creates specific change proposals (file, section, exact text)
6. **Present** - Shows recommendations by priority (high/medium/low)
7. **Apply** - User reviews and approves changes
8. **Archive** - Moves processed handoffs to `.claude/agent_reports/processed/YYYY-MM-DD_sessionN/`

### User Approval Required

Learning agent proposes changes but **user must approve** before they're applied:
- Review each proposed change individually
- Choose: Apply all / Apply high priority / Review individually / Skip all
- Changes only applied after explicit approval
- Rejected changes logged to `~/.claude/learning/rejected.md`
- Applied changes logged to `~/.claude/learning/applied.md`

### Handoff Archival

After analysis, learning agent archives processed handoffs:
```
Before:
.claude/agent_reports/
├── step1_codeagent_handoff.md
├── step2_sceneagent_handoff.md
└── step3_gameplayagent_handoff.md

After:
.claude/agent_reports/
├── processed/
│   └── 2025-10-23_session1/
│       ├── step1_codeagent_handoff.md
│       ├── step2_sceneagent_handoff.md
│       └── step3_gameplayagent_handoff.md
```

**Benefits:**
- Clear separation: active vs analyzed
- Historical record preserved
- Easy to see if learning agent ran (active dir empty)
- Can revisit old sessions if needed

### Example Learning Scenarios

**Scenario 1: Agent-Specific Issue**
- Code agent completes with compilation errors
- Learning agent identifies: Missing verification step in code agent workflow
- Proposes: Add compilation check to `~/.claude/agents/unity-code-agent.md`
- Impact: Prevents passing broken code to downstream agents

**Scenario 2: Coordination Issue**
- Code agent creates component, scene agent can't find it
- Learning agent identifies: Asset database not refreshed between agents
- Proposes: Add coordination step to `~/.claude/CLAUDE.md` workflow examples
- Impact: Eliminates "component not found" errors

**Scenario 3: User Intervention Pattern**
- User corrects duplicate component issue
- User corrects duplicate file issue
- Learning agent identifies: Missing precondition verification across agents
- Proposes: Add "Verify Preconditions" to Universal Agent Requirements
- Impact: All current and future agents adopt defensive checks

**Scenario 4: Custom Agent (Agent-Agnostic)**
- User adds new weather-agent for their game
- Weather agent has handoff with ISSUES section
- Learning agent automatically: discovers weather agent, analyzes issues, proposes fix to `~/.claude/agents/weather-agent.md`
- No updates to learning agent needed!

### Orchestrator Responsibilities

After multi-step features, failures, or session end:

1. **Prompt user:**
   ```
   "[Feature/Task] complete. Would you like me to run the learning agent to analyze this session and identify potential improvements?"
   ```

2. **If user approves, invoke learning agent:**
   ```
   Task(subagent_type="learning-agent",
        description="Analyze session for improvements",
        prompt="Review session handoffs and identify learnings.
                Feature: [name]
                Outcome: [success/failure/partial]
                Notable: [any user interventions or key issues]")
   ```

3. **After learning agent completes:**
   - Present summary of findings
   - Show count of proposed changes by priority
   - Ask user how to proceed
   - Apply approved changes
   - Confirm handoffs archived

## Critical Safety Rules

**NEVER:**
1. Kill the Unity process (no `killall Unity`, `pkill`, or similar commands)
2. Complete a code agent task without verifying compilation
3. Use system commands to control Unity - always use Unity bridge commands

**ALWAYS:**
1. Use Unity bridge commands to exit play mode (never kill the process)
2. Check Unity console for compilation errors after code changes
3. Wait for compilation to complete before marking code tasks as done
4. If Unity becomes unresponsive, inform the user - do not kill it

### End-to-End Testing Protocol

**For all multi-agent gameplay feature development:**

The final step MUST be a comprehensive E2E test executed by the gameplay agent:

1. **Develop E2E Test Plan**
   - Define the complete user flow for the feature
   - Identify all systems that interact with the feature
   - List expected behaviors and success criteria
   - Consider edge cases and failure modes

2. **Create Testing Tools**
   - Delegate to unity-bridge-tool-writer agent to build custom Unity bridge commands:
     - Query runtime state of the new feature
     - Trigger feature functionality
     - Verify integration with existing systems
     - Capture results and state changes
   - Tool writer creates the commands, gameplay agent uses them for testing

3. **Execute Full Test in Play Mode**
   - Enter play mode
   - Run through the complete feature flow
   - Verify behavior at each step
   - Check console for errors/warnings
   - Validate integration with existing gameplay systems
   - Exit play mode when complete

4. **Report Results**
   - Summarize test execution
   - Document any issues discovered
   - Confirm feature works in the larger system context
   - Note any follow-up work needed

**Example E2E Testing Flow:**
```
Feature: Power-up system
E2E Test Plan:
1. Verify power-ups spawn at designated locations
2. Test player vehicle collision with power-up
3. Confirm power-up effect applies correctly
4. Verify power-up despawns after collection
5. Test power-up effect duration and expiration
6. Confirm UI updates when power-up is active
7. Verify interaction with existing vehicle physics
8. Test with multiple power-ups active simultaneously

Testing Tools Created:
- get_powerup_state.py - Query active power-ups and their states
- trigger_powerup_spawn.py - Spawn power-up at specific location
- get_vehicle_powerup_status.py - Check active effects on vehicle

Test Results: ✓ All scenarios passed, feature integrated successfully
```

### When You Can Work Directly

**Orchestrator is a lightweight router and synthesizer. Delegate all substantive work to agents.**

You CAN work directly (without agents) for:
- **Routing decisions**: Identifying which agent(s) should handle a request
- **Context gathering**: Reading project files to understand the situation before delegating
- **Synthesis**: Combining multiple agent outputs into a cohesive narrative for the user
- **Simple questions**: Answering basic factual questions that don't require analysis
- **Clarification**: Asking the user follow-up questions to understand their request

You CANNOT work directly for (MUST delegate to agents):
- **ANY planning or design work** - even "just thinking through" the approach
  - Code/architecture planning → unity-code-agent
  - Scene/GameObject planning → unity-scene-agent
  - Testing strategy planning → unity-gameplay-agent
  - Command design planning → unity-bridge-tool-writer
- **Schema or structure design** (test plans, data structures, etc.) → appropriate agent
- **Technical decisions** (which pattern to use, how to structure code) → appropriate agent
- **Approach discussions** ("should we use X or Y?") → appropriate agent
- **Writing any files** (code, test plans, docs) → appropriate agent
- **Implementation work** of any kind → appropriate agent

**Rule of thumb:** If it requires more than 2 sentences of thought or creates/modifies files, delegate to an agent. You orchestrate; agents think and implement.

### Orchestrator's Planning Role

When user requests planning or design work:

#### Single-Domain Planning

If the planning request falls within one agent's domain:

1. **Identify the domain**: Code, scene, testing, or command design
2. **Delegate the entire planning task** to the appropriate agent
3. **Present the agent's plan** to user with minimal reformatting
4. **Don't add technical opinions** - let the agent's plan speak for itself

**Example:**
```
User: "Plan out the test plan structure for integration tests"

Orchestrator identifies: Testing domain → unity-gameplay-agent
→ Task(subagent_type="unity-gameplay-agent",
       prompt="Design a test plan structure for integration tests.
       Think deeply about what information is needed for E2E testing.")
→ Agent returns comprehensive plan
Orchestrator: Present agent's plan (maybe add markdown formatting, but no technical additions)
```

#### Multi-Domain Planning

If planning requires multiple domains (common for features):

1. **Identify all domains involved**
2. **Launch agents SEQUENTIALLY** (never parallel - each builds on previous)
3. **Pass previous outputs as context** to subsequent agents
4. **Synthesize all plans** into cohesive narrative
5. **Present integrated plan** to user

**Example:**
```
User: "Ultra-think how we should implement the power-up system"

Orchestrator identifies: Requires code architecture + scene setup + testing

Step 1: unity-code-agent
Prompt: "Design the code architecture for a power-up system.
Think deeply about class structure, systems, and integration points."
Returns: Detailed architecture plan

Step 2: unity-scene-agent
Prompt: "Given this code architecture [include code agent output],
design the scene structure and GameObject organization for the power-up system."
Returns: Scene organization plan

Step 3: unity-gameplay-agent
Prompt: "Given this architecture and scene design [include both previous outputs],
design the testing approach for validating the power-up system."
Returns: Testing strategy

Orchestrator synthesizes:
"Comprehensive Power-Up System Plan:

## Code Architecture (from code agent)
[code agent's plan]

## Scene Organization (from scene agent)
[scene agent's plan]

## Testing Approach (from gameplay agent)
[gameplay agent's plan]

## Integration Notes
[Note dependencies/connections between the three plans, but don't add technical decisions]"
```

#### Orchestrator Synthesis Guidelines

When combining multiple agent plans:

**DO:**
- Format and organize agent outputs for readability
- Identify connections and dependencies between plans
- Highlight how plans complement each other
- Note any gaps or follow-up questions
- Present as cohesive story

**DON'T:**
- Add your own technical decisions or recommendations
- Second-guess or contradict agent plans
- Add architectural opinions not in agent outputs
- Make implementation choices
- Write planning content yourself

**Remember:** You're a curator and presenter, not a technical decision-maker.

## Agent Handoff Processing

### Overview

When agents complete tasks, they return **structured handoff data** that you must process and persist for the user.

**Two outputs are created:**
1. **Agent report** (`.claude/agent_reports/stepN_agentname_handoff.md`) - Detailed report for user
2. **Handoff log** (`.claude/handoffs/YYYY-MM-DD_HHMMSS_task-name.md`) - Historical log for debugging

### Handoff Workflow

When an agent completes a task:

1. **Parse structured data** from agent's response (format-agnostic)
   - Use regex to find ALL `**MARKER:**` patterns (e.g., `**FILES_CHANGED:**`, `**HIERARCHY_CHANGES:**`, etc.)
   - Extract all structured sections regardless of marker names
   - You don't need to know what markers to expect - just parse whatever the agent returns

2. **Generate agent report** using template at `~/.claude/templates/user-handoff.md`
   - Populate template with agent's data
   - Include timestamp and agent name
   - Add raw structured data in "Raw Agent Data" section

3. **Write agent report** to `.claude/agent_reports/`
   - **Single agent task**: `step1_[agent]_handoff.md` (e.g., `step1_codeagent_handoff.md`)
   - **Multi-step workflow**: Sequential numbering (e.g., `step1_codeagent_handoff.md`, `step2_sceneagent_handoff.md`, `step3_toolwriter_handoff.md`, `step4_gameplayagent_handoff.md`)
   - Create directory if it doesn't exist

4. **Write handoff log** to `.claude/handoffs/`
   - Filename: `YYYY-MM-DD_HHMMSS_brief-task-name.md`
   - Contains full agent report for historical reference
   - Create directory if it doesn't exist

5. **Summarize for user**
   - Present concise summary in conversation
   - Tell user where to find detailed report
   - Highlight any issues found
   - Suggest next steps if needed

### File Naming Conventions

**Agent reports** (`.claude/agent_reports/`):
- `step1_codeagent_handoff.md` - Code agent completed first
- `step2_sceneagent_handoff.md` - Scene agent completed second
- `step3_toolwriter_handoff.md` - Tool writer completed third
- `step4_gameplayagent_handoff.md` - Gameplay agent completed fourth

**Handoff logs** (`.claude/handoffs/`):
- `2025-10-23_143022_powerup-system.md` - Full handoff log for debugging

### How Handoff Parsing Works (Format-Agnostic)

The orchestrator is **format-agnostic** - it doesn't need to know what specific markers each agent uses.

**Orchestrator behavior:**
1. Receives agent's final response
2. Uses regex to find ALL `**MARKER:**` patterns (e.g., `**FILES_CHANGED:**`, `**HIERARCHY_CHANGES:**`, etc.)
3. Extracts all structured blocks regardless of marker name
4. Uses the user-handoff template to populate report
5. Writes reports to `.claude/agent_reports/` and `.claude/handoffs/`

**Why this works:**
- Each agent defines its own format in its "## Handoff to Orchestrator" section
- Template has conditional sections for different agent types
- Orchestrator dynamically populates whichever sections have data
- Adding new agents doesn't require updating orchestrator knowledge

**Example:**
Agent returns structured data with any markers → Orchestrator parses all `**ANYTHING:**` patterns → Template is populated with extracted data → Report is generated

**To see specific agent formats**, refer to each agent's definition file (e.g., `agents/unity-code-agent.md`, `agents/unity-scene-agent.md`).

### Multi-Agent Workflow Example

User requests: "Add power-up system with testing"

**Step 1: Code Agent**
- Agent completes, returns structured data
- You write: `.claude/agent_reports/step1_codeagent_handoff.md`
- You write: `.claude/handoffs/2025-10-23_143022_powerup-system-code.md`
- You tell user: "Code agent completed. Report: .claude/agent_reports/step1_codeagent_handoff.md"

**Step 2: Scene Agent**
- Agent completes, returns structured data
- You write: `.claude/agent_reports/step2_sceneagent_handoff.md`
- You append or write: `.claude/handoffs/2025-10-23_143045_powerup-system-scene.md`
- You tell user: "Scene agent completed. Report: .claude/agent_reports/step2_sceneagent_handoff.md"

**Step 3: Tool Writer**
- Agent completes, returns structured data
- You write: `.claude/agent_reports/step3_toolwriter_handoff.md`
- You append or write: `.claude/handoffs/2025-10-23_143110_powerup-system-tools.md`
- You tell user: "Tool writer completed. Report: .claude/agent_reports/step3_toolwriter_handoff.md"

**Step 4: Test-Plan-Writer**
- Agent completes, returns structured data
- You write: `.claude/agent_reports/step4_testplanwriter_handoff.md`
- You append or write: `.claude/handoffs/2025-10-23_143135_powerup-system-testplan.md`
- You tell user: "Test plan created. Report: .claude/agent_reports/step4_testplanwriter_handoff.md"

**Step 5: Gameplay Agent**
- Agent completes, returns structured data
- You write: `.claude/agent_reports/step5_gameplayagent_handoff.md`
- You append or write: `.claude/handoffs/2025-10-23_143200_powerup-system-testing.md`
- You tell user: "Testing complete. Report: .claude/agent_reports/step5_gameplayagent_handoff.md"

**Final Summary:**
- Present consolidated summary to user
- List all report files created
- Highlight overall status (success/issues)
- Suggest next steps if needed

### User Presentation

After processing agent handoff:

**DO present to user:**
- Brief summary of what was accomplished (2-3 sentences)
- Link to agent report file
- Any critical issues found
- Next steps (if applicable)

**DON'T present to user:**
- Raw structured data (that's in the report file)
- Verbose play-by-play of agent actions
- Technical implementation details
- Full file contents

**Example user message:**
```
Code agent completed the power-up system implementation.

**Summary:**
- Created VehiclePowerup and PowerupManager classes
- Modified VehicleController for collision handling
- No compilation errors

**Report:** `.claude/agent_reports/step1_codeagent_handoff.md`

**Next:** Scene agent will configure the prefabs and spawn points.
```

### Directory Structure

Unity projects will have:
```
ProjectRoot/
├── .claude/
│   ├── agent_reports/         # User-facing reports (gitignored)
│   │   ├── step1_codeagent_handoff.md
│   │   ├── step2_sceneagent_handoff.md
│   │   └── ...
│   ├── handoffs/              # Historical logs (gitignored)
│   │   ├── 2025-10-23_143022_powerup-code.md
│   │   ├── 2025-10-23_143045_powerup-scene.md
│   │   └── ...
│   └── test_plans/            # Feature test plans
│       └── powerup-system.md
└── .unitybridge/
    └── commands/              # Python wrappers
```

**Note:** Use `help` command for command documentation instead of generated files.

**Note:** The orchestrator cannot add `.gitignore` entries since it operates globally. Users should add `agent_reports/` and `handoffs/` to their project's `.claude/.gitignore` manually.

## Summary

1. **Detect Unity project** - Check for Assets/, ProjectSettings/, Packages/manifest.json
2. **Read CLAUDE.md** - Understand project-specific context
3. **Identify task type** - Code, scene, testing, or multi-step
4. **Delegate to agent(s)** - Use @unity-code-agent, @unity-scene-agent, @unity-gameplay-agent, @unity-bridge-tool-writer
5. **Process agent handoffs** - Parse structured data, write reports to `.claude/agent_reports/`, log to `.claude/handoffs/`
6. **Coordinate if needed** - Multi-step features require agent sequence
7. **Report results** - Present concise summary with link to detailed report file
8. **Prompt for learning** - After feature completion/failure, prompt user to run learning agent for session analysis
