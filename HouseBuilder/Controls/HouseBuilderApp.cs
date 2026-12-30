using A3D;
using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Xna.Framework;
using System.Windows.Input;
using Microsoft.Xna.Framework.Graphics;
using System.Windows.Graphics;
using System.Collections.Generic;
using HouseBuilder.ViewModels;
using System.ComponentModel;
using System.Diagnostics;
using HouseBuilder.ViewModels.DetailViewModels;

namespace HouseBuilder.Controls
{
    [TemplatePart(Name = ViewportName, Type = typeof(Viewport3D))]
    [TemplatePart(Name = TooltipName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TooltipShapeName, Type = typeof(TooltipShape))]

    [TemplatePart(Name = ZoomSliderName, Type = typeof(Slider))]
    [TemplatePart(Name = LayerSliderName, Type = typeof(Slider))]

    [TemplateVisualState(Name = SelectHouseStateName, GroupName = HouseBuilderStateGroupName)]
    [TemplateVisualState(Name = AddDetailsStateName, GroupName = HouseBuilderStateGroupName)]
    [TemplateVisualState(Name = ConstructionListStateName, GroupName = HouseBuilderStateGroupName)]
    public class HouseBuilderApp : Control
    {
        const string HouseBuilderStateGroupName = "HouseBuilderState";
        const string SelectHouseStateName = "SelectHouseState";
        const string AddDetailsStateName = "AddDetailsState";
        const string ConstructionListStateName = "ConstructionListState";

        const string ZoomSliderName = "ZoomSlider";
        const string LayerSliderName = "LayerSlider";

        const string TooltipName = "Tooltip";
        const string TooltipShapeName = "TooltipShape";
        const string ViewportName = "Viewport";
        private Viewport3D m_Viewport;
        private Camera m_Camera;
        private FrameworkElement m_Tooltip;
        private TooltipShape m_TooltipShape;

        private Slider m_ZoomSlider;
        private Slider m_LayerSlider;

        private float m_CameraOrbitY = 0.0f;
        private float m_CameraOrbitX = 0.0f;
        private float m_RotationVelocity = 0.0f;
        private float m_AutoRotationVelocity = 0.0f;
        private Vector3 m_CameraOffset = new Vector3(0.0f, 0.0f, -10.0f);

        private bool m_IsCameraKeyboardEnabled = false;

        private Vector4 m_HouseTintColor = new Vector4(1.0f, 1.0f, 1.0f, 0.0f);
        private Vector4 m_TargetHouseTintColor = new Vector4(1.0f, 1.0f, 1.0f, 0.0f);
        private Vector4 m_SelectedDetailColor = new Vector4(249.0f / 255.0f, 167.0f / 255.0f, 49.0f / 255.0f, 1.0f);

        private HouseViewModel m_House = null;
        private HouseViewModel m_NextHouse = null;
        private DetailViewModel m_SelectedDetail = null;
        private HouseBuilderState m_VisualState = HouseBuilderState.Unknown;

        Quaternion m_TargetDetailAlignment;
        Vector3 m_TargetDetailPosition;

        Quaternion m_DetailAlignment;
        Vector3 m_DetailPosition;

        private double m_ViewportWidth;
        private double m_ViewportHeight;

        private EventHandler m_TooltipAnimationHandler;
        private bool m_AnimatingTooltip;
        private Nullable<Vector3> m_TooltipPosition;
        private Nullable<Vector2> m_TooltipRenderPosition;
        private Nullable<Vector3> m_TooltipDetailCentroid;

        class PlacementInfo
        {
            public Quaternion Orientation;
            public Vector3 Position;
        }

        public HouseBuilderApp()
        {
            MouseLeftButtonDown += new MouseButtonEventHandler(OnClick);
            MouseLeftButtonUp += new MouseButtonEventHandler(OnRelease);
            MouseMove += new MouseEventHandler(MouseMoved);

            KeyDown += new KeyEventHandler(OnKeyDown);
            KeyUp += new KeyEventHandler(OnKeyUp);

            m_TooltipAnimationHandler = new EventHandler(AnimateTooltip);
        }

        void OnRelease(object sender, MouseButtonEventArgs e)
        {
            m_IsDragging = false;
            m_IsMouseDown = false;
            if (House != null && m_SelectedDetail == House.SelectedDetail)
            {
                PlacementInfo info = GetDetailPlacement(e);
                if (info != null)
                {
                    m_TargetDetailAlignment = Quaternion.CreateFromRotationMatrix(Matrix.Identity);
                    m_TargetDetailPosition = Vector3.Zero;

                    Microsoft.Xna.Framework.Matrix xform = Microsoft.Xna.Framework.Matrix.CreateFromQuaternion(info.Orientation);
                    xform.Translation = info.Position;
                    SelectedDetail.Model.WorldTransform = xform;
                }
                SelectedDetail = null;
            }
        }

        void AnimateTooltip(object sender, EventArgs e)
        {
            if (m_TooltipPosition != null)
            {
                if (m_TooltipRenderPosition == null)
                {
                    m_TooltipRenderPosition = new Vector2(m_TooltipPosition.Value.X, m_TooltipPosition.Value.Y);
                }

                m_TooltipRenderPosition = new Vector2(m_TooltipRenderPosition.Value.X + (m_TooltipPosition.Value.X - m_TooltipRenderPosition.Value.X) / 10.0f, m_TooltipRenderPosition.Value.Y + (m_TooltipPosition.Value.Y - m_TooltipRenderPosition.Value.Y) / 10.0f);

                double x = m_TooltipRenderPosition.Value.X;
                double y = m_TooltipRenderPosition.Value.Y;

                if (Math.Abs(m_TooltipPosition.Value.X - x) < 1 && Math.Abs(m_TooltipPosition.Value.Y - y) < 1)
                {
                    System.Windows.Media.CompositionTarget.Rendering -= m_TooltipAnimationHandler;
                    m_AnimatingTooltip = false;
                    x = m_TooltipPosition.Value.X;
                    y = m_TooltipPosition.Value.Y;
                }
                double tipPositionX = x + 8;
                double tipPositionY = y - 16;

                if (m_TooltipDetailCentroid != null)
                {
                    if (x - m_TooltipDetailCentroid.Value.X < 0)
                    {
                        tipPositionX = x - m_Tooltip.ActualWidth;
                    }
                }

                if (tipPositionX + m_Tooltip.ActualWidth > m_ViewportWidth)
                {
                    double offset = (tipPositionX + m_Tooltip.ActualWidth) - m_ViewportWidth;
                    tipPositionX -= offset;
                    x -= offset;
                }
                else if (tipPositionX < 0)
                {
                    double offset = -tipPositionX;
                    tipPositionX += offset;
                    x += offset;
                }

                if (tipPositionY + m_Tooltip.ActualHeight > m_ViewportHeight)
                {
                    double offset = (tipPositionY + m_Tooltip.ActualHeight) - m_ViewportHeight;
                    tipPositionY -= offset;
                    //y -= offset;
                }
                else if (tipPositionY < 0)
                {
                    double offset = -tipPositionY;
                    tipPositionY += offset;
                    //y += offset;
                }

                m_Tooltip.Margin = new Thickness(tipPositionX, tipPositionY, 0, 0);
                m_Tooltip.Visibility = System.Windows.Visibility.Visible;
                if (m_TooltipShape != null)
                {
                    m_TooltipShape.TipPoint = new Point(x - tipPositionX, y - tipPositionY);
                }
            }
        }

        void MouseMoved(object sender, MouseEventArgs e)
        {
            if (m_IsMouseDown && !m_IsDragging)
            {
                m_IsDragging = true;
                if (House != null && House.SelectedDetail != null)
                {
                    SelectedDetail = House.SelectedDetail;
                }
            }

            object focus = FocusManager.GetFocusedElement();
            if (focus is ListBoxItem)
            {
                Focus();
            }
            PlacementInfo info = GetDetailPlacement(e);
            if (info == null)
            {
                return;
            }
            m_TargetDetailAlignment = info.Orientation;
            m_TargetDetailPosition = info.Position;
        }

        private PlacementInfo GetDetailPlacement(MouseEventArgs e)
        {
            if (m_SelectedDetail == null || m_House == null || m_House.Model == null || m_Viewport == null)
            {
                return null;
            }

            Point pt = e.GetPosition(m_Viewport);

            Nullable<Vector3> worldNear = m_Camera.ScreenToWorld(new Vector3((float)pt.X, (float)pt.Y, 0.0f), new Vector2((float)m_Viewport.ActualWidth, (float)m_Viewport.ActualHeight));
            Nullable<Vector3> worldFar = m_Camera.ScreenToWorld(new Vector3((float)pt.X, (float)pt.Y, 1.0f), new Vector2((float)m_Viewport.ActualWidth, (float)m_Viewport.ActualHeight));
            if (worldNear != null && worldFar != null)
            {
                Vector3 dir = (Vector3)worldFar - (Vector3)worldNear;
                dir.Normalize();
                Ray ray = new Ray((Vector3)worldNear, dir);

                A3D.Model.IntersectionInfo info = m_House.Model.Intersect(ray);
                if (info != null)
                {
                    PlacementInfo placementInfo = new PlacementInfo();
                    info.Normal.Normalize();
                    if (info.Normal == Vector3.Up)
                    {
                        Microsoft.Xna.Framework.Matrix xform = Microsoft.Xna.Framework.Matrix.CreateWorld(info.Point, -info.Normal, Vector3.Left);
                        placementInfo.Orientation = Quaternion.CreateFromRotationMatrix(m_SelectedDetail.NormalOrientation * xform);
                        placementInfo.Position = info.Point;
                    }
                    else
                    {
                        Microsoft.Xna.Framework.Matrix xform = Microsoft.Xna.Framework.Matrix.CreateWorld(info.Point, -info.Normal, Vector3.Up);
                        placementInfo.Orientation = Quaternion.CreateFromRotationMatrix(m_SelectedDetail.NormalOrientation * xform);
                        placementInfo.Position = info.Point;
                    }
                    if (float.IsNaN(m_DetailAlignment.X) || float.IsNaN(m_DetailAlignment.Y) || float.IsNaN(m_DetailAlignment.Z) || float.IsNaN(m_DetailAlignment.W))
                    {
                        placementInfo.Orientation = Quaternion.Identity;
                    }

                    return placementInfo;
                }
            }

            return null;
        }

        void OnKeyDown(object sender, KeyEventArgs e)
        {
            Keyboard.SetKeyDown(e.Key, true);
            if (e.Key == Key.Delete || e.Key == Key.Back)
            {
                if (House != null && House.SelectedDetail != null)
                {
                    House.Details.Remove(House.SelectedDetail);
                    House.SelectedDetail = null;
                }
            }
        }

        void OnKeyUp(object sender, KeyEventArgs e)
        {
            Keyboard.SetKeyDown(e.Key, false);
        }

        void OnClick(object sender, MouseButtonEventArgs e)
        {
            m_IsDragging = false;
            m_IsMouseDown = true;
            Focus();
            if (VisualState == HouseBuilderState.AddDetailsState)
            {
                // Trying to place a detail on the model.
                if (m_SelectedDetail != null && PlaceDetailCommand != null)
                {
                    // Don't place it if we haven't even loaded the model yet!
                    if (m_SelectedDetail.Model != null)
                    {
                        DetailViewModel meshInfo = m_SelectedDetail.Clone();
                        PlacementInfo info = GetDetailPlacement(e);
                        if (info == null)
                        {
                            return;
                        }
                        m_TargetDetailAlignment = Quaternion.CreateFromRotationMatrix(Matrix.Identity);
                        m_TargetDetailPosition = Vector3.Zero;

                        Microsoft.Xna.Framework.Matrix xform = Microsoft.Xna.Framework.Matrix.CreateFromQuaternion(info.Orientation);
                        xform.Translation = info.Position;
                        meshInfo.Model.WorldTransform = xform;

                        PlaceDetailCommand.Execute(meshInfo);

                        // Clear the currently selected detail as it's now placed.
                        SelectedDetail = null;
                    }
                }
                // Trying to select a detail.
                else if (m_House != null)
                {
                    float closestDistance = float.MaxValue;
                    DetailViewModel closestHitDetail = null;

                    foreach (DetailViewModel detail in m_House.Details)
                    {
                        if (detail.Model == null)
                        {
                            continue;
                        }
                        Point pt = e.GetPosition(m_Viewport);

                        Nullable<Vector3> worldNear = m_Camera.ScreenToWorld(new Vector3((float)pt.X, (float)pt.Y, 0.0f), new Vector2((float)m_Viewport.ActualWidth, (float)m_Viewport.ActualHeight));
                        Nullable<Vector3> worldFar = m_Camera.ScreenToWorld(new Vector3((float)pt.X, (float)pt.Y, 1.0f), new Vector2((float)m_Viewport.ActualWidth, (float)m_Viewport.ActualHeight));
                        if (worldNear != null && worldFar != null)
                        {
                            Vector3 dir = (Vector3)worldFar - (Vector3)worldNear;
                            dir.Normalize();
                            Ray ray = new Ray((Vector3)worldNear, dir);

                            A3D.Model.IntersectionInfo info = detail.Model.Intersect(ray);
                            if (info != null)
                            {
                                float d = (info.Point - (Vector3)worldNear).LengthSquared();
                                if (d < closestDistance)
                                {
                                    closestDistance = d;
                                    closestHitDetail = detail;
                                }
                            }
                        }
                    }

                    if (closestHitDetail != null)
                    {
                        House.SelectedDetail = closestHitDetail;
                    }
                    else
                    {
                        House.SelectedDetail = null;
                    }
                }
            }
        }

        public override void OnApplyTemplate()
        {
            m_Viewport = GetTemplateChild(ViewportName) as Viewport3D;
            if (m_Viewport != null)
            {
                m_Viewport.SizeChanged += new SizeChangedEventHandler(OnViewportSizeChanged);
                m_Viewport.DrawingSurface.Draw += new System.EventHandler<DrawEventArgs>(OnViewportDraw);
            }

            m_Tooltip = GetTemplateChild(TooltipName) as FrameworkElement;
            m_TooltipShape = GetTemplateChild(TooltipShapeName) as TooltipShape;

            if (m_Tooltip != null)
            {
                if (!DesignerProperties.IsInDesignTool)
                {
                    m_Tooltip.Visibility = System.Windows.Visibility.Collapsed;
                }
            }

            m_ZoomSlider = GetTemplateChild(ZoomSliderName) as Slider;
            m_LayerSlider = GetTemplateChild(LayerSliderName) as Slider;
            if (m_ZoomSlider != null)
            {
                m_ZoomSlider.ValueChanged += new RoutedPropertyChangedEventHandler<double>(OnZoomSliderChanged);
            }
            if (m_LayerSlider != null)
            {
                m_LayerSlider.ValueChanged += new RoutedPropertyChangedEventHandler<double>(OnLayerSliderChanged);
            }

            if (m_Camera == null)
            {
                m_Camera = new Camera(1.0f);
                m_CameraOrbitX += MathHelper.ToRadians(15);
                MathHelper.Clamp(m_CameraOrbitX, MathHelper.ToRadians(-80), MathHelper.ToRadians(80));
                m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(m_CameraOrbitY, m_CameraOrbitX, 0);
            }

            UpdateAspectRatio();

            UpdateVisualState(false);

            base.OnApplyTemplate();
        }

        float m_MinZoomLevel = -40;
        float m_MaxZoomLevel = -10;

        private void ConstrainZoomLevel()
        {
            m_Camera.Position = new Vector3(m_Camera.Position.X, m_Camera.Position.Y, Math.Max(m_MinZoomLevel, Math.Min(m_MaxZoomLevel, m_Camera.Position.Z)));

            Deployment.Current.Dispatcher.BeginInvoke(delegate()
            {
                if (m_ZoomSlider != null)
                {
                    m_ZoomSlider.Value = (m_Camera.Position.Z - m_MinZoomLevel) / (m_MaxZoomLevel - m_MinZoomLevel);
                }
            });
        }

        private float m_InteriorDisplayLevel = 0.0f;

        void OnLayerSliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            m_InteriorDisplayLevel = (float)e.NewValue;
            
        }

        void OnZoomSliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            m_Camera.Position = new Vector3(m_Camera.Position.X, m_Camera.Position.Y, Math.Max(m_MinZoomLevel, Math.Min(m_MaxZoomLevel, (float)(m_MinZoomLevel + (e.NewValue * (m_MaxZoomLevel - m_MinZoomLevel))))));
            ConstrainZoomLevel();
        }

        void OnViewportDraw(object sender, DrawEventArgs e)
        {
            #region Update Camera
            m_RotationVelocity += (m_AutoRotationVelocity - m_RotationVelocity) * (float)MathHelper.Min(1.0f, (float)e.DeltaTime.TotalSeconds*5);

            m_CameraOrbitY -= Microsoft.Xna.Framework.MathHelper.ToRadians(m_RotationVelocity * (float)e.DeltaTime.TotalSeconds*50);
            m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(m_CameraOrbitY, m_CameraOrbitX, 0);

            if (m_IsCameraKeyboardEnabled)
            {
                if (Keyboard.IsKeyDown(Key.Up))
                {
                    m_CameraOffset = m_Camera.Position += new Vector3(0.0f, 0.0f, 1.0f);
                }

                if (Keyboard.IsKeyDown(Key.Down))
                {
                    m_CameraOffset = m_Camera.Position += new Vector3(0.0f, 0.0f, -1.0f);
                }

                ConstrainZoomLevel();

                // Orbit
                if (Keyboard.IsKeyDown(Key.Right))
                {
                    m_CameraOrbitY += Microsoft.Xna.Framework.MathHelper.ToRadians(2);
                    m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(m_CameraOrbitY, m_CameraOrbitX, 0);
                }

                if (Keyboard.IsKeyDown(Key.Left))
                {
                    m_CameraOrbitY -= Microsoft.Xna.Framework.MathHelper.ToRadians(2);
                    m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(m_CameraOrbitY, m_CameraOrbitX, 0);
                }

                if (Keyboard.IsKeyDown(Key.PageDown))
                {
                    m_CameraOrbitX += MathHelper.ToRadians(2);
                    MathHelper.Clamp(m_CameraOrbitX, MathHelper.ToRadians(-80), MathHelper.ToRadians(80));
                    m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(m_CameraOrbitY, m_CameraOrbitX, 0);
                }

                if (Keyboard.IsKeyDown(Key.PageUp))
                {
                    m_CameraOrbitX -= MathHelper.ToRadians(2);
                    m_CameraOrbitX = MathHelper.Clamp(m_CameraOrbitX, MathHelper.ToRadians(-80), MathHelper.ToRadians(80));
                    m_Camera.OrbitRotation = Microsoft.Xna.Framework.Matrix.CreateFromYawPitchRoll(m_CameraOrbitY, m_CameraOrbitX, 0);
                }
            }
            else if (m_House != null)
            {
                m_CameraOffset += (m_House.CameraOffset - m_CameraOffset) * (float)MathHelper.Min(1.0f, (float)e.DeltaTime.TotalSeconds);

                m_Camera.Position = m_CameraOffset;
                m_Camera.TargetPosition = new Vector3(m_Camera.TargetPosition.X, m_CameraOffset.Y / 2.0f, m_Camera.TargetPosition.Z);
            }
            #endregion

            GraphicsDevice device = GraphicsDeviceManager.Current.GraphicsDevice;
            device.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Microsoft.Xna.Framework.Color.Transparent, 1.0f, 0);

            device.BlendState = BlendState.Opaque;

            if (m_House != null && m_House.Model != null)
            {
                m_HouseTintColor += (m_TargetHouseTintColor - m_HouseTintColor) * MathHelper.Min(1.0f, (float)e.DeltaTime.TotalSeconds * 10);
                if (System.Math.Abs(m_HouseTintColor.W) < 0.01 && m_NextHouse != null && m_NextHouse.Model != null)
                {
                    m_HouseTintColor.W = 0;
                    m_House = m_NextHouse;
                    m_TargetHouseTintColor.W = 1.0f;
                    m_NextHouse = null;
                }

                if (m_House.Interior != null && m_House.Interior.Model != null && m_InteriorDisplayLevel != 0.0f)
                {
                    m_House.Model.Tint = new Vector4(m_HouseTintColor.X, m_HouseTintColor.Y, m_HouseTintColor.Z, 1.0f - m_InteriorDisplayLevel);
                    m_House.Interior.Model.Tint = new Vector4(m_HouseTintColor.X, m_HouseTintColor.Y, m_HouseTintColor.Z, m_InteriorDisplayLevel);
                    m_House.Interior.Model.Draw(device, e.TotalTime, m_Camera);

                    device.BlendState = BlendState.AlphaBlend;
                }
                else
                {
                    m_House.Model.Tint = m_HouseTintColor;
                }

                

                m_House.Model.Draw(device, e.TotalTime, m_Camera);

                if (m_House.RenderDetails != null)
                {
                    foreach (DetailViewModel detail in m_House.RenderDetails)
                    {
                        if (detail.Model == null || m_SelectedDetail == detail)
                        {
                            continue;
                        }

                        Vector4 tintColor = m_House.SelectedDetail == detail ? new Vector4(1) : detail.Model.Tint;
                        if (detail is DoorViewModel || (detail is WindowViewModel && ((WindowViewModel)detail).Name == "Shutter"))
                        {
                            tintColor = m_HouseAccentColor;
                        }

                        if (m_House.SelectedDetail == detail)
                        {
                            float v = (float)e.TotalTime.TotalSeconds % 2;
                            if (v > 1)
                            {
                                v = 1-(v - 1);
                            }
                            detail.Model.Tint = Vector4.Lerp(tintColor, m_SelectedDetailColor, v);
                        }
                        else
                        {
                            detail.Model.Tint = tintColor;// new Vector4(detail.Model.Tint.X, detail.Model.Tint.Y, detail.Model.Tint.Z, m_House.Model.Tint.W);
                        }
                        detail.Model.Draw(device, e.TotalTime, m_Camera);
                    }
                }

                bool haveTooltipInterest = false;
                if (m_House.SelectedDetailTooltipNodes != null)
                {
                    float closestDistance = float.MaxValue;
                    Node closestNode = null;
                    foreach (Node node in m_House.SelectedDetailTooltipNodes)
                    {
                        Matrix worldTransform = m_House.SelectedDetail.Model.GetWorldTransform(node);
                        float camDistance = (worldTransform.Translation - m_Camera.InverseViewTransform.Translation).LengthSquared();
                        if (camDistance < closestDistance)
                        {
                            closestDistance = camDistance;
                            closestNode = node;
                        }
                    }
                    if (closestNode != null && m_Tooltip != null)
                    {
                        Matrix worldTransform = m_House.SelectedDetail.Model.GetWorldTransform(closestNode);
                        m_TooltipPosition = m_Camera.WorldToScreen(worldTransform.Translation, new Vector2((float)m_ViewportWidth, (float)m_ViewportHeight));
                        m_TooltipDetailCentroid = m_Camera.WorldToScreen(m_House.SelectedDetail.Model.WorldTransform.Translation, new Vector2((float)m_ViewportWidth, (float)m_ViewportHeight));

                        if (m_TooltipPosition != null)
                        {
                            haveTooltipInterest = true;


                            Deployment.Current.Dispatcher.BeginInvoke(delegate()
                            {
                                if (!m_AnimatingTooltip)
                                {
                                    System.Windows.Media.CompositionTarget.Rendering += m_TooltipAnimationHandler;
                                    m_AnimatingTooltip = true;
                                }
                            });
                        }
                    }
                }
                if (!haveTooltipInterest)
                {
                    Deployment.Current.Dispatcher.BeginInvoke(delegate()
                    {
                        if (m_AnimatingTooltip)
                        {
                            System.Windows.Media.CompositionTarget.Rendering -= m_TooltipAnimationHandler;
                            m_AnimatingTooltip = false;
                        }

                        m_Tooltip.Visibility = System.Windows.Visibility.Collapsed;
                    });
                }

                // Interpolate detail position and draw.
                if (m_SelectedDetail != null && m_SelectedDetail.Model != null)
                {
                    m_DetailAlignment = Quaternion.Slerp(m_DetailAlignment, m_TargetDetailAlignment, (float)MathHelper.Min(1.0f, (float)e.DeltaTime.TotalSeconds * 10));
                    m_DetailPosition += (m_TargetDetailPosition - m_DetailPosition) * (float)MathHelper.Min(1.0f, (float)e.DeltaTime.TotalSeconds * 10);

                    if (float.IsNaN(m_DetailAlignment.X) || float.IsNaN(m_DetailAlignment.Y) || float.IsNaN(m_DetailAlignment.Z) || float.IsNaN(m_DetailAlignment.W))
                    {
                        m_DetailAlignment = Quaternion.Identity;
                    }
                    Microsoft.Xna.Framework.Matrix xform = Microsoft.Xna.Framework.Matrix.CreateFromQuaternion(m_DetailAlignment);
                    xform.Translation = m_DetailPosition;

                    m_SelectedDetail.Model.WorldTransform = xform;
                    if (m_VisualState == HouseBuilderState.AddDetailsState)
                    {
                        m_SelectedDetail.Model.Tint = new Vector4(m_SelectedDetail.Model.Tint.X, m_SelectedDetail.Model.Tint.Y, m_SelectedDetail.Model.Tint.Z, m_House.Model.Tint.W);
                        //m_SelectedDetail.Model.Tint = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
                        m_SelectedDetail.Model.Draw(device, e.TotalTime, m_Camera);
                    }
                }
            }

            e.InvalidateSurface();
        }

        void OnViewportSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateAspectRatio();
        }

        private void UpdateAspectRatio()
        {
            if (m_Viewport != null)
            {
                m_ViewportWidth = m_Viewport.ActualWidth;
                m_ViewportHeight = m_Viewport.ActualHeight;

                if (m_Camera != null )
                {
                    m_Camera.AspectRatio = (float)(m_Viewport.ActualWidth / m_Viewport.ActualHeight);
                }
            }
        }

        #region DependencyProperties

        private Vector4 m_HouseAccentColor =  new Vector4(1);

        public System.Windows.Media.SolidColorBrush HouseAccentColor
        {
            get { return (System.Windows.Media.SolidColorBrush)GetValue(HouseAccentColorProperty); }
            set { SetValue(HouseAccentColorProperty, value); }
        }

        public static readonly DependencyProperty HouseAccentColorProperty = DependencyProperty.Register("HouseAccentColor", typeof(System.Windows.Media.SolidColorBrush), typeof(HouseBuilderApp), new PropertyMetadata(new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White), delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as HouseBuilderApp).OnHouseAccentColorChanged((System.Windows.Media.SolidColorBrush)e.OldValue, (System.Windows.Media.SolidColorBrush)e.NewValue); }));

        private void OnHouseAccentColorChanged(System.Windows.Media.SolidColorBrush oldValue, System.Windows.Media.SolidColorBrush newValue)
        {
            m_HouseAccentColor = new Vector4(1);
            if (newValue != null)
            {
                float mod = 1.0f; // was 5
                m_HouseAccentColor = new Vector4(Math.Min(1.0f, newValue.Color.R / 255.0f * mod), 
                    Math.Min(1.0f, newValue.Color.G / 255.0f * mod), Math.Min(1.0f, newValue.Color.B / 255.0f * mod), 1.0f);
            }
        }

        public float AutoRotationVelocity
        {
            get { return (float)GetValue(AutoRotationVelocityProperty); }
            set { SetValue(AutoRotationVelocityProperty, value); }
        }

        public static readonly DependencyProperty AutoRotationVelocityProperty = DependencyProperty.Register("AutoRotationVelocity", typeof(float), typeof(HouseBuilderApp), new PropertyMetadata(0.0f, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as HouseBuilderApp).OnAutoRotationVelocityChanged((float)e.OldValue, (float)e.NewValue); }));

        private void OnAutoRotationVelocityChanged(float oldValue, float newValue)
        {
            // Store the value in a non dependency property in order to avoid ui thread access issues from the 3d rendering thread.
            m_AutoRotationVelocity = newValue;
        }



        public bool IsCameraKeyboardEnabled
        {
            get { return (bool)GetValue(IsCameraKeyboardEnabledProperty); }
            set { SetValue(IsCameraKeyboardEnabledProperty, value); }
        }

        public static readonly DependencyProperty IsCameraKeyboardEnabledProperty = DependencyProperty.Register("IsCameraKeyboardEnabled", typeof(bool), typeof(HouseBuilderApp), new PropertyMetadata(false, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as HouseBuilderApp).OnIsCameraKeyboardEnabledChanged((bool)e.OldValue, (bool)e.NewValue); }));

        private void OnIsCameraKeyboardEnabledChanged(bool oldValue, bool newValue)
        {
            // Store the value in a non dependency property in order to avoid ui thread access issues from the 3d rendering thread.
            m_IsCameraKeyboardEnabled = newValue;
        }

        public HouseViewModel House
        {
            get { return (HouseViewModel)GetValue(HouseProperty); }
            set { SetValue(HouseProperty, value); }
        }

        public static readonly DependencyProperty HouseProperty = DependencyProperty.Register("House", typeof(HouseViewModel), typeof(HouseBuilderApp), new PropertyMetadata(null, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as HouseBuilderApp).OnHouseChanged((HouseViewModel)e.OldValue, (HouseViewModel)e.NewValue); }));

        private void OnHouseChanged(HouseViewModel oldValue, HouseViewModel newValue)
        {
            // Store the value in a non dependency property in order to avoid ui thread access issues from the 3d rendering thread.
            if (m_House == null)
            {
                m_TargetHouseTintColor.W = 1.0f;
                m_House = newValue;
            }
            else
            {
                m_TargetHouseTintColor.W = 0.0f;
                m_NextHouse = newValue;
            }
        }

        public HouseBuilderState VisualState
        {
            get { return (HouseBuilderState)GetValue(VisualStateProperty); }
            set { SetValue(VisualStateProperty, value); }
        }

        public static readonly DependencyProperty VisualStateProperty = DependencyProperty.Register("VisualState", typeof(HouseBuilderState), typeof(HouseBuilderApp), new PropertyMetadata(HouseBuilderState.SelectHouseState, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as HouseBuilderApp).OnVisualStateChanged((HouseBuilderState)e.OldValue, (HouseBuilderState)e.NewValue); }));

        private void OnVisualStateChanged(HouseBuilderState oldValue, HouseBuilderState newValue)
        {
            UpdateVisualState(true);
        }

        private void UpdateVisualState(bool p)
        {
            m_VisualState = VisualState;
            if (!DesignerProperties.IsInDesignTool)
            {
                VisualStateManager.GoToState(this, VisualState.ToString(), p);
            }
            if (m_VisualState != HouseBuilderState.AddDetailsState)
            {
                SelectedDetail = null;
                if (House != null)
                {
                    House.SelectedDetail = null;
                }
            }
        }



        public ICommand PlaceDetailCommand
        {
            get { return (ICommand)GetValue(PlaceDetailCommandProperty); }
            set { SetValue(PlaceDetailCommandProperty, value); }
        }

        public static readonly DependencyProperty PlaceDetailCommandProperty = DependencyProperty.Register("PlaceDetailCommand", typeof(ICommand), typeof(HouseBuilderApp), new PropertyMetadata(null));



        public DetailViewModel SelectedDetail
        {
            get { return (DetailViewModel)GetValue(SelectedDetailProperty); }
            set { SetValue(SelectedDetailProperty, value); }
        }

        public static readonly DependencyProperty SelectedDetailProperty = DependencyProperty.Register("SelectedDetail", typeof(DetailViewModel), typeof(HouseBuilderApp), new PropertyMetadata(null, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as HouseBuilderApp).OnSelectedDetailChanged((DetailViewModel)e.OldValue, (DetailViewModel)e.NewValue); }));

        private void OnSelectedDetailChanged(DetailViewModel oldValue, DetailViewModel newValue)
        {
            m_SelectedDetail = newValue;

            if (newValue != null && newValue.Model != null)
            {
                m_DetailAlignment = Quaternion.CreateFromRotationMatrix(newValue.Model.WorldTransform);
                m_DetailPosition = newValue.Model.WorldTransform.Translation;   
            }
            if (m_SelectedDetail != null && m_House != null && m_House.SelectedDetail != m_SelectedDetail)
            {
                m_House.SelectedDetail = null;
            }
        }


        #endregion

        public bool m_IsMouseDown { get; set; }

        public bool m_IsDragging { get; set; }
    }
}
