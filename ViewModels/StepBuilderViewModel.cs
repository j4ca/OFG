using Microsoft.Win32;
using OFG.Helpers;
using OFG.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;

namespace OFG.ViewModels
{
    public class StepBuilderViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<Step> AvailableSteps { get; } = new ObservableCollection<Step>();
        public ObservableCollection<AttributeViewModel> StepAttributes { get; } = new ObservableCollection<AttributeViewModel>();

        public ObservableCollection<Step> AddedSteps { get; } = new ObservableCollection<Step>();

        private Step _selectedStep;
        public Step SelectedStep
        {
            get => _selectedStep;
            set
            {
                if (_selectedStep != value)
                {
                    _selectedStep = value;
                    OnPropertyChanged();
                    LoadCurrentStepAttributes();
                }
            }
        }

        public StepBuilderViewModel()
        {
            LoadAvailableSteps();
        }

        private void LoadCurrentStepAttributes()
        {
            StepAttributes.Clear();
            if (SelectedStep != null && SelectedStep.Attributes != null)
            {
                foreach (var attr in SelectedStep.Attributes)
                {
                    var attrViewModel = new AttributeViewModel(attr.Key)
                    {
                        Value = attr.Value
                    };

                    if (attr.Key == "ExactMatch" || attr.Key == "PartialMatch")
                    {
                        attrViewModel.ControlType = AttributeControlType.CheckBox;
                    }

                    if (attr.Key == "Mechanism")
                    {
                        attrViewModel.ControlType = AttributeControlType.ComboBox;
                        attrViewModel.Options.Add("ID");
                        attrViewModel.Options.Add("NAME");
                        attrViewModel.Options.Add("XPATH");
                        attrViewModel.Options.Add("CSSSELECTOR");
                        attrViewModel.Options.Add("CLASSNAME");
                        attrViewModel.Options.Add("TAGNAME");
                        attrViewModel.Options.Add("LINKTEXT");
                        attrViewModel.Options.Add("PARTIALLINKTEXT");
                    }

                    StepAttributes.Add(attrViewModel);
                }
            }
        }

        private void LoadAvailableSteps()
        {
            AvailableSteps.Add(new Step
            {
                TagName = "GoToURL",
                Attributes = new Dictionary<string, string>
                {
                    { "URL", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "RefreshPage"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrollToElement",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SwitchToFrameByWebElement",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SwitchToFrameByIndex",
                Attributes = new Dictionary<string, string>
                {
                    { "Index", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SwitchToFrameByName",
                Attributes = new Dictionary<string, string>
                {
                    { "Name", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SwitchToParentFrame"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SwitchToDefaultContent"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SwitchToWindow",
                Attributes = new Dictionary<string, string>
                {
                    { "Name", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ClickElement",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ClickElementByInnerText",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "InnerText", "" },
                    { "ExactMatch", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ExecuteJS"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "EnterData",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "Data", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "EnterDataWithCustomDelay",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "Data", "" },
                    { "Delay", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ClearElement",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SelectOptionByText",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "Text", "" },
                    { "PartialMatch", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SelectOptionByValue",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "Value", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SelectOptionByIndex",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "Index", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "Wait",
                Attributes = new Dictionary<string, string>
                {
                    { "Seconds", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "WaitForPageToLoad"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "WaitForElementToBeDisplayed",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "WaitForCAPTCHAToBeResolvedIfExists"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeWindowHandles",
                Attributes = new Dictionary<string, string>
                {
                    { "SaveAs", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeCurrentWindowHandle",
                Attributes = new Dictionary<string, string>
                {
                    { "SaveAs", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeElementInnerText",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeElementInnerTextByInnerText",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "InnerText", "" },
                    { "ExactMatch", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeConfirmation",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeConfirmationByElementInnerText",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "InnerText", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeConfirmationByElementInnerTextLength",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "Length", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ScrapeConfirmationByElementInnerTextApproxLength",
                Attributes = new Dictionary<string, string>
                {
                    { "Mechanism", "" },
                    { "Anchor", "" },
                    { "LimitA", "" },
                    { "LimitB", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ShowWindow"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "HideWindow"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "FormatProperty",
                Attributes = new Dictionary<string, string>
                {
                    { "Name", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "FormatConfirmation"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "FormatVariable",
                Attributes = new Dictionary<string, string>
                {
                    { "Name", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "FailTransaction",
                Attributes = new Dictionary<string, string>
                {
                    { "Reason", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "EscalateTransaction",
                Attributes = new Dictionary<string, string>
                {
                    { "Reason", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ConfirmTransaction"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "SeparateWords",
                Attributes = new Dictionary<string, string>
                {
                    { "Data", "" },
                    { "Separator", "" },
                    { "SaveAs", "" }
                }
            });

            AvailableSteps.Add(new Step
            {
                TagName = "Break"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "Continue"
            });

            AvailableSteps.Add(new Step
            {
                TagName = "ConfirmData",
                Attributes = new Dictionary<string, string>
                {
                    { "Data", "" },
                    { "Color", "" }
                }
            });
        }


        private ICommand _addStepCommand;
        public ICommand AddStepCommand
        {
            get
            {
                _addStepCommand = new RelayCommand(p =>
                {
                    var stepToAdd = new Step
                    {
                        TagName = SelectedStep.TagName,
                        Attributes = StepAttributes.ToDictionary(a => a.Name, a => a.Value ?? string.Empty)
                    };

                    AddedSteps.Add(stepToAdd);

                    foreach (var attr in StepAttributes)
                    {
                        if (attr.Options.Count > 0)
                        {
                            attr.Value = attr.Options.FirstOrDefault();
                        }
                        else
                        {
                            attr.Value = string.Empty;
                        }
                    }
                });

                return _addStepCommand;
            }
        }


        private ICommand _clearAttributesCommand;
        public ICommand ClearAttributesCommand
        {
            get
            {
                _clearAttributesCommand = new RelayCommand(p =>
                {
                    foreach (var attr in StepAttributes)
                    {
                        if (attr.Options.Count > 0)
                        {
                            attr.Value = attr.Options.FirstOrDefault();
                        }
                        else
                        {
                            attr.Value = string.Empty;
                        }
                    }
                });
                return _clearAttributesCommand;
            }
        }


        private ICommand _generateXMLFileCommand;
        public ICommand GenerateXMLFileCommand
        {
            get
            {
                _generateXMLFileCommand = new RelayCommand(p =>
                {
                    var file = new StepFile
                    {
                        Steps = AddedSteps.ToList()
                    };

                    var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), file.ToXElement());

                    var saveDialog = new SaveFileDialog
                    {
                        Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*",
                        FileName = "Steps.xml",
                        DefaultExt = ".xml"
                    };

                    var result = saveDialog.ShowDialog();
                    if (result == true)
                    {
                        doc.Save(saveDialog.FileName);
                        MessageBox.Show("XML generated and saved.", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                });

                return _generateXMLFileCommand;
            }
        }

    }
}
