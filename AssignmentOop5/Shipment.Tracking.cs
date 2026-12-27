using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop5
{
    internal abstract partial class Shipment
    {
        private string status="Pending";
        public string GetTrackingStatus()
        {
            return status;
        }
        public void UpdateTrackingStatus(string newStatus)
        {
            if (newStatus != null)
            {  status = newStatus;
                OnTrackingStatusChanged(newStatus);
             }
                
        }
        partial void OnTrackingStatusChanged(string newStatus);

    }
}
