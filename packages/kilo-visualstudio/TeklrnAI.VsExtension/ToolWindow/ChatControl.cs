using System.Windows;
using System.Windows.Controls;

namespace TeklrnAI.VsExtension.ToolWindow;

/// <summary>
/// WPF control hosted inside the Visual Studio tool window.
/// </summary>
public partial class ChatControl : UserControl
{
    public ChatControl(ChatViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        Loaded += async (_, _) => await vm.InitializeAsync();
    }

    private void InputBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Return)
            return;
        e.Handled = true;
        Submit();
    }

    private void Send_Click(object sender, RoutedEventArgs e) => Submit();

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ChatViewModel vm)
            _ = vm.CancelAsync();
    }

    private void Submit()
    {
        if (DataContext is not ChatViewModel vm)
            return;
        if (InputBox.Text is not { Length: > 0 } text)
            return;
        InputBox.Clear();
        _ = vm.SendAsync(text);
    }
}