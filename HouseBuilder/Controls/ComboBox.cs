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
using System.Collections.Generic;

namespace HouseBuilder.Controls
{
    public class ComboBox : System.Windows.Controls.ComboBox
    {
        public ComboBox()
        {
            SelectionChanged += new SelectionChangedEventHandler(ComboBox_SelectionChanged);
        }

        void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Selection = SelectedItem;
        }

        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);

            if (ItemsSource != null)
            {
                SelectedItem = Selection;
            }
            
        }


        public object Selection
        {
            get { return (object)GetValue(SelectionProperty); }
            set { SetValue(SelectionProperty, value); }
        }

        public static readonly DependencyProperty SelectionProperty = DependencyProperty.Register("Selection", typeof(object), typeof(ComboBox), new PropertyMetadata(null, delegate(DependencyObject d, DependencyPropertyChangedEventArgs e) { (d as ComboBox).OnSelectionChanged((object)e.OldValue, (object)e.NewValue); }));

        private void OnSelectionChanged(object oldValue, object newValue)
        {
            SelectedItem = Selection;
        }

        
    }
}
