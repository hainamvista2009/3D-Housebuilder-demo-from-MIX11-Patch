using System.Collections.Generic;
using System.Collections.ObjectModel;
using System;
using Microsoft.Xna.Framework;
namespace HouseBuilder.ViewModels
{
    public class HouseSelector : ViewModel
    {
        private Main m_MainViewModel;

        public HouseSelector(Main main)
        {
            m_MainViewModel = main;

            Houses = new ObservableCollection<HouseViewModel>
            {
                new HouseViewModel(new Uri("house/ColladaHouse.dae", UriKind.Relative), "Basic House")
                {
                    CameraOffset = new Vector3( 0.0f, 0.0f, -18.0f),

                    Description = "A basic house",

                    BaseItemList = new List<IConstructionListItem>
                    {
                        
                        new HouseConstructionItem
                        {
                            Name = "Base House Price",
                            Quantity = 1,
                            Cost = 500000
                        }
                    }
                },
                //new HouseViewModel(new Uri("yellowHouse/yellowHouse.dae", UriKind.Relative), "Yellow House")
                //{
                //    CameraOffset = new Vector3( 0.0f, 0.0f, -18.0f),

                //    Description = "A yellow house",

                //    BaseItemList = new List<IConstructionListItem>
                //    {
                //        new HouseConstructionItem
                //        {
                //            Name = "2\"6\"x14\" Pine Boards",
                //            Quantity = 30,
                //            Cost = 163
                //        },
                //        new HouseConstructionItem
                //        {
                //            Name = "3/4\" AFG Pipe",
                //            Quantity = 30,
                //            Cost = 280
                //        },
                //        new HouseConstructionItem
                //        {
                //            Name = "Fiberglass",
                //            Quantity = 20,
                //            Cost = 200
                //        }
                //    }
                //},
                new HouseViewModel(new Uri("SaltBox/SaltboxHouse.dae", UriKind.Relative), "Salt Box House")
                {
                    CameraOffset = new Vector3( 0.0f, 2.0f, -19.0f),

                    Description = "A salt box house",

                    BaseItemList = new List<IConstructionListItem>
                    {
                        new HouseConstructionItem
                        {
                            Name = "Base House Price",
                            Quantity = 1,
                            Cost = 200000
                        }
                    }
                },
                //new HouseViewModel(new Uri("HouseTwoStory/HouseTwoStory.dae", UriKind.Relative), "Two Story House")
                //{
                //    CameraOffset = new Vector3( 0.0f, 9.0f, -27.0f),

                //    Description = "A two story house",

                //    BaseItemList = new List<IConstructionListItem>
                //    {
                //        new HouseConstructionItem
                //        {
                //            Name = "2\"6\"x14\" Pine Boards",
                //            Quantity = 30,
                //            Cost = 163
                //        },
                //        new HouseConstructionItem
                //        {
                //            Name = "3/4\" AFG Pipe",
                //            Quantity = 30,
                //            Cost = 280
                //        },
                //        new HouseConstructionItem
                //        {
                //            Name = "Fiberglass",
                //            Quantity = 20,
                //            Cost = 200
                //        }
                //    }
                //},
                new HouseViewModel(new Uri("HouseTwoStoryBrick/HouseTwoStoryBrick.dae", UriKind.Relative), "Two Story Brick House")
                {
                    Interior = new MeshViewModel(new Uri("interior/HouseInterior.dae", UriKind.Relative), "Interior"),

                    CameraOffset = new Vector3( 0.0f, 4.0f, -20.0f),

                    Description = "A two story brick house",

                    BaseItemList = new List<IConstructionListItem>
                    {
                        new HouseConstructionItem
                        {
                            Name = "Base House Price",
                            Quantity = 1,
                            Cost = 300000
                        }
                    }
                },
                new HouseViewModel(new Uri("modHouse/ModHouse.dae", UriKind.Relative), "Modern House")
                {
                    CameraOffset = new Vector3( 0.0f, 2.0f, -14.0f),

                    Description = "A modern house",

                    BaseItemList = new List<IConstructionListItem>
                    {
                        new HouseConstructionItem
                        {
                            Name = "Base House Price",
                            Quantity = 1,
                            Cost = 1300000
                        }
                    }
                }
            };

            SelectedHouse = ((ObservableCollection<HouseViewModel>)Houses)[0];
        }

        private IList<HouseViewModel> m_Houses;
        public IList<HouseViewModel> Houses
        {
            get
            {
                return m_Houses;
            }
            set
            {
                if (m_Houses == value)
                {
                    return;
                }
                m_Houses = value;
                NotifyPropertyChanged("Houses");
            }
        }

        private HouseViewModel m_SelectedHouse;
        public HouseViewModel SelectedHouse
        {
            get
            {
                return m_SelectedHouse;
            }
            set
            {
                if (m_SelectedHouse == value)
                {
                    return;
                }
                m_SelectedHouse = value;
                NotifyPropertyChanged("SelectedHouse");

                // When a house gets selected, make sure it starts loading.
                if (m_SelectedHouse != null)
                {
                    m_SelectedHouse.Load();

                    if (m_SelectedHouse.Interior != null)
                    {
                        m_SelectedHouse.Interior.Load();
                    }
                }
            }
        }
    }
}
