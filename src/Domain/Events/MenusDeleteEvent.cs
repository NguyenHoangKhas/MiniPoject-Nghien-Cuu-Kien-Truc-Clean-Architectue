
namespace MyProject.Domain.Events;

public class MenusDeleteEvent : BaseEvent
{
    public Guid MenuId { get; }
    public MenusDeleteEvent(Guid menuId)
    {
        MenuId = menuId;
    }
}
