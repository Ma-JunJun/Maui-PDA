using Android.App;
using Android.Content;
using Android.Util;
using Android.Widget;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using Java.Lang;
using ListenBroadcast.Entity;
using ListenBroadcast.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace ListenBroadcast.vm
{
    public partial class MainPageVM : ObservableObject
    {
        public MainPageVM()
        {
            Tag = this.GetType().Name;
            broadcastDatas = [];
            // Replace MessagingCenter (internal/inaccessible) with CommunityToolkit WeakReferenceMessenger
            WeakReferenceMessenger.Default.Register<ValueChangedMessage<BroadcastDataType>>(this, (r, msg) =>
            {
                BroadcastDatas.Add(msg.Value);
            });
        }
        public string Tag;
        [ObservableProperty]
        public ObservableCollection<BroadcastDataType> broadcastDatas;
        BroadcastReceiver receiver;


        //https://juejin.cn/post/7136760778098966542 各大PDA品牌扫描后发送的广播，以及传输值名称。
        [ObservableProperty]
        private string action = "com.android.server.scannerservice.broadcast";

        [RelayCommand]
        private void OnStartListen(Entry entry)
        {
            entry.IsEnabled = false;
            Toast.MakeText(Android.App.Application.Context, "开始监听", ToastLength.Short).Show();

            var context = Android.App.Application.Context;
            receiver = new BroadcastListenService();
            context.RegisterReceiver(receiver, new IntentFilter(Action));
        }

        [RelayCommand]
        private void OnStopListen(Entry entry)
        {
            entry.IsEnabled = true;
            Toast.MakeText(Android.App.Application.Context, "停止监听", ToastLength.Short).Show();

            var context = Android.App.Application.Context;
            if (receiver != null)
            {
                context.UnregisterReceiver(receiver);
                receiver = null;
            }
        }

        
    }
}
