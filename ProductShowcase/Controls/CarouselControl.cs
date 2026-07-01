using System;
using System.Collections;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;

namespace ProductShowcase.Controls;

public class CarouselControl : TemplatedControl
{
    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<CarouselControl, int>(nameof(SelectedIndex), defaultValue: 0, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<CarouselControl, IEnumerable?>(nameof(ItemsSource));

    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<CarouselControl, IDataTemplate?>(nameof(ItemTemplate));

    public static readonly StyledProperty<double> PositionProperty =
        AvaloniaProperty.Register<CarouselControl, double>(nameof(Position));

    private readonly List<CardVisual> _cards = new();
    private Canvas? _canvas;
    private int _count;
    private double _logical;

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public double Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    static CarouselControl()
    {
        SelectedIndexProperty.Changed.AddClassHandler<CarouselControl>((x, _) => x.OnSelectedIndexChanged());
        ItemsSourceProperty.Changed.AddClassHandler<CarouselControl>((x, _) => x.BuildItems());
        ItemTemplateProperty.Changed.AddClassHandler<CarouselControl>((x, _) => x.OnItemTemplateChanged());
        PositionProperty.Changed.AddClassHandler<CarouselControl>((x, _) => x.ArrangeCards());
    }

    public CarouselControl()
    {
        Transitions = new Transitions
        {
            new DoubleTransition
            {
                Property = PositionProperty,
                Duration = TimeSpan.FromMilliseconds(480),
                Easing = new CubicEaseInOut()
            }
        };

        this.GetObservable(BoundsProperty).Subscribe(new AnonymousObserver(() => ArrangeCards()));
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _canvas = e.NameScope.Find("PART_Canvas") as Canvas;
        BuildItems();
    }

    private void BuildItems()
    {
        if (_canvas == null) return;

        _canvas.Children.Clear();
        _cards.Clear();
        _count = 0;

        if (ItemsSource == null) return;

        var cardBackground = Background ?? new SolidColorBrush(Color.Parse("#16161F"));
        int i = 0;

        foreach (var item in ItemsSource)
        {
            var content = new ContentControl
            {
                Content = item,
                ContentTemplate = ItemTemplate,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Stretch,
                Padding = new Thickness(0),
                Background = Brushes.Transparent
            };

            var darken = new Border
            {
                Background = Brushes.Black,
                Opacity = 0,
                IsHitTestVisible = false,
                CornerRadius = new CornerRadius(16)
            };

            var grid = new Grid();
            grid.Children.Add(content);
            grid.Children.Add(darken);

            var border = new Border
            {
                CornerRadius = new CornerRadius(16),
                ClipToBounds = true,
                Background = cardBackground,
                Child = grid,
                BoxShadow = BoxShadows.Parse("0 10 34 6 #66000000")
            };

            _canvas.Children.Add(border);
            _cards.Add(new CardVisual(i, border, darken, content));
            i++;
        }

        _count = i;
        if (_count == 0) return;

        _logical = ((SelectedIndex % _count) + _count) % _count;
        SetValue(PositionProperty, _logical);
        ArrangeCards();
    }

    private void OnItemTemplateChanged()
    {
        foreach (var card in _cards)
            card.Content.ContentTemplate = ItemTemplate;
        ArrangeCards();
    }

    private void OnSelectedIndexChanged()
    {
        if (_count == 0) return;

        int n = _count;
        int target = ((SelectedIndex % n) + n) % n;
        int current = (int)(((long)Math.Round(_logical) % n + n) % n);

        int forward = ((target - current) % n + n) % n;
        int delta = forward <= n - forward ? forward : forward - n;
        if (delta == 0) return;

        _logical += delta;
        SetValue(PositionProperty, _logical);
    }

    private void ArrangeCards()
    {
        if (_canvas == null || _count == 0) return;

        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 0 || h <= 0) return;

        double position = Position;

        double radiusX = w * 0.33;
        double radiusY = h * 0.15;
        double centerX = w / 2;
        double centerY = h * 0.50;
        double baseW = w * 0.40;
        double baseH = h * 0.58;
        double minScale = 0.52;
        double angleStep = 2 * Math.PI / _count;

        foreach (var card in _cards)
        {
            double slot = card.Index + Math.Round((position - card.Index) / _count) * _count;
            double phi = (slot - position) * angleStep;

            double depth = Math.Cos(phi);
            double front = (depth + 1) / 2;

            double px = centerX + radiusX * Math.Sin(phi);
            double py = centerY + radiusY * depth;
            double scale = minScale + (1 - minScale) * front;
            double darken = (1 - front) * 0.55;

            Canvas.SetLeft(card.Border, px - baseW / 2);
            Canvas.SetTop(card.Border, py - baseH / 2);
            card.Border.Width = baseW;
            card.Border.Height = baseH;
            card.Border.RenderTransformOrigin = RelativePoint.Center;
            card.Border.RenderTransform = new ScaleTransform(scale, scale);
            card.Darken.Opacity = darken;
            card.Border.ZIndex = (int)(depth * 1000);
        }
    }

    private sealed class CardVisual
    {
        public CardVisual(int index, Border border, Border darken, ContentControl content)
        {
            Index = index;
            Border = border;
            Darken = darken;
            Content = content;
        }

        public int Index { get; }
        public Border Border { get; }
        public Border Darken { get; }
        public ContentControl Content { get; }
    }

    private sealed class AnonymousObserver : IObserver<Rect>
    {
        private readonly Action _onNext;
        public AnonymousObserver(Action onNext) => _onNext = onNext;
        public void OnCompleted() { }
        public void OnError(Exception error) { }
        public void OnNext(Rect value) => _onNext();
    }
}
