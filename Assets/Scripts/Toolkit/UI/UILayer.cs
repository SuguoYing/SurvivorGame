namespace Toolkit.UIFramework
{
    /// <summary>
    /// UI 分层枚举
    /// 用于管理 UI 的显示层级，数值越大显示越靠上
    /// 
    /// 各层级用途说明：
    /// - Background (0): 底层 UI，如血条/经验条等 HUD 背景
    /// - Main (100): 主游戏界面，如摇杆、技能按钮等核心玩法 UI
    /// - Popup (200): 弹窗类 UI，如升级选择、宝箱、暂停菜单
    /// - Overlay (300): 覆盖层 UI，如伤害数字、提示文本等浮动信息
    /// - Top (400): 最顶层 UI，如系统公告、Loading 界面等需要覆盖所有的 UI
    /// </summary>
    public enum UILayer
    {
        Background = 0,   /// 底层 - 背景 HUD 元素
        Main = 100,       /// 主界面 - 核心游戏操作 UI
        Popup = 200,      /// 弹窗 - 模态对话框和菜单
        Overlay = 300,    /// 覆盖层 - 浮动信息和特效
        Top = 400         /// 最顶层 - 系统级提示和加载界面
    }
}