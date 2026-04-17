/// 
namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -           
    /// <summary>
    /// Handheld-generated event with refill ID    
    
    /// </summary>
    public interface IRefillEvent : IAddressedEvent
	{
        /// <returns> the refill ID </returns>
        int getRefillID();

    }

}