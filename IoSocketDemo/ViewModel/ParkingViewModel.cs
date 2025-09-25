using IoSocketDemo.Models;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
namespace IoSocketDemo.ViewModel
{
  public class ParkingViewModel : INotifyPropertyChanged
    {
        private ParkingMessage _latestMessage;
        private readonly SocketManager _socketManager = new();

        public ParkingMessage LatestMessage
        {
            get => _latestMessage;
            set
            {
                _latestMessage = value;
                OnPropertyChanged();
            }
        }

        public void Start()
        {
            _socketManager.Connect(message =>
            {
                LatestMessage = message;
            });
        }

        public void Stop()
        {
            _socketManager.Disconnect();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
