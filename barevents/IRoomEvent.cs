/// 
namespace FlexiBarStub4.flexibar.barevents
{
	/// RD - 31/07/2022 -       
 /// /// <summary>	 
 /// Describes room events 
 /// </summary>
    public interface IRoomEvent : IHandheldEvent
	{
        /// <returns> the room ID </returns>
        int getRoomID();
    }

}