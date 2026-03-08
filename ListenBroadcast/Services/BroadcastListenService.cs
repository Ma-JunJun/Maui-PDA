using Android.Content;
using ListenBroadcast.Entity;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace ListenBroadcast.Services
{
     internal class BroadcastListenService : Android.Content.BroadcastReceiver
    {
   

        public override void OnReceive(Context? context, Intent? intent)
        {
            string scannerdata = intent?.GetStringExtra("scannerdata") ?? "";
            string codetype = intent?.GetStringExtra("codetype") ?? "";

            var data = new BroadcastDataType
            {
                scannerdata = scannerdata,
                codetype = codetype
            };

            // Send the scanned data to the view model using CommunityToolkit messenger
            WeakReferenceMessenger.Default.Send(new ValueChangedMessage<BroadcastDataType>(data));
        }
    }
}
