using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using DroidLab.Desktop.Controls;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var knob = new RotaryKnob { Minimum = 10, Maximum = 60, Value = 10, SmallChange = 5, LargeChange = 10 };
        AutomationProperties.SetName(knob, "Discovery interval in seconds");
        var peer = UIElementAutomationPeer.CreatePeerForElement(knob) ?? throw new Exception("Missing knob automation peer");
        Check(peer.GetName() == "Discovery interval in seconds", "Knob accessible name");
        var range = peer.GetPattern(PatternInterface.RangeValue) as IRangeValueProvider ?? throw new Exception("Missing knob range provider");
        Check(!range.IsReadOnly && range.Minimum == 10 && range.Maximum == 60, "Knob range");
        range.SetValue(35);
        Check(knob.Value == 35, "Automation updates knob");
        knob.Value = 100;
        Check(knob.Value == 60, "Upper bound");
        knob.Value = -1;
        Check(knob.Value == 10, "Lower bound");

        knob.ApplyTemplate();
        Check(knob.Template.TargetType == typeof(RotaryKnob), "Rotary-specific template");
        Check(knob.Template.FindName("PART_Track", knob) == null, "Native slider track absent");
        CheckPointerMapping(knob);

        var meter = new RadialMeter { Minimum = 0, Maximum = 100 };
        AutomationProperties.SetName(meter, "Battery charge");
        var meterPeer = UIElementAutomationPeer.CreatePeerForElement(meter) ?? throw new Exception("Missing meter automation peer");
        Check(meterPeer.GetName() == "Battery charge", "Meter accessible name");
        Check(!meter.IsValueKnown && meterPeer.GetPattern(PatternInterface.RangeValue) == null, "Unknown reading hides numeric range");
        Check(meterPeer.GetItemStatus() == "Reading unavailable", "Unknown reading status");
        meter.IsValueKnown = true;
        meter.Value = 0;
        var reading = meterPeer.GetPattern(PatternInterface.RangeValue) as IRangeValueProvider ?? throw new Exception("Known zero missing range");
        Check(reading.IsReadOnly && reading.Value == 0, "Known zero is read-only and distinct from unknown");
        meter.Value = 75;
        Check(reading.Value == 75, "Updated reading");
        meter.IsIndeterminate = true;
        Check(meterPeer.GetPattern(PatternInterface.RangeValue) == null, "Indeterminate reading hides numeric range");
        CheckThemeTemplates();
        Console.WriteLine("WPF runtime control smoke checks passed.");
    }

    private static void CheckThemeTemplates()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new ResourceDictionary {
            Source = new Uri("pack://application:,,,/DroidLab.Desktop;component/Themes/Obsidian.xaml") });
        app.Resources.MergedDictionaries.Add(new ResourceDictionary {
            Source = new Uri("pack://application:,,,/DroidLab.Desktop;component/Themes/Components.xaml") });
        var panel = new System.Windows.Controls.StackPanel();
        var combo = new System.Windows.Controls.ComboBox { Style = (Style)app.FindResource("DroidLabDropdown") };
        combo.Items.Add("Sample"); combo.SelectedIndex = 0;
        var expander = new System.Windows.Controls.Expander { Header = "Sample", Content = "Details" };
        var scroll = new System.Windows.Controls.Primitives.ScrollBar { Height = 100, Maximum = 100, ViewportSize = 20 };
        var knob = new RotaryKnob { Width = 100, Height = 100 };
        panel.Children.Add(combo); panel.Children.Add(expander); panel.Children.Add(scroll); panel.Children.Add(knob);
        var input = new System.Windows.Controls.TextBox { Style = (Style)app.FindResource("DroidLabTextInput"), Text = "Selection sample" };
        panel.Children.Add(input);
        var window = new Window { Content = panel, Width = 320, Height = 420, ShowInTaskbar = false };
        try
        {
            window.Show();
            foreach (bool light in new[] { false, true, false })
            {
                var ink = light ? "#172536" : "#F2F6FC";
                var surface = light ? "#FFFFFF" : "#182433";
                var edge = light ? "#A8B8C8" : "#344358";
                // Deliberately distinct brushes exercise live DynamicResource invalidation.
                var accent = light ? "#006B55" : "#00E5B0";
                var accentInk = light ? "#FFFFFF" : "#0B1119";
                foreach (var pair in new[] { ("Ink", ink), ("Surface", surface), ("Edge", edge), ("Accent", accent), ("AccentInk", accentInk) })
                    app.Resources[pair.Item1] = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(pair.Item2));
                window.UpdateLayout();
                combo.ApplyTemplate(); expander.ApplyTemplate(); scroll.ApplyTemplate(); knob.ApplyTemplate();
                Check(Equals(combo.Foreground, app.Resources["Ink"]), "ComboBox theme foreground");
                input.ApplyTemplate();
                input.SelectAll();
                Check(input.SelectionLength == input.Text.Length, "Shared text input supports selection");
                Check(Equals(input.SelectionBrush, app.Resources["Accent"]) && Equals(input.SelectionTextBrush, app.Resources["AccentInk"]), "Shared text input selection follows theme");
                Check(Equals(combo.Background, app.Resources["Surface"]), "ComboBox theme surface");
                Check(combo.BorderThickness == new Thickness(1), "ComboBox default focus border thickness");
                var item = new System.Windows.Controls.ComboBoxItem { Content = "Selection layout regression", Style = combo.ItemContainerStyle };
                panel.Children.Add(item);
                try
                {
                    window.UpdateLayout();
                    item.ApplyTemplate();
                    var itemBorder = (System.Windows.Controls.Border)item.Template.FindName("ItemBorder", item);
                    Check(itemBorder.BorderThickness == new Thickness(2, 0, 0, 0), "Unselected dropdown reserves indicator space");
                    Check(Equals(item.Foreground, app.Resources["Ink"]) && Equals(itemBorder.Background, app.Resources["Surface"]), "Dropdown item foreground and surface follow theme");
                    // IsHighlighted is read-only; verify the template's combined state contract without synthesizing input.
                    var combinedState = item.Template.Triggers.OfType<MultiTrigger>().Single(t =>
                        t.Conditions.Count == 2 && t.Conditions.Cast<System.Windows.Condition>().Any(c => c.Property == System.Windows.Controls.ComboBoxItem.IsHighlightedProperty && Equals(c.Value, true)) &&
                        t.Conditions.Cast<System.Windows.Condition>().Any(c => c.Property == System.Windows.Controls.ComboBoxItem.IsSelectedProperty && Equals(c.Value, true)));
                    Check(combinedState.Setters.OfType<Setter>().Any(s => s.TargetName == "ItemBorder" && s.Property == System.Windows.Controls.Border.BorderBrushProperty && s.Value is DynamicResourceExtension resource && Equals(resource.ResourceKey, "AccentInk")), "Selected highlighted dropdown indicator uses contrasting theme resource");
                    Check(item.HorizontalContentAlignment == HorizontalAlignment.Stretch && item.VerticalContentAlignment == VerticalAlignment.Center, "Dropdown item default alignment");
                    Check(item.MinHeight == 32, "Dropdown item minimum interaction height follows shared style");
                    item.HorizontalContentAlignment = HorizontalAlignment.Right;
                    item.VerticalContentAlignment = VerticalAlignment.Center;
                    window.UpdateLayout();
                    var itemPresenter = itemBorder.Child as System.Windows.Controls.ContentPresenter
                        ?? throw new Exception("Missing dropdown item presenter");
                    Check(itemPresenter.HorizontalAlignment == item.HorizontalContentAlignment && itemPresenter.VerticalAlignment == item.VerticalContentAlignment, "Dropdown item honors content alignment");
                    Check(!itemPresenter.RecognizesAccessKey, "Dropdown data labels preserve literal underscores");
                    item.IsSelected = true;
                    window.UpdateLayout();
                    Check(itemBorder.BorderThickness == new Thickness(2, 0, 0, 0), "Selected dropdown preserves indicator space");
                    Check(Equals(itemBorder.BorderBrush, app.Resources["Accent"]), "Selected dropdown indicator follows accent");
                    item.IsSelected = false;
                    Check(Equals(itemBorder.BorderBrush, System.Windows.Media.Brushes.Transparent), "Unselected dropdown indicator is transparent");
                }
                finally { panel.Children.Remove(item); }
                Check(combo.Template.FindName("PART_Popup", combo) is System.Windows.Controls.Primitives.Popup, "Custom dropdown popup");
                var dropScroll = combo.Template.FindName("DropDownScroll", combo) as System.Windows.Controls.ScrollViewer
                    ?? throw new Exception("Missing dropdown scroll viewer");
                Check(dropScroll.CanContentScroll && dropScroll.VerticalScrollBarVisibility == System.Windows.Controls.ScrollBarVisibility.Auto, "Dropdown default scroll policy");
                System.Windows.Controls.ScrollViewer.SetCanContentScroll(combo, false);
                System.Windows.Controls.ScrollViewer.SetHorizontalScrollBarVisibility(combo, System.Windows.Controls.ScrollBarVisibility.Disabled);
                window.UpdateLayout();
                Check(!dropScroll.CanContentScroll && dropScroll.HorizontalScrollBarVisibility == System.Windows.Controls.ScrollBarVisibility.Disabled, "Dropdown honors owner scroll policy");
                combo.ClearValue(System.Windows.Controls.ScrollViewer.CanContentScrollProperty);
                combo.ClearValue(System.Windows.Controls.ScrollViewer.HorizontalScrollBarVisibilityProperty);
                window.UpdateLayout();
                Check(dropScroll.CanContentScroll && dropScroll.HorizontalScrollBarVisibility == System.Windows.Controls.ScrollBarVisibility.Auto, "Dropdown restores scroll policy");
                Check(combo.Template.FindName("DropToggle", combo) is System.Windows.Controls.Primitives.ToggleButton, "Custom dropdown toggle");
                var dropToggle = (System.Windows.Controls.Primitives.ToggleButton)combo.Template.FindName("DropToggle", combo);
                dropToggle.ApplyTemplate();
                var dropSurface = System.Windows.Media.VisualTreeHelper.GetChild(dropToggle, 0) as System.Windows.Controls.Border
                    ?? throw new Exception("Missing rendered dropdown surface");
                Check(Equals(dropSurface.Background, combo.Background), "Rendered dropdown surface follows theme");
                var customSurface = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.SlateGray);
                combo.Background = customSurface;
                window.UpdateLayout();
                Check(Equals(dropSurface.Background, customSurface), "Rendered dropdown honors control background");
                combo.ClearValue(System.Windows.Controls.Control.BackgroundProperty);
                window.UpdateLayout();
                Check(Equals(dropSurface.Background, app.Resources["Surface"]), "Rendered dropdown restores theme surface");
                var popup = (System.Windows.Controls.Primitives.Popup)combo.Template.FindName("PART_Popup", combo);
                var popupSurface = popup.Child as System.Windows.Controls.Border
                    ?? throw new Exception("Missing popup surface");
                Check(Equals(popupSurface.Background, combo.Background) && Equals(popupSurface.BorderBrush, combo.BorderBrush), "Popup surface follows owner theme");
                Check(popupSurface.UseLayoutRounding && popupSurface.SnapsToDevicePixels, "Dropdown popup surface aligns borders at fractional DPI");
                var customEdge = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Coral);
                combo.Background = customSurface;
                combo.BorderBrush = customEdge;
                combo.IsDropDownOpen = true;
                window.UpdateLayout();
                Check(Equals(popupSurface.Background, customSurface) && Equals(popupSurface.BorderBrush, customEdge), "Open popup honors owner overrides");
                combo.IsDropDownOpen = false;
                combo.ClearValue(System.Windows.Controls.Control.BackgroundProperty);
                combo.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
                window.UpdateLayout();
                Check(Equals(popupSurface.Background, combo.Background) && Equals(popupSurface.BorderBrush, combo.BorderBrush), "Popup restores owner theme");
                var arrow = dropSurface.Child as System.Windows.Shapes.Path
                    ?? throw new Exception("Missing dropdown chevron");
                Check(Equals(arrow.Stroke, combo.Foreground) && dropSurface.BorderThickness == combo.BorderThickness,
                    "Dropdown toggle follows owner foreground and thickness");
                combo.IsDropDownOpen = true;
                window.UpdateLayout();
                Check(arrow.RenderTransform is System.Windows.Media.RotateTransform rotation && rotation.Angle == 180, "Open dropdown chevron points up");
                combo.IsDropDownOpen = false;
                window.UpdateLayout();
                Check(arrow.RenderTransform.Value.IsIdentity, "Closed dropdown chevron restores direction");
                var customInk = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Gold);
                combo.Foreground = customInk;
                combo.BorderThickness = new Thickness(3);
                combo.IsEditable = true;
                window.UpdateLayout();
                var editor = combo.Template.FindName("PART_EditableTextBox", combo) as System.Windows.Controls.TextBox
                    ?? throw new Exception("Missing editable dropdown input");
                Check(Equals(arrow.Stroke, customInk) && dropSurface.BorderThickness == new Thickness(3),
                    "Dropdown toggle honors owner overrides");
                Check(Equals(editor.Foreground, customInk) && Equals(editor.CaretBrush, customInk)
                    && Equals(editor.Background, combo.Background), "Editable dropdown honors owner colors");
                Check(editor.Visibility == Visibility.Visible, "Editable dropdown input is visible");
                Check(editor.ClipToBounds, "Editable dropdown rendering is clipped to editor bounds");
                Check(Equals(editor.SelectionBrush, app.Resources["Accent"]) && Equals(editor.SelectionTextBrush, app.Resources["AccentInk"]), "Editable dropdown selection follows theme");
                Check(editor.Padding == combo.Padding, "Editable dropdown follows default padding");
                Check(editor.HorizontalContentAlignment == combo.HorizontalContentAlignment && editor.VerticalContentAlignment == combo.VerticalContentAlignment, "Editable dropdown follows default alignment");
                combo.HorizontalContentAlignment = HorizontalAlignment.Right;
                combo.VerticalContentAlignment = VerticalAlignment.Bottom;
                window.UpdateLayout();
                Check(editor.HorizontalContentAlignment == HorizontalAlignment.Right && editor.VerticalContentAlignment == VerticalAlignment.Bottom, "Editable dropdown honors owner alignment");
                combo.ClearValue(System.Windows.Controls.Control.HorizontalContentAlignmentProperty);
                combo.ClearValue(System.Windows.Controls.Control.VerticalContentAlignmentProperty);
                window.UpdateLayout();
                Check(editor.HorizontalContentAlignment == combo.HorizontalContentAlignment && editor.VerticalContentAlignment == combo.VerticalContentAlignment, "Editable dropdown restores default alignment");
                combo.Padding = new Thickness(4, 3, 8, 2);
                window.UpdateLayout();
                Check(editor.Padding == combo.Padding, "Editable dropdown honors owner padding");
                combo.ClearValue(System.Windows.Controls.Control.PaddingProperty);
                window.UpdateLayout();
                Check(editor.Padding == combo.Padding, "Editable dropdown restores default padding");
                Check(Equals(editor.BorderBrush, combo.BorderBrush) && editor.BorderThickness == combo.BorderThickness, "Editable dropdown border follows owner");
                Check(popupSurface.BorderThickness == combo.BorderThickness, "Popup thickness follows owner override");
                combo.ClearValue(System.Windows.Controls.Control.ForegroundProperty);
                combo.ClearValue(System.Windows.Controls.Control.BorderThicknessProperty);
                window.UpdateLayout();
                Check(Equals(arrow.Stroke, combo.Foreground) && dropSurface.BorderThickness == combo.BorderThickness
                    && Equals(editor.Foreground, combo.Foreground) && Equals(editor.CaretBrush, combo.Foreground)
                    && editor.BorderThickness == combo.BorderThickness && popupSurface.BorderThickness == combo.BorderThickness,
                    "Dropdown toggle and editor restore owner theme");
                combo.IsEditable = false;
                window.UpdateLayout();
                var selection = (System.Windows.Controls.ContentPresenter)combo.Template.FindName("Selection", combo);
                Check(Equals(selection.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), app.Resources["Ink"]), "Rendered dropdown selection follows theme");
                Check(selection.ContentStringFormat == combo.SelectionBoxItemStringFormat, "Rendered dropdown preserves selection string format");
                Check(selection.Margin == combo.Padding, "Dropdown selection follows default padding");
                var selectionSurface = combo.Template.FindName("SelectionSurface", combo) as System.Windows.Controls.Border;
                Check(selectionSurface != null && selectionSurface.ClipToBounds, "Dropdown selection is clipped before arrow area");
                Check(selectionSurface!.Visibility == Visibility.Visible, "Selection surface visible in noneditable mode");
                combo.IsEditable = true;
                window.UpdateLayout();
                Check(selectionSurface.Visibility == Visibility.Collapsed && editor.Visibility == Visibility.Visible, "Editable mode hides selection surface and shows editor");
                combo.IsEditable = false;
                window.UpdateLayout();
                Check(selectionSurface.Visibility == Visibility.Visible && editor.Visibility == Visibility.Collapsed, "Noneditable mode restores selection surface");
                combo.Padding = new Thickness(4, 3, 8, 2);
                window.UpdateLayout();
                Check(selection.Margin == combo.Padding, "Dropdown selection honors owner padding");
                combo.ClearValue(System.Windows.Controls.Control.PaddingProperty);
                window.UpdateLayout();
                Check(selection.Margin == combo.Padding, "Dropdown selection restores default padding");
                Check(selection.HorizontalAlignment == combo.HorizontalContentAlignment && selection.VerticalAlignment == combo.VerticalContentAlignment, "Rendered dropdown preserves selection alignment");
                Check(Equals(expander.Foreground, app.Resources["Ink"]), "Expander theme foreground");
                var header = expander.Template.FindName("HeaderSite", expander) as System.Windows.Controls.Primitives.ToggleButton
                    ?? throw new Exception("Missing themed Expander header");
                header.ApplyTemplate();
                Check(Equals(header.BorderBrush, expander.BorderBrush), "Expander header inherits semantic border brush");
                expander.BorderBrush = System.Windows.Media.Brushes.Coral;
                window.UpdateLayout();
                Check(Equals(header.BorderBrush, expander.BorderBrush), "Expander header honors owner border brush");
                expander.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
                window.UpdateLayout();
                Check(Equals(header.BorderBrush, expander.BorderBrush), "Expander header restores theme border brush");
                var hoverTrigger = header.Template.Triggers.OfType<System.Windows.Trigger>().Single(t => t.Property == UIElement.IsMouseOverProperty && Equals(t.Value, true));
                Check(hoverTrigger.Setters.OfType<System.Windows.Setter>().Any(s => s.TargetName == "HeaderBorder" && s.Property == System.Windows.Controls.Border.BackgroundProperty && s.Value is System.Windows.DynamicResourceExtension resource && Equals(resource.ResourceKey, "Edge")), "Expander hover uses semantic theme brush");
                var sectionName = light ? "Light section" : "Dark section";
                expander.Header = sectionName;
                window.UpdateLayout();
                Check(AutomationProperties.GetName(header) == sectionName, "Expander accessible name follows section header");

                var chevron = header.Template.FindName("Chevron", header) as System.Windows.Controls.TextBlock
                    ?? throw new Exception("Missing Expander chevron");
                Check(Equals(header.Foreground, app.Resources["Ink"]) && Equals(chevron.Foreground, app.Resources["Ink"]), "Rendered Expander header follows theme");
                // Inspect the actual header content, not only the toggle and chevron.
                var headerContent = header.Content as System.Windows.Controls.ContentPresenter
                    ?? throw new Exception("Missing Expander header content presenter");
                Check(Equals(headerContent.GetValue(System.Windows.Documents.TextElement.ForegroundProperty),
                    app.Resources["Ink"]), "Expander header content follows live theme");
                Check(headerContent.Content?.ToString() == sectionName, "Expander header content follows live label");
                Check(headerContent.RecognizesAccessKey, "Expander rendered header recognizes access keys");
                var renderedHeader = header.Template.FindName("RenderedHeaderContent", header) as System.Windows.Controls.ContentPresenter
                    ?? throw new Exception("Missing rendered toggle presenter");
                Check(renderedHeader.HorizontalAlignment == header.HorizontalContentAlignment && renderedHeader.VerticalAlignment == header.VerticalContentAlignment, "Expander toggle presenter follows content alignment");
                Check(renderedHeader.ClipToBounds, "Expander rendered header clips overflow within layout bounds");
                var headerBorder = (System.Windows.Controls.Border)header.Template.FindName("HeaderBorder", header);
                Check(headerBorder.SnapsToDevicePixels, "Expander visible header border snaps to device pixels");
                Check(headerBorder.UseLayoutRounding, "Expander visible header rounds layout at fractional DPI");
                expander.BorderBrush = System.Windows.Media.Brushes.Coral;
                window.UpdateLayout();
                Check(Equals(headerBorder.BorderBrush, header.BorderBrush), "Expander visible border honors owner brush");
                expander.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
                window.UpdateLayout();
                Check(Equals(headerBorder.BorderBrush, header.BorderBrush), "Expander visible border restores theme brush");
                expander.BorderThickness = new System.Windows.Thickness(2, 3, 4, 5);
                window.UpdateLayout();
                Check(header.BorderThickness == expander.BorderThickness && headerBorder.BorderThickness == expander.BorderThickness, "Expander visible border honors owner thickness");
                expander.ClearValue(System.Windows.Controls.Control.BorderThicknessProperty);
                window.UpdateLayout();
                Check(header.BorderThickness == expander.BorderThickness && headerBorder.BorderThickness == expander.BorderThickness, "Expander visible border restores thickness");
                Check(headerBorder.Padding == header.Padding && header.Padding == new System.Windows.Thickness(8), "Expander rendered header default padding");
                header.SetCurrentValue(System.Windows.Controls.Control.PaddingProperty, new System.Windows.Thickness(12, 6, 10, 4));
                Check(headerBorder.Padding == header.Padding, "Expander rendered header honors padding override");
                header.SetCurrentValue(System.Windows.Controls.Control.PaddingProperty, new System.Windows.Thickness(8));
                Check(headerBorder.Padding == header.Padding, "Expander rendered header restores padding");
                header.VerticalContentAlignment = System.Windows.VerticalAlignment.Bottom;
                window.UpdateLayout();
                Check(renderedHeader.VerticalAlignment == System.Windows.VerticalAlignment.Bottom, "Expander toggle presenter honors vertical alignment override");
                header.ClearValue(System.Windows.Controls.Control.VerticalContentAlignmentProperty);
                window.UpdateLayout();
                Check(renderedHeader.VerticalAlignment == header.VerticalContentAlignment, "Expander toggle presenter restores vertical alignment");
                expander.HorizontalContentAlignment = HorizontalAlignment.Right;
                expander.VerticalContentAlignment = VerticalAlignment.Bottom;
                window.UpdateLayout();
                Check(header.HorizontalContentAlignment == HorizontalAlignment.Right && header.VerticalContentAlignment == VerticalAlignment.Bottom && renderedHeader.HorizontalAlignment == HorizontalAlignment.Right && renderedHeader.VerticalAlignment == VerticalAlignment.Bottom, "Expander owner alignment reaches rendered header");
                expander.ClearValue(System.Windows.Controls.Control.HorizontalContentAlignmentProperty);
                expander.ClearValue(System.Windows.Controls.Control.VerticalContentAlignmentProperty);
                window.UpdateLayout();
                Check(header.HorizontalContentAlignment == expander.HorizontalContentAlignment && header.VerticalContentAlignment == expander.VerticalContentAlignment && renderedHeader.HorizontalAlignment == header.HorizontalContentAlignment && renderedHeader.VerticalAlignment == header.VerticalContentAlignment, "Expander rendered header restores owner alignment");
                expander.Foreground = System.Windows.Media.Brushes.Coral;
                window.UpdateLayout();
                Check(Equals(headerContent.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), header.Foreground), "Expander header content honors owner foreground");
                Check(Equals(renderedHeader.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), header.Foreground) && Equals(chevron.Foreground, header.Foreground), "Expander visible presenter and chevron honor owner foreground");
                expander.ClearValue(System.Windows.Controls.Control.ForegroundProperty);
                window.UpdateLayout();
                Check(Equals(headerContent.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), app.Resources["Ink"]), "Expander header content restores theme foreground");
                Check(Equals(renderedHeader.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), app.Resources["Ink"]) && Equals(chevron.Foreground, app.Resources["Ink"]), "Expander visible presenter and chevron restore theme foreground");
                expander.HeaderStringFormat = "Section: {0}";
                window.UpdateLayout();
                Check(headerContent.ContentStringFormat == expander.HeaderStringFormat, "Expander header honors string format");
                expander.ClearValue(System.Windows.Controls.HeaderedContentControl.HeaderStringFormatProperty);
                window.UpdateLayout();
                Check(headerContent.ContentStringFormat == expander.HeaderStringFormat, "Expander header restores string format");
                var details = (System.Windows.Controls.ContentPresenter)expander.Template.FindName("ExpandSite", expander);
                Check(Equals(details.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), app.Resources["Ink"]), "Expander details follow live theme");
                expander.Foreground = System.Windows.Media.Brushes.Coral;
                window.UpdateLayout();
                Check(Equals(details.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), expander.Foreground), "Expander details honor owner foreground");
                expander.ClearValue(System.Windows.Controls.Control.ForegroundProperty);
                window.UpdateLayout();
                Check(Equals(details.GetValue(System.Windows.Documents.TextElement.ForegroundProperty), app.Resources["Ink"]), "Expander details restore theme foreground");
                expander.HorizontalContentAlignment = HorizontalAlignment.Right;
                expander.VerticalContentAlignment = VerticalAlignment.Bottom;
                window.UpdateLayout();
                Check(details.HorizontalAlignment == HorizontalAlignment.Right && details.VerticalAlignment == VerticalAlignment.Bottom, "Expander content honors owner alignment");
                expander.ClearValue(System.Windows.Controls.Control.HorizontalContentAlignmentProperty);
                expander.ClearValue(System.Windows.Controls.Control.VerticalContentAlignmentProperty);
                window.UpdateLayout();
                Check(details.HorizontalAlignment == expander.HorizontalContentAlignment && details.VerticalAlignment == expander.VerticalContentAlignment, "Expander content restores default alignment");
                expander.IsExpanded = true;
                window.UpdateLayout();
                Check(header.IsChecked == true && details.Visibility == Visibility.Visible, "Expander opens");
                expander.IsExpanded = false;
                window.UpdateLayout();
                Check(header.IsChecked == false && details.Visibility == Visibility.Collapsed, "Expander closes");
                Check(Equals(scroll.Background, app.Resources["Surface"]), "ScrollBar theme surface");
                Check(scroll.Template.FindName("PART_Track", scroll) is System.Windows.Controls.Primitives.Track track && track.Thumb != null, "ScrollBar track and thumb");
                var scrollTrack = (System.Windows.Controls.Primitives.Track)scroll.Template.FindName("PART_Track", scroll);
                scrollTrack.Thumb.ApplyTemplate();
                Check(Equals(scrollTrack.Thumb.Background, app.Resources["Ink"]), "ScrollBar thumb follows theme");
                var grip = scrollTrack.Thumb.Template.FindName("Grip", scrollTrack.Thumb) as System.Windows.Controls.Border;
                Check(grip != null && Equals(grip.Background, app.Resources["Ink"]), "Rendered scrollbar grip follows theme");
                Check(grip != null && grip.MinWidth == 4 && grip.MinHeight == 4, "Scrollbar vertical grip minimum visible dimensions");
                Check(grip!.SnapsToDevicePixels, "Vertical scrollbar grip snaps to device pixels");
                Check(System.Windows.Media.VisualTreeHelper.GetParent(grip) is System.Windows.Controls.Grid hitAreaVertical && Equals(hitAreaVertical.Background, System.Windows.Media.Brushes.Transparent) && hitAreaVertical.SnapsToDevicePixels, "Vertical scrollbar thumb has a continuous hit surface");
                var verticalSurface = (System.Windows.Controls.Border)scroll.Template.FindName("ScrollSurface", scroll);
                Check(verticalSurface.SnapsToDevicePixels, "verticalSurface snaps to device pixels");
                scroll.BorderBrush = System.Windows.Media.Brushes.Coral;
                scroll.BorderThickness = new Thickness(1);
                window.UpdateLayout();
                Check(Equals(verticalSurface.BorderBrush, scroll.BorderBrush) && verticalSurface.BorderThickness == scroll.BorderThickness, "Scrollbar vertical surface honors border overrides");
                scroll.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
                scroll.ClearValue(System.Windows.Controls.Control.BorderThicknessProperty);
                window.UpdateLayout();
                Check(Equals(verticalSurface.BorderBrush, scroll.BorderBrush) && verticalSurface.BorderThickness == scroll.BorderThickness, "Scrollbar vertical surface restores border defaults");
                Check(Equals(verticalSurface.BorderBrush, app.Resources["Edge"]), "Scrollbar vertical border follows live theme");
                Check(verticalSurface.BorderThickness == new Thickness(1), "Scrollbar vertical default border is visible");
                // Exercise the horizontal template as well as the vertical one.
                scroll.Orientation = System.Windows.Controls.Orientation.Horizontal;
                scroll.Height = 14;
                scroll.Width = 200;
                window.UpdateLayout();
                scroll.ApplyTemplate();
                var horizontalTrack = scroll.Template.FindName("PART_Track", scroll) as System.Windows.Controls.Primitives.Track
                    ?? throw new Exception("Missing horizontal scrollbar track");
                Check(horizontalTrack.Orientation == System.Windows.Controls.Orientation.Horizontal, "Horizontal scrollbar orientation");
                Check(scroll.MinHeight == 14 && scroll.MinWidth == 0, "Horizontal scrollbar minimum hit area follows orientation");
                horizontalTrack.Thumb.ApplyTemplate();
                var horizontalGrip = horizontalTrack.Thumb.Template.FindName("Grip", horizontalTrack.Thumb) as System.Windows.Controls.Border;
                Check(horizontalGrip != null && Equals(horizontalGrip.Background, app.Resources["Ink"]), "Horizontal scrollbar grip follows theme");
                Check(horizontalGrip != null && horizontalGrip.MinWidth == 4 && horizontalGrip.MinHeight == 4, "Scrollbar horizontal grip minimum visible dimensions");
                Check(horizontalGrip!.SnapsToDevicePixels, "Horizontal scrollbar grip snaps to device pixels");
                Check(System.Windows.Media.VisualTreeHelper.GetParent(horizontalGrip) is System.Windows.Controls.Grid hitAreaHorizontal && Equals(hitAreaHorizontal.Background, System.Windows.Media.Brushes.Transparent) && hitAreaHorizontal.SnapsToDevicePixels, "Horizontal scrollbar thumb has a continuous hit surface");
                var horizontalSurface = (System.Windows.Controls.Border)scroll.Template.FindName("ScrollSurface", scroll);
                Check(horizontalSurface.SnapsToDevicePixels, "horizontalSurface snaps to device pixels");
                scroll.BorderBrush = System.Windows.Media.Brushes.Coral;
                scroll.BorderThickness = new Thickness(1);
                window.UpdateLayout();
                Check(Equals(horizontalSurface.BorderBrush, scroll.BorderBrush) && horizontalSurface.BorderThickness == scroll.BorderThickness, "Scrollbar horizontal surface honors border overrides");
                scroll.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
                scroll.ClearValue(System.Windows.Controls.Control.BorderThicknessProperty);
                window.UpdateLayout();
                Check(Equals(horizontalSurface.BorderBrush, scroll.BorderBrush) && horizontalSurface.BorderThickness == scroll.BorderThickness, "Scrollbar horizontal surface restores border defaults");
                Check(Equals(horizontalSurface.BorderBrush, app.Resources["Edge"]), "Scrollbar horizontal border follows live theme");
                Check(horizontalSurface.BorderThickness == new Thickness(1), "Scrollbar horizontal default border is visible");
                scroll.Orientation = System.Windows.Controls.Orientation.Vertical;
                scroll.ClearValue(FrameworkElement.WidthProperty);
                scroll.Height = 100;
                window.UpdateLayout();
                Check(scroll.MinWidth == 14 && scroll.MinHeight == 0, "Vertical scrollbar restores orientation-specific minimum hit area");
                Check(knob.Template.TargetType == typeof(RotaryKnob) && knob.Template.FindName("PART_Track", knob) == null, "Rotary template survives theme switch");
            }
        }
        finally { window.Close(); }
        CheckDeviceThumbnail();
        CheckWorkspaceOutput();
        CheckCompactNavigation();
        CheckNavigationTransition();
    }

    private static void CheckDeviceThumbnail()
    {
        var workspace = new DroidLab.Desktop.MainWindow();
        var cards = (System.Windows.Controls.ListBox)workspace.FindName("DeviceCards");
        var card = (System.Windows.Controls.Border)cards.ItemTemplate.LoadContent();
        card.DataContext = new { Serial = "Synthetic QA", Transport = "Test", State = "Offline", Details = "No hardware" };
        var host = new Window { Content = card, Width = 320, Height = 180, ShowInTaskbar = false };
        try
        {
            host.Show();
            var grid = (System.Windows.Controls.Grid)card.Child;
            var thumbnail = (System.Windows.Controls.Viewbox)grid.Children[0];
            var canvas = (System.Windows.Controls.Canvas)thumbnail.Child;
            var frame = (System.Windows.Shapes.Rectangle)canvas.Children[0];
            var screen = (System.Windows.Shapes.Rectangle)canvas.Children[1];
            Check(!thumbnail.IsHitTestVisible && !thumbnail.Focusable, "Thumbnail does not intercept input");
            Check(canvas.Children.Count == 4 && frame.RadiusX > 0, "Device illustration geometry");
            var resources = Application.Current.Resources;
            var oldCanvas = resources["Canvas"];
            var oldSurface = resources["Surface"];
            try
            {
                foreach (var color in new[] { "#0B1119", "#F4F7FA", "#0B1119" })
                {
                    var brush = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
                    resources["Canvas"] = brush;
                    resources["Surface"] = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Gray);
                    host.UpdateLayout();
                    Check(Equals(frame.Fill, brush) && Equals(screen.Fill, resources["Surface"]), "Thumbnail follows theme resources");
                    Check(thumbnail.ActualWidth > 0 && thumbnail.ActualHeight > 0, "Thumbnail has rendered layout");
                }
            }
            finally { resources["Canvas"] = oldCanvas; resources["Surface"] = oldSurface; }
            var labels = (System.Windows.Controls.StackPanel)grid.Children[1];
            Check(((System.Windows.Controls.TextBlock)labels.Children[0]).Text == "Synthetic QA", "Device identity binding preserved");
        }
        finally { host.Close(); workspace.Close(); }
    }

    private static void CheckWorkspaceOutput()
    {
        var window = new DroidLab.Desktop.MainWindow();
        try
        {
            var output = (System.Windows.Controls.TextBox)window.FindName("Output");
            var toggle = (System.Windows.Controls.Primitives.ToggleButton)window.FindName("OutputCollapse");
            var row = (System.Windows.Controls.RowDefinition)window.FindName("OutputRow");
            var navigation = (System.Windows.Controls.ListBox)window.FindName("Navigation");
            Check(toggle.IsChecked == true && output.Visibility == Visibility.Collapsed && row.Height.IsAuto, "Empty console starts collapsed");
            toggle.IsChecked = false;
            output.Text = "Regression evidence";
            row.Height = new GridLength(240);
            toggle.IsChecked = true;
            Check(output.Visibility == Visibility.Collapsed && row.Height.IsAuto, "Console collapses");
            navigation.SelectedIndex = 1;
            Check(output.Visibility == Visibility.Collapsed, "Navigation preserves collapsed console");
            toggle.IsChecked = false;
            Check(output.Visibility == Visibility.Visible && row.Height.Value == 240, "Console restores height");
            Check(output.Text == "Regression evidence", "Console preserves text");
        }
        finally { window.Close(); }
    }

    private static void CheckCompactNavigation()
    {
        var directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "DroidLab-VisualSmoke-" + Guid.NewGuid().ToString("N"));
        var preferencePath = System.IO.Path.Combine(directory, "appearance.txt");
        var window = new DroidLab.Desktop.MainWindow(preferencePath);
        try
        {
            window.Show();
            window.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle, new Action(() => { }));
            Check(window.IsVisible, "Compact navigation test host is visible");
            var toggle = (System.Windows.Controls.Primitives.ToggleButton)window.FindName("CompactNavigation");
            var navigation = (System.Windows.Controls.ListBox)window.FindName("Navigation");
            var search = (System.Windows.Controls.TextBox)window.FindName("ModuleSearch");
            var root = (System.Windows.Controls.Grid)window.Content;
            Check(navigation.Items.Count == 18, "All workspace routes available");
            Check(System.Windows.Input.KeyboardNavigation.GetTabNavigation(navigation) == System.Windows.Input.KeyboardNavigationMode.Once, "Workspace list uses a single keyboard tab stop");
            Check(toggle.IsChecked != true && AutomationProperties.GetName(toggle) == "Collapse workspace navigation" && Equals(toggle.Content, "«") && Equals(toggle.ToolTip, "Collapse workspace navigation"), "Initial expanded sidebar announces collapse before any toggle");
            foreach (bool light in new[] { false, true, false })
            {
                var picker = (System.Windows.Controls.ComboBox)window.FindName("AppearancePicker");
                var mode = light ? "Light" : "Dark";
                picker.SelectedItem = Enum.Parse(picker.SelectedItem.GetType(), mode);
                if (light || System.IO.File.Exists(preferencePath))
                    Check(System.IO.File.ReadAllText(preferencePath) == mode, "Production selector persists isolated preference");
                var expectedInk = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(light ? "#172536" : "#F2F6FC");
                var expectedCanvas = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(light ? "#F4F7FA" : "#0B1119");
                Check(((System.Windows.Media.SolidColorBrush)Application.Current.Resources["Ink"]).Color == expectedInk, "Production theme ink");
                Check(((System.Windows.Media.SolidColorBrush)Application.Current.Resources["Canvas"]).Color == expectedCanvas, "Production theme canvas");
                window.UpdateLayout();
                Check(window.IsVisible, "Navigation host remains visible after theme resource switch");
            foreach (bool compact in new[] { false, true, false })
            {
                toggle.IsChecked = compact;
                window.UpdateLayout();
                Check(root.ColumnDefinitions[0].Width.Value == (compact ? 76 : 268), "Sidebar width follows toggle");
                Check(AutomationProperties.GetName(toggle) == (compact ? "Expand workspace navigation" : "Collapse workspace navigation"), "Sidebar toggle announces next action");
                Check(Equals(toggle.Content, compact ? "»" : "«"), "Sidebar toggle glyph follows mode across themes");
                Check(Equals(toggle.ToolTip, AutomationProperties.GetName(toggle)), "Sidebar tooltip matches accessible action across themes");
                var header = (System.Windows.Controls.StackPanel)window.FindName("NavigationHeader");
                var expected = compact ? Visibility.Collapsed : Visibility.Visible;
                Check(header.Visibility == expected && search.Visibility == expected, "Explicit header and search visibility follows sidebar mode");
                Check(search.IsVisible != compact, $"Search visibility follows sidebar mode (compact={compact}, window={window.IsVisible}, header={header.IsVisible}, search={search.IsVisible})");
                navigation.SelectedIndex = 1;
                navigation.ScrollIntoView(navigation.SelectedItem);
                window.UpdateLayout();
                var item = (System.Windows.Controls.ListBoxItem)navigation.ItemContainerGenerator.ContainerFromIndex(1);
                Check(item != null && AutomationProperties.GetName(item) == navigation.SelectedItem.ToString(), "Navigation accessible name preserved");
                Check(navigation.SelectedIndex == 1, "Navigation selection preserved");
            }
            }
        }
        finally { window.Close(); if (System.IO.Directory.Exists(directory)) System.IO.Directory.Delete(directory, true); }
    }

    private static void CheckNavigationTransition()
    {
        var window = new DroidLab.Desktop.MainWindow();
        try
        {
            var heading = (System.Windows.Controls.TextBlock)window.FindName("Heading");
            var navigation = (System.Windows.Controls.ListBox)window.FindName("Navigation");
            navigation.SelectedIndex = 1;
            Check(!heading.HasAnimatedProperties, "Unloaded navigation skips animation");
            window.Show();
            window.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle, new Action(() => { }));
            foreach (int index in new[] { 2, 3, 1 })
            {
                navigation.SelectedIndex = index;
                Check(heading.Text == navigation.SelectedItem.ToString(), "Rapid navigation updates heading");
                if (!SystemParameters.ClientAreaAnimation || SystemParameters.HighContrast)
                    Check(!heading.HasAnimatedProperties && heading.Opacity == 1, "Reduced motion or high contrast skips animation");
                else
                    Check(heading.HasAnimatedProperties, "Loaded navigation starts heading animation");
            }
            heading.BeginAnimation(UIElement.OpacityProperty, null);
            Check(heading.Opacity == 1, "Heading restores base opacity");
        }
        finally { window.Close(); }
    }

    private static void CheckPointerMapping(RotaryKnob knob)
    {
        knob.Measure(new Size(100, 100));
        knob.Arrange(new Rect(0, 0, 100, 100));
        var method = typeof(RotaryKnob).GetMethod("SetFromPoint",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?? throw new Exception("Missing pointer mapping handler");
        void PointAt(double fraction)
        {
            var angle = (135 + 270 * fraction) * Math.PI / 180;
            method.Invoke(knob, new object[] { new Point(knob.ActualWidth / 2 + 30 * Math.Cos(angle),
                knob.ActualHeight / 2 + 30 * Math.Sin(angle)) });
        }
        knob.IsSnapToTickEnabled = true;
        knob.TickFrequency = 5;
        PointAt(.26);
        Check(knob.Value == 25, "Pointer snaps to frequency");
        knob.Ticks = new System.Windows.Media.DoubleCollection { 18, 42 };
        PointAt(.60);
        Check(knob.Value == 42, "Pointer respects explicit ticks");
        PointAt(.99);
        Check(knob.Value == 60, "Pointer preserves upper endpoint");
        PointAt(.01);
        Check(knob.Value == 10, "Pointer preserves lower endpoint");
        knob.IsSnapToTickEnabled = false;
        PointAt(.26);
        Check(Math.Abs(knob.Value - 23) < .0001, "Pointer remains continuous when snapping disabled");
    }

    private static void Check(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
        Console.WriteLine("PASS: " + label);
    }
}
