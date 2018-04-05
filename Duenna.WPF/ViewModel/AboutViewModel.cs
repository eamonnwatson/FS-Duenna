using Duenna.WPF.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using System.Reflection;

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
#elif RC
            ProgramVersion += " RELEASE CANDIDATE";
#endif

            CloseCommand = new RelayCommand<ICloseable>(window => window.Close());

        }

    }
}
