using Duenna.WPF.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.ViewModel
{
    public class AboutViewModel : ViewModelBase
    {
        private string programVersion;
        public string ProgramVersion
        {
            get { return programVersion; }
            set { Set(ref programVersion, value); }
        }

        public RelayCommand<ICloseable> CloseCommand { get; private set; }
        
        public AboutViewModel()
        {
            var ver = Assembly.GetExecutingAssembly().GetName(false).Version;
            ProgramVersion = $"V{ver}";
#if BETA
            ProgramVersion += " BETA";
#endif

            CloseCommand = new RelayCommand<ICloseable>(window => window.Close());

        }

    }
}
