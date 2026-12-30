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
using System.Collections;

namespace HouseBuilder.Controls
{
    [TemplatePart(Name = CurrentSelectionName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = NextSelectionName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = NextAnimationName, Type = typeof(Storyboard))]
    [TemplatePart(Name = PreviousAnimationName, Type = typeof(Storyboard))]
    [TemplatePart(Name = NextButtonName, Type = typeof(Button))]
    [TemplatePart(Name = PreviousButtonName, Type = typeof(Button))]
    public class IterativeSelector : Control
    {
        const string CurrentSelectionName = "CurrentSelection";
        const string NextSelectionName = "NextSelection";
        const string NextAnimationName = "NextStoryboard";
        const string PreviousAnimationName = "PreviousStoryboard";
        const string NextButtonName = "NextButton";
        const string PreviousButtonName = "PreviousButton";

        private FrameworkElement m_CurrentSelection;
        private FrameworkElement m_NextSelection;
        private Storyboard m_NextStoryboard;
        private Storyboard m_PreviousStoryboard;

        private Button m_NextButton;
        private Button m_PreviousButton;

        private object m_DelayedSelection;
        private object m_LastSelection;

        private class EmptyDataContext
        {
            public override string ToString()
            {
                return "";
            }
        };

        public override void OnApplyTemplate()
        {
            m_CurrentSelection = GetTemplateChild(CurrentSelectionName) as FrameworkElement;
            m_NextSelection = GetTemplateChild(NextSelectionName) as FrameworkElement;
            m_NextStoryboard = GetTemplateChild(NextAnimationName) as Storyboard;
            m_PreviousStoryboard = GetTemplateChild(PreviousAnimationName) as Storyboard;

            m_NextButton = GetTemplateChild(NextButtonName) as Button;
            m_PreviousButton = GetTemplateChild(PreviousButtonName) as Button;

            if (m_CurrentSelection == null)
            {
                m_CurrentSelection.DataContext = new EmptyDataContext();
            }

            if (m_NextSelection == null)
            {
                m_NextSelection.DataContext = new EmptyDataContext();
            }

            if (m_NextButton != null)
            {
                m_NextButton.Click += new RoutedEventHandler(OnClickNext);
            }
            if (m_PreviousButton != null)
            {
                m_PreviousButton.Click += new RoutedEventHandler(OnClickPrevious);
            }

            if (m_PreviousStoryboard != null)
            {
                m_PreviousStoryboard.Completed += new EventHandler(OnStoryboardCompleted);
            }

            if (m_NextStoryboard != null)
            {
                m_NextStoryboard.Completed += new EventHandler(OnStoryboardCompleted);
            }

            SelectItem(SelectedItem);

            base.OnApplyTemplate();
        }

        void OnStoryboardCompleted(object sender, EventArgs e)
        {
            ((Storyboard)sender).Stop();
            m_CurrentSelection.DataContext = m_DelayedSelection;
            m_LastSelection = m_DelayedSelection;
            m_DelayedSelection = null;
        }

        void OnClickPrevious(object sender, RoutedEventArgs e)
        {
            if (Items == null || Items.Count == 0)
            {
                return;
            }

            int index = Items.IndexOf(SelectedItem);
            if (index == -1)
            {
                index = 0;
            }
            else
            {
                index--;
            }
            if (index < 0)
            {
                index += Items.Count;
            }

            SelectItem(Items[index], -1);
        }

        void OnClickNext(object sender, RoutedEventArgs e)
        {
            if (Items == null || Items.Count == 0)
            {
                return;
            }

            int index = Items.IndexOf(SelectedItem);
            if (index == -1)
            {
                index = 0;
            }
            else
            {
                index++;
            }
            if (index >= Items.Count)
            {
                index -= Items.Count;
            }

            SelectItem(Items[index], 1);
        }

        private void SelectItem(object item)
        {
            SelectItem(item, 0);
        }

        private void SelectItem(object item, int forceDirection)
        {
            SelectedItem = m_DelayedSelection = item;

            if (m_NextSelection == null || m_CurrentSelection == null || item == null)
            {
                if (m_CurrentSelection != null)
                {
                    m_CurrentSelection.DataContext = new EmptyDataContext();
                }
                return;
            }

            if (m_NextStoryboard == null || m_PreviousStoryboard == null)
            {
                m_CurrentSelection.DataContext = item;
                m_LastSelection = item;
                return;
            }

            m_NextSelection.DataContext = item;
            int indexCurrent = Items.IndexOf(m_LastSelection);
            int indexDelayed = Items.IndexOf(m_DelayedSelection);

            if (forceDirection == 1)
            {
                m_NextStoryboard.Begin();
            }
            else if (forceDirection == -1)
            {
                m_PreviousStoryboard.Begin();
            }
            else if (indexCurrent > indexDelayed)
            {
                m_PreviousStoryboard.Begin();
            }
            else
            {
                m_NextStoryboard.Begin();
            }
        }

        public object SelectedItem
        {
            get { return (object)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(IterativeSelector), new PropertyMetadata(null, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as IterativeSelector).OnSelectedItemChanged((object)e.OldValue, (object)e.NewValue); }));

        private void OnSelectedItemChanged(object oldValue, object newValue)
        {
            if (m_DelayedSelection == newValue)
            {
                return;
            }
            SelectItem(newValue);
        }


        public IList Items
        {
            get { return (IList)GetValue(ItemsProperty); }
            set { SetValue(ItemsProperty, value); }
        }

        public static readonly DependencyProperty ItemsProperty = DependencyProperty.Register("Items", typeof(IList), typeof(IterativeSelector), new PropertyMetadata(null, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as IterativeSelector).OnItemsChanged((IList)e.OldValue, (IList)e.NewValue); }));

        private void OnItemsChanged(IList oldValue, IList newValue)
        {
            SelectItem(SelectedItem);
        }

    }
}
