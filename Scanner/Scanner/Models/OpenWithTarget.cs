using Microsoft.UI.Xaml.Media.Imaging;

namespace Scanner.Models;

/// <summary>
///     An app offered in the "Open with" menu.
/// </summary>
public record OpenWithTarget(string AppUserModelId, string PackageFamilyName, string DisplayName, BitmapImage? Logo);
