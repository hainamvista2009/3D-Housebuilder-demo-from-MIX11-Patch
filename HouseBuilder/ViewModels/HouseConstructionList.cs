using System.Collections.Generic;
using HouseBuilder.ViewModels.DetailViewModels;
using System.ComponentModel;
namespace HouseBuilder.ViewModels
{
    public class HouseConstructionList : ViewModel
    {
        private Main m_MainViewModel;
        private System.EventHandler m_ItemPriceChangedHandler;


        public HouseConstructionList(Main main)
        {
            m_MainViewModel = main;

            m_ItemPriceChangedHandler = new System.EventHandler(OnItemPriceChanged);

            Quantities = new List<int>
            {
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                8,
                9,
                10,
                20,
                30
            };

            DoorMaterialTypes = new List<MaterialTypeViewModel>
            {
                new MaterialTypeViewModel
                {
                     Name = "Natural Wood",
                     Cost = 100
                },
                new MaterialTypeViewModel
                {
                     Name = "Energy Efficient",
                     Cost = 150
                },
                new MaterialTypeViewModel
                {
                     Name = "Steel",
                     Cost = 200
                },
                new MaterialTypeViewModel
                {
                     Name = "Glass and Aluminum",
                     Cost = 250
                }
            };

            WindowMaterialTypes = new List<MaterialTypeViewModel>
            {
                new MaterialTypeViewModel
                {
                     Name = "Aluminum",
                     Cost = 250
                },
                new MaterialTypeViewModel
                {
                     Name = "Double Paned",
                     Cost = 300
                },
                new MaterialTypeViewModel
                {
                     Name = "Fiberglass",
                     Cost = 150
                },
                new MaterialTypeViewModel
                {
                     Name = "Wood",
                     Cost = 200
                },
                new MaterialTypeViewModel
                {
                     Name = "Fibrex",
                     Cost = 250
                }
            };

            #region Sample Data for Blend
            if (DesignerProperties.IsInDesignTool)
            {

                ItemList = new List<IConstructionListItem>
                {
                    new DoorViewModel(new System.Uri("http://archetype-inc.com/", System.UriKind.Absolute), "Door")
                    {
                        Cost = 50,
                        ListIndex = 1,
                        MaterialType= DoorMaterialTypes[0]
                    },
                    new LightViewModel(new System.Uri("http://archetype-inc.com/", System.UriKind.Absolute), "Light")
                    {
                        Wattage = new WattageViewModel{ Watts=90 },
                        Cost = 30,
                        ListIndex = 2
                    },
                    new WindowViewModel(new System.Uri("http://archetype-inc.com/", System.UriKind.Absolute), "Window")
                    {
                        Cost = 20,
                        ListIndex = 3
                    },
                    new DetailViewModel(new System.Uri("http://archetype-inc.com/", System.UriKind.Absolute), "Other")
                    {
                        Cost = 20,
                        ListIndex = 4
                    }
                };
            } 
            #endregion
        }

        private IList<MaterialTypeViewModel> m_WindowMaterialTypes;
        public IList<MaterialTypeViewModel> WindowMaterialTypes
        {
            get
            {
                return m_WindowMaterialTypes;
            }
            set
            {
                if (m_WindowMaterialTypes == value)
                {
                    return;
                }
                m_WindowMaterialTypes = value;
                NotifyPropertyChanged("WindowMaterialTypes");
            }
        }

        private IList<MaterialTypeViewModel> m_DoorMaterialTypes;
        public IList<MaterialTypeViewModel> DoorMaterialTypes
        {
            get
            {
                return m_DoorMaterialTypes;
            }
            set
            {
                if (m_DoorMaterialTypes == value)
                {
                    return;
                }
                m_DoorMaterialTypes = value;
                NotifyPropertyChanged("DoorMaterialTypes");
            }
        }

        private IList<int> m_Quantities;
        public IList<int> Quantities
        {
            get
            {
                return m_Quantities;
            }
            set
            {
                if (m_Quantities == value)
                {
                    return;
                }
                m_Quantities = value;
                NotifyPropertyChanged("Quantities");
            }
        }

        private IList<IConstructionListItem> m_ItemList;
        public IList<IConstructionListItem> ItemList
        {
            get
            {
                return m_ItemList;
            }
            set
            {
                if (m_ItemList == value)
                {
                    return;
                }
                m_ItemList = value;
                NotifyPropertyChanged("ItemList");
            }
        }

        public void BuildList()
        {
            if (DesignerProperties.IsInDesignTool)
            {
                return;
            }
            #region Cleanup Handler References
            if (ItemList != null)
            {
                foreach (IConstructionListItem item in ItemList)
                {
                    item.PriceChanged -= m_ItemPriceChangedHandler;
                }
            }

            #endregion

            List<IConstructionListItem> list = new List<IConstructionListItem>();

            int index = 1;

            if (m_MainViewModel.Selector != null && m_MainViewModel.Selector.SelectedHouse != null)
            {
                HouseViewModel house = m_MainViewModel.Selector.SelectedHouse;
                if (house.BaseItemList != null)
                {
                    foreach (IConstructionListItem item in house.BaseItemList)
                    {
                        item.ListIndex = index++;
                        list.Add(item);
                        item.PriceChanged += m_ItemPriceChangedHandler;
                    }
                }

                if (house.Details != null)
                {
                    foreach (DetailViewModel detail in house.Details)
                    {
                        detail.ListIndex = index++;
                        list.Add(detail);
                        detail.PriceChanged += m_ItemPriceChangedHandler;
                    }
                }
            }
            ItemList = list;

            UpdateTotal();
        }

        void OnItemPriceChanged(object sender, System.EventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            double total = 0;
            if (ItemList != null)
            {
                foreach (IConstructionListItem item in ItemList)
                {
                    total += item.Total;
                }
            }

            SubTotal = total;
            Total = SubTotal - Discount; 
        }



        private double m_Discount;
        public double Discount
        {
            get
            {
                return m_Discount;
            }
            set
            {
                if (m_Discount == value)
                {
                    return;
                }
                m_Discount = value;
                UpdateTotal();
                NotifyPropertyChanged("Discount");
            }
        }



        private double m_SubTotal;
        public double SubTotal
        {
            get
            {
                return m_SubTotal;
            }
            set
            {
                if (m_SubTotal == value)
                {
                    return;
                }
                m_SubTotal = value;
                NotifyPropertyChanged("SubTotal");
            }
        }

        private double m_Total;
        public double Total
        {
            get
            {
                return m_Total;
            }
            set
            {
                if (m_Total == value)
                {
                    return;
                }
                m_Total = value;
                NotifyPropertyChanged("Total");
            }
        }

    }
}
