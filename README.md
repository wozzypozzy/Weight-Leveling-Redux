### Overview

**Weight Leveling Redux** is my fork of [Weight Leveling by SomeTransGirl](https://sp-mod.com/mod/2961/weight-leveling). I as well as a few commenters on the original page were interested in having a config to tweak the mod with, but I guess OP wasn't interested in providing that so I did and a little more! (no shade at OP).
 
WLR keeps the original idea of reducing _all_ item and gear weights as your PMC level increases, but now contains three variables for you to configure and adds a couple robustness and performance improvements.

---

### Settings
You can configure the mod via the BepInEx menu in-game (F12)

`Reduction Per Step (%)`
 - 0 - 100 || Percent of item weight removed for each step.

`Levels Per Step`
 - 1 - 100 || Number of levels that make up one step; a step being a block of levels. With `Levels Per Step = 5`, the weight reduction modifier will be applied every **5** levels.
 - The value here shows as a percentage; it's not. 

`Max Reduction (%)`
 - 0 - 100 || Upper limit on the total reduction. 50 means items never weigh less than 50% of their normal weight.


Recommended settings:
 - `levels per step`: 2-5
 - `reduction per step`: 5-15%
 - `max reduction`: 50-90%

---

### Installation

Download the latest version from the releases page. Extract the contents of the zip into your SPT folder where your EscapeFromTarkov.exe is located. You should end up with:

`<SPT folder>/BepInEx/plugins/WeightLevelingRedux/WeightLevelingRedux.dll`

---

### Notes

- The reduction is based on your **PMC** level. The weight reduction also applies to your Scav.
- It applies to the weight of every item and is applied once per item. Container and stack totals are built from the reduced item weights, so a loaded backpack is not reduced twice.
- Underbarrel launchers use their own weight calculation in the game, so they're patched separately and their weight is reduced the same way as every other item.
- When you make a config change, the mod clears its cached multiplier and tells the game to recalculate your total weight. The weight display and the stamina/overweight effects update right away

### Recommended mod(s)
[Better BepInEx](https://sp-mod.com/mod/3207/better-bepinex)
- Name speaks for itself

### Credits

[SomeTransGirl](https://sp-mod.com/user/120119/sometransgirly): author of the original Weight Leveling mod, which I forked from.
