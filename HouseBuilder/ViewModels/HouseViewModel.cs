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
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using A3D;

namespace HouseBuilder.ViewModels
{
    public class HouseViewModel : MeshViewModel
    {
        public Vector3 CameraOffset { get; set; }

        public HouseViewModel(Uri uri, string name) : base(uri, name)
        {
            Details = new ObservableCollection<DetailViewModel>();
            Details.CollectionChanged += new System.Collections.Specialized.NotifyCollectionChangedEventHandler(OnDetailsCollectionChanged);
        }

        void OnDetailsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RenderDetails = new DetailViewModel[Details.Count];
            for (int i = 0; i < Details.Count; i++)
            {
                RenderDetails[i] = Details[i];
            }
        }

        private MeshViewModel m_Interior;
        public MeshViewModel Interior
        {
            get
            {
                return m_Interior;
            }
            set
            {
                if (m_Interior == value)
                {
                    return;
                }
                m_Interior = value;
                NotifyPropertyChanged("Interior");
            }
        }

        public DetailViewModel[] RenderDetails;

        public ObservableCollection<DetailViewModel> Details
        {
            get;
            private set;
        }

        private List<Node> m_SelectedDetailTooltipNodes;
        public List<Node> SelectedDetailTooltipNodes
        {
            get
            {
                return m_SelectedDetailTooltipNodes;
            }
            set
            {
                if (m_SelectedDetailTooltipNodes == value)
                {
                    return;
                }
                m_SelectedDetailTooltipNodes = value;
                NotifyPropertyChanged("SelectedDetailTooltipNodes");
            }
        }

        private DetailViewModel m_SelectedDetail;
        public DetailViewModel SelectedDetail
        {
            get
            {
                return m_SelectedDetail;
            }
            set
            {
                if (m_SelectedDetail != null)
                {
                    m_SelectedDetail.Model.Tint = new Vector4(1.0f, 1.0f, 1.0f, m_SelectedDetail.Model.Tint.W);
                }
                m_SelectedDetail = value;
                if (m_SelectedDetail != null)
                {
                    //m_SelectedDetail.Model.Tint = new Vector4(1.0f, 0.2f, 0.2f, m_SelectedDetail.Model.Tint.W);
                    int i = 0;
                    List<Node> tooltipNodes = new List<Node>();
                    while (true)
                    {
                        Node node = SelectedDetail.Model.GetNode("tooltip" + i);
                        if (node == null)
                        {
                            break;
                        }
                        tooltipNodes.Add(node);
                        i++;
                    }

                    SelectedDetailTooltipNodes = tooltipNodes;
                }
                else
                {
                    SelectedDetailTooltipNodes = null;
                }

                Deployment.Current.Dispatcher.BeginInvoke(delegate()
                {
                    NotifyPropertyChanged("SelectedDetail");
                });
            }
        }

        private string m_Description;
        public string Description
        {
            get
            {
                return m_Description;
            }
            set
            {
                if (m_Description == value)
                {
                    return;
                }
                m_Description = value;
                NotifyPropertyChanged("Description");
            }
        }

        private IList<IConstructionListItem> m_BaseItemList;
        public IList<IConstructionListItem> BaseItemList
        {
            get
            {
                return m_BaseItemList;
            }
            set
            {
                if (m_BaseItemList == value)
                {
                    return;
                }
                m_BaseItemList = value;
                if (value != null)
                {
                    double price = 0;
                    foreach (IConstructionListItem item in value)
                    {
                        price += item.Cost;
                    }
                    BasePrice = price;
                }
                NotifyPropertyChanged("BaseItemList");
            }
        }



        private double m_BasePrice;
        public double BasePrice
        {
            get
            {
                return m_BasePrice;
            }
            set
            {
                if (m_BasePrice == value)
                {
                    return;
                }
                m_BasePrice = value;
                NotifyPropertyChanged("BasePrice");
            }
        }

    }
}
