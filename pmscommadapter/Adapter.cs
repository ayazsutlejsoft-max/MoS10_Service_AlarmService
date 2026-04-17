using FlexiBarStub4.barcommadapter;
namespace FlexiBarStub4.flexibar.pmscommadapter
{


    /// RD - 9/9/2022 -  
    /// <summary>
    /// Interface describing methods used to communicate with a PMS via an adapter. 
    /// NOT used for adapters used to communicate with the web application. 
    /// 
    /// </summary>


    public interface Adapter<T,S> where T : FlexiBarStub4.flexibar.mesgs.Sendable where S: MinibarConfig
	{

     public bool sendMessage(T msg);
     public MinibarConfig getConfig();
     public void setConfig(S pConfig);
     public void stop();
     public void openPort();
     public void closePort();
     public bool isOffline { get;  }

    }
}