using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using HouseBuilder.Commands;
using Microsoft.Xna.Framework;
using HouseBuilder.ViewModels.DetailViewModels;

namespace HouseBuilder.ViewModels
{
    public class HouseDetails : ViewModel
    {
        private Main m_MainViewModel;

        public HouseDetails(Main main)
        {
            m_MainViewModel = main;
            

            Details = new ObservableCollection<DetailViewModel>
            {
                new DoorViewModel(new Uri("door1/door2.dae", UriKind.Relative), "Door")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "A simple door.",
                    MaterialType = main.ConstructionList.DoorMaterialTypes[0],

                    Cost = 200
                },

                //new DoorViewModel(new Uri("SteelDoor/SteelDoor.dae", UriKind.Relative), "Steel Door")
                //{
                //    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                //    Description = "A strong steel door.",
                //    MaterialType = main.ConstructionList.DoorMaterialTypes[0],

                //    Cost = 250
                //},
                
                //new DoorViewModel(new Uri("WoodDoor/WoodDoor.dae", UriKind.Relative), "Wood Door")
                //{
                //    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                //    Description = "A wooden door.",
                //    MaterialType = main.ConstructionList.DoorMaterialTypes[0],

                //    Cost = 220
                //},

                new DoorViewModel(new Uri("garageDoor/GarageDoor.dae", UriKind.Relative), "Garage Door")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "A car garage door.",
                    MaterialType = main.ConstructionList.DoorMaterialTypes[0],

                    Cost = 300
                },

                new LightViewModel(new Uri("lamp/Lamp.dae", UriKind.Relative), "Lamp")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "A stylish lamp.",

                    Cost = 60
                },

                new WindowViewModel(new Uri("Lwindow/Lwindow.dae", UriKind.Relative), "Large Window")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "A large window",
                    MaterialType = main.ConstructionList.WindowMaterialTypes[0],

                    Cost = 110
                },

                new DetailViewModel(new Uri("Planter/Planter.dae", UriKind.Relative), "Planter")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(-90)),
                    Description = "A planter.",

                    Cost = 20
                },

                new WindowViewModel(new Uri("shutter/Shutter.dae", UriKind.Relative), "Shutter")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "Shutter with blinds.",
                    MaterialType = main.ConstructionList.WindowMaterialTypes[0],

                    Cost = 50
                },

                new WindowViewModel(new Uri("Swindow/Swindow.dae", UriKind.Relative), "Small Window")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "A small single paned window.",
                    MaterialType = main.ConstructionList.WindowMaterialTypes[0],

                    Cost = 90
                },

                new DetailViewModel(new Uri("steps/Steps.dae", UriKind.Relative), "Steps")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(-90)),
                    Description = "Concrete steps.",

                    Cost = 120
                },

                new DetailViewModel(new Uri("StovePipe/StovePipe.dae", UriKind.Relative), "Stove Pipe")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Left, MathHelper.ToRadians(-90)),
                    Description = "A stove pipe.",

                    Cost = 90
                },

                new DoorViewModel(new Uri("frenchDoor/frenchDoor.dae", UriKind.Relative), "French Door")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "French door.",
                    MaterialType = main.ConstructionList.DoorMaterialTypes[0],

                    Cost = 230
                },
                
                new WindowViewModel(new Uri("bayWindow/bayWindow.dae", UriKind.Relative), "Bay Window")
                {
                    NormalOrientation = Matrix.CreateFromAxisAngle(Vector3.Up, MathHelper.ToRadians(0)),
                    Description = "Stylish bay window.",
                    MaterialType = main.ConstructionList.WindowMaterialTypes[0],

                    Cost = 500
                }
            };


            PlaceDetailCommand = new DelegateCommand<DetailViewModel>
            {
                ExecuteCommand = delegate(DetailViewModel detail)
                {
                    if (main.Selector.SelectedHouse != null)
                    {
                        main.Selector.SelectedHouse.Details.Add(detail);
                    }
                }
            };
        }



        private IList<DetailViewModel> m_Details;
        public IList<DetailViewModel> Details
        {
            get
            {
                return m_Details;
            }
            set
            {
                if (m_Details == value)
                {
                    return;
                }
                m_Details = value;
                NotifyPropertyChanged("Details");
            }
        }

        public ICommand PlaceDetailCommand { get; private set; }

        private DetailViewModel m_SelectedDetail;
        public DetailViewModel SelectedDetail
        {
            get
            {
                return m_SelectedDetail;
            }
            set
            {
                if (m_SelectedDetail == value)
                {
                    return;
                }
                if ((m_SelectedDetail = value) != null)
                {
                    m_SelectedDetail.Load();
                }

                NotifyPropertyChanged("SelectedDetail");
            }
        }

    }
}
