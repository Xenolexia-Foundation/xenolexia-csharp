// Copyright (C) 2016-2026 Husain Alamri (H4n) and Xenolexia Foundation.
// Licensed under the GNU Affero General Public License v3.0 (AGPL-3.0). See LICENSE.

using System.Reflection;

namespace Xenolexia.Desktop.ViewModels;

public class AboutViewModel : ViewModelBase
{
    public string Version { get; } = GetVersion();

    private static string GetVersion()
    {
        var asm = Assembly.GetExecutingAssembly();
        var version = asm.GetName().Version;
        return version != null ? $"Version {version.Major}.{version.Minor}.{version.Build}" : "Version 1.0.0";
    }
}
