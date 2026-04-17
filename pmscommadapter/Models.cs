// Version update - Build 1.24
using System.Net;
using System.Net.Sockets;
//using System.Windows.Forms;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class Models
    {
        public EndPoint epLocal, epRemote;
        public Socket sck;
        public string localIp;
        public string localPort;
        public string remoteIp;
        public string remotePort;
    }

    public class Product
    {
        public int Id { get; set; }
        public string PName { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public float Price { get; set; }
    }

    public class CommunicationDtls
    {
        public int Id { get; set; }
        public string IpAddress { get; set; }
        public string Port { get; set; }
        public string RoomNo { get; set; }
        public string DateTimeStamp { get; set; }
        public string BarSts { get; set; }
        public string TrasactionDtls { get; set; }
        public BillingInfo GuestDtls { get; set; }
    }

    public class GuestInfo
    {
        public string GuestName { get; set; }
        public string GuestID { get; set; }
        public List<Product> ProductList { get; set; }
    }

    public class BillingInfo
    {
        public GuestInfo GustInfo { get; set; }
        public string InvoiceNo { get; set; }
        public string Amount { get; set; }
    }

    //public class BarAllocation
    //{
    //    public Button BtnSnsrPosition { get; set; }
    //    public Product DedicatedPrdct { get; set; }
    //}

    public class Events
    {
        public int EventID { get; set; }
        public string Event_Name { get; set; }
        public string Event_SourceIP { get; set; }
        public int Event_SourcePort { get; set; }
        public string Event_DestinationIP { get; set; }
        public int Event_DestinationPort { get; set; }
        public string Event_Message { get; set; }
    }

    //public class IPData : SmallCmd
    //{
    //    public string myBarAddress { get; set; }
    //    public dynamic myData { get; set; }
    //}

    public class SetLockIntentionCmdObj
    {
        public int myIntendedState { get; set; }
        public int myRequestor { get; set; }
        public int myTimeout { get; set; }
        public int myType { get; set; }
        public int myResult { get; set; }
        public int mySize { get; set; }
        public dynamic myData { get; set; }
        public int myDataOffset { get; set; }
        public bool myIsReply { get; set; }
        public int mySeqN { get; set; }
    }

    //public class IPCommCmd
    //{
    //    public string myBarID { get; set; }
    //    public bool myMisconfigured { get; set; }
    //    public bool myDirectConnected { get; set; }
    //    public int myType { get; set; }
    //    public int myResult { get; set; }
    //    public int mySize { get; set; }
    //    public dynamic myData { get; set; }
    //    public int myBarAddress { get; set; }
    //    public int myIntendedState { get; set; }
    //    public int myRequestor { get; set; }
    //    public int myTimeout { get; set; }
    //    public int myDataOffset { get; set; }
    //    public bool myIsReply { get; set; }
    //    public int mySeqN { get; set; }
    //}
}
