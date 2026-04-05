# Keyboard Mouse Controller Tool - User Guide

## Overview
This tool allows you to control your mouse cursor using your keyboard and simulate all mouse functions. It includes a global keyboard hook to intercept keyboard input even when the application is not in focus, and provides **highly customizable cursor speed** with adjustable performance settings.

## Installation & Running
1. Build and run the application
2. The application window will display all available keyboard shortcuts
3. Press **Ctrl+Alt+M** to activate/deactivate the tool
4. Press **Ctrl+Alt+S** to open the Settings dialog for customization

## Features

### 1. Mouse Movement (Arrow Keys)
- **Up Arrow**: Move cursor UP
- **Down Arrow**: Move cursor DOWN
- **Left Arrow**: Move cursor LEFT
- **Right Arrow**: Move cursor RIGHT
- Combine multiple arrow keys for diagonal movement (e.g., Up + Right)
- Movement is continuous while keys are held down

### 2. Mouse Clicks
- **Z**: Left Click (standard click)
- **X**: Right Click (context menu)
- **C**: Middle Click
- **D**: Double Click (useful for opening files/folders)

### 3. Mouse Button Control (for Dragging)
- **V**: Mouse Button Down (hold left button)
- **B**: Mouse Button Up (release left button)
- Use V to start dragging, then use arrow keys to move, then press B to release

### 4. Scroll Functionality
- **W**: Scroll UP
- **S**: Scroll DOWN

### 5. Speed Control
- **+ (Plus)**: Increase mouse cursor speed
- **- (Minus)**: Decrease mouse cursor speed
- Default speed is 10 pixels per keystroke
- Maximum speed is now 100 (much faster than before!)
- Current speed range is displayed in the application window

### 6. Customization Features (NEW!)
- **Ctrl+Alt+S** or click **? Settings** button to open Settings dialog
- **Customize Current Speed**: Set the speed to any value between min and max
- **Customize Min/Max Range**: Set your own minimum (default 1) and maximum (default 100) speed limits
- **Performance Tuning**: Adjust timer interval (5-100ms) for responsiveness vs. CPU usage
  - Lower values = Faster cursor movement but higher CPU usage
  - Default is 20ms for optimal balance
- **Reset to Defaults**: Restore all settings to factory defaults with one click

### 7. Activation/Deactivation
- **Ctrl+Alt+M**: Toggle the tool ON/OFF
- When active: Status shows "ACTIVE" in GREEN
- When inactive: Status shows "INACTIVE" in RED
- When inactive, keyboard shortcuts won't trigger mouse movements

## Technical Details

### Speed Improvements
1. **Increased Maximum Speed**: From 20 to 100 pixels per keystroke
2. **Optimized Timer**: Changed default interval from 30ms to 20ms for faster response
3. **Customizable Performance**: Users can fine-tune the timer interval based on their needs
4. **No Speed Limitations**: Users can now set speed from 1 to 100 freely

### Files Included
1. **MouseController.cs** - Handles all mouse operations using Windows API (P/Invoke)
   - Mouse movement with boundary checking
   - Click operations (left, right, middle, double)
   - Scroll functionality
   - Drag operations (button down/up)
   - **NEW**: Configurable min/max speed limits

2. **GlobalKeyboardHook.cs** - Implements a global keyboard hook
   - Intercepts keyboard input system-wide
   - Works even when application window is not focused
   - Custom event system for key down/up events

3. **Form1.cs** - Main application logic
   - Manages keyboard input events
   - Controls mouse operations based on key presses
   - Handles tool activation/deactivation
   - Manages cursor speed adjustment
   - **NEW**: Settings integration

4. **Form1.Designer.cs** - UI layout
   - Displays status information
   - Shows all available shortcuts
   - Shows current cursor speed and range
   - **NEW**: Settings button for easy access

5. **SettingsForm.cs & SettingsForm.Designer.cs** - NEW!
   - Comprehensive settings dialog
   - Speed customization
   - Min/Max range customization
   - Timer interval adjustment
   - Reset to defaults option

## Usage Tips

### For Precise Positioning
- Set speed to a lower value (e.g., 1-5) in Settings for pixel-perfect accuracy

### For Fast Movement
- Set speed to a higher value (e.g., 50-100) in Settings for rapid cursor navigation
- Adjust timer interval down to 5-10ms for maximum responsiveness

### For Dragging Operations
1. Position cursor over the item you want to drag
2. Press **V** (button down)
3. Use arrow keys to drag to the new location
4. Press **B** (button up) to complete the drag

### Performance Optimization
- If your CPU usage is high, increase timer interval (e.g., 30-50ms)
- If mouse movement feels sluggish, decrease timer interval (e.g., 10-15ms)
- The default 20ms provides good balance for most systems

### Settings Persistence
- Settings are applied immediately and remain until you restart the application
- Use the Reset button to restore defaults at any time

## Compatibility
- Works on Windows operating systems with .NET Framework 4.8
- Requires administrator privileges for the global keyboard hook
- Won't interfere with regular keyboard input in other applications

## Keyboard Shortcuts Summary
| Shortcut | Action |
|----------|--------|
| **Ctrl+Alt+M** | Activate/Deactivate Tool |
| **Ctrl+Alt+S** | Open Settings |
| **Arrow Keys** | Move Mouse |
| **Z** | Left Click |
| **X** | Right Click |
| **C** | Middle Click |
| **D** | Double Click |
| **W** | Scroll Up |
| **S** | Scroll Down |
| **+** | Increase Speed |
| **-** | Decrease Speed |
| **V** | Hold Mouse Button |
| **B** | Release Mouse Button |

## Notes
- The tool is always active once launched (activate/deactivate state is controlled by Ctrl+Alt+M)
- Mouse position is clamped to screen boundaries to prevent cursor from going off-screen
- Keyboard events are processed efficiently with configurable intervals
- All mouse functions are simulated through Windows API calls
- Changes in Settings are applied immediately without restart
