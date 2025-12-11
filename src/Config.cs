using System;
using System.Collections.Generic;
using System.Text;

namespace Jointeam;
public class PluginConfig
{
    public string Ctcommand { get; set; } = "ct";
    public string TerroristCommand { get; set; } = "t";
    public string SpecCommand { get; set; } = "spec";
    public bool AutoJoin { get; set; } = true;
    public bool RespawnAfterJoin { get; set; } = true;
    public int AutoJoinTeam { get; set; } = 3;
}
