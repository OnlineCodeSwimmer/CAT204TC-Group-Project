from __future__ import annotations

import sys
from pathlib import Path

from docx import Document
from docx.shared import Inches, Pt, RGBColor


BACKUP_DOCS = Path(r"D:\sirens0\study\CAT204TC\Document\_Codex_Artifacts\docs")
sys.path.insert(0, str(BACKUP_DOCS))

from build_w7_logs import (  # noqa: E402
    GOLD,
    GOLD_PALE,
    NAVY,
    TEXT,
    add_caption,
    add_figure_pair,
    add_header_footer,
    add_heading,
    add_paragraph,
    add_single_figure,
    add_table,
    add_title,
    optimize_image,
    set_document_defaults,
)
from build_development_journal import (  # noqa: E402
    add_decision,
    add_label_paragraph,
)


DOCUMENT_DIR = Path(r"D:\sirens0\study\CAT204TC\Document")
TEAM_MEMBERS = "Jinyang.Li, Xing.Zhang, Xubei.Chen, Yixiao.Tian"


def add_meta_table(document: Document, font: str, lang: str) -> None:
    if lang == "zh":
        headers = ["项目组", "组员", "我负责的周次与范围"]
        values = [["Group 5", TEAM_MEMBERS, "W7 / W10 · 视觉与特效"]]
    else:
        headers = ["Team", "Members", "Weeks and scope I own"]
        values = [["Group 5", TEAM_MEMBERS, "W7 / W10 · Visual and effects"]]
    add_table(document, headers, values, [1.2, 4.1, 1.6], font, font_size=8.2, first_column_bold=True)


def add_part_heading(document: Document, font: str, text: str) -> None:
    add_heading(document, text, font, 2)


def build_chinese() -> Path:
    font = "Microsoft YaHei"
    output = DOCUMENT_DIR / "Group5_Development_Journal_W7_W10_中文.docx"
    document = Document()
    set_document_defaults(document, font)
    add_header_footer(document, "CAT204TC · Group 5 · 设计开发日志（W7 / W10）", font)
    add_title(
        document,
        "Group 5 设计开发日志：W7 与 W10",
        "CAT204TC Advanced Game Development · 我负责的视觉与特效部分",
        font,
    )
    add_meta_table(document, font, "zh")
    add_paragraph(
        document,
        "这是小组设计日志中由我负责的 W7 和 W10 两部分。每周都按同样格式展开：先写决定，"
        "再写为什么这样决定，最后写实际做了什么和对应证据。W7 主要建立视觉方向、界面结构和特效系统；"
        "W10 主要补齐新增卡牌、回合 Debuff、首页、设置、音效以及整合与性能修复。",
        font,
        9.8,
    )

    add_heading(document, "Week 7：视觉方向、UI 与基础特效", font)

    add_part_heading(document, font, "一、决定了什么")
    add_decision(
        document,
        font,
        "W7 决定",
        "确定“暗色塔罗棋盘 + 羊皮纸界面 + 淡金色焦点光”的整体方向；固定 HUD 四个信息区；"
        "用模块化素材替换逐屏硬编码；放弃单纯调亮首版 VFX，改用硬边、程序生成的图形语言；"
        "并按“一个事件、一个对象、一个可见变化”完成颜色反馈规范。",
    )

    add_part_heading(document, font, "二、为什么这样决定")
    add_paragraph(
        document,
        "卡牌原画已经是塔罗和占卜风格，界面继续走亮色街机风会抢走卡牌的注意力，写实 3D 又会把小特效压进背景。"
        "暗色背景加暖色高光更容易区分棋盘、文字和得分反馈，所以方向先定，细节后做。",
        font,
    )
    add_paragraph(
        document,
        "HUD 不按装饰来摆，而按玩家实际看哪里来摆。左上信息、上方卡牌、中央棋盘、底部操作四个区域可以缩短扫视距离，"
        "也避免浮动面板遮住球和挡钉。首版 VFX 的问题不是粒子不够多，而是轮廓太软、亮度太散，"
        "所以决定保留 ParticleSystem 的运动能力，但替换纹理、材质和渲染方式。",
        font,
    )
    add_paragraph(
        document,
        "颜色规范只选金币增加一个事件，是因为它频繁、对象明确，能直接证明颜色变化确实传递了信息。"
        "如果一次写十几种效果，每项都会变得浅，反而不像规范。",
        font,
    )

    add_part_heading(document, font, "三、做了什么与证据")
    add_paragraph(
        document,
        "先用绿色底图检查透明区域、锚点和按钮比例，再制作背景、羊皮纸按钮、卷轴、卡框和装饰边，"
        "并接入同一套 UI 资源入口。首页和游戏内界面由此形成一致的层级。",
        font,
    )
    add_figure_pair(
        document,
        optimize_image("image3.jpeg", "w7_ui_map.jpg", (1100, 800)),
        optimize_image("image10.png", "w7_home.jpg", (1200, 760)),
        "绿色底图：透明区域与锚点检查",
        "最终首页：模块化素材落地",
        font,
    )
    add_caption(document, "图 1  W7 的 UI 结构检查与素材落地。", font)

    add_paragraph(
        document,
        "首版粒子因暗背景、小尺寸和分散亮度而存在感低。修改后不是删掉粒子系统，而是用 C# 生成星形、菱形、"
        "圆环、三角线和六瓣花遮罩，配合无光照加色 Shader、Billboard 或 Stretch 渲染，得到硬边图形反馈。"
        "编辑器里的“3D 圆边”来自面向摄像机的面片和柔圆纹理；游戏里的“2D 硬边”来自纹理和渲染设置的变化。",
        font,
    )
    add_figure_pair(
        document,
        optimize_image("image2.png", "w7_before.jpg", (1000, 700)),
        optimize_image("image5.png", "w7_after.jpg", (1300, 800)),
        "修改前：反馈弱、层次散",
        "修改后：HUD 和特效更清楚",
        font,
    )
    add_caption(document, "图 2  W7 特效修改前后的同一棋盘。", font)

    add_paragraph(
        document,
        "特效按事件组织：挡钉随机使用 Effect_1–5，进球随机使用 Effect_6/7 并固定追加 Effect_8；"
        "实例到期后停止、清空并回到对象池。下面两表分别记录风格选择和实现模块。",
        font,
    )
    add_table(
        document,
        ["风格决策", "我们的答案"],
        [
            ["Palette", "Ink #090707；Parchment #E8D6B0；Ivory #FFF5D6；Gold #FFC751；Crimson #730E0E。"],
            ["Lighting", "UI 平面表现；粒子实时、无光照加色；不依赖烘焙。"],
            ["Outline", "普通界面用素材装饰边框；Debuff 黑卡用强金色 Outline。"],
            ["Particles", "挡钉稀疏、得分中等、Debuff 密集。"],
            ["Animation", "平滑缓动、分段节奏，目标 60 FPS。"],
        ],
        [1.2, 5.7],
        font,
        font_size=8.2,
        first_column_bold=True,
    )
    add_table(
        document,
        ["模块", "实现方式", "为什么这样选"],
        [
            ["事件触发", "Pinball 和 ScoreSlot 通知 GameFeedback。", "让玩法与表现解耦。"],
            ["随机映射", "枚举池选择 1–5 或 6–7；计分框固定追加 Effect_8。", "有变化，同时保留固定识别。"],
            ["对象池", "停止、清空后回栈；同类最多并发 3 个。", "减少创建和旧粒子残留。"],
            ["颜色与透明度", "CanvasGroup 或粒子 startColor；保留 Effect_1–5 原有重力。", "控制层级而不改变已有运动。"],
            ["形状与渲染", "程序遮罩、加色材质、Billboard 与 Stretch。", "保留粒子运动，呈现硬边图形。"],
            ["位置与缩放", "SmoothStep、坐标插值和曲线。", "给飞行、上飘和脉冲设定节奏。"],
            ["Canvas 层级", "重要提示使用高排序 Canvas。", "避免被卡牌或其他特效遮挡。"],
        ],
        [1.25, 4.05, 1.6],
        font,
        font_size=7.7,
        first_column_bold=True,
    )
    add_table(
        document,
        ["W7 效果", "实际反馈", "选择理由"],
        [
            ["球撞挡钉", "随机 Effect_1–5；尺寸和透明度较低。", "连续确认碰撞，不遮球路。"],
            ["球进计分框", "Effect_6/7 + 固定 Effect_8；比挡钉更明显。", "得分比普通碰撞更重要。"],
            ["Effect_8", "36 个等大粒子径向发射并拉伸。", "短促、清楚的得分爆发。"],
            ["一分为二花朵", "六瓣花固定圆心，旋转并放大。", "直接标记触发位置。"],
            ["普通爆发火花", "ParticleSystem、加色 Shader、星形和菱形。", "暗背景上保持轮廓。"],
            ["金币增加颜色变化", "HUD 数值变淡金，+N 与硬币图标上飘并淡出。", "用颜色直接说明经济变化。"],
        ],
        [1.55, 3.8, 1.55],
        font,
        font_size=7.8,
        first_column_bold=True,
    )

    add_heading(document, "W7 材质效果规范：金币增加", font, 2)
    add_table(
        document,
        ["Effect specification", "我们的答案"],
        [
            ["Event", "玩家在回合奖励或金币卡效果中获得金币。"],
            ["What the player should understand", "金币增加了，并且知道增加了多少。"],
            ["Object", "左上 HUD 的金币数值，以及从数值上方出现的小弹窗。"],
            ["Before colour", "Ivory #FFF5D6。"],
            ["At-event colour", "Pale gold #EBC28A；显示 +N 和硬币图标。"],
            ["Duration", "约 1 秒：向上移动、淡入，再淡出。"],
            ["Audio", "无；连续获得金币时不叠加音效。"],
            ["Fallback", "保留 +N 和颜色变化，删去图标与粒子爆发。"],
        ],
        [1.7, 5.2],
        font,
        font_size=8.2,
        first_column_bold=True,
    )
    add_paragraph(
        document,
        "Buildable check  ☒ 一个对象发生颜色变化    ☒ 不使用 dissolve    ☒ 不使用地面指示    ☒ 可在 Unity 中完成视觉部分",
        font,
        8.5,
        bold=True,
        color=RGBColor.from_string(NAVY),
    )

    document.add_page_break()
    add_heading(document, "Week 10：新玩法反馈、界面与整合", font)

    add_part_heading(document, font, "一、决定了什么")
    add_decision(
        document,
        font,
        "W10 决定",
        "把回合 Debuff 做成“暂停—黑卡浮现—金粒扩散—翻面淡出—撞钟”的短仪式；"
        "让主动卡和被动卡都使用指向真实卡槽的旋转入场，并把使用、刷新、被动触发动画统一起来；"
        "补齐金币弹窗、里程碑数字、计分框塔罗图标和边缘金色流；制作首页与设置菜单，并修复 Esc、"
        "全屏遮挡和粒子性能问题。",
    )

    add_part_heading(document, font, "二、为什么这样决定")
    add_paragraph(
        document,
        "Debuff 会在下一球前改变规则，普通文字提示很容易漏看，因此需要一次明确的停顿。"
        "黑卡在黑遮罩上不够清楚，所以加金色描边和亮色粒子；撞钟如果跟着视觉遮罩一起关闭，声音会被截断，"
        "所以使用独立音源并让它自然播放完。",
        font,
    )
    add_paragraph(
        document,
        "卡牌动画如果只把牌画到临时位置，玩家会以为购买失败或落错槽。主动卡第二次刷新时曾落到被动槽，"
        "说明动画必须读取真实库存目标。商店刷新要在两边动画结束后才允许再次点击，否则连续点击会产生状态冲突。",
        font,
    )
    add_paragraph(
        document,
        "金币、里程碑、塔罗图标和边缘流分别对应不同重要程度：金币变化频繁、里程碑是少见的高分、"
        "塔罗图标强调某个计分框短时间的高收益、边缘流只提示目标完成。它们各自走独立通道，"
        "才不会互相遮挡。首页和设置界面保留在场景内但默认关闭，既能方便继续编辑，又不会在启动时重复生成。",
        font,
    )

    add_part_heading(document, font, "三、做了什么与证据")
    add_paragraph(
        document,
        "Debuff 动画读取 RoundEffectData 的真实规则文本。黑卡从 22% 放大出现，停留 0.5 秒，"
        "绕 Y 轴翻转、缩小并淡出；背景生成 180 个白金色粒子，黑卡加金色 Outline；撞钟由独立 AudioSource 播放，"
        "忽略监听暂停并允许自然结束。第一版残留的全屏拦截层已修复：Canvas 先关闭并销毁，再清空状态、执行回调，"
        "并保留 4.5 秒兜底。",
        font,
    )
    add_paragraph(
        document,
        "主动卡购买、使用、刷新和被动卡触发均与真实库存状态绑定。主动卡购买与被动卡一样在 0.6 秒内旋转飞入真实卡槽；"
        "主动卡使用先闪光、再放大淡出并散出 26 个金色碎片；被动卡触发做衰减式小丑牌晃动；"
        "商店刷新翻面，主动池稍晚开始，Refresh 在两边动画结束前保持不可用。",
        font,
    )
    add_paragraph(
        document,
        "HUD 反馈补全：金币增减显示带正负号的弹窗；分数达到 100、200、500、1000、1500，之后每 500 显示一次"
        "巨大暗金数字，并采用出现—停留—放大淡出状态机；短时间高收益的计分框随机闪烁 icon_0–20；"
        "目标完成时出现 96 个沿屏幕边缘移动的金色粒子。",
        font,
    )
    add_figure_pair(
        document,
        optimize_image("image10.png", "w10_home.jpg", (1200, 760)),
        optimize_image("image11.png", "w10_settings.jpg", (900, 700)),
        "首页：Start / Settings / Quit",
        "设置：音量、继续、回首页与退出",
        font,
    )
    add_caption(document, "图 3  W10 完成的首页与设置界面。", font)

    document.add_page_break()
    add_table(
        document,
        ["W10 效果", "实际反馈", "选择理由"],
        [
            ["主动卡使用", "白光闪一下，卡牌放大淡出，并散出 26 个金色碎片。", "明确表示卡牌已被消耗。"],
            ["主动/被动卡购买", "临时卡牌在 0.6 秒内旋转并移动到真实卡槽。", "让动画与库存状态一致。"],
            ["商店刷新", "Y 轴翻面、替换内容，主动池稍晚，完成后才开放刷新。", "让顺序可读并防止连续点击。"],
            ["被动卡触发", "小丑牌式衰减旋转 + 对应卡牌特效。", "把卡牌状态和场上效果连接起来。"],
            ["金币增减", "HUD 附近出现 +N/−N 小弹窗并快速淡出。", "玩家不必离开棋盘就能理解经济变化。"],
            ["里程碑数字", "大号暗金数字出现、停留、放大淡出；新值直接替换。", "高分时刻更强，且不会被旧数字挡住。"],
            ["计分框塔罗图标", "高排序 Canvas 中随机 icon_0–20，脉冲后放大淡出。", "强调高收益位置，又不会常驻遮挡。"],
            ["目标分边缘流", "96 个 UI 粒子沿屏幕边缘移动并渐隐。", "确认目标完成，不覆盖中央棋盘。"],
            ["回合 Debuff", "黑卡、金粒、金色描边和独立撞钟。", "在下一球前解释规则并保持对比度。"],
            ["首页与设置", "常驻 Canvas、默认关闭、不可用按钮置灰。", "便于编辑，状态清楚，不重复生成。"],
        ],
        [1.5, 3.75, 1.65],
        font,
        font_size=7.6,
        first_column_bold=True,
    )

    add_heading(document, "W10 调试与性能记录", font, 2)
    add_table(
        document,
        ["问题", "原因", "处理结果"],
        [
            ["Unity 报错播放中修改 duration", "池化粒子正在播放时被直接改时长。", "先 Stop(true, StopEmittingAndClear)，再配置并重新播放。"],
            ["Debuff 后全屏变黑且按钮失效", "独立 Canvas 未随控制器销毁，遮罩继续拦截点击。", "关闭并销毁 Canvas，清空状态、执行回调，并加 4.5 秒超时。"],
            ["游戏内 Esc 无法打开菜单", "输入绑定依赖场景对象和 UI Action，加载后没有稳定保持。", "使用常驻管理器、InputAction 与键盘回退，并按帧去重。"],
            ["主动卡第二次刷新落错槽", "动画读取临时目录位置，而不是真实库存卡槽。", "绑定真实目标，并在两边动画结束前锁定 Refresh。"],
            ["首次 GitHub 上传失败", "跨设备后 Library 损坏；备份文件留在项目内使体积过大。", "删除损坏 Library 和备份文件后重新上传。"],
        ],
        [1.5, 3.0, 2.4],
        font,
        font_size=7.6,
        first_column_bold=True,
    )

    document.add_page_break()
    add_heading(document, "我负责的代码与资源位置", font, 2)
    add_table(
        document,
        ["文件或目录", "负责内容"],
        [
            ["Assets/Script/VFX/GameFeedback.cs", "HUD 弹窗、卡牌动画、普通爆发、花朵、边缘流、结算面板和程序化材质。"],
            ["Assets/Script/VFX/GameFeedback.SkillEffectTriggers.cs", "事件映射、随机池、对象池、里程碑和计分框塔罗图标。"],
            ["Assets/Script/VFX/TarotIconLibrary.cs", "icon_0–20 的运行期索引。"],
            ["Assets/Script/UI/Menu/HomeMenuController.cs", "首页结构与按钮状态。"],
            ["Assets/Script/UI/Menu/GameSettingsMenu.cs", "共用设置、音量和 Esc 暂停。"],
            ["Assets/Script/UI/Menu/RoundDebuffIntro.cs", "Debuff 黑卡、粒子、描边、音频和清理。"],
            ["Assets/Resources/SkillEffects", "Effect_1–20、Effect_Glow 材质和 CardEffectParticleGlow Shader。"],
        ],
        [2.25, 4.65],
        font,
        font_size=7.9,
        first_column_bold=True,
    )

    document.core_properties.author = "Jinyang.Li"
    document.core_properties.last_modified_by = "Jinyang.Li"
    document.core_properties.title = "Group 5 Development Journal W7-W10 中文"
    document.core_properties.subject = "CAT204TC Advanced Game Development"
    document.save(output)
    return output


def build_english() -> Path:
    font = "Aptos"
    output = DOCUMENT_DIR / "Group5_Development_Journal_W7_W10_EN.docx"
    document = Document()
    set_document_defaults(document, font)
    add_header_footer(document, "CAT204TC · Group 5 · Development Journal (W7 / W10)", font)
    add_title(
        document,
        "Group 5 Development Journal: W7 and W10",
        "CAT204TC Advanced Game Development · My visual and effects sections",
        font,
    )
    add_meta_table(document, font, "en")
    add_paragraph(
        document,
        "These two parts of the group journal cover the visual and effects work I own. Each week uses the same structure: "
        "first the decision, then why we chose it, and finally what we implemented with evidence. W7 establishes the visual "
        "direction, interface structure and base effects; W10 covers the later cards, round Debuff, home, settings, audio "
        "and integration fixes.",
        font,
        9.8,
    )

    add_heading(document, "Week 7: Visual direction, UI and base effects", font)
    add_part_heading(document, font, "Part 1: What we decided")
    add_decision(
        document,
        font,
        "W7 decision",
        "Commit to a dark tarot board with parchment UI and pale-gold focal light; fix four HUD zones; replace per-screen "
        "assets with a modular pipeline; stop tuning the first VFX pass and move to hard-edged procedural graphics; specify "
        "one event, one object and one visible colour change.",
    )
    add_part_heading(document, font, "Part 2: Why this choice")
    add_paragraph(
        document,
        "The card art already uses tarot and fortune-telling imagery, so a bright arcade palette would compete with it and "
        "realistic lighting would bury small effects in the background. A dark board with warm light creates clearer layers "
        "for text, playfield and feedback, which is why direction came before detail.",
        font,
    )
    add_paragraph(
        document,
        "The HUD follows where the player actually looks, not decoration: information upper-left, cards across the top, "
        "board in the centre and actions at the bottom. The first VFX problem was not too few particles, but soft outlines "
        "and scattered brightness, so we kept ParticleSystem motion and changed the textures, material and rendering.",
        font,
    )
    add_paragraph(
        document,
        "Coin gain was chosen for the colour spec because it is frequent, has a clear object and makes it obvious whether "
        "colour is serving information. A broad list would make every item shallow instead of acting as a real specification.",
        font,
    )
    add_part_heading(document, font, "Part 3: What we implemented and the evidence")
    add_paragraph(
        document,
        "A green layout map checked transparency, anchors and button proportions. Backgrounds, parchment buttons, scrolls, "
        "card frames and decorative borders were assembled into one shared asset entry point, giving the home and game "
        "screens a consistent hierarchy.",
        font,
    )
    add_figure_pair(
        document,
        optimize_image("image3.jpeg", "w7_ui_map_en.jpg", (1100, 800)),
        optimize_image("image10.png", "w7_home_en.jpg", (1200, 760)),
        "Green map: transparency and anchor check",
        "Final home page: modular assets in place",
        font,
    )
    add_caption(document, "Figure 1  W7 interface structure check and asset delivery.", font)
    add_paragraph(
        document,
        "The first particle pass was weak because it was small, soft and low-contrast on the dark board. The revision did "
        "not remove particle systems: C# now generates star, diamond, ring, triangle and six-petal masks, combined with an "
        "unlit additive shader and Billboard or Stretch rendering. The rounded editor look comes from camera-facing quads "
        "and soft textures; the flat in-game look comes from the changed masks and render settings.",
        font,
    )
    add_figure_pair(
        document,
        optimize_image("image2.png", "w7_before_en.jpg", (1000, 700)),
        optimize_image("image5.png", "w7_after_en.jpg", (1300, 800)),
        "Before: weak feedback and scattered hierarchy",
        "After: clearer HUD and effect separation",
        font,
    )
    add_caption(document, "Figure 2  The same board before and after the W7 effect pass.", font)
    add_paragraph(
        document,
        "Effects follow events: peg hits randomly use Effect_1–5; slot entry randomly uses Effect_6/7 and always adds "
        "Effect_8. Instances stop, clear and return to a pool. The next tables record the style and implementation choices.",
        font,
    )
    add_table(
        document,
        ["Style decision", "Our answer"],
        [
            ["Palette", "Ink #090707; Parchment #E8D6B0; Ivory #FFF5D6; Gold #FFC751; Crimson #730E0E."],
            ["Lighting", "Flat UI; real-time unlit additive particles; no baked lighting."],
            ["Outline", "Painted decorative frames; one strong gold Outline for the Debuff card."],
            ["Particles", "Sparse on peg hits, medium on scoring, dense for the round Debuff."],
            ["Animation", "Smooth easing, staged timing and a 60 FPS target."],
        ],
        [1.25, 5.65],
        font,
        font_size=8.1,
        first_column_bold=True,
    )
    add_table(
        document,
        ["Module", "Implementation", "Why it was chosen"],
        [
            ["Event trigger", "Pinball and ScoreSlot notify GameFeedback.", "Keeps gameplay separate from presentation."],
            ["Random mapping", "Enum pools select 1–5 or 6–7; slot entry always adds Effect_8.", "Adds variety while keeping scoring recognisable."],
            ["Object pool", "Instances stop, clear and return to a stack; three of one type may run together.", "Limits creation and leftover particles."],
            ["Colour and opacity", "CanvasGroup or particle start colours; Effect_1–5 gravity is preserved.", "Controls hierarchy without changing motion."],
            ["Shape and rendering", "Procedural masks, additive material, Billboard and Stretch.", "Keeps particle motion with a flat graphic finish."],
            ["Position and scale", "SmoothStep, coordinate interpolation and curves.", "Gives flight, rise and pulse readable timing."],
            ["Canvas layering", "Important prompts use high-sorting-order canvases.", "Stops cards or other effects hiding them."],
        ],
        [1.2, 4.0, 1.7],
        font,
        font_size=7.6,
        first_column_bold=True,
    )
    add_table(
        document,
        ["W7 effect", "Implemented response", "Reason"],
        [
            ["Ball hits a peg", "Random Effect_1–5; reduced scale and opacity.", "Continuous feedback without hiding the route."],
            ["Ball enters a scoring slot", "Effect_6/7 plus fixed Effect_8; stronger than a peg hit.", "Scoring deserves more emphasis."],
            ["Effect_8", "36 equal particles radiate from the centre and stretch.", "A short, readable score burst."],
            ["Split flower", "Six-petal flower fixed at the peg, rotating and enlarging.", "Marks the exact trigger point."],
            ["Impact sparks", "ParticleSystem, additive shader, star and diamond masks.", "Keeps contrast on a dark board."],
            ["Coin-gain colour change", "HUD value turns pale gold; +N and a coin icon rise and fade.", "Uses colour to explain the economy."],
        ],
        [1.55, 3.8, 1.55],
        font,
        font_size=7.7,
        first_column_bold=True,
    )
    add_heading(document, "W7 material effect specification: coin gain", font, 2)
    add_table(
        document,
        ["Effect specification", "Our answer"],
        [
            ["Event", "Player gains coins from a round reward or gold-producing card."],
            ["Player understanding", "Gold increased and the amount is visible."],
            ["Object", "Upper-left Gold value and the temporary pop-up above it."],
            ["Before colour", "Ivory #FFF5D6."],
            ["At-event colour", "Pale gold #EBC28A with +N and a coin icon."],
            ["Duration", "About one second: rise, fade in, then fade out."],
            ["Audio", "None; repeated rewards should not stack sounds."],
            ["Fallback", "Keep +N and the colour change; remove icon and coin burst."],
        ],
        [1.75, 5.15],
        font,
        font_size=8.1,
        first_column_bold=True,
    )
    add_paragraph(
        document,
        "Buildable check  ☒ Colour change on one object    ☒ No dissolve    ☒ No ground indicator    ☒ Lab can build the visual part",
        font,
        8.5,
        bold=True,
        color=RGBColor.from_string(NAVY),
    )

    document.add_page_break()
    add_heading(document, "Week 10: New gameplay feedback, interface and integration", font)
    add_part_heading(document, font, "Part 1: What we decided")
    add_decision(
        document,
        font,
        "W10 decision",
        "Treat the round Debuff as a short ritual: pause, reveal a black card, scatter gold particles, flip and fade, and "
        "play one bell. Unify passive and active card transactions around the real inventory slot. Add coin pop-ups, "
        "milestones, slot-tarot flashes and edge flow. Build the home and settings screens and repair Escape, overlay and "
        "particle-performance problems.",
    )
    add_part_heading(document, font, "Part 2: Why this choice")
    add_paragraph(
        document,
        "A Debuff changes the rules before the next throw, so a small text prompt is easy to miss. The black card disappears "
        "into the dark overlay without a gold edge and bright particles. The bell must live on its own audio source or it "
        "would be cut when the visual layer closes.",
        font,
    )
    add_paragraph(
        document,
        "Card animation must resolve to the real state. The second active-card refresh once landed in a passive slot because "
        "the motion used a temporary catalogue position. Shop refresh also needs a lockout until both animations finish.",
        font,
    )
    add_paragraph(
        document,
        "Coins, milestones, slot-tarot flashes and edge flow represent different importance, so each gets its own channel "
        "and layering. The home and settings canvases stay in the scene but start disabled, which keeps them editable and "
        "avoids rebuilding the interface every time the game loads.",
        font,
    )
    add_part_heading(document, font, "Part 3: What we implemented and the evidence")
    add_paragraph(
        document,
        "The Debuff reads RoundEffectData so the explanation matches the real rule. The card scales from 22%, holds for "
        "0.5 seconds, rotates around Y, shrinks and fades; 180 white-gold particles radiate outward; the bell uses an "
        "independent AudioSource with ignoreListenerPause and is allowed to finish. The old full-screen blocker was fixed "
        "by disabling and destroying the Canvas, clearing state, invoking the callback and keeping a 4.5-second timeout.",
        font,
    )
    add_paragraph(
        document,
        "Active-card purchase now travels and rotates into the real slot over 0.6 seconds, matching the passive flow. "
        "Active use adds a flash, enlargement, fade and 26 gold shards; passive triggers use a damped joker-style wobble. "
        "Shop refresh flips the card face, starts the active pool slightly later and keeps Refresh disabled until both "
        "animation sets finish.",
        font,
    )
    add_paragraph(
        document,
        "The HUD gained signed coin pop-ups, milestone numbers at 100, 200, 500, 1000 and 1500 and then every 500, "
        "top-layer tarot icon flashes for high short-term slot scores, and a 96-particle gold edge flow when the target is "
        "reached.",
        font,
    )
    add_figure_pair(
        document,
        optimize_image("image10.png", "w10_home_en.jpg", (1200, 760)),
        optimize_image("image11.png", "w10_settings_en.jpg", (900, 700)),
        "Home: Start / Settings / Quit",
        "Settings: volume, resume, main menu, quit",
        font,
    )
    add_caption(document, "Figure 3  The home and settings screens completed during W10.", font)
    add_table(
        document,
        ["W10 effect", "Implemented response", "Reason"],
        [
            ["Active-card use", "White flash, enlargement, fade and 26 gold shards.", "Clearly shows the card was consumed."],
            ["Active/passive purchase", "A temporary card rotates and travels to the real slot over 0.6 seconds.", "Keeps motion consistent with inventory state."],
            ["Shop refresh", "Y-axis flip, content replacement, later active pool and a full lockout.", "Makes the sequence readable and prevents repeat clicks."],
            ["Passive-card trigger", "Damped joker-style wobble plus the matching card effect.", "Connects card state with the board."],
            ["Coin gain/loss", "A signed +N/−N pop-up near the HUD fades out quickly.", "Explains economy changes without leaving the board."],
            ["Milestone number", "A large dark-gold number appears, holds, enlarges and fades; new values replace it.", "Makes high scores strong without old numbers blocking new ones."],
            ["Slot-tarot icon", "Random icon_0–20 on a top-layer canvas pulses, enlarges and fades.", "Highlights a high-value slot without permanent clutter."],
            ["Target-edge flow", "96 UI particles move around the screen edge and fade.", "Confirms success without covering play."],
            ["Round Debuff", "Black card, gold particles, gold outline and an independent bell.", "Explains the rule with enough contrast before play resumes."],
            ["Home and settings", "Persistent canvases start disabled; unavailable actions grey out.", "Stays editable and communicates state clearly."],
        ],
        [1.5, 3.75, 1.65],
        font,
        font_size=7.5,
        first_column_bold=True,
    )
    add_heading(document, "W10 debugging and performance record", font, 2)
    add_table(
        document,
        ["Problem", "Cause", "Resolution"],
        [
            ["Unity warning about changing duration while playing", "A pooled particle system was edited during playback.", "Stop with StopEmittingAndClear before reconfiguring and restarting."],
            ["Debuff left a black screen and blocked input", "A separate Canvas survived its controller and kept its raycast target.", "Disable/destroy the Canvas, clear state, invoke the callback and add a 4.5-second timeout."],
            ["Escape failed only in gameplay", "Input binding depended on scene objects and UI Action availability.", "Use a persistent manager, InputAction plus Keyboard.current fallback, and deduplicate by frame."],
            ["Active card second refresh landed in the wrong slot", "The animation used a temporary catalogue position instead of the real inventory card.", "Bind to the real destination and lock Refresh until both shops finish."],
            ["First GitHub upload failed", "Library was corrupted during transfer and a backup archive remained inside the project.", "Remove the damaged Library and backup, then re-upload."],
        ],
        [1.5, 3.0, 2.4],
        font,
        font_size=7.5,
        first_column_bold=True,
    )
    add_heading(document, "My code and asset locations", font, 2)
    add_table(
        document,
        ["Path", "Owned content"],
        [
            ["Assets/Script/VFX/GameFeedback.cs", "HUD pop-ups, card motion, bursts, flower, edge stream, result panel, procedural materials."],
            ["Assets/Script/VFX/GameFeedback.SkillEffectTriggers.cs", "Event mapping, random pools, pooling, milestones and slot-tarot flashes."],
            ["Assets/Script/VFX/TarotIconLibrary.cs", "Runtime index for icon_0–20."],
            ["Assets/Script/UI/Menu/HomeMenuController.cs", "Home layout and button state."],
            ["Assets/Script/UI/Menu/GameSettingsMenu.cs", "Shared settings, volume and Escape pause."],
            ["Assets/Script/UI/Menu/RoundDebuffIntro.cs", "Debuff card, particles, outline, audio and cleanup."],
            ["Assets/Resources/SkillEffects", "Effect_1–20, Effect_Glow material and CardEffectParticleGlow shader."],
        ],
        [2.3, 4.6],
        font,
        font_size=7.8,
        first_column_bold=True,
    )

    document.core_properties.author = "Jinyang.Li"
    document.core_properties.last_modified_by = "Jinyang.Li"
    document.core_properties.title = "Group 5 Development Journal W7-W10 English"
    document.core_properties.subject = "CAT204TC Advanced Game Development"
    document.save(output)
    return output


def main() -> None:
    DOCUMENT_DIR.mkdir(parents=True, exist_ok=True)
    zh = build_chinese()
    en = build_english()
    print(f"Created: {zh}")
    print(f"Created: {en}")


if __name__ == "__main__":
    main()
