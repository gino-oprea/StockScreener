using System.Globalization;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace StockScreener.Behaviors;

public enum NumericKind
{
    None,
    /// <summary>Non-negative whole numbers, e.g. a discount rate or a terminal multiple.</summary>
    PositiveInteger,
    /// <summary>Numbers with an optional sign and decimals, using the current culture's decimal separator.</summary>
    Decimal,
    /// <summary>Non-negative numbers with optional decimals.</summary>
    PositiveDecimal,
}

/// <summary>
/// Restricts a TextBox to numeric input: <c>behaviors:NumericInput.Kind="Decimal"</c>.
/// Typed characters that would make the text invalid are ignored, and any other change
/// that does (a paste, for example) is undone. Partial input such as "-" or "1." is allowed while typing.
/// </summary>
public static class NumericInput
{
    public static readonly AttachedProperty<NumericKind> KindProperty =
        AvaloniaProperty.RegisterAttached<TextBox, NumericKind>("Kind", typeof(NumericInput));

    private static readonly AttachedProperty<string?> LastValidTextProperty =
        AvaloniaProperty.RegisterAttached<TextBox, string?>("LastValidText", typeof(NumericInput));

    static NumericInput()
    {
        KindProperty.Changed.AddClassHandler<TextBox>(OnKindChanged);
    }

    public static NumericKind GetKind(TextBox textBox) => textBox.GetValue(KindProperty);
    public static void SetKind(TextBox textBox, NumericKind value) => textBox.SetValue(KindProperty, value);

    private static void OnKindChanged(TextBox textBox, AvaloniaPropertyChangedEventArgs e)
    {
        textBox.RemoveHandler(InputElement.TextInputEvent, OnTextInput);
        textBox.TextChanged -= OnTextChanged;

        if (GetKind(textBox) == NumericKind.None)
            return;

        textBox.AddHandler(InputElement.TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        textBox.TextChanged += OnTextChanged;
        textBox.SetValue(LastValidTextProperty, IsValid(textBox.Text, GetKind(textBox)) ? textBox.Text : "");
    }

    /// <summary>Ignores a typed character when the text it would produce is not a number.</summary>
    private static void OnTextInput(object? sender, TextInputEventArgs e)
    {
        if (sender is not TextBox textBox || string.IsNullOrEmpty(e.Text))
            return;

        var text = textBox.Text ?? "";
        int start = System.Math.Min(textBox.SelectionStart, textBox.SelectionEnd);
        int end = System.Math.Max(textBox.SelectionStart, textBox.SelectionEnd);
        start = System.Math.Clamp(start, 0, text.Length);
        end = System.Math.Clamp(end, 0, text.Length);

        var result = text[..start] + e.Text + text[end..];
        if (!IsValid(result, GetKind(textBox)))
            e.Handled = true;
    }

    /// <summary>Backstop for changes that bypass typing, such as a paste: restore the last valid text.</summary>
    private static void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not TextBox textBox)
            return;

        if (IsValid(textBox.Text, GetKind(textBox)))
        {
            textBox.SetValue(LastValidTextProperty, textBox.Text);
            return;
        }

        var lastValid = textBox.GetValue(LastValidTextProperty) ?? "";
        int caret = System.Math.Min(textBox.CaretIndex, lastValid.Length);
        textBox.Text = lastValid;
        textBox.CaretIndex = caret;
    }

    private static bool IsValid(string? text, NumericKind kind)
    {
        if (string.IsNullOrEmpty(text) || kind == NumericKind.None)
            return true;

        var separator = Regex.Escape(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
        var pattern = kind switch
        {
            NumericKind.PositiveInteger => @"^\d*$",
            NumericKind.PositiveDecimal => $@"^\d*({separator}\d*)?$",
            _ => $@"^-?\d*({separator}\d*)?$",
        };
        return Regex.IsMatch(text, pattern);
    }
}
