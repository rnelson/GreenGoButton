using System.Collections.ObjectModel;
using System.ComponentModel;
using ICSharpCode.AvalonEdit.Highlighting;

namespace GreenGoButton;

public class MainWindowViewModel : INotifyPropertyChanged
{
    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    public IHighlightingDefinition? HighlightingDefinition
    {
        get;
        init
        {
            if (field == value)
                return;

            field = value;
            OnPropertyChanged(nameof(HighlightingDefinition));
        }
    }

    public static ReadOnlyCollection<IHighlightingDefinition>? HighlightingDefinitions
    {
        get
        {
            var manager = HighlightingManager.Instance;
            return manager?.HighlightingDefinitions;
        }
    }

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new(propertyName));
    }
}