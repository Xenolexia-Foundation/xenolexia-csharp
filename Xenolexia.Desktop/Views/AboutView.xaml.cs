// Copyright (C) 2016-2026 Husain Alamri (H4n) and Xenolexia Foundation.
// Licensed under the GNU Affero General Public License v3.0 (AGPL-3.0). See LICENSE.

using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Xenolexia.Desktop.Views;

public partial class AboutView : UserControl
{
    public AboutView()
    {
        InitializeComponent();
        DataContext = new ViewModels.AboutViewModel();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
