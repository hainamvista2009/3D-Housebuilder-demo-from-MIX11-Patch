using System.ComponentModel;
using System.Collections.Generic;
using System.Windows.Media;

namespace HouseBuilder.ViewModels
{
    public class Main : ViewModel
    {
        private HouseSelector m_Selector;
        public HouseSelector Selector
        {
            get
            {
                return m_Selector;
            }
            set
            {
                if (m_Selector == value)
                {
                    return;
                }
                m_Selector = value;
                NotifyPropertyChanged("Selector");
            }
        }

        private HouseDetails m_Details;
        public HouseDetails Details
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

        private HouseConstructionList m_ConstructionList;
        public HouseConstructionList ConstructionList
        {
            get
            {
                return m_ConstructionList;
            }
            set
            {
                if (m_ConstructionList == value)
                {
                    return;
                }
                m_ConstructionList = value;
                NotifyPropertyChanged("ConstructionList");
            }
        }

        private HouseBuilderState m_State = HouseBuilderState.Unknown;
        public HouseBuilderState State
        {
            get
            {
                return m_State;
            }
            set
            {
                if (m_State == value)
                {
                    return;
                }
                m_State = value;

                switch (m_State)
                {
                    case HouseBuilderState.SelectHouseState:
                        AutoRotationVelocity = .4f;
                        IsCameraKeyboardControlEnabled = false;
                        break;
                    case HouseBuilderState.AddDetailsState:
                        AutoRotationVelocity = 0;
                        IsCameraKeyboardControlEnabled = true;
                        break;
                    case HouseBuilderState.ConstructionListState:
                        AutoRotationVelocity = .4f;
                        ConstructionList.BuildList();
                        IsCameraKeyboardControlEnabled = false;
                        break;
                }
                NotifyPropertyChanged("State");
            }
        }

        private bool m_IsCameraKeyboardControlEnabled;
        public bool IsCameraKeyboardControlEnabled
        {
            get
            {
                return m_IsCameraKeyboardControlEnabled;
            }
            set
            {
                if (m_IsCameraKeyboardControlEnabled == value)
                {
                    return;
                }
                m_IsCameraKeyboardControlEnabled = value;
                NotifyPropertyChanged("IsCameraKeyboardControlEnabled");
            }
        }

        private float m_AutoRotationVelocity;
        public float AutoRotationVelocity
        {
            get
            {
                return m_AutoRotationVelocity;
            }
            set
            {
                if (m_AutoRotationVelocity == value)
                {
                    return;
                }
                m_AutoRotationVelocity = value;
                NotifyPropertyChanged("AutoRotationVelocity");
            }
        }



        private IList<System.Windows.Media.SolidColorBrush> m_HouseAccentColorOptions = new List<System.Windows.Media.SolidColorBrush>
            {
                new System.Windows.Media.SolidColorBrush(Color.FromArgb(255,110,25,25)), // maroon
                new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green),
                new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Brown),
                new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Yellow),
                //new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Magenta),
                new System.Windows.Media.SolidColorBrush(Color.FromArgb(255,50,25,90)), //purple
                new System.Windows.Media.SolidColorBrush(Color.FromArgb(255,25,25,90)), // navy
                //new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Blue),
            };

        public IList<System.Windows.Media.SolidColorBrush> HouseAccentColorOptions
        {
            get
            {
                return m_HouseAccentColorOptions;
            }
            set
            {
                if (m_HouseAccentColorOptions == value)
                {
                    return;
                }
                m_HouseAccentColorOptions = value;
                NotifyPropertyChanged("HouseAccentColorOptions");
            }
        }


        private System.Windows.Media.SolidColorBrush m_HouseAccentColor;
        public System.Windows.Media.SolidColorBrush HouseAccentColor
        {
            get
            {
                return m_HouseAccentColor;
            }
            set
            {
                if (m_HouseAccentColor == value)
                {
                    return;
                }
                m_HouseAccentColor = value;
                NotifyPropertyChanged("HouseAccentColor");
            }
        }

        public Main()
        {
            ConstructionList = new HouseConstructionList(this);
            Selector = new HouseSelector(this);
            Details = new HouseDetails(this);

            if (!DesignerProperties.IsInDesignTool)
            {
                IsSelectHouseState = true;
            }
            else
            {
                HouseAccentColor = HouseAccentColorOptions[1];
            }

            
        }

        #region State Selection Properties
        private bool m_IsSelectHouseState;
        public bool IsSelectHouseState
        {
            get
            {
                return m_IsSelectHouseState;
            }
            set
            {
                if (m_IsSelectHouseState == value)
                {
                    return;
                }
                if ((m_IsSelectHouseState = value))
                {
                    State = HouseBuilderState.SelectHouseState;
                }
                NotifyPropertyChanged("IsSelectHouseState");
            }
        }

        private bool m_IsAddDetailsState;
        public bool IsAddDetailsState
        {
            get
            {
                return m_IsAddDetailsState;
            }
            set
            {
                if (m_IsAddDetailsState == value)
                {
                    return;
                }
                if ((m_IsAddDetailsState = value))
                {
                    State = HouseBuilderState.AddDetailsState;
                }
                NotifyPropertyChanged("IsAddDetailsState");
            }
        }

        private bool m_IsConstructionListState;
        public bool IsConstructionListState
        {
            get
            {
                return m_IsConstructionListState;
            }
            set
            {
                if (m_IsConstructionListState == value)
                {
                    return;
                }
                if ((m_IsConstructionListState = value))
                {
                    State = HouseBuilderState.ConstructionListState;
                }
                NotifyPropertyChanged("IsConstructionListState");
            }
        } 
        #endregion
    }
}
