Name: Fitness Bar
Summary: Shows your hidden Fitness stat on the HUD as a thin bar under the Life bar, turning amber below 40 and red below 30, where you become Weakened. Hover it for a box that says what Fitness does, its exact value, how far you are from Weakened and what raises it. Looks like the game's other bars, in seven languages. Needs Exiled's Toolkit.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/1-save-safe.png[/img][/center]

Your character has a Fitness stat the HUD never shows. High Fitness lowers your chance of getting sick, and below 30 you become Weakened. Staying Hungry or Fatigued for too long wears it down. Fitness Bar puts it on screen, right under the Life bar, so you can see it drop before it hurts.

[size=5]Main features[/size]
[list]
[*][b]Fitness under the Life bar[/b]: a thin bar that looks like the game's other bars, with the value on it.[/*]
[*][b]Warning colors[/b]: the bar is green, turns amber below 40 and turns red below 30, where Weakened starts.[/*]
[*][b]Hover box[/b]: shows your Fitness and its maximum, what Fitness does, how far you are from Weakened, and what raises it.[/*]
[*][b]Clicks work as before[/b]: the bar only catches the mouse when you point right at it.[/*]
[*][b]Seven languages[/b]: follows the game's language, in English, Chinese, Korean, Japanese, Russian, French or Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's Language setting.[/*]
[/list]
Fitness Bar only reads your Fitness and draws it. It never changes the game's data, adds nothing to your save and does not edit game files. You can remove it at any time.

[size=5]Known issues[/size]
The value is read every couple of seconds, so a change can take that long to show.
While Vital Signs shows its Fitness bar in the same spot, Fitness Bar stays off. Turn that bar off in Vital Signs and this one shows instead.

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.3.25706. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.36.0 or newer. Fitness Bar does not load without it.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install Exiled's Toolkit the same way: download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\FitnessBar.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]FitnessBar.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
There's one setting, [font=Courier New]Enabled[/font], which turns the mod on or off. Change it in [font=Courier New]BepInEx\config\com.dev.survivallog.fitnessbar.cfg[/font] or on the Mod Manager's Mods screen. It takes effect at once.

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font] and [font=Courier New]BepInEx\fitness-bar.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-FitnessBar]github.com/AnExiledDev/SurvivalLog-FitnessBar[/url]

[line]
[size=5]简体中文[/size]

你的角色有一项 HUD 从不显示的「健康」属性。良好的健康可以降低生病的概率，低于30会陷入「亚健康」。长期「饥饿」或「疲劳」会降低健康。Fitness Bar 把它显示在生命条正下方，让你在它造成影响之前就看到它在下降。

[size=5]主要功能[/size]
[list]
[*][b]生命条下的健康条[/b]：和游戏里其他状态条一样的细条，上面显示数值。[/*]
[*][b]警示颜色[/b]：正常为绿色，低于40变成琥珀色，低于30（「亚健康」）变成红色。[/*]
[*][b]悬停提示[/b]：显示健康的当前值和上限、健康的作用、离「亚健康」还有多远，以及如何提高它。[/*]
[*][b]点击照常[/b]：只有鼠标正好指着健康条时它才会响应，其他地方的点击和原来一样。[/*]
[*][b]七种语言[/b]：跟随游戏语言，支持英文、中文、韩文、日文、俄文、法文和西班牙文。韩文、日文、俄文、法文和西班牙文是机器翻译，需要 Exiled's Toolkit 0.47.0 或更高版本（西班牙文需要 0.53.1）。游戏没有法语翻译包，想用法语请在 Toolkit 的「Language」设置中选择。[/*]
[/list]
Fitness Bar 只读取并显示你的健康，从不改动游戏数据，不会往存档里写入任何内容，也不会修改游戏文件。你可以随时移除它。

[size=5]已知问题[/size]
数值每隔几秒读取一次，所以变化可能要等这么久才会显示。
Vital Signs 在同一位置显示它自己的健康条时，Fitness Bar 保持关闭。在 Vital Signs 里关掉那条，就会显示这一条。

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.3.25706。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.36.0 或更新版本。没有它，Fitness Bar 无法加载。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里它的「模组」界面修改每项设置，并看到每项的说明，不用打开配置文件。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 Exiled's Toolkit：下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\FitnessBar.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]FitnessBar.dll[/font]。

[size=5]配置[/size]
只有一项设置 [font=Courier New]Enabled[/font]，用来开关本模组。可以在 [font=Courier New]BepInEx\config\com.dev.survivallog.fitnessbar.cfg[/font] 里修改，也可以在 Mod Manager 的「模组」界面修改，改动立即生效。

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font] 和 [font=Courier New]BepInEx\fitness-bar.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-FitnessBar]github.com/AnExiledDev/SurvivalLog-FitnessBar[/url]
