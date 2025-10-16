using MyProject.Domain.Common;
using MyProject.Domain.Entities;

namespace MyProject.Domain.Events;

public class MenuUpdatedEvent : BaseEvent
{
    public MenuUpdatedEvent(Menu menu)
    {
        Menu = menu;
    }

    public Menu Menu { get; }
}
