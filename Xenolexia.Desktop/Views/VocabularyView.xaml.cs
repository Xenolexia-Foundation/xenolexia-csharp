// Copyright (C) 2016-2026 Husain Alamri (H4n) and Xenolexia Foundation.
// Licensed under the GNU Affero General Public License v3.0 (AGPL-3.0). See LICENSE.

using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Xenolexia.Desktop.ViewModels;

namespace Xenolexia.Desktop.Views;

public partial class VocabularyView : UserControl
{
    public VocabularyView()
    {
        InitializeComponent();
        DataContext = new VocabularyViewModel();
        
        if (DataContext is VocabularyViewModel vm)
        {
            vm.LoadVocabularyCommand.Execute(null);
        }
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
