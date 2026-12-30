using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Data;

namespace HouseBuilder.Controls
{
    public class TooltipShape : UserControl
    {
        private Path m_Path;
        private Canvas m_Root;

        public TooltipShape()
        {
            Content = m_Root = new Canvas();

            m_Root.Children.Add((m_Path = new Path()));

            SizeChanged += new SizeChangedEventHandler(OnShapeSizeChanged);

            m_Path.SetBinding(Path.FillProperty, new Binding("Fill") { Source = this });
            m_Path.SetBinding(Path.StrokeProperty, new Binding("Stroke") { Source = this });

            Draw();
        }

        void OnShapeSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Draw();
        }

        private void Draw()
        {
            double strokePad = m_Path.Stroke == null ? 0 : m_Path.StrokeThickness / 2.0;
            Point tipPoint = TipPoint == null ? new Point() : TipPoint;
            double halfTipSize = TipSize/2.0f;

            PathGeometry geom = new PathGeometry();
            geom.Figures = new PathFigureCollection();
            PathFigure figure = new PathFigure
            {
                IsClosed = true
            };
            figure.StartPoint = new Point(strokePad, strokePad + CornerRadius);
            figure.Segments = new PathSegmentCollection();

            

            figure.Segments.Add(new QuadraticBezierSegment
                {
                    Point1 = new Point(strokePad, strokePad),
                    Point2 = new Point(strokePad + CornerRadius, strokePad)
                });

            if (tipPoint.Y < 0)
            {
                tipPoint.X = Math.Max(strokePad + CornerRadius, Math.Min(ActualWidth - CornerRadius - strokePad - TipSize, tipPoint.X));

                figure.Segments.Add(new LineSegment { Point = new Point(tipPoint.X, strokePad) });
                figure.Segments.Add(new LineSegment { Point = new Point(tipPoint.X + halfTipSize, strokePad - TipSize/2) });
                figure.Segments.Add(new LineSegment { Point = new Point(tipPoint.X + TipSize, strokePad ) });
            }

            figure.Segments.Add(new LineSegment { Point = new Point(ActualWidth - strokePad - CornerRadius, strokePad) });

            figure.Segments.Add(new QuadraticBezierSegment
            {
                Point1 = new Point(ActualWidth - strokePad, strokePad),
                Point2 = new Point(ActualWidth - strokePad, strokePad+CornerRadius)
            });

            if (tipPoint.Y >= 0 && tipPoint.Y <= ActualHeight && tipPoint.X >= ActualWidth)
            {
                tipPoint.Y = Math.Max(strokePad + CornerRadius, Math.Min(ActualHeight - CornerRadius - strokePad - TipSize, tipPoint.Y));

                figure.Segments.Add(new LineSegment { Point = new Point(ActualWidth - strokePad, tipPoint.Y) });
                figure.Segments.Add(new LineSegment { Point = new Point(ActualWidth - strokePad + TipSize / 2, tipPoint.Y + halfTipSize) });
                figure.Segments.Add(new LineSegment { Point = new Point(ActualWidth - strokePad, tipPoint.Y + TipSize) });
            }

            figure.Segments.Add(new LineSegment { Point = new Point(ActualWidth - strokePad, ActualHeight - strokePad - CornerRadius) });

            figure.Segments.Add(new QuadraticBezierSegment
            {
                Point1 = new Point(ActualWidth - strokePad, ActualHeight - strokePad),
                Point2 = new Point(ActualWidth - strokePad - CornerRadius, ActualHeight - strokePad)
            });


            if (tipPoint.Y > ActualHeight)
            {
                tipPoint.X = Math.Max(strokePad + CornerRadius, Math.Min(ActualWidth - CornerRadius - strokePad - TipSize, tipPoint.X));

                figure.Segments.Add(new LineSegment { Point = new Point(tipPoint.X + TipSize, ActualHeight - strokePad) });
                figure.Segments.Add(new LineSegment { Point = new Point(tipPoint.X + halfTipSize, ActualHeight - strokePad + TipSize / 2) });
                figure.Segments.Add(new LineSegment { Point = new Point(tipPoint.X, ActualHeight - strokePad) });
            }

            figure.Segments.Add(new LineSegment { Point = new Point(strokePad + CornerRadius, ActualHeight - strokePad) });

            figure.Segments.Add(new QuadraticBezierSegment
            {
                Point1 = new Point(strokePad, ActualHeight - strokePad),
                Point2 = new Point(strokePad, ActualHeight - strokePad - CornerRadius)
            });


            if (tipPoint.Y >= 0 && tipPoint.Y <= ActualHeight && tipPoint.X < 0)
            {
                tipPoint.Y = Math.Max(strokePad + CornerRadius, Math.Min(ActualHeight - CornerRadius - strokePad - TipSize, tipPoint.Y));

                
                
                figure.Segments.Add(new LineSegment { Point = new Point(strokePad, tipPoint.Y + TipSize) });
                figure.Segments.Add(new LineSegment { Point = new Point(strokePad - TipSize / 2, tipPoint.Y + halfTipSize) });
                figure.Segments.Add(new LineSegment { Point = new Point(strokePad, tipPoint.Y) });
            }

            geom.Figures.Add(figure);
            m_Path.Data = geom;
        }

        #region Dependency Properties
        public double CornerRadius
        {
            get { return (double)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(double), typeof(TooltipShape), new PropertyMetadata(5.0, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as TooltipShape).OnCornerRadiusChanged((double)e.OldValue, (double)e.NewValue); }));

        private void OnCornerRadiusChanged(double oldValue, double newValue)
        {
            Draw();
        }

        public Point TipPoint
        {
            get { return (Point)GetValue(TipPointProperty); }
            set { SetValue(TipPointProperty, value); }
        }

        public static readonly DependencyProperty TipPointProperty = DependencyProperty.Register("TipPoint", typeof(Point), typeof(TooltipShape), new PropertyMetadata(new Point(), delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as TooltipShape).OnTipPointChanged((Point)e.OldValue, (Point)e.NewValue); }));

        private void OnTipPointChanged(Point oldValue, Point newValue)
        {
            Draw();
        }

        public Brush Stroke
        {
            get { return (Brush)GetValue(StrokeProperty); }
            set { SetValue(StrokeProperty, value); }
        }

        public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(TooltipShape), new PropertyMetadata(null, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as TooltipShape).OnStrokeChanged((Brush)e.OldValue, (Brush)e.NewValue); }));

        private void OnStrokeChanged(Brush oldValue, Brush newValue)
        {
            Draw();
        }

        public Brush Fill
        {
            get { return (Brush)GetValue(FillProperty); }
            set { SetValue(FillProperty, value); }
        }

        public static readonly DependencyProperty FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(TooltipShape), new PropertyMetadata(null, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as TooltipShape).OnFillChanged((Brush)e.OldValue, (Brush)e.NewValue); }));

        private void OnFillChanged(Brush oldValue, Brush newValue)
        {
        }

        public double TipSize
        {
            get { return (double)GetValue(TipSizeProperty); }
            set { SetValue(TipSizeProperty, value); }
        }

        public static readonly DependencyProperty TipSizeProperty = DependencyProperty.Register("TipSize", typeof(double), typeof(TooltipShape), new PropertyMetadata(10.0, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as TooltipShape).OnTipSizeChanged((double)e.OldValue, (double)e.NewValue); }));

        private void OnTipSizeChanged(double oldValue, double newValue)
        {
            Draw();
        }
        #endregion

    }
}
