# Quick Reference - Speed Customization

## How Speed Works Now

### Speed = Distance per keystroke
- Speed 1 = 1 pixel per arrow key press
- Speed 10 = 10 pixels per arrow key press (default)
- Speed 100 = 100 pixels per arrow key press (maximum)

### Timer Interval = How often movement happens
- 5ms = 200 updates/second (very fast, high CPU)
- 20ms = 50 updates/second (default, balanced)
- 100ms = 10 updates/second (slow, low CPU)

### Maximum Speed Calculation
**Max Distance/Second = Speed × (1000 ÷ Timer Interval)**

Examples:
- Default: 10 × 50 = 500 pixels/second
- Fast: 50 × 50 = 2500 pixels/second
- Ultra-Fast: 100 × 20 = 5000 pixels/second

## Getting Started with Settings

1. **Press Ctrl+Alt+S** to open Settings dialog
2. **Adjust Current Speed** slider to desired value
3. **Check "Current Speed" display** to see live feedback
4. **Click OK** to apply changes

## Recommended Presets

### Precision Work (Drawing, Photo Editing)
- Speed: 2-5
- Timer: 15ms
- Use: Pixel-perfect control

### General Computing
- Speed: 10 (default)
- Timer: 20ms (default)
- Use: Balanced for daily tasks

### Fast Navigation
- Speed: 30-40
- Timer: 15ms
- Use: Quick screen navigation

### Extreme Speed
- Speed: 80-100
- Timer: 10ms
- Use: Maximum cursor velocity

### Low Power Mode
- Speed: 15-20
- Timer: 50-100ms
- Use: Reduce CPU consumption

## Troubleshooting Speed Issues

### Mouse moves too slow?
1. Increase Speed to 30-50
2. Decrease Timer Interval to 10-15ms
3. Combine both for maximum effect

### Mouse moves too fast?
1. Decrease Speed to 5-10
2. Increase Timer Interval to 30-50ms

### High CPU usage?
1. Increase Timer Interval to 50-100ms
2. Decrease Speed to lower values

### Mouse jittery or jumping?
1. Decrease Speed
2. Decrease Timer Interval slightly
3. Add more pixels at slower rate

## Real-World Speed Examples

### At 50 pixels/second (Speed 10, Timer 20ms)
- Cross 1920px display: ~38 seconds
- Cross 1080px display: ~21 seconds

### At 500 pixels/second (Speed 50, Timer 20ms)
- Cross 1920px display: ~3.8 seconds
- Cross 1080px display: ~2.1 seconds

### At 5000 pixels/second (Speed 100, Timer 5ms)
- Cross 1920px display: ~0.38 seconds
- Cross 1080px display: ~0.21 seconds

## One-Click Speed Presets

To quickly switch between presets without opening settings:

**For Slow Speed:** Press - several times (reduces speed 1 per press)
**For Fast Speed:** Press + multiple times (increases speed 1 per press)

Or open Settings and adjust the slider to your preferred value.

## Advanced Tweaking

### For Gaming
- Speed: 40-60
- Timer: 10-15ms
- Reason: Need responsive, fast cursor

### For Coding
- Speed: 15-25
- Timer: 20ms
- Reason: Moderate accuracy needed

### For Accessibility
- Speed: 20-30
- Timer: 30-50ms
- Reason: Large movements, lower power

### For Accessibility (Tremor Issues)
- Speed: 5-10
- Timer: 50-100ms
- Reason: Slow, steady movement

## Settings Persistence

?? Note: Settings are **NOT** saved between sessions
- Changes apply immediately
- Lost when you close the application
- Use Reset button to return to defaults
- Each startup uses default values

## Need Help?

1. **Speed too fast?** Lower the number
2. **Speed too slow?** Raise the number
3. **Movement stuttering?** Reduce Timer Interval
4. **High CPU?** Increase Timer Interval
5. **Reset everything?** Click the Reset button in Settings

---

**Default Values:**
- Speed: 10
- Min: 1
- Max: 100
- Timer: 20ms
