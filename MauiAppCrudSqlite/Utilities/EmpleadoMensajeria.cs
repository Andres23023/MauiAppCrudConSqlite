using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace MauiAppCrudSqlite.Utilities
{
    public class EmpleadoMensajeria : ValueChangedMessage<EmpleadoMensaje>
    {

        public EmpleadoMensajeria(EmpleadoMensaje value): base(value)
        {
            
        }
    }
}
