using LibBundle3.Nodes;
using PoeRedux.Helpers;

namespace PoeRedux.Patches;

public class Shadow : IPatch
{
    public string Id => "shadow";
    public string Name => "阴影";
    public string Description => "去除阴影";

    public void Collect(DirectoryNode root, PatchPlan plan) =>
        EnvironmentSettings.EditAll(root, plan, EnvironmentSettings.DisableShadows);
}
