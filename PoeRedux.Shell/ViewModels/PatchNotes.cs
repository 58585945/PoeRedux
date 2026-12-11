namespace PoeRedux.ViewModels;

/// <summary>
/// What each patch changes in the game files, shown above its settings. Every file and value named here was
/// checked in both games on 18 Nov 2026, the Monster Icons ones on 4 Dec 2026.
/// </summary>
public static class PatchNotes
{
    public static string For(string patchId) => patchId switch
    {
        "color-mods" => "重新着色游戏属性描述中选定的地图与异界石词缀行。",
        "monster-hp" => "在 monster.ot 中为每个怪物设定 1 点基础生命与能量护盾，使每个怪物头顶都显示血条。",
        "camera" => "在 character.ot 中设置起始缩放，并移除游戏自身的镜头移动。",
        "minimap" => "修改两个小地图着色器，使整张地图从一开始就完全显示。",
        "monster-icons" => "为首领、按稀有度区分的怪物以及选定对象添加小地图图标。",
        "atlas-fog" => "清空图鉴战争迷雾着色器图 worldmap_fogofwar.fxgraph。",
        "environment" => "关闭每个区域 .env 文件中的天气图层。",
        "light" => "关闭每个区域 .env 文件中的光照图层。",
        "shadow" => "在每个区域的 .env 文件中将 shadows_enabled 设为 false。",
        "post-process" => "关闭屏幕着色器 postprocessuber.hlsl 中的滤镜。",
        "particles" => "清空除商店特效和保留文件夹之外的所有粒子文件（.pet、.trl）。",
        "effects" => "清空技能、增益和怪物特效文件（.epk、.ao），但保留其声音及保留文件夹。",
        "mtx" => "清空 metadata/effects/microtransactions 下除保留文件夹之外的商店特效。",
        "corpse" => "怪物死亡一秒后停止绘制其尸体；复活的怪物会重新显示。",
        "delirium" => "将癫狂（Delirium）的雾与灰烬替换为空对象。",
        "loading-screen" => "隐藏加载画面布局中的所有元素。",
        "black-screen" => "剥离游戏文件中的特效、材质与着色器，仅供测试使用。",
        _ => "",
    };
}
